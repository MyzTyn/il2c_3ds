using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace N3DS
{
    public static class gfx
    {
        public enum GfxScreen
        {
            GFX_TOP = 0,
            GFX_BOTTOM = 1,
        }

        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void gfxInitDefault();

        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void gfxExit();

        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern NativePointer consoleInit(GfxScreen screen, NativePointer console);


        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern bool aptMainLoop();

        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void hidScanInput();

        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern uint hidKeysDown();

        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void gfxFlushBuffers();

        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void gfxSwapBuffers();

        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void gspWaitForVBlank();

    }
}
