using System;
using System.IO;
using static IMGBlibrary.Support.IMGBFlags;

namespace IMGBlibrary.Support
{
    internal class X360PaddingHelpers
    {
        public static byte[] RemovePadding(GTEX gtex, byte[] mipData)
        {
            var nonPaddedMipData = Array.Empty<byte>();

            // remove later
            if (X360Helpers.MipHeight < 128 && X360Helpers.MipWidth < 128)
            {
                return nonPaddedMipData;
            }

            var paddedY = X360Helpers.MipHeight % 128;
            var paddedX = X360Helpers.MipWidth % 128;

            var isPaddedY = paddedY != 0;
            var isPaddedX = paddedX != 0;

            int paddedWidth = 0;
            if (isPaddedX)
            {
                paddedWidth = (128 - paddedX);
            }

            var padType1 = isPaddedX && isPaddedY && X360Helpers.MipWidth > 128 && X360Helpers.MipHeight < 128;
            var padType2 = isPaddedX && isPaddedY && X360Helpers.MipHeight > 128 && X360Helpers.MipWidth > 128;
            var padType3 = isPaddedX && isPaddedY && X360Helpers.MipHeight < 128 && X360Helpers.MipWidth < 128;
            var padType4 = !isPaddedX && isPaddedY;

            switch (gtex.ImgFormat)
            {
                case ImageFormats.r8g8b8a8_type3:
                case ImageFormats.r8g8b8a8:
                    if (padType1)
                    {
                        nonPaddedMipData = PaddingType1R8G8B8A8(mipData, paddedWidth);
                        return nonPaddedMipData;
                    }

                    if (padType2)
                    {
                        nonPaddedMipData = PaddingType2R8G8B8A8(mipData, paddedWidth);  // not available
                        return nonPaddedMipData;
                    }
                    break;

                case ImageFormats.dxt1:
                    if (padType1)
                    {
                        nonPaddedMipData = PaddingType1BC1(mipData, paddedWidth);  //not available
                        return nonPaddedMipData;
                    }

                    if (padType2)
                    {
                        nonPaddedMipData = PaddingType2BC1(mipData, paddedWidth);
                        return nonPaddedMipData;
                    }
                    break;

                case ImageFormats.dxt3:
                case ImageFormats.dxt5:
                    if (padType1)
                    {
                        nonPaddedMipData = PaddingType1BC2And3(mipData, paddedWidth); //not available
                        return nonPaddedMipData;
                    }

                    if (padType2)
                    {
                        nonPaddedMipData = PaddingType2BC2And3(mipData, paddedWidth);
                        return nonPaddedMipData;
                    }
                    break;
            }

            return nonPaddedMipData;
        }


        #region R8G8B8A8 Padding
        private static byte[] PaddingType1R8G8B8A8(byte[] mipData, int paddedWidth)
        {
            var nonPaddedMipData = Array.Empty<byte>();

            using (var mipDataReader = new BinaryReader(new MemoryStream(mipData)))
            {
                using (var nonPaddedDataStream = new MemoryStream())
                {
                    for (int y = 0; y < X360Helpers.MipHeight; y++)
                    {
                        for (int x = 0; x < X360Helpers.MipWidth; x++)
                        {
                            var dataToWrite = mipDataReader.ReadBytes(4);
                            nonPaddedDataStream.Write(dataToWrite, 0, 4);
                        }

                        _ = mipDataReader.ReadBytes(4 * paddedWidth);
                    }

                    nonPaddedDataStream.Seek(0, SeekOrigin.Begin);
                    nonPaddedMipData = nonPaddedDataStream.ToArray();
                }
            }

            return nonPaddedMipData;
        }

        private static byte[] PaddingType2R8G8B8A8(byte[] mipData, int paddedWidth)
        {
            var nonPaddedMipData = Array.Empty<byte>();

            return nonPaddedMipData;
        }
        #endregion


        #region BC1 Padding
        private static byte[] PaddingType1BC1(byte[] mipData, int paddedWidth)
        {
            var nonPaddedMipData = Array.Empty<byte>();

            return nonPaddedMipData;
        }

        private static byte[] PaddingType2BC1(byte[] mipData, int paddedWidth)
        {
            var nonPaddedMipData = Array.Empty<byte>();

            using (var mipDataReader = new BinaryReader(new MemoryStream(mipData)))
            {
                using (var nonPaddedDataStream = new MemoryStream())
                {
                    for (int y = 0; y < X360Helpers.MipHeight; y += 4)
                    {
                        for (int x = 0; x < X360Helpers.MipWidth; x += 2)
                        {
                            var dataToWrite = mipDataReader.ReadBytes(4);
                            nonPaddedDataStream.Write(dataToWrite, 0, 4);
                        }

                        for (int x = 0; x < paddedWidth; x += 2)
                        {
                            _ = mipDataReader.ReadBytes(4);
                        }
                    }

                    nonPaddedDataStream.Seek(0, SeekOrigin.Begin);
                    nonPaddedMipData = nonPaddedDataStream.ToArray();
                }
            }

            return nonPaddedMipData;
        }
        #endregion


        #region BC2 and 3 Padding
        private static byte[] PaddingType1BC2And3(byte[] mipData, int paddedWidth)
        {
            var nonPaddedMipData = Array.Empty<byte>();

            return nonPaddedMipData;
        }

        private static byte[] PaddingType2BC2And3(byte[] mipData, int paddedWidth)
        {
            var nonPaddedMipData = Array.Empty<byte>();

            using (var mipDataReader = new BinaryReader(new MemoryStream(mipData)))
            {
                using (var nonPaddedDataStream = new MemoryStream())
                {
                    for (int y = 0; y < X360Helpers.MipHeight; y += 4)
                    {
                        for (int x = 0; x < X360Helpers.MipWidth; x += 4)
                        {
                            var dataToWrite = mipDataReader.ReadBytes(16);
                            nonPaddedDataStream.Write(dataToWrite, 0, 16);
                        }

                        for (int x = 0; x < paddedWidth; x += 4)
                        {
                            _ = mipDataReader.ReadBytes(16);
                        }
                    }

                    nonPaddedDataStream.Seek(0, SeekOrigin.Begin);
                    nonPaddedMipData = nonPaddedDataStream.ToArray();
                }
            }

            return nonPaddedMipData;
        }
        #endregion
    }
}