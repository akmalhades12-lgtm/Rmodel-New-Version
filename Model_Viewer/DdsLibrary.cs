// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Model_Viewer.DdsLibrary
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

#nullable disable
namespace RYL_Model_Converter.Model_Viewer
{
  public static class DdsLibrary
  {
    private const int DDSD_CAPS = 1;
    private const int DDSD_HEIGHT = 2;
    private const int DDSD_WIDTH = 4;
    private const int DDSD_PITCH = 8;
    private const int DDSD_PIXELFORMAT = 4096;
    private const int DDSD_MIPMAPCOUNT = 131072;
    private const int DDSD_LINEARSIZE = 524288;
    private const int DDSD_DEPTH = 8388608;
    private const int DDPF_ALPHAPIXELS = 1;
    private const int DDPF_ALPHA = 2;
    private const int DDPF_FOURCC = 4;
    private const int DDPF_RGB = 64;
    private const int DDPF_YUV = 512;
    private const int DDPF_LUMINANCE = 8192;
    private const int DDPF_Q8W8V8U8 = 524288;
    private const int DDSCAPS_COMPLEX = 8;
    private const int DDSCAPS_MIPMAP = 4194304;
    private const int DDSCAPS_TEXTURE = 4096;
    private const int DDSCAPS2_CUBEMAP = 512;
    private const int DDSCAPS2_CUBEMAP_POSITIVEX = 1024;
    private const int DDSCAPS2_CUBEMAP_NEGATIVEX = 2048;
    private const int DDSCAPS2_CUBEMAP_POSITIVEY = 4096;
    private const int DDSCAPS2_CUBEMAP_NEGATIVEY = 8192;
    private const int DDSCAPS2_CUBEMAP_POSITIVEZ = 16384;
    private const int DDSCAPS2_CUBEMAP_NEGATIVEZ = 32768;
    private const int DDSCAPS2_VOLUME = 2097152;
    private const uint DDS_MAGIC = 542327876;
    private static Dictionary<int, byte[]> mipDataSet = new Dictionary<int, byte[]>();

    private static bool IsCubemapTest(int ddsCaps1, int ddsCaps2)
    {
      return (ddsCaps1 & 8) != 0 && (ddsCaps2 & 512) != 0;
    }

    private static bool IsVolumeTextureTest(int ddsCaps1, int ddsCaps2)
    {
      return (ddsCaps2 & 2097152) != 0;
    }

    private static bool IsCompressedTest(uint pfFlags) => (pfFlags & 4U) > 0U;

    private static bool HasAlphaTest(uint pfFlags) => (pfFlags & 1U) > 0U;

    private static int MipMapSize(int map, int size)
    {
      for (int index = 0; index < map; ++index)
        size >>= 1;
      return size <= 0 ? 1 : size;
    }

    private static DdsLibrary.LoadSurfaceFormat GetLoadSurfaceFormat(
      uint pixelFlags,
      uint pixelFourCC,
      int bitCount,
      uint rBitMask,
      uint gBitMask,
      uint bBitMask,
      uint aBitMask,
      DdsLibrary.FourCC compressionFormat)
    {
      switch ((DdsLibrary.FourCC) pixelFourCC)
      {
        case DdsLibrary.FourCC.D3DFMT_A16B16G16R16:
          return DdsLibrary.LoadSurfaceFormat.A16B16G16R16;
        case DdsLibrary.FourCC.D3DFMT_Q8W8V8U8:
          return DdsLibrary.LoadSurfaceFormat.Q8W8V8U8;
        case DdsLibrary.FourCC.D3DFMT_R16F:
          return DdsLibrary.LoadSurfaceFormat.R16F;
        case DdsLibrary.FourCC.D3DFMT_G16R16F:
          return DdsLibrary.LoadSurfaceFormat.G16R16F;
        case DdsLibrary.FourCC.D3DFMT_A16B16G16R16F:
          return DdsLibrary.LoadSurfaceFormat.A16B16G16R16F;
        case DdsLibrary.FourCC.D3DFMT_R32F:
          return DdsLibrary.LoadSurfaceFormat.R32F;
        case DdsLibrary.FourCC.D3DFMT_G32R32F:
          return DdsLibrary.LoadSurfaceFormat.G32R32F;
        case DdsLibrary.FourCC.D3DFMT_A32B32G32R32F:
          return DdsLibrary.LoadSurfaceFormat.A32B32G32R32F;
        case DdsLibrary.FourCC.D3DFMT_CxV8U8:
          return DdsLibrary.LoadSurfaceFormat.CxV8U8;
        default:
          if ((pixelFlags & 4U) > 0U)
          {
            int num;
            switch (pixelFourCC)
            {
              case 827611204:
                return DdsLibrary.LoadSurfaceFormat.Dxt1;
              case 861165636:
                num = 1;
                break;
              default:
                num = pixelFourCC == 844388420U ? 1 : 0;
                break;
            }
            if (num != 0)
              return DdsLibrary.LoadSurfaceFormat.Dxt3;
            if (pixelFourCC == 894720068U || pixelFourCC == 877942852U)
              return DdsLibrary.LoadSurfaceFormat.Dxt5;
          }
          if ((pixelFlags & 64U) > 0U)
          {
            if (pixelFlags == 64U && bitCount == 16 && pixelFourCC == 0U && rBitMask == 31744U && gBitMask == 992U && bBitMask == 31U && aBitMask == 0U)
              return DdsLibrary.LoadSurfaceFormat.RGB555;
            if (pixelFlags == 65U && bitCount == 32 && pixelFourCC == 0U && rBitMask == 16711680U && gBitMask == 65280U && bBitMask == (uint) byte.MaxValue && aBitMask == 4278190080U)
              return DdsLibrary.LoadSurfaceFormat.A8R8G8B8;
            if (pixelFlags == 64U && bitCount == 32 && pixelFourCC == 0U && rBitMask == 16711680U && gBitMask == 65280U && bBitMask == (uint) byte.MaxValue && aBitMask == 0U)
              return DdsLibrary.LoadSurfaceFormat.X8R8G8B8;
            if (pixelFlags == 65U && bitCount == 32 && pixelFourCC == 0U && rBitMask == (uint) byte.MaxValue && gBitMask == 65280U && bBitMask == 16711680U && aBitMask == 4278190080U)
              return DdsLibrary.LoadSurfaceFormat.A8B8G8R8;
            if (pixelFlags == 64U && bitCount == 32 && pixelFourCC == 0U && rBitMask == (uint) byte.MaxValue && gBitMask == 65280U && bBitMask == 16711680U && aBitMask == 0U)
              return DdsLibrary.LoadSurfaceFormat.X8B8G8R8;
            if (pixelFlags == 65U && bitCount == 16 && pixelFourCC == 0U && rBitMask == 31744U && gBitMask == 992U && bBitMask == 31U && aBitMask == 32768U)
              return DdsLibrary.LoadSurfaceFormat.Bgra5551;
            if (pixelFlags == 65U && bitCount == 16 && pixelFourCC == 0U && rBitMask == 3840U && gBitMask == 240U && bBitMask == 15U && aBitMask == 61440U)
              return DdsLibrary.LoadSurfaceFormat.Bgra4444;
            if (pixelFlags == 64U && bitCount == 24 && pixelFourCC == 0U && rBitMask == 16711680U && gBitMask == 65280U && bBitMask == (uint) byte.MaxValue && aBitMask == 0U)
              return DdsLibrary.LoadSurfaceFormat.R8G8B8;
            if (pixelFlags == 64U && bitCount == 16 && pixelFourCC == 0U && rBitMask == 63488U && gBitMask == 2016U && bBitMask == 31U && aBitMask == 0U)
              return DdsLibrary.LoadSurfaceFormat.Bgr565;
            if (pixelFlags == 2U && bitCount == 8 && pixelFourCC == 0U && rBitMask == 0U && gBitMask == 0U && bBitMask == 0U && aBitMask == (uint) byte.MaxValue)
              return DdsLibrary.LoadSurfaceFormat.Alpha8;
            if (pixelFlags == 64U && bitCount == 32 && pixelFourCC == 0U && rBitMask == (uint) ushort.MaxValue && gBitMask == 4294901760U && bBitMask == 0U && aBitMask == 0U)
              return DdsLibrary.LoadSurfaceFormat.G16R16;
            if (pixelFlags == 65U && bitCount == 32 && pixelFourCC == 0U && rBitMask == 1072693248U && gBitMask == 1047552U && bBitMask == 1023U && aBitMask == 3221225472U)
              return DdsLibrary.LoadSurfaceFormat.A2B10G10R10;
          }
          return pixelFlags == 524288U && bitCount == 32 && (pixelFourCC == 0U || pixelFourCC == 63U) && rBitMask == (uint) byte.MaxValue && gBitMask == 65280U && bBitMask == 16711680U && aBitMask == 4278190080U ? DdsLibrary.LoadSurfaceFormat.Q8W8V8U8 : DdsLibrary.LoadSurfaceFormat.Unknown;
      }
    }

