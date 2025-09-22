// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.AttachmentMesh
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RYL_Model_Converter.Model_Viewer;
using RYL_Model_Converter.Util;
using System.IO;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  internal class AttachmentMesh : BaseFileType
  {
    public override void Load(string filename)
    {
      using (MemoryStream input = new MemoryStream(File.ReadAllBytes(filename)))
      {
        this.Model = new RYL_Model_Converter.Model_Viewer.Model();
        BinaryReader br = new BinaryReader((Stream) input);
        int num1 = (int) br.ReadInt16();
        int num2 = (int) br.ReadInt16();
        ModelPiece modelPiece = new ModelPiece();
        for (int index = 0; index < num1; ++index)
        {
          Vector3 position = br.ReadVector3();
          Vector3 normal = br.ReadVector3();
          Vector2 textureCoordinate = br.ReadVector2();
          br.ReadVector3();
          modelPiece.Vertexes.Add(new VertexPositionNormalTexture(position, normal, textureCoordinate));
        }
        for (int index = 0; index < num2; ++index)
          modelPiece.Indices.Add(br.ReadInt16());
        this.Model.Marker1 = new short?(br.ReadInt16());
        this.Model.Marker2 = new short?(br.ReadInt16());
        this.Model.Parts.Add(modelPiece);
      }
    }

    public override void Save(string filename)
    {
      using (MemoryStream output = new MemoryStream())
      {
        BinaryWriter bw = new BinaryWriter((Stream) output);
        ModelPiece part = this.Model.Parts[0];
        bw.Write((short) part.Vertexes.Count);
        bw.Write((short) part.Indices.Count);
        foreach (VertexPositionNormalTexture vertex in part.Vertexes)
        {
          bw.Write(vertex.Position);
          bw.Write(vertex.Normal);
          bw.Write(vertex.TextureCoordinate);
          bw.Write(Vector3.Zero);
        }
        foreach (short index in part.Indices)
          bw.Write(index);
        if (this.Model.Marker1.HasValue)
          bw.Write(this.Model.Marker1.Value);
        else
          bw.Write((short) 0);
        if (this.Model.Marker2.HasValue)
          bw.Write(this.Model.Marker2.Value);
        else
          bw.Write((short) 0);
        File.WriteAllBytes(filename, output.ToArray());
      }
    }
  }
}
