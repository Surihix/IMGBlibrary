namespace IMGBlibrary.Repack
{
    internal class ImageInfo
    {
        public byte ImgTypeFlag;
        public ushort Height;
        public ushort Width;
        public ushort Depth;
        public byte MipCount;
        public byte PixelFormatFlag;
        public bool IsValid;
    }
}