    private static DdsLibrary.FourCC GetCompressionFormat(uint pixelFlags, uint pixelFourCC)
    {
      return (pixelFlags & 4U) > 0U ? (DdsLibrary.FourCC) pixelFourCC : (DdsLibrary.FourCC) 0;
    }

    private static int MipMapSizeInBytes(
      int map,
      int width,
      int height,
      bool isCompressed,
      DdsLibrary.FourCC compressionFormat,
      int depth)
    {
      width = DdsLibrary.MipMapSize(map, width);
      height = DdsLibrary.MipMapSize(map, height);
      switch (compressionFormat)
      {
        case DdsLibrary.FourCC.D3DFMT_A16B16G16R16:
          return width * height * 8;
        case DdsLibrary.FourCC.D3DFMT_Q8W8V8U8:
          return width * height * 4;
        case DdsLibrary.FourCC.D3DFMT_R16F:
          return width * height * 2;
        case DdsLibrary.FourCC.D3DFMT_G16R16F:
          return width * height * 4;
        case DdsLibrary.FourCC.D3DFMT_A16B16G16R16F:
          return width * height * 8;
        case DdsLibrary.FourCC.D3DFMT_R32F:
          return width * height * 4;
        case DdsLibrary.FourCC.D3DFMT_G32R32F:
          return width * height * 8;
        case DdsLibrary.FourCC.D3DFMT_A32B32G32R32F:
          return width * height * 16;
        case DdsLibrary.FourCC.D3DFMT_CxV8U8:
          return width * height * 2;
        default:
          if (!isCompressed)
            return width * height * (depth / 8);
          int num = compressionFormat == DdsLibrary.FourCC.D3DFMT_DXT1 ? 8 : 16;
          return (width + 3) / 4 * ((height + 3) / 4) * num;
      }
    }

    private static void GetMipMaps(
      int offsetInStream,
      int map,
      bool hasMipMaps,
      int width,
      int height,
      bool isCompressed,
      DdsLibrary.FourCC compressionFormat,
      int rgbBitCount,
      bool partOfCubeMap,
      BinaryReader reader,
      DdsLibrary.LoadSurfaceFormat loadSurfaceFormat,
      ref byte[] data,
      out int numBytes)
    {
      int offset = 128 + offsetInStream;
      for (int map1 = 0; map1 < map; ++map1)
        offset += DdsLibrary.MipMapSizeInBytes(map1, width, height, isCompressed, compressionFormat, rgbBitCount);
      reader.BaseStream.Seek((long) offset, SeekOrigin.Begin);
      numBytes = DdsLibrary.MipMapSizeInBytes(map, width, height, isCompressed, compressionFormat, rgbBitCount);
      if (!isCompressed && rgbBitCount == 24)
        numBytes += numBytes / 3;
      if (data == null || data.Length < numBytes)
        data = new byte[numBytes];
      if (!isCompressed && loadSurfaceFormat == DdsLibrary.LoadSurfaceFormat.R8G8B8)
      {
        for (int index = 0; index < numBytes; index += 4)
        {
          data[index] = reader.ReadByte();
          data[index + 1] = reader.ReadByte();
          data[index + 2] = reader.ReadByte();
          data[index + 3] = byte.MaxValue;
        }
      }
      else
        reader.Read(data, 0, numBytes);
      if (loadSurfaceFormat == DdsLibrary.LoadSurfaceFormat.X8R8G8B8 || loadSurfaceFormat == DdsLibrary.LoadSurfaceFormat.X8B8G8R8)
      {
        for (int index = 0; index < numBytes; index += 4)
          data[index + 3] = byte.MaxValue;
      }
      if (loadSurfaceFormat != DdsLibrary.LoadSurfaceFormat.A8R8G8B8 && loadSurfaceFormat != DdsLibrary.LoadSurfaceFormat.X8R8G8B8 && loadSurfaceFormat != DdsLibrary.LoadSurfaceFormat.R8G8B8)
        return;
      if ((rgbBitCount == 32 || rgbBitCount == 24 ? 4 : 3) == 3)
      {
        for (int index = 0; index < numBytes - 2; index += 3)
        {
          byte num1 = data[index];
          byte num2 = data[index + 2];
          data[index] = num2;
          data[index + 2] = num1;
        }
      }
      else
      {
        for (int index = 0; index < numBytes - 3; index += 4)
        {
          byte num3 = data[index];
          byte num4 = data[index + 2];
          data[index] = num4;
          data[index + 2] = num3;
        }
      }
    }

