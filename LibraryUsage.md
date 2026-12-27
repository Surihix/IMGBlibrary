# Library usage

As we are dealing with DDS type image files, each image file is made up of one or more mips or mip maps. each mip data is stored in the IMGB file and the necessary offsets/position for each mip is given in the image header block file.

This header block file contains all the necessary information about the image such as the DDS pixel format, the image type, the number of mips that make up the image, and the dimensions of the image. all of this information, will be present after the `GTEX` section in the file and for more information on the `GTEX` section, please refer to this [page](https://github.com/LR-Research-Team/Datalog/wiki/TRB#gtex).

## Unpacking
```c# 
public static void UnpackIMGB(string imgHeaderBlockFile, string imgbFile, string extractIMGBdir, bool showLog)
{

}
```
This function will get each mip data stored in the IMGB file, by using the image header block file, and creates a DDS image file with the mips. these following parameters has to be specified:
- `imgHeaderBlockFile`
<br>Full path to the image header block file with the `GTEX` section.

- `inImgbFile`
<br>Full path to the `.imgb` file.

- `extractIMGBdir`
<br>Full path to the folder in which you want to unpack the image file.

- `showLog`
<br>Set this to `true`, if you want to see headerblock related parsing information, that is used when unpacking the image file. 

### General notes
- If the unpacked image filename end with `_cbmap.dds`, then the image file is a DDS cubemap.

- If the unpacked image filenames end with `_volume.dds`, then the image file is a DDS volumemap, that uses a single header block file. do note that the image files should contain only one mip and if there are multiple mips, then the image file itself will not be unpacked.

- For a list of image types, please refer to this [page](https://github.com/LR-Research-Team/Datalog/wiki/TRB#texture-type).

- For PS3 version image files that are swizzled or in a different color order, the image will be unswizzled and the color order is changed to RGBA.

- The Xbox 360 version image files are partially supported. this is still experimental and future versions will make it more stable.

- Once you are done unpacking images from an IMGB file, call this function below, to clear the IMGB data buffer. this step is really important and if the buffer is not cleared, then the mip data stored in a different IMGB file will continue using the previously loaded IMGB data buffer, which in turn will cause incorrect mip data to be unpacked or possibly run into array related errors.
```c#
public static void EndCurrentLibrarySession()
{

}
```

## Loading
```c#
public static byte[] LoadIMGB(byte[] imgHeaderBlockData, string imgHeaderBlockName, byte[] imgbFileData, bool showLog)
{

}
```
This function will get each mip data stored in the IMGB data buffer, by using the image header block data buffer, and returns a DDS image data with the mips. these following parameters has to be specified:
- `imgHeaderBlockData`
<br>Byte array of the image header block data with the `GTEX` section.

- `imgHeaderBlockName`
<br>Name of the Header Block file. can be anything custom too.

- `inImgbFile`
<br>Byte array of the `.imgb` file data.

- `showLog`
<br>Set this to `true`, if you want to see headerblock related parsing information, that is used when unpacking the image file. 


### General notes
- Most of what is mentioned for the Unpacking function above, also applies for this function.

## Repacking
The `IMGBRepack` class provides two types of repacking functions to repack image files into the IMGB file. repacking is supported only for the PC version image files.

### Repack Function 1
```c# 
public static void RepackIMGBType1(string imgHeaderBlockFile, string outImgbFile, string extractedIMGBdir)
{

}
```

This function will repack the image file only when the image file's pixel format, dimensions, mip count are all same as the original image file.<br>This function is recommended for repacking image files that are inside `.imgb` files that are paired with `.xgr`, or `.xfv` files and the header block file will not be updated by this function. these following parameters to be specified:
- `imgHeaderBlockFile`
<br>Full path to the image header block file with the `GTEX` section. the image file should be in `.dds` extension, and contain the same name as the header block file without the block file's extension (`.txb`, `.txbh`, `.vtex`), but can contain the `_cbmap` or `_volume` at the end of the filename.

- `outImgbFile`
<br> Full path to the `.imgb` file. the file should be present in the path.

- `extractedIMGBdir`
<br>Full path to the folder in which the unpacked image file is present.

### Repack Function 2
```c# 
public static void RepackIMGBType2(string imgHeaderBlockFile, string outImgbFile, string extractedIMGBdir)
{

}
```
This function will repack image files that has a different pixel format (see [supported](https://github.com/LR-Research-Team/Datalog/wiki/TRB#texture-format) formats), different dimensions, and different mip count compared to the original image file.<br>This function is recommended for repacking image files that are inside `.imgb` files paired with `.trb` files and the header block file will be updated by this function. these following parameters have to be specified:
- `imgHeaderBlockFile`
<br>Full path to the image header block file with the `GTEX` section. the image file should be in `.dds` extension, and contain the same name as the header block file without the block file's extension (`.txb`, `.txbh`), but can contain the `_cbmap` or `_volume` at the end of the filename.

- `outImgbFile`
<br>Full path to the `.imgb` file. the file may or may not exist in the path.

- `extractedIMGBdir`
<br>Full path to the folder in which the unpacked image file is present.

### General notes
- If you have repacked an image with a different pixel format and the image doesn't look proper ingame, then try using the same pixel format as the orignal image file. this issue can occur when the shader used by the game is expecting the pixel format of the image to be similar to the original image.

- Do not modify image files that are mean't to be used by the game's shaders. you can identify these image files by their content and the non standard dimensions. modfying these images can cause all sorts of rendering issues to crop up ingame. 
