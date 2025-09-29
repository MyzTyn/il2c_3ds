using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using Result = System.Int32;

namespace HelloWorld._3DS
{
    internal class romfs
    {
        [NativeMethod("3ds.h", CharSet = NativeCharSet.UTF8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern Result romfsMountSelf(string name);


        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern Result romfsInit();

        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern Result romfsExit();


    }
}
