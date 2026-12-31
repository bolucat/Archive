//! Handle-based trust checks for service-owned files and their ancestors.
use crate::acl::{ADMINISTRATORS_GROUP_SID, SYSTEM_SID};
use anyhow::{Result, ensure};
use std::{
    fs::File,
    os::windows::{ffi::OsStrExt, io::AsRawHandle},
    path::Path,
    ptr,
};
use windows::{
    Win32::{
        Foundation::{HANDLE, HLOCAL, LocalFree},
        Security::{Authorization::*, *},
        Storage::FileSystem::*,
        System::SystemServices::{ACCESS_ALLOWED_ACE_TYPE, ACCESS_DENIED_ACE_TYPE},
    },
    core::{PCWSTR, PWSTR, w},
};

const TRUSTED_INSTALLER: &str = "S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464";

struct Local(HLOCAL);
impl Drop for Local {
    fn drop(&mut self) {
        // SAFETY: constructed only for owned LocalAlloc results below.
        unsafe {
            let _ = LocalFree(Some(self.0));
        }
    }
}

unsafe fn trusted(sid: PSID) -> Result<bool> {
    ensure!(!sid.0.is_null(), "missing owner");
    let mut text = PWSTR::null();
    // SAFETY: caller holds the descriptor owning this SID through conversion.
    unsafe { ConvertSidToStringSidW(sid, &mut text)? };
    let _text = Local(HLOCAL(text.0.cast()));
    let text = unsafe { text.to_string()? };
    Ok(matches!(
        text.as_str(),
        SYSTEM_SID | ADMINISTRATORS_GROUP_SID | TRUSTED_INSTALLER
    ))
}

pub fn verify(file: &File, dir: bool, ancestor: bool) -> Result<()> {
    let handle = HANDLE(file.as_raw_handle());
    let mut info = BY_HANDLE_FILE_INFORMATION::default();
    // SAFETY: file remains open, all output buffers live through their calls.
    unsafe { GetFileInformationByHandle(handle, &mut info)? };
    ensure!(
        info.dwFileAttributes & FILE_ATTRIBUTE_REPARSE_POINT.0 == 0,
        "reparse point"
    );
    ensure!(dir || info.nNumberOfLinks == 1, "multiple links");
    let mut owner = PSID::default();
    let mut acl = ptr::null_mut();
    let mut sd = PSECURITY_DESCRIPTOR::default();
    unsafe {
        GetSecurityInfo(
            handle,
            SE_FILE_OBJECT,
            OWNER_SECURITY_INFORMATION | DACL_SECURITY_INFORMATION,
            Some(&mut owner),
            None,
            Some(&mut acl),
            None,
            Some(&mut sd),
        )
        .ok()?;
    }
    let _sd = Local(HLOCAL(sd.0));
    // SAFETY: owner, DACL and ACEs refer to the live system descriptor.
    unsafe {
        ensure!(
            trusted(owner)? && !acl.is_null(),
            "untrusted owner or missing DACL"
        );
        for index in 0..(*acl).AceCount {
            let mut ace = ptr::null_mut();
            GetAce(acl, index.into(), &mut ace)?;
            let header = &*ace.cast::<ACE_HEADER>();
            if header.AceFlags & INHERIT_ONLY_ACE.0 as u8 != 0
                || u32::from(header.AceType) == ACCESS_DENIED_ACE_TYPE
            {
                continue;
            }
            ensure!(
                u32::from(header.AceType) == ACCESS_ALLOWED_ACE_TYPE,
                "unsupported ACE"
            );
            let allow = &*ace.cast::<ACCESS_ALLOWED_ACE>();
            // System ancestors (e.g. ProgramData) may grant creation of
            // unrelated siblings. They must never allow child replacement.
            let mut forbidden =
                DELETE.0 | WRITE_DAC.0 | WRITE_OWNER.0 | FILE_DELETE_CHILD.0 | 0x50000000;
            if !ancestor {
                forbidden |= FILE_WRITE_DATA.0
                    | FILE_APPEND_DATA.0
                    | FILE_WRITE_ATTRIBUTES.0
                    | FILE_WRITE_EA.0;
            }
            if allow.Mask & forbidden != 0 {
                ensure!(
                    trusted(PSID(ptr::addr_of!(allow.SidStart).cast_mut().cast()))?,
                    "untrusted writer"
                );
            }
        }
    }
    Ok(())
}

/// Apply a protected DACL at creation so no inherited writer can race setup.
pub fn create_private(path: &Path) -> Result<()> {
    let path: Vec<_> = path.as_os_str().encode_wide().chain([0]).collect();
    let mut sd = PSECURITY_DESCRIPTOR::default();
    // SAFETY: both strings are terminated, sd is retained through creation.
    unsafe {
        ConvertStringSecurityDescriptorToSecurityDescriptorW(
            w!("O:BAD:P(A;OICI;FA;;;SY)(A;OICI;FA;;;BA)"),
            SDDL_REVISION_1,
            &mut sd,
            None,
        )?;
        let _sd = Local(HLOCAL(sd.0));
        let attrs = SECURITY_ATTRIBUTES {
            nLength: size_of::<SECURITY_ATTRIBUTES>() as u32,
            lpSecurityDescriptor: sd.0,
            bInheritHandle: false.into(),
        };
        CreateDirectoryW(PCWSTR(path.as_ptr()), Some(&attrs))?;
    }
    Ok(())
}
