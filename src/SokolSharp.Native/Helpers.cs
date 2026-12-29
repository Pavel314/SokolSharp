using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: DisableRuntimeMarshalling]

namespace SokolSharp.Native
{
    [StructLayout(LayoutKind.Sequential, Size = 1)]
    public readonly record struct CBool(byte Value)
    {
        public static implicit operator bool(CBool b) => b.Value != 0;
        public static implicit operator CBool(bool b) => new(b ? (byte)1 : (byte)0);
    }
}