    private static bool CheckFullMipChain(int width, int height, int numMip)
    {
      int num1 = Math.Max(width, height);
      int num2 = 0;
      while (num1 > 1)
      {
        num1 /= 2;
        ++num2;
      }
      return num2 <= numMip;
    }

    public static void DDSFromFile(
      string fileName,
      GraphicsDevice device,
      bool loadMipMap,
      out Texture2D texture)
    {
      Stream stream = (Stream) File.OpenRead(fileName);
      Texture texture1;
      DdsLibrary.InternalDDSFromStream(stream, device, 0, loadMipMap, out texture1);
      stream.Close();
      texture = texture1 as Texture2D;
      if (texture == null)
        throw new Exception("The data in the stream contains a TextureCube not Texture2D");
    }

    public static void DDSFromFile(
      string fileName,
      GraphicsDevice device,
      bool loadMipMap,
      out TextureCube texture)
    {
      Stream stream = (Stream) File.OpenRead(fileName);
      Texture texture1;
      DdsLibrary.InternalDDSFromStream(stream, device, 0, loadMipMap, out texture1);
      stream.Close();
      texture = texture1 as TextureCube;
      if (texture == null)
        throw new Exception("The data in the stream contains a Texture2D not TextureCube");
    }

    public static void DDSFromFile(
      string fileName,
      GraphicsDevice device,
      bool loadMipMap,
      out Texture3D texture)
    {
      Stream stream = (Stream) File.OpenRead(fileName);
      Texture texture1;
      DdsLibrary.InternalDDSFromStream(stream, device, 0, loadMipMap, out texture1);
      stream.Close();
      texture = texture1 as Texture3D;
      if (texture == null)
        throw new Exception("The data in the stream contains a Texture2D not TextureCube");
    }

    public static void DDSFromStream(
      Stream stream,
      GraphicsDevice device,
      int streamOffset,
      bool loadMipMap,
      out Texture2D texture)
    {
      Texture texture1;
      DdsLibrary.InternalDDSFromStream(stream, device, streamOffset, loadMipMap, out texture1);
      texture = texture1 as Texture2D;
      if (texture == null)
        throw new Exception("The data in the stream contains a TextureCube not Texture2D");
    }

    public static void DDSFromStream(
      Stream stream,
      GraphicsDevice device,
      int streamOffset,
      bool loadMipMap,
      out TextureCube texture)
    {
      Texture texture1;
      DdsLibrary.InternalDDSFromStream(stream, device, streamOffset, loadMipMap, out texture1);
      texture = texture1 as TextureCube;
      if (texture == null)
        throw new Exception("The data in the stream contains a Texture2D not TextureCube");
    }

    public static void DDSFromStream(
      Stream stream,
      GraphicsDevice device,
      int streamOffset,
      bool loadMipMap,
      out Texture3D texture)
    {
      Texture texture1;
      DdsLibrary.InternalDDSFromStream(stream, device, streamOffset, loadMipMap, out texture1);
      texture = texture1 as Texture3D;
      if (texture == null)
        throw new Exception("The data in the stream contains a Texture2D not TextureCube");
    }

    private static byte[] mipData
    {
      get
      {
        int managedThreadId = Thread.CurrentThread.ManagedThreadId;
        if (DdsLibrary.mipDataSet.ContainsKey(managedThreadId))
          return DdsLibrary.mipDataSet[managedThreadId];
        lock (DdsLibrary.mipDataSet)
          DdsLibrary.mipDataSet.Add(managedThreadId, new byte[1]);
        return DdsLibrary.mipDataSet[managedThreadId];
      }
      set
      {
        lock (DdsLibrary.mipDataSet)
        {
          int managedThreadId = Thread.CurrentThread.ManagedThreadId;
          DdsLibrary.mipDataSet[managedThreadId] = value;
        }
      }
    }

    private static SurfaceFormat SurfaceFormatFromLoadFormat(
      DdsLibrary.LoadSurfaceFormat loadSurfaceFormat,
      DdsLibrary.FourCC compressionFormat,
      uint pixelFlags,
      int rgbBitCount)
    {
      switch (loadSurfaceFormat)
      {
        case DdsLibrary.LoadSurfaceFormat.Unknown:
          switch (compressionFormat)
          {
            case (DdsLibrary.FourCC) 0:
              int num;
              switch (rgbBitCount)
              {
                case 8:
                  return SurfaceFormat.Alpha8;
                case 16:
                  return DdsLibrary.HasAlphaTest(pixelFlags) ? SurfaceFormat.Bgr565 : SurfaceFormat.Bgra4444;
                case 32:
                  num = 1;
                  break;
                default:
                  num = rgbBitCount == 24 ? 1 : 0;
                  break;
              }
              if (num != 0)
                return SurfaceFormat.Color;
              throw new Exception("Unsuported format");
            case DdsLibrary.FourCC.D3DFMT_DXT1:
              return SurfaceFormat.Dxt1;
            case DdsLibrary.FourCC.D3DFMT_DXT3:
              return SurfaceFormat.Dxt3;
            case DdsLibrary.FourCC.D3DFMT_DXT5:
              return SurfaceFormat.Dxt5;
            default:
              throw new Exception("Unsuported format");
          }
        case DdsLibrary.LoadSurfaceFormat.Dxt1:
          return SurfaceFormat.Dxt1;
        case DdsLibrary.LoadSurfaceFormat.Dxt3:
          return SurfaceFormat.Dxt3;
        case DdsLibrary.LoadSurfaceFormat.Dxt5:
          return SurfaceFormat.Dxt5;
        case DdsLibrary.LoadSurfaceFormat.R8G8B8:
          return SurfaceFormat.Color;
        case DdsLibrary.LoadSurfaceFormat.Bgra5551:
          return SurfaceFormat.Bgra5551;
        case DdsLibrary.LoadSurfaceFormat.Bgra4444:
          return SurfaceFormat.Bgra4444;
        case DdsLibrary.LoadSurfaceFormat.Bgr565:
          return SurfaceFormat.Bgr565;
        case DdsLibrary.LoadSurfaceFormat.Alpha8:
          return SurfaceFormat.Alpha8;
        case DdsLibrary.LoadSurfaceFormat.X8R8G8B8:
          return SurfaceFormat.Color;
        case DdsLibrary.LoadSurfaceFormat.A8R8G8B8:
          return SurfaceFormat.Color;
        case DdsLibrary.LoadSurfaceFormat.A8B8G8R8:
          return SurfaceFormat.Color;
        case DdsLibrary.LoadSurfaceFormat.X8B8G8R8:
          return SurfaceFormat.Color;
        case DdsLibrary.LoadSurfaceFormat.R32F:
          return SurfaceFormat.Single;
        case DdsLibrary.LoadSurfaceFormat.R16F:
          return SurfaceFormat.HalfSingle;
        case DdsLibrary.LoadSurfaceFormat.A32B32G32R32F:
          return SurfaceFormat.Vector4;
        case DdsLibrary.LoadSurfaceFormat.A16B16G16R16F:
          return SurfaceFormat.HalfVector4;
        case DdsLibrary.LoadSurfaceFormat.Q8W8V8U8:
          return SurfaceFormat.NormalizedByte4;
        case DdsLibrary.LoadSurfaceFormat.CxV8U8:
          return SurfaceFormat.NormalizedByte2;
        case DdsLibrary.LoadSurfaceFormat.G16R16F:
          return SurfaceFormat.HalfVector2;
        case DdsLibrary.LoadSurfaceFormat.G32R32F:
          return SurfaceFormat.Vector2;
        case DdsLibrary.LoadSurfaceFormat.G16R16:
          return SurfaceFormat.Rg32;
        case DdsLibrary.LoadSurfaceFormat.A2B10G10R10:
          return SurfaceFormat.Rgba1010102;
        case DdsLibrary.LoadSurfaceFormat.A16B16G16R16:
          return SurfaceFormat.Rgba64;
        default:
          throw new Exception(loadSurfaceFormat.ToString() + " is an unsuported format");
      }
    }

    private static TextureCube GenerateNewCubeTexture(
      DdsLibrary.LoadSurfaceFormat loadSurfaceFormat,
      DdsLibrary.FourCC compressionFormat,
      GraphicsDevice device,
      int width,
      bool hasMipMaps,
      uint pixelFlags,
      int rgbBitCount)
    {
      SurfaceFormat format = DdsLibrary.SurfaceFormatFromLoadFormat(loadSurfaceFormat, compressionFormat, pixelFlags, rgbBitCount);
      TextureCube newCubeTexture = new TextureCube(device, width, hasMipMaps, format);
      if (newCubeTexture.Format != format)
        throw new Exception("Can't generate a " + format.ToString() + " surface.");
      return newCubeTexture;
    }

    private static Texture2D GenerateNewTexture2D(
      DdsLibrary.LoadSurfaceFormat loadSurfaceFormat,
      DdsLibrary.FourCC compressionFormat,
      GraphicsDevice device,
      int width,
      int height,
      bool hasMipMaps,
      uint pixelFlags,
      int rgbBitCount)
    {
      SurfaceFormat format = DdsLibrary.SurfaceFormatFromLoadFormat(loadSurfaceFormat, compressionFormat, pixelFlags, rgbBitCount);
      Texture2D newTexture2D = new Texture2D(device, width, height, hasMipMaps, format);
      if (newTexture2D.Format != format)
        throw new Exception("Can't generate a " + format.ToString() + " surface.");
      return newTexture2D;
    }

    private static Texture3D GenerateNewTexture3D(
      DdsLibrary.LoadSurfaceFormat loadSurfaceFormat,
      DdsLibrary.FourCC compressionFormat,
      GraphicsDevice device,
      int width,
      int height,
      int depth,
      bool hasMipMaps,
      uint pixelFlags,
      int rgbBitCount)
    {
      SurfaceFormat format = DdsLibrary.SurfaceFormatFromLoadFormat(loadSurfaceFormat, compressionFormat, pixelFlags, rgbBitCount);
      Texture3D newTexture3D = new Texture3D(device, width, height, depth, hasMipMaps, format);
      if (newTexture3D.Format != format)
        throw new Exception("Can't generate a " + format.ToString() + " surface.");
      return newTexture3D;
    }

    private static void InternalDDSFromStream(
      Stream stream,
      GraphicsDevice device,
      int streamOffset,
      bool loadMipMap,
      out Texture texture)
    {
      BinaryReader reader = stream != null ? new BinaryReader(stream) : throw new Exception("Can't read from a null stream");
      if ((long) streamOffset > reader.BaseStream.Length)
        throw new Exception("The stream you offered is smaller then the offset you are proposing for it.");
      reader.BaseStream.Seek((long) streamOffset, SeekOrigin.Begin);
      if (reader.ReadUInt32() != 542327876U)
        throw new Exception("Can't open non DDS data.");
      reader.BaseStream.Position += 8L;
      int num1 = reader.ReadInt32();
      int num2 = reader.ReadInt32();
      reader.BaseStream.Position += 4L;
      int num3 = reader.ReadInt32();
      int numMip = reader.ReadInt32();
      reader.BaseStream.Position += 48L;
      uint num4 = reader.ReadUInt32();
      uint pixelFourCC = reader.ReadUInt32();
      int num5 = reader.ReadInt32();
      uint rBitMask = reader.ReadUInt32();
      uint gBitMask = reader.ReadUInt32();
      uint bBitMask = reader.ReadUInt32();
      uint aBitMask = reader.ReadUInt32();
      int ddsCaps1 = reader.ReadInt32();
      int ddsCaps2 = reader.ReadInt32();
      reader.BaseStream.Position += 12L;
      bool partOfCubeMap = DdsLibrary.IsCubemapTest(ddsCaps1, ddsCaps2);
      bool flag1 = DdsLibrary.IsVolumeTextureTest(ddsCaps1, ddsCaps2);
      DdsLibrary.FourCC compressionFormat = DdsLibrary.GetCompressionFormat(num4, pixelFourCC);
      if (compressionFormat == DdsLibrary.FourCC.DX10)
        throw new Exception("The Dxt 10 header reader is not implemented");
      DdsLibrary.LoadSurfaceFormat loadSurfaceFormat = DdsLibrary.GetLoadSurfaceFormat(num4, pixelFourCC, num5, rBitMask, gBitMask, bBitMask, aBitMask, compressionFormat);
      bool isCompressed = DdsLibrary.IsCompressedTest(num4);
      bool flag2 = DdsLibrary.CheckFullMipChain(num2, num1, numMip);
      bool hasMipMaps1 = numMip > 0;
      bool hasMipMaps2 = flag2 & loadMipMap;
      if (partOfCubeMap)
      {
        TextureCube newCubeTexture = DdsLibrary.GenerateNewCubeTexture(loadSurfaceFormat, compressionFormat, device, num2, hasMipMaps2, num4, num5);
        int num6 = 0;
        if (numMip == 0)
          numMip = 1;
        if (!hasMipMaps2)
        {
          for (int map = 0; map < numMip; ++map)
            num6 += DdsLibrary.MipMapSizeInBytes(map, num2, num1, isCompressed, compressionFormat, num5);
        }
        for (int index = 0; index < numMip; ++index)
        {
          int numBytes = 0;
          byte[] mipData = DdsLibrary.mipData;
          DdsLibrary.GetMipMaps(streamOffset, index, hasMipMaps1, num2, num1, isCompressed, compressionFormat, num5, partOfCubeMap, reader, loadSurfaceFormat, ref mipData, out numBytes);
          DdsLibrary.mipData = mipData;
          if (hasMipMaps2)
            num6 += numBytes;
          if (index == 0 | hasMipMaps2)
            newCubeTexture.SetData<byte>(CubeMapFace.PositiveX, index, new Rectangle?(), mipData, 0, numBytes);
          else
            break;
        }
        for (int index = 0; index < numMip; ++index)
        {
          int numBytes = 0;
          byte[] mipData = DdsLibrary.mipData;
          DdsLibrary.GetMipMaps(num6 + streamOffset, index, hasMipMaps1, num2, num1, isCompressed, compressionFormat, num5, partOfCubeMap, reader, loadSurfaceFormat, ref mipData, out numBytes);
          DdsLibrary.mipData = mipData;
          if (index == 0 | hasMipMaps2)
            newCubeTexture.SetData<byte>(CubeMapFace.NegativeX, index, new Rectangle?(), mipData, 0, numBytes);
          else
            break;
        }
        for (int index = 0; index < numMip; ++index)
        {
          int numBytes = 0;
          byte[] mipData = DdsLibrary.mipData;
          DdsLibrary.GetMipMaps(num6 * 2 + streamOffset, index, hasMipMaps1, num2, num1, isCompressed, compressionFormat, num5, partOfCubeMap, reader, loadSurfaceFormat, ref mipData, out numBytes);
          DdsLibrary.mipData = mipData;
          if (index == 0 | hasMipMaps2)
            newCubeTexture.SetData<byte>(CubeMapFace.PositiveY, index, new Rectangle?(), mipData, 0, numBytes);
          else
            break;
        }
        for (int index = 0; index < numMip; ++index)
        {
          int numBytes = 0;
          byte[] mipData = DdsLibrary.mipData;
          DdsLibrary.GetMipMaps(num6 * 3 + streamOffset, index, hasMipMaps1, num2, num1, isCompressed, compressionFormat, num5, partOfCubeMap, reader, loadSurfaceFormat, ref mipData, out numBytes);
          DdsLibrary.mipData = mipData;
          if (index == 0 | hasMipMaps2)
            newCubeTexture.SetData<byte>(CubeMapFace.NegativeY, index, new Rectangle?(), mipData, 0, numBytes);
          else
            break;
        }
        for (int index = 0; index < numMip; ++index)
        {
          int numBytes = 0;
          byte[] mipData = DdsLibrary.mipData;
          DdsLibrary.GetMipMaps(num6 * 4 + streamOffset, index, hasMipMaps1, num2, num1, isCompressed, compressionFormat, num5, partOfCubeMap, reader, loadSurfaceFormat, ref mipData, out numBytes);
          DdsLibrary.mipData = mipData;
          if (index == 0 | hasMipMaps2)
            newCubeTexture.SetData<byte>(CubeMapFace.PositiveZ, index, new Rectangle?(), mipData, 0, numBytes);
          else
            break;
        }
        for (int index = 0; index < numMip; ++index)
        {
          int numBytes = 0;
          byte[] mipData = DdsLibrary.mipData;
          DdsLibrary.GetMipMaps(num6 * 5 + streamOffset, index, hasMipMaps1, num2, num1, isCompressed, compressionFormat, num5, partOfCubeMap, reader, loadSurfaceFormat, ref mipData, out numBytes);
          DdsLibrary.mipData = mipData;
          if (index == 0 | hasMipMaps2)
            newCubeTexture.SetData<byte>(CubeMapFace.NegativeZ, index, new Rectangle?(), mipData, 0, numBytes);
          else
            break;
        }
        texture = (Texture) newCubeTexture;
      }
      else if (flag1)
      {
        Texture3D newTexture3D = DdsLibrary.GenerateNewTexture3D(loadSurfaceFormat, compressionFormat, device, num2, num1, num3, hasMipMaps2, num4, num5);
        int offsetInStream = streamOffset;
        for (int index = 0; index < newTexture3D.LevelCount; ++index)
        {
          int num7 = DdsLibrary.MipMapSize(index, num2);
          int num8 = DdsLibrary.MipMapSize(index, num1);
          int num9 = DdsLibrary.MipMapSize(index, num3);
          for (int front = 0; front < num9; ++front)
          {
            int numBytes = 0;
            byte[] mipData = DdsLibrary.mipData;
            DdsLibrary.GetMipMaps(offsetInStream, 0, hasMipMaps1, num7, num8, isCompressed, compressionFormat, num5, partOfCubeMap, reader, loadSurfaceFormat, ref mipData, out numBytes);
            offsetInStream += numBytes;
            DdsLibrary.mipData = mipData;
            newTexture3D.SetData<byte>(index, 0, 0, num7, num8, front, front + 1, mipData, 0, numBytes);
          }
        }
        texture = (Texture) newTexture3D;
      }
      else
      {
        Texture2D newTexture2D = DdsLibrary.GenerateNewTexture2D(loadSurfaceFormat, compressionFormat, device, num2, num1, hasMipMaps2, num4, num5);
        for (int index = 0; index < newTexture2D.LevelCount; ++index)
        {
          int numBytes = 0;
          byte[] mipData = DdsLibrary.mipData;
          DdsLibrary.GetMipMaps(streamOffset, index, hasMipMaps1, num2, num1, isCompressed, compressionFormat, num5, partOfCubeMap, reader, loadSurfaceFormat, ref mipData, out numBytes);
          DdsLibrary.mipData = mipData;
          newTexture2D.SetData<byte>(index, new Rectangle?(), mipData, 0, numBytes);
        }
        texture = (Texture) newTexture2D;
      }
    }

    private static bool IsXNATextureCompressed(Texture texture)
    {
      return texture.Format == SurfaceFormat.Dxt1 || texture.Format == SurfaceFormat.Dxt3 || texture.Format == SurfaceFormat.Dxt5;
    }

    private static DdsLibrary.FourCC XNATextureFourCC(Texture texture)
    {
      if (texture.Format == SurfaceFormat.Rgba64)
        return DdsLibrary.FourCC.D3DFMT_A16B16G16R16;
      if (texture.Format == SurfaceFormat.Vector4)
        return DdsLibrary.FourCC.D3DFMT_A32B32G32R32F;
      if (texture.Format == SurfaceFormat.Vector2)
        return DdsLibrary.FourCC.D3DFMT_G32R32F;
      if (texture.Format == SurfaceFormat.HalfVector2)
        return DdsLibrary.FourCC.D3DFMT_G16R16F;
      if (texture.Format == SurfaceFormat.NormalizedByte4)
        return DdsLibrary.FourCC.D3DFMT_Q8W8V8U8;
      if (texture.Format == SurfaceFormat.NormalizedByte2)
        return DdsLibrary.FourCC.D3DFMT_CxV8U8;
      if (texture.Format == SurfaceFormat.HalfVector4)
        return DdsLibrary.FourCC.D3DFMT_A16B16G16R16F;
      if (texture.Format == SurfaceFormat.Single)
        return DdsLibrary.FourCC.D3DFMT_R32F;
      if (texture.Format == SurfaceFormat.HalfSingle)
        return DdsLibrary.FourCC.D3DFMT_R16F;
      if (texture.Format == SurfaceFormat.Dxt1)
        return DdsLibrary.FourCC.D3DFMT_DXT1;
      if (texture.Format == SurfaceFormat.Dxt3)
        return DdsLibrary.FourCC.D3DFMT_DXT3;
      return texture.Format == SurfaceFormat.Dxt5 ? DdsLibrary.FourCC.D3DFMT_DXT5 : (DdsLibrary.FourCC) 0;
    }

    private static int XNATextureColorDepth(Texture texture)
    {
      return DdsLibrary.XNATextureNumBytesPerPixel(texture) * 8;
    }

    private static int XNATextureNumBytesPerPixel(Texture texture)
    {
      int num;
      switch (texture.Format)
      {
        case SurfaceFormat.Color:
        case SurfaceFormat.NormalizedByte4:
        case SurfaceFormat.Rgba1010102:
        case SurfaceFormat.Rg32:
        case SurfaceFormat.Single:
        case SurfaceFormat.HalfVector2:
          num = 4;
          break;
        case SurfaceFormat.Bgr565:
        case SurfaceFormat.Bgra5551:
        case SurfaceFormat.Bgra4444:
        case SurfaceFormat.NormalizedByte2:
        case SurfaceFormat.HalfSingle:
          num = 2;
          break;
        case SurfaceFormat.Dxt1:
        case SurfaceFormat.Dxt3:
        case SurfaceFormat.Dxt5:
          num = 0;
          break;
        case SurfaceFormat.Rgba64:
        case SurfaceFormat.Vector2:
        case SurfaceFormat.HalfVector4:
          num = 8;
          break;
        case SurfaceFormat.Alpha8:
          num = 1;
          break;
        case SurfaceFormat.Vector4:
          num = 16;
          break;
        default:
          throw new Exception(texture.Format.ToString() + " has no save as DDS support.");
      }
      return num;
    }

    private static void GenerateDdspf(
      SurfaceFormat fileFormat,
      out uint flags,
      out uint rgbBitCount,
      out uint rBitMask,
      out uint gBitMask,
      out uint bBitMask,
      out uint aBitMask,
      out uint fourCC)
    {
      switch (fileFormat)
      {
        case SurfaceFormat.Color:
          flags = 65U;
          rgbBitCount = 32U;
          fourCC = 0U;
          rBitMask = 16711680U;
          gBitMask = 65280U;
          bBitMask = (uint) byte.MaxValue;
          aBitMask = 4278190080U;
          break;
        case SurfaceFormat.Bgr565:
          flags = 64U;
          fourCC = 0U;
          rgbBitCount = 16U;
          rBitMask = 63488U;
          gBitMask = 2016U;
          bBitMask = 31U;
          aBitMask = 0U;
          break;
        case SurfaceFormat.Bgra5551:
          flags = 65U;
          rgbBitCount = 16U;
          fourCC = 0U;
          rBitMask = 31744U;
          gBitMask = 992U;
          bBitMask = 31U;
          aBitMask = 32768U;
          break;
        case SurfaceFormat.Bgra4444:
          flags = 65U;
          rgbBitCount = 16U;
          fourCC = 0U;
          rBitMask = 3840U;
          gBitMask = 240U;
          bBitMask = 15U;
          aBitMask = 61440U;
          break;
        case SurfaceFormat.Dxt1:
        case SurfaceFormat.Dxt3:
        case SurfaceFormat.Dxt5:
          flags = 4U;
          rgbBitCount = 0U;
          rBitMask = 0U;
          gBitMask = 0U;
          bBitMask = 0U;
          aBitMask = 0U;
          fourCC = 0U;
          if (fileFormat == SurfaceFormat.Dxt1)
            fourCC = 827611204U;
          if (fileFormat == SurfaceFormat.Dxt3)
            fourCC = 861165636U;
          if (fileFormat != SurfaceFormat.Dxt5)
            break;
          fourCC = 894720068U;
          break;
        case SurfaceFormat.NormalizedByte2:
          flags = 4U;
          fourCC = 117U;
          rgbBitCount = 16U;
          rBitMask = (uint) byte.MaxValue;
          gBitMask = 65280U;
          bBitMask = 0U;
          aBitMask = 0U;
          break;
        case SurfaceFormat.NormalizedByte4:
          flags = 524288U;
          fourCC = 63U;
          rgbBitCount = 32U;
          rBitMask = (uint) byte.MaxValue;
          gBitMask = 65280U;
          bBitMask = 16711680U;
          aBitMask = 4278190080U;
          break;
        case SurfaceFormat.Rgba1010102:
          flags = 65U;
          fourCC = 0U;
          rgbBitCount = 32U;
          rBitMask = 1072693248U;
          gBitMask = 1047552U;
          bBitMask = 1023U;
          aBitMask = 3221225472U;
          break;
        case SurfaceFormat.Rg32:
          flags = 64U;
          fourCC = 0U;
          rgbBitCount = 32U;
          rBitMask = (uint) ushort.MaxValue;
          gBitMask = 4294901760U;
          bBitMask = 0U;
          aBitMask = 0U;
          break;
        case SurfaceFormat.Rgba64:
          flags = 4U;
          fourCC = 36U;
          rgbBitCount = 64U;
          rBitMask = 0U;
          gBitMask = 0U;
          bBitMask = 0U;
          aBitMask = 0U;
          break;
        case SurfaceFormat.Alpha8:
          flags = 2U;
          fourCC = 0U;
          rgbBitCount = 8U;
          rBitMask = 0U;
          gBitMask = 0U;
          bBitMask = 0U;
          aBitMask = (uint) byte.MaxValue;
          break;
        case SurfaceFormat.Single:
          flags = 4U;
          fourCC = 114U;
          rgbBitCount = 0U;
          rBitMask = 0U;
          gBitMask = 0U;
          bBitMask = 0U;
          aBitMask = 0U;
          break;
        case SurfaceFormat.Vector2:
          flags = 4U;
          fourCC = 115U;
          rgbBitCount = 0U;
          rBitMask = 0U;
          gBitMask = 0U;
          bBitMask = 0U;
          aBitMask = 0U;
          break;
        case SurfaceFormat.Vector4:
          flags = 4U;
          fourCC = 116U;
          rgbBitCount = 0U;
          rBitMask = 0U;
          gBitMask = 0U;
          bBitMask = 0U;
          aBitMask = 0U;
          break;
        case SurfaceFormat.HalfSingle:
          flags = 4U;
          fourCC = 111U;
          rgbBitCount = 0U;
          rBitMask = 0U;
          gBitMask = 0U;
          bBitMask = 0U;
          aBitMask = 0U;
          break;
        case SurfaceFormat.HalfVector2:
          flags = 4U;
          fourCC = 112U;
          rgbBitCount = 0U;
          rBitMask = 0U;
          gBitMask = 0U;
          bBitMask = 0U;
          aBitMask = 0U;
          break;
        case SurfaceFormat.HalfVector4:
          flags = 4U;
          fourCC = 113U;
          rgbBitCount = 0U;
          rBitMask = 0U;
          gBitMask = 0U;
          bBitMask = 0U;
          aBitMask = 0U;
          break;
        default:
          throw new Exception("Unsuported format");
      }
    }

