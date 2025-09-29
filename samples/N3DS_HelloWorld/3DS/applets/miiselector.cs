using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;


namespace HelloWorld._3DS.applets
{
    // No idea if Data layout is match
    internal class miiselector
    {
        const int MIISELECTOR_TITLE_LEN = 64;
        const int MIISELECTOR_GUESTMII_SLOTS = 6;
        const int MIISELECTOR_USERMII_SLOTS = 100;
        const int MIISELECTOR_GUESTMII_NAME_LEN = 12;

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct MiiSelectorConf
        {
            public byte enable_cancel_button;    // u8
            public byte enable_selecting_guests; // u8
            public byte show_on_top_screen;      // u8

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
            public byte[] _unk0x3;               // u8[5]

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MIISELECTOR_TITLE_LEN)]
            public ushort[] title;               // u16[MIISELECTOR_TITLE_LEN]

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] _unk0x88;              // u8[4]

            public byte show_guest_page;         // u8

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] _unk0x8D;              // u8[3]

            public uint initial_index;           // u32

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MIISELECTOR_GUESTMII_SLOTS)]
            public byte[] mii_guest_whitelist;  // u8[MIISELECTOR_GUESTMII_SLOTS]

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MIISELECTOR_USERMII_SLOTS)]
            public byte[] mii_whitelist;         // u8[MIISELECTOR_USERMII_SLOTS]

            public ushort _unk0xFE;              // u16

            public uint magic;                   // u32
        }


        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct MiiSelectorReturn
        {
            public uint no_mii_selected;         // u32
            public uint guest_mii_was_selected; // u32
            public uint guest_mii_index;         // u32

            public MiiData mii;                  // Assume MiiData is another struct you define separately

            public ushort _pad0x68;              // u16

            public ushort checksum;              // u16

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MIISELECTOR_GUESTMII_NAME_LEN)]
            public ushort[] guest_mii_name;     // u16[MIISELECTOR_GUESTMII_NAME_LEN]
        }


        [Flags]
        public enum Options : uint
        {
            MIISELECTOR_CANCEL = 1u << 0, ///< Show the cancel button
            MIISELECTOR_GUESTS = 1u << 1, ///< Make Guets Miis selectable
            MIISELECTOR_TOP = 1u << 2, ///< Show AppletEd on top screen
            MIISELECTOR_GUESTSTART = 1u << 3, ///< Start on guest page
        };

        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void miiSelectorInit(NativePointer conf);

        [NativeMethod("3ds.h")]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void miiSelectorLaunch(NativePointer conf, NativePointer returnbuf);

        [NativeMethod("3ds.h", CharSet = NativeCharSet.UTF8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void miiSelectorSetTitle(NativePointer conf, string text);

        [NativeMethod("3ds.h", CharSet = NativeCharSet.UTF8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void miiSelectorSetOptions(NativePointer conf, uint options);

        [NativeMethod("3ds.h", CharSet = NativeCharSet.UTF8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void miiSelectorSetInitialIndex(NativePointer conf, uint index);


        [NativeMethod("3ds.h", CharSet = NativeCharSet.UTF8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern void miiSelectorBlacklistUserMii(NativePointer conf, uint index);

        [NativeMethod("3ds.h", CharSet = NativeCharSet.UTF8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern bool miiSelectorChecksumIsValid(NativePointer returnbuf);

        [NativeMethod("3ds.h", CharSet = NativeCharSet.UTF8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern unsafe void miiSelectorReturnGetName(NativePointer returnbuf, char[] name, int max_size);

        [NativeMethod("3ds.h", CharSet = NativeCharSet.UTF8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern unsafe void miiSelectorReturnGetAuthor(NativePointer returnbuf, char[] author, int max_size);


        // Mii Data

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct MiiData
        {
            public byte version;

            // Mii options as 1 byte (bitfields packed)
            public byte mii_options;

            // Mii position as 1 byte
            public byte mii_pos;

            // Console identity as 1 byte
            public byte console_identity;

            public ulong system_id;
            public uint mii_id;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] mac;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
            public byte[] pad;

            // Mii details as ushort bitfield
            public ushort mii_details;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public ushort[] mii_name;

            public byte height;
            public byte width;

            // Face style (ushort)
            public ushort face_style;

            // Face details (ushort)
            public ushort face_details;

            public byte hair_style;

            // Hair details (ushort)
            public ushort hair_details;

            // Eye details (ushort)
            public ushort eye_details;

            // Additional Eye layout fields (not bit-packed)
            public ushort eye_rotation;
            public ushort eye_xspacing;
            public ushort eye_yposition;

            // Eyebrow details split into 2 ushorts
            public ushort eyebrow_details1;
            public ushort eyebrow_details2;

            // Nose details (ushort)
            public ushort nose_details;

            // Mouth details (ushort)
            public ushort mouth_details;

            // Mustache details (ushort)
            public ushort mustache_details;

            // Beard details (ushort)
            public ushort beard_details;

            // Glasses details (ushort)
            public ushort glasses_details;

            // Mole details (ushort)
            public ushort mole_details;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public ushort[] author_name;
        }

    }
}
