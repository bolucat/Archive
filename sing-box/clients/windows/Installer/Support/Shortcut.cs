using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Box.Installer
{
    internal static class Shortcut
    {
        private const int VariantString = 31;

        [ComImport, Guid("00021401-0000-0000-C000-000000000046")]
        private class ShellLink
        {
        }

        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
        private interface IPropertyStore
        {
            void GetCount(out uint count);
            void GetAt(uint index, out PropertyKey key);
            void GetValue(ref PropertyKey key, out PropertyVariant value);
            void SetValue(ref PropertyKey key, ref PropertyVariant value);
            void Commit();
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        private struct PropertyKey
        {
            public Guid FormatId;
            public int PropertyId;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct PropertyVariant
        {
            [FieldOffset(0)] public ushort Type;
            [FieldOffset(8)] public IntPtr Pointer;
        }

        [DllImport("ole32.dll")]
        private static extern int PropVariantClear(ref PropertyVariant value);

        internal static int SetApplicationID(string path, string id)
        {
            var link = new ShellLink();
            try
            {
                ((IPersistFile)link).Load(path, 2);
                var key = new PropertyKey { FormatId = new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3"), PropertyId = 5 };
                var value = new PropertyVariant { Type = VariantString, Pointer = Marshal.StringToCoTaskMemUni(id) };
                try
                {
                    var store = (IPropertyStore)link;
                    store.SetValue(ref key, ref value);
                    store.Commit();
                }
                finally
                {
                    PropVariantClear(ref value);
                }
                ((IPersistFile)link).Save(path, true);
                return 0;
            }
            finally
            {
                Marshal.ReleaseComObject(link);
            }
        }
    }
}
