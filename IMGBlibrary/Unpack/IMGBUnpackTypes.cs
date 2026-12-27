using IMGBlibrary.Load;
using IMGBlibrary.Support;
using System.IO;

namespace IMGBlibrary.Unpack
{
    internal class IMGBUnpackTypes
    {
        #region Classic type
        public static void UnpackClassic(string imgHeaderBlockFile, string extractIMGBdir, GTEX gtex)
        {
            var ddsData = IMGBLoadTypes.LoadClassic(File.ReadAllBytes(imgHeaderBlockFile), gtex, false);

            var ddsFile = Path.Combine(extractIMGBdir, gtex.ImageName + ".dds");
            File.WriteAllBytes(ddsFile, ddsData);

            SharedMethods.DisplayLogMessage("Unpacked " + ddsFile, true);
        }
        #endregion


        #region Cubemap type
        public static void UnpackCubemap(string imgHeaderBlockFile, string extractIMGBdir, GTEX gtex)
        {
            if (gtex.Platform == IMGBFlags.Platforms.win32 || gtex.Platform == IMGBFlags.Platforms.ps3)
            {
                var ddsData = IMGBLoadTypes.LoadCubemap(File.ReadAllBytes(imgHeaderBlockFile), gtex, false);

                var ddsFile = Path.Combine(extractIMGBdir, gtex.ImageName + "_cbmap.dds");
                File.WriteAllBytes(ddsFile, ddsData);

                SharedMethods.DisplayLogMessage("Unpacked " + ddsFile, true);
            }

            if (gtex.Platform == IMGBFlags.Platforms.x360)
            {
                var ddsData = IMGBLoadTypes.LoadCubemapX360(File.ReadAllBytes(imgHeaderBlockFile), gtex, false);

                var ddsFile = Path.Combine(extractIMGBdir, gtex.ImageName + "_cbmap.dds");
                File.WriteAllBytes(ddsFile, ddsData);

                SharedMethods.DisplayLogMessage("Unpacked " + ddsFile, true);
            }
        }
        #endregion


        #region Volumemap type
        public static void UnpackVolumemap(string imgHeaderBlockFile, string extractIMGBdir, GTEX gtex)
        {
            if (gtex.MipCount > 1)
            {
                SharedMethods.DisplayLogMessage("Detected more than one mip. mip 0 alone would be unpacked", true);
            }

            var ddsData = IMGBLoadTypes.LoadVolumemap(File.ReadAllBytes(imgHeaderBlockFile), gtex, false);

            var ddsFile = Path.Combine(extractIMGBdir, gtex.ImageName + "_volume.dds");
            File.WriteAllBytes(ddsFile, ddsData);

            SharedMethods.DisplayLogMessage("Unpacked " + ddsFile, true);
        }
        #endregion
    }
}