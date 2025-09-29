//using System;
//using System.Runtime.InteropServices;
//using System.Text;
//using HelloWorld._3DS;
//using HelloWorld._3DS.applets;
//using HelloWorld._3DS.util;
//using N3DS;

//namespace HelloWorld
//{
//    internal class MiiSelectorDemo
//    {
//        static unsafe void Main()
//        {
//            gfx.gfxInitDefault();
//            gfx.consoleInit(gfx.GfxScreen.GFX_TOP, IntPtr.Zero);

//            Console.WriteLine("Mii selector demo.");
//            Console.WriteLine("Press A to bring up Mii selector with default settings.");
//            Console.WriteLine("Press B to bring up Mii selector with custom settings.");
//            Console.WriteLine("Press START to exit.");

//            var msConf = new miiselector.MiiSelectorConf();
//            var msRet = new miiselector.MiiSelectorReturn();

//            var confHandle = GCHandle.Alloc(msConf, GCHandleType.Pinned);
//            var retHandle = GCHandle.Alloc(msRet, GCHandleType.Pinned);

//            char[] miiname = new char[30];
//            char[] miiauthor = new char[30];

//            try
//            {
//                IntPtr confPtr = confHandle.AddrOfPinnedObject();
//                IntPtr retPtr = retHandle.AddrOfPinnedObject();

//                while (gfx.aptMainLoop())
//                {
//                    gfx.hidScanInput();
//                    hid.Keys kDown = (hid.Keys)gfx.hidKeysDown();

//                    if ((kDown & hid.Keys.KEY_START) != 0)
//                        break;

//                    bool didit = false;

//                    if ((kDown & hid.Keys.KEY_A) != 0)
//                    {
//                        didit = true;
//                        miiselector.miiSelectorInit(confPtr);
//                        miiselector.miiSelectorLaunch(confPtr, retPtr);
//                    }

//                    if ((kDown & hid.Keys.KEY_B) != 0)
//                    {
//                        didit = true;
//                        miiselector.miiSelectorInit(confPtr);
//                        miiselector.miiSelectorSetTitle(confPtr, "This is a custom title!");
//                        miiselector.miiSelectorSetOptions(confPtr, (uint)(1u << 0 | 1u << 1));
//                        miiselector.miiSelectorSetInitialIndex(confPtr, 1);
//                        miiselector.miiSelectorBlacklistUserMii(confPtr, 0);
//                        miiselector.miiSelectorLaunch(confPtr, retPtr);
//                    }

//                    if (didit)
//                    {
//                        if (miiselector.miiSelectorChecksumIsValid(retPtr))
//                        {
//                            if (msRet.no_mii_selected == 0)
//                            {
//                                Console.WriteLine("A Mii was selected.");
//                                // ... your display code here ...
//                                miiselector.miiSelectorReturnGetName(retPtr, miiname, miiname.Length);
//                                Console.WriteLine(miiname);

//                                miiselector.miiSelectorReturnGetName(retPtr, miiauthor, miiauthor.Length);
//                                Console.WriteLine(miiauthor);

//                            }
//                            else
//                            {
//                                Console.WriteLine("No Mii was selected.");
//                            }
//                        }
//                        else
//                        {
//                            Console.WriteLine("Return checksum invalid.");
//                        }
//                    }

//                    gfx.gfxFlushBuffers();
//                    gfx.gfxSwapBuffers();
//                    gfx.gspWaitForVBlank();
//                }
//            }
//            finally
//            {
//                confHandle.Free();
//                retHandle.Free();
//            }

//        }
//    }
//}
