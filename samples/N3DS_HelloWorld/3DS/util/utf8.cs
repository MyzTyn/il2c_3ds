using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace HelloWorld._3DS.util
{
    internal class utf8
    {
        [NativeMethod("3ds.h", CharSet = NativeCharSet.UTF8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static unsafe extern int utf16_to_utf8(char[] output, ushort[] inside, int len);
    }
}
