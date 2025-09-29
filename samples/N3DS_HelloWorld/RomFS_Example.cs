using System;
using HelloWorld._3DS;
using N3DS;

namespace HelloWorld
{
    internal class RomFS_Example
    {
        static void Main()
        {
            gfx.gfxInitDefault();
            gfx.consoleInit(gfx.GfxScreen.GFX_TOP, IntPtr.Zero);

            //int rc = romfs.romfsInit();
            int rc = romfs.romfsMountSelf("romfs");

            if (rc != 0)
            {
                Console.WriteLine(string.Format("romfsInit: {0:X8}", rc));
            }
            else
            {
                Console.WriteLine("romfs Init Successful!\n");

                printfile("romfs:/folder/file.txt");
                // Test reading a file with non-ASCII characters in the name
                printfile("romfs:/フォルダ/ファイル.txt");
            }

            while (gfx.aptMainLoop())
            {
                gfx.gspWaitForVBlank();
                gfx.hidScanInput();

                // Your code goes here
                uint kDown = gfx.hidKeysDown();
                if (((hid.Keys)kDown & hid.Keys.KEY_START) != 0)
                {
                    break; // break in order to return to hbmenu
                }
            }

            romfs.romfsExit();
            gfx.gfxExit();
        }

        static void printfile(string path)
        {
            string result = System.IO.File.ReadAllText(path);
            Console.WriteLine(result);
            Console.WriteLine(">>EOF<<\n");
        }
    }
}