    private static void WriteTexture(
      BinaryWriter writer,
      CubeMapFace face,
      Texture texture,
      bool saveMipMaps,
      int width,
      int height,
      bool isCompressed,
      DdsLibrary.FourCC fourCC,
      int rgbBitCount)
    {
      int levelCount = texture.LevelCount;
      int num1 = saveMipMaps ? levelCount : 1;
      for (int index1 = 0; index1 < num1; ++index1)
      {
        int length = DdsLibrary.MipMapSizeInBytes(index1, width, height, isCompressed, fourCC, rgbBitCount);
        byte[] numArray = DdsLibrary.mipData;
        if (numArray == null || numArray.Length < length)
          numArray = new byte[length];
        if (texture is TextureCube)
          (texture as TextureCube).GetData<byte>(face, index1, new Rectangle?(), numArray, 0, length);
        if (texture is Texture2D)
          (texture as Texture2D).GetData<byte>(index1, new Rectangle?(), numArray, 0, length);
        if (texture.Format == SurfaceFormat.Color)
        {
          for (int index2 = 0; index2 < length - 3; index2 += 4)
          {
            byte num2 = numArray[index2];
            byte num3 = numArray[index2 + 2];
            numArray[index2] = num3;
            numArray[index2 + 2] = num2;
          }
        }
        writer.Write(numArray, 0, length);
        DdsLibrary.mipData = numArray;
      }
    }

    private static void WriteTexture(
      BinaryWriter writer,
      CubeMapFace face,
      Texture texture,
      int mipLevel,
      int depth,
      int width,
      int height,
      bool isCompressed,
      DdsLibrary.FourCC fourCC,
      int rgbBitCount)
    {
      int length = DdsLibrary.MipMapSizeInBytes(mipLevel, width, height, isCompressed, fourCC, rgbBitCount);
      byte[] numArray = DdsLibrary.mipData;
      if (numArray == null || numArray.Length < length)
        numArray = new byte[length];
      if (texture is TextureCube)
        (texture as TextureCube).GetData<byte>(face, mipLevel, new Rectangle?(), numArray, 0, length);
      if (texture is Texture2D)
        (texture as Texture2D).GetData<byte>(mipLevel, new Rectangle?(), numArray, 0, length);
      if (texture is Texture3D)
      {
        Texture3D texture3D = texture as Texture3D;
        int right = DdsLibrary.MipMapSize(mipLevel, width);
        int bottom = DdsLibrary.MipMapSize(mipLevel, height);
        texture3D.GetData<byte>(mipLevel, 0, 0, right, bottom, depth, depth + 1, numArray, 0, length);
      }
      if (texture.Format == SurfaceFormat.Color)
      {
        for (int index = 0; index < length - 3; index += 4)
        {
          byte num1 = numArray[index];
          byte num2 = numArray[index + 2];
          numArray[index] = num2;
          numArray[index + 2] = num1;
        }
      }
      writer.Write(numArray, 0, length);
      DdsLibrary.mipData = numArray;
    }

