using System;
using System.IO;
using System.Linq;
using System.Text;
using static IMGBlibrary.Support.IMGBFlags;

namespace IMGBlibrary.Support
{
    internal class SharedMethods
    {
        public static void DisplayLogMessage(string message, bool showMsg)
        {
            if (showMsg)
            {
                Console.WriteLine(message);
            }
        }

        public static GTEX GetGTEXInfo(byte[] inImgHeaderBlockData, string inImgHeaderBlockName)
        {
            var gtex = new GTEX()
            {
                ImageName = Path.GetFileNameWithoutExtension(inImgHeaderBlockName)
            };

            var offsetFound = GetGTEXChunkOffset(inImgHeaderBlockData);

            if (offsetFound == -1)
            {
                gtex.IsValid = false;
                return gtex;
            }

            gtex.IsValid = true;
            gtex.GTEXOffset = (uint)offsetFound;

            GetGTEXData(inImgHeaderBlockData, gtex);

            return gtex;
        }

        private static int GetGTEXChunkOffset(byte[] inImgHeaderBlockData)
        {
            int offset = -1;
            const string gtexChunkMagic = "GTEX";

            var readBuffer = new byte[4];
            var limitPos = inImgHeaderBlockData.Length - 4;

            for (int i = 0; i < inImgHeaderBlockData.Length; i++)
            {
                if (i != limitPos)
                {
                    Array.ConstrainedCopy(inImgHeaderBlockData, i, readBuffer, 0, 4);

                    if (Encoding.ASCII.GetString(readBuffer) == gtexChunkMagic)
                    {
                        offset = i;
                        break;
                    }
                }
                else
                {
                    break;
                }
            }

            return offset;
        }

        private static void GetGTEXData(byte[] inImgHeaderBlockData, GTEX gtex)
        {
            using (var gtexReader = new BinaryReader(new MemoryStream(inImgHeaderBlockData)))
            {
                _ = gtexReader.BaseStream.Position = gtex.GTEXOffset + 4;
                gtex.Version = gtexReader.ReadByte();
                gtex.PlatformFlag = gtexReader.ReadByte();
                gtex.ImgFormatFlag = gtexReader.ReadByte();
                gtex.MipCount = gtexReader.ReadByte();
                gtex.UnkFlag = gtexReader.ReadByte();
                gtex.ImgTypeFlag = gtexReader.ReadByte();
                gtex.Width = gtexReader.ReadBytesUInt16(true);
                gtex.Height = gtexReader.ReadBytesUInt16(true);
                gtex.Depth = gtexReader.ReadBytesUInt16(true);
                gtex.MipInfoTableOffset = gtexReader.ReadBytesUInt32(true);
                gtex.MipDataStartOffset = gtexReader.ReadBytesUInt32(true);

                if (gtex.MipDataStartOffset != 0)
                {
                    gtex.IsMipPackedAfterGTEX = true;
                }
            }
        }

        private static readonly byte[] GTEXPlatformVales = new byte[] { 1, 2, 3 };
        private static readonly byte[] GTEXFormatValues = new byte[] { 3, 4, 5, 24, 25, 26 };
        private static readonly byte[] GTEXTypeValues = new byte[] { 0, 1, 2, 4, 5 };
        public static bool CheckGTEXFlags(GTEX gtex)
        {
            if (GTEXPlatformVales.Contains(gtex.PlatformFlag) && GTEXFormatValues.Contains(gtex.ImgFormatFlag) && GTEXTypeValues.Contains(gtex.ImgTypeFlag))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static void LoadGTEXFlags(GTEX gtex)
        {
            gtex.Platform = (Platforms)gtex.PlatformFlag;
            gtex.ImgFormat = (ImageFormats)gtex.ImgFormatFlag;
            gtex.ImgType = (ImageTypes)gtex.ImgTypeFlag;
        }
    }
}