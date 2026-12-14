using Microsoft.Win32.SafeHandles;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;

namespace Box.Installer
{
    public static class DirectoryAccessControl
    {
        public static bool ContainsReparsePoint(string path)
        {
            foreach (var item in new DirectoryInfo(path).EnumerateFileSystemInfos())
            {
                if ((item.Attributes & FileAttributes.ReparsePoint) != 0) return true;
                if (item is DirectoryInfo && ContainsReparsePoint(item.FullName)) return true;
            }
            return false;
        }

        public static void SetDataDirectoryAccessControl(string path, string userId)
        {
            var system = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
            var admins = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
            var user = string.IsNullOrEmpty(userId) ? null : new SecurityIdentifier(userId);
            var owner = user == null ? system : admins;
            var acl = new DirectorySecurity();
            acl.SetAccessRuleProtection(true, false);
            foreach (var sid in new[] { system, admins, user })
            {
                if (sid == null) continue;
                acl.AddAccessRule(new FileSystemAccessRule(sid, FileSystemRights.FullControl,
                    InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                    PropagationFlags.None, AccessControlType.Allow));
            }
            const AccessControlSections access = AccessControlSections.Access;
            var current = Directory.GetAccessControl(path, AccessControlSections.Owner | access);
            if (!owner.Equals(current.GetOwner(typeof(SecurityIdentifier))))
            {
                var start = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "icacls.exe"),
                    "\"" + path.TrimEnd('\\') + "\" /setowner *" + owner.Value + " /Q")
                {
                    UseShellExecute = false, CreateNoWindow = true
                };
                using var process = Process.Start(start);
                process.WaitForExit();
                if (process.ExitCode != 0) throw new Win32Exception(process.ExitCode);
            }
            if (current.GetSecurityDescriptorSddlForm(access) != acl.GetSecurityDescriptorSddlForm(access))
                Directory.SetAccessControl(path, acl);
        }

        internal static int PrepareApplicationData(string path, string id, string userId)
        {
            if (string.IsNullOrWhiteSpace(id)) return 25;
            var directory = Directory.CreateDirectory(path);
            if ((directory.Attributes & FileAttributes.ReparsePoint) != 0) return 25;
            var existingId = ReadDirectoryMarker(directory.FullName);
            if (existingId != id && (!string.IsNullOrWhiteSpace(existingId) || directory.EnumerateFileSystemInfos().Any()))
                return 25;
            if (string.IsNullOrEmpty(userId))
            {
                using var identity = WindowsIdentity.GetCurrent();
                userId = identity.User.Value;
            }
            SetDataDirectoryAccessControl(directory.FullName, userId);
            if (existingId != id) WriteDirectoryMarker(directory.FullName, id);
            return 0;
        }

        private const uint MaximumAllowed = 0x02000000;
        private const uint ShareRead = 0x00000001;
        private const uint ShareWrite = 0x00000002;
        private const uint ShareDelete = 0x00000004;
        private const uint OpenExisting = 3;
        private const uint CreateAlways = 2;
        private const uint GenericRead = 0x80000000;
        private const uint GenericWrite = 0x40000000;
        private const uint OpenReparsePoint = 0x00200000;
        private const uint BackupSemantics = 0x02000000;
        private const int FileObject = 1;
        private const uint DiscretionaryAccessControlListSecurityInformation = 0x00000004;

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFile(
            string fileName,
            uint desiredAccess,
            uint shareMode,
            IntPtr securityAttributes,
            uint creationDisposition,
            uint flagsAndAttributes,
            IntPtr templateFile
        );

        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetSecurityDescriptorDacl(
            IntPtr securityDescriptor,
            [MarshalAs(UnmanagedType.Bool)] out bool discretionaryAccessControlListPresent,
            out IntPtr discretionaryAccessControlList,
            [MarshalAs(UnmanagedType.Bool)] out bool discretionaryAccessControlListDefaulted
        );

        [DllImport("advapi32.dll")]
        private static extern uint SetSecurityInfo(
            SafeFileHandle handle,
            int objectType,
            uint securityInformation,
            IntPtr owner,
            IntPtr group,
            IntPtr discretionaryAccessControlList,
            IntPtr systemAccessControlList
        );

        public static void SetCurrentDirectoryAccessControl(string path, byte[] securityDescriptor)
        {
            using (SafeFileHandle handle = CreateFile(
                path,
                MaximumAllowed,
                ShareRead | ShareWrite | ShareDelete,
                IntPtr.Zero,
                OpenExisting,
                OpenReparsePoint | BackupSemantics,
                IntPtr.Zero
            ))
            {
                if (handle.IsInvalid)
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }
                IntPtr descriptor = Marshal.AllocHGlobal(securityDescriptor.Length);
                try
                {
                    Marshal.Copy(securityDescriptor, 0, descriptor, securityDescriptor.Length);
                    bool accessControlListPresent;
                    bool accessControlListDefaulted;
                    IntPtr accessControlList;
                    if (!GetSecurityDescriptorDacl(
                        descriptor,
                        out accessControlListPresent,
                        out accessControlList,
                        out accessControlListDefaulted
                    ))
                    {
                        throw new Win32Exception(Marshal.GetLastWin32Error());
                    }
                    if (!accessControlListPresent || accessControlList == IntPtr.Zero)
                    {
                        throw new InvalidOperationException("The directory has an empty access control list.");
                    }
                    uint result = SetSecurityInfo(
                        handle,
                        FileObject,
                        DiscretionaryAccessControlListSecurityInformation,
                        IntPtr.Zero,
                        IntPtr.Zero,
                        accessControlList,
                        IntPtr.Zero
                    );
                    if (result != 0)
                    {
                        throw new Win32Exception((int)result);
                    }
                }
                finally
                {
                    Marshal.FreeHGlobal(descriptor);
                }
            }
        }

        public static string ReadDirectoryMarker(string path)
        {
            SafeFileHandle handle = CreateFile(
                path + ":sing-box.installation-id",
                GenericRead,
                ShareRead | ShareWrite | ShareDelete,
                IntPtr.Zero,
                OpenExisting,
                BackupSemantics,
                IntPtr.Zero
            );
            if (handle.IsInvalid)
            {
                int error = Marshal.GetLastWin32Error();
                handle.Dispose();
                if (error == 2 || error == 3)
                {
                    return null;
                }
                throw new Win32Exception(error);
            }
            using (FileStream stream = new FileStream(handle, FileAccess.Read))
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8, false))
            {
                return reader.ReadToEnd();
            }
        }

        public static void WriteDirectoryMarker(string path, string value)
        {
            SafeFileHandle handle = CreateFile(
                path + ":sing-box.installation-id",
                GenericWrite,
                ShareRead,
                IntPtr.Zero,
                CreateAlways,
                BackupSemantics,
                IntPtr.Zero
            );
            if (handle.IsInvalid)
            {
                int error = Marshal.GetLastWin32Error();
                handle.Dispose();
                throw new Win32Exception(error);
            }
            using (FileStream stream = new FileStream(handle, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)))
            {
                writer.Write(value);
            }
        }
    }

    public static class InstallationVolume
    {
        public const uint FixedDrive = 3;

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetVolumePathName(
            string fileName,
            StringBuilder volumePathName,
            int bufferLength
        );

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern uint GetDriveType(string rootPathName);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern uint QueryDosDevice(
            string deviceName,
            StringBuilder targetPath,
            int maximumLength
        );

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetVolumeInformation(
            string rootPathName,
            StringBuilder volumeNameBuffer,
            int volumeNameSize,
            out uint volumeSerialNumber,
            out uint maximumComponentLength,
            out uint fileSystemFlags,
            StringBuilder fileSystemNameBuffer,
            int fileSystemNameSize
        );

        public static string ResolveVolumePath(string path)
        {
            StringBuilder volumePath = new StringBuilder(32768);
            if (!GetVolumePathName(path, volumePath, volumePath.Capacity))
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }
            string resolvedVolumePath = volumePath.ToString();
            if (ResolveSubstitutedVolumePath(resolvedVolumePath) != null)
            {
                return Path.GetPathRoot(resolvedVolumePath);
            }
            return resolvedVolumePath;
        }

        public static uint ResolveDriveType(string volumePath)
        {
            return GetDriveType(volumePath);
        }

        public static string ResolveFileSystemName(string volumePath)
        {
            StringBuilder fileSystemName = new StringBuilder(32);
            uint volumeSerialNumber;
            uint maximumComponentLength;
            uint fileSystemFlags;
            bool resolved = GetVolumeInformation(
                volumePath,
                null,
                0,
                out volumeSerialNumber,
                out maximumComponentLength,
                out fileSystemFlags,
                fileSystemName,
                fileSystemName.Capacity
            );
            if (!resolved)
            {
                string resolvedVolumePath = ResolveSubstitutedVolumePath(volumePath);
                if (resolvedVolumePath == null)
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }
                resolved = GetVolumeInformation(
                    resolvedVolumePath,
                    null,
                    0,
                    out volumeSerialNumber,
                    out maximumComponentLength,
                    out fileSystemFlags,
                    fileSystemName,
                    fileSystemName.Capacity
                );
                if (!resolved)
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }
            }
            return fileSystemName.ToString();
        }

        private static string ResolveSubstitutedVolumePath(string volumePath)
        {
            string rootPath = Path.GetPathRoot(volumePath);
            if (String.IsNullOrEmpty(rootPath))
            {
                return null;
            }
            string deviceName = rootPath.TrimEnd('\\');
            if (deviceName.Length != 2 || deviceName[1] != ':')
            {
                return null;
            }
            StringBuilder targetPath = new StringBuilder(32768);
            if (QueryDosDevice(deviceName, targetPath, targetPath.Capacity) == 0)
            {
                return null;
            }
            string resolvedPath = targetPath.ToString();
            if (!resolvedPath.StartsWith("\\??\\", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            string resolvedRootPath = Path.GetPathRoot(resolvedPath.Substring(4));
            if (String.IsNullOrEmpty(resolvedRootPath))
            {
                return null;
            }
            return resolvedRootPath;
        }
    }
}