    public static void DDSToStream(
      Stream stream,
      int streamOffset,
      bool saveMipMaps,
      Texture texture)
    {
      if (stream == null)
        throw new Exception("Can't write to a null stream");
      Texture2D texture2D = texture != null && !texture.IsDisposed ? texture as Texture2D : throw new Exception("Can't read from a null texture.");
      Texture3D texture3D = texture as Texture3D;
      TextureCube textureCube = texture as TextureCube;
      BinaryWriter writer = new BinaryWriter(stream);
      writer.BaseStream.Seek((long) streamOffset, SeekOrigin.Begin);
      writer.Write(542327876U);
      writer.Write(124);
      int num1 = 4103;
      bool isCompressed = DdsLibrary.IsXNATextureCompressed(texture);
      int num2 = isCompressed ? num1 | 524288 : num1 | 8;
      if (texture.LevelCount > 1 & saveMipMaps)
        num2 |= 131072;
      if (texture3D != null)
        num2 |= 8388608;
      writer.Write(num2);
      int width = 1;
      int height = 1;
      if (texture2D != null)
      {
        width = texture2D.Width;
        height = texture2D.Height;
      }
      if (texture3D != null)
      {
        width = texture3D.Width;
        height = texture3D.Height;
      }
      if (textureCube != null)
      {
        width = textureCube.Size;
        height = textureCube.Size;
      }
      writer.Write(height);
      writer.Write(width);
      uint num3 = !isCompressed ? (uint) (width * DdsLibrary.XNATextureNumBytesPerPixel(texture)) : (uint) ((width + 3) / 4 * ((height + 3) / 4) * (texture.Format != SurfaceFormat.Dxt1 ? 8 : 16));
      writer.Write(num3);
      if (texture3D != null)
        writer.Write(texture3D.Depth);
      else
        writer.Write(0);
      int num4 = texture.LevelCount == 1 ? 0 : texture.LevelCount;
      if (!saveMipMaps)
        num4 = 0;
      writer.Write(num4);
      for (int index = 0; index < 11; ++index)
        writer.Write(0);
      uint flags;
      uint rgbBitCount;
      uint rBitMask;
      uint gBitMask;
      uint bBitMask;
      uint aBitMask;
      uint fourCC;
      DdsLibrary.GenerateDdspf(texture.Format, out flags, out rgbBitCount, out rBitMask, out gBitMask, out bBitMask, out aBitMask, out fourCC);
      writer.Write(32);
      writer.Write(flags);
      writer.Write(fourCC);
      writer.Write(rgbBitCount);
      writer.Write(rBitMask);
      writer.Write(gBitMask);
      writer.Write(bBitMask);
      writer.Write(aBitMask);
      uint num5 = 4096;
      if (texture.LevelCount > 1 & saveMipMaps)
        num5 = num5 | 4194304U | 8U;
      if (textureCube != null || texture3D != null)
        num5 |= 8U;
      writer.Write(num5);
      uint num6 = 0;
      if (textureCube != null)
        num6 = num6 | 512U | 2048U | 8192U | 32768U | 1024U | 4096U | 16384U;
      if (texture3D != null)
        num6 |= 2097152U;
      writer.Write(num6);
      for (int index = 0; index < 3; ++index)
        writer.Write(0);
      if (texture2D != null)
        DdsLibrary.WriteTexture(writer, CubeMapFace.PositiveX, texture, saveMipMaps, width, height, isCompressed, (DdsLibrary.FourCC) fourCC, (int) rgbBitCount);
      if (textureCube != null)
      {
        DdsLibrary.WriteTexture(writer, CubeMapFace.PositiveX, texture, saveMipMaps, width, height, isCompressed, (DdsLibrary.FourCC) fourCC, (int) rgbBitCount);
        DdsLibrary.WriteTexture(writer, CubeMapFace.NegativeX, texture, saveMipMaps, width, height, isCompressed, (DdsLibrary.FourCC) fourCC, (int) rgbBitCount);
        DdsLibrary.WriteTexture(writer, CubeMapFace.PositiveY, texture, saveMipMaps, width, height, isCompressed, (DdsLibrary.FourCC) fourCC, (int) rgbBitCount);
        DdsLibrary.WriteTexture(writer, CubeMapFace.NegativeY, texture, saveMipMaps, width, height, isCompressed, (DdsLibrary.FourCC) fourCC, (int) rgbBitCount);
        DdsLibrary.WriteTexture(writer, CubeMapFace.PositiveZ, texture, saveMipMaps, width, height, isCompressed, (DdsLibrary.FourCC) fourCC, (int) rgbBitCount);
        DdsLibrary.WriteTexture(writer, CubeMapFace.NegativeZ, texture, saveMipMaps, width, height, isCompressed, (DdsLibrary.FourCC) fourCC, (int) rgbBitCount);
      }
      if (texture3D == null)
        return;
      for (int index = 0; index < texture3D.LevelCount; ++index)
      {
        int num7 = DdsLibrary.MipMapSize(index, texture3D.Depth);
        for (int depth = 0; depth < num7; ++depth)
          DdsLibrary.WriteTexture(writer, CubeMapFace.PositiveX, texture, index, depth, width, height, isCompressed, (DdsLibrary.FourCC) fourCC, (int) rgbBitCount);
      }
    }

    public static void DDSToFile(
      string fileName,
      bool saveMipMaps,
      Texture texture,
      bool throwExceptionIfFileExist)
    {
      if (throwExceptionIfFileExist && File.Exists(fileName))
        throw new Exception("The file allready exists and \"throwExceptionIfFileExist\" is true");
      Stream stream = (Stream) null;
      try
      {
        stream = (Stream) File.Create(fileName);
        DdsLibrary.DDSToStream(stream, 0, saveMipMaps, texture);
      }
      catch (Exception ex)
      {
        throw ex;
      }
      finally
      {
        stream?.Close();
      }
    }

    public static int GetDataByteSize(Texture2D texture, int mipMapLevel)
    {
      return texture.LevelCount <= mipMapLevel ? -1 : DdsLibrary.MipMapSizeInBytes(mipMapLevel, texture.Width, texture.Height, DdsLibrary.IsXNATextureCompressed((Texture) texture), DdsLibrary.XNATextureFourCC((Texture) texture), DdsLibrary.XNATextureColorDepth((Texture) texture));
    }

    public static int GetDataByteSize(TextureCube texture, int mipMapLevel)
    {
      return texture.LevelCount <= mipMapLevel ? -1 : DdsLibrary.MipMapSizeInBytes(mipMapLevel, texture.Size, texture.Size, DdsLibrary.IsXNATextureCompressed((Texture) texture), DdsLibrary.XNATextureFourCC((Texture) texture), DdsLibrary.XNATextureColorDepth((Texture) texture));
    }

    [Flags]
    private enum FourCC : uint
    {
      D3DFMT_DXT1 = 827611204, // 0x31545844
      D3DFMT_DXT2 = 844388420, // 0x32545844
      D3DFMT_DXT3 = 861165636, // 0x33545844
      D3DFMT_DXT4 = 877942852, // 0x34545844
      D3DFMT_DXT5 = 894720068, // 0x35545844
      DX10 = 808540228, // 0x30315844
      DXGI_FORMAT_BC4_UNORM = 1429488450, // 0x55344342
      DXGI_FORMAT_BC4_SNORM = 1395934018, // 0x53344342
      DXGI_FORMAT_BC5_UNORM = 843666497, // 0x32495441
      DXGI_FORMAT_BC5_SNORM = 1395999554, // 0x53354342
      D3DFMT_R8G8_B8G8 = 1195525970, // 0x47424752
      D3DFMT_G8R8_G8B8 = 1111970375, // 0x42475247
      D3DFMT_A16B16G16R16 = 36, // 0x00000024
      D3DFMT_Q16W16V16U16 = 110, // 0x0000006E
      D3DFMT_R16F = 111, // 0x0000006F
      D3DFMT_G16R16F = 112, // 0x00000070
      D3DFMT_A16B16G16R16F = 113, // 0x00000071
      D3DFMT_R32F = 114, // 0x00000072
      D3DFMT_G32R32F = 115, // 0x00000073
      D3DFMT_A32B32G32R32F = 116, // 0x00000074
      D3DFMT_UYVY = 1498831189, // 0x59565955
      D3DFMT_YUY2 = 844715353, // 0x32595559
      D3DFMT_CxV8U8 = 117, // 0x00000075
      D3DFMT_Q8W8V8U8 = 63, // 0x0000003F
    }

    private enum LoadSurfaceFormat
    {
      Unknown,
      Dxt1,
      Dxt3,
      Dxt5,
      R8G8B8,
      B8G8R8,
      Bgra5551,
      Bgra4444,
      Bgr565,
      Alpha8,
      X8R8G8B8,
      A8R8G8B8,
      A8B8G8R8,
      X8B8G8R8,
      RGB555,
      R32F,
      R16F,
      A32B32G32R32F,
      A16B16G16R16F,
      Q8W8V8U8,
      CxV8U8,
      G16R16F,
      G32R32F,
      G16R16,
      A2B10G10R10,
      A16B16G16R16,
    }
  }
}
