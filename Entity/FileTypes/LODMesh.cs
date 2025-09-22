// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.LODMesh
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
  internal class LODMesh : BaseFileType
  {
    public static short GetMeshType(string path)
    {
      if (!File.Exists(path))
        return 0;
      using (FileStream input = new FileStream(path, FileMode.Open))
        return new BinaryReader((Stream) input).ReadInt16();
    }

    public override void Load(string filename)
    {
      using (MemoryStream input = new MemoryStream(File.ReadAllBytes(filename)))
      {
        this.Model = new RYL_Model_Converter.Model_Viewer.Model();
        BinaryReader br = new BinaryReader((Stream) input);
        this.Model.PartId = new int?((int) br.ReadInt16());
        int num1 = br.ReadInt32();
        int num2 = br.ReadInt32();
        br.ReadInt32();
        br.ReadInt32();
        br.ReadInt32();
        ModelPiece modelPiece = new ModelPiece();
        for (int index = 0; index < num1; ++index)
        {
          Vector3 position = br.ReadVector3();
          float num3 = br.ReadSingle();
          byte num4 = br.ReadByte();
          byte num5 = br.ReadByte();
          br.ReadBytes(2);
          Vector3 normal = br.ReadVector3();
          br.ReadVector3();
          Vector2 textureCoordinate = br.ReadVector2();
          br.ReadByte();
          br.ReadBytes(3);
          VertexExtraInfo vertexExtraInfo = new VertexExtraInfo()
          {
            Bone1 = (int) num4,
            Bone2 = (int) num5,
            Bone1Weight = num3
          };
          modelPiece.Vertexes.Add(new VertexPositionNormalTexture(position, normal, textureCoordinate));
          modelPiece.VertexExtraInfo.Add(vertexExtraInfo);
        }
        for (int index = 0; index < num2; ++index)
          modelPiece.Indices.Add(br.ReadInt16());
        this.Model.Parts.Add(modelPiece);
      }
    }

    public override void Save(string filename) => this.Save(filename, (ModelPiece) null);

    public void Save(string filename, ModelPiece model_part)
    {
      ModelPiece modelPiece = model_part ?? this.Model.Parts[0];
      using (MemoryStream output = new MemoryStream())
      {
        BinaryWriter bw = new BinaryWriter((Stream) output);
        bw.Write(this.Model.PartId.HasValue ? (short) this.Model.PartId.Value : (short) 0);
        bw.Write(modelPiece.Vertexes.Count);
        for (int index = 0; index < 4; ++index)
          bw.Write(modelPiece.Indices.Count);
        int index1 = 0;
        foreach (VertexPositionNormalTexture vertex in modelPiece.Vertexes)
        {
          VertexExtraInfo vertexExtraInfo = modelPiece.VertexExtraInfo.Count > 0 ? modelPiece.VertexExtraInfo[index1] : new VertexExtraInfo();
          bw.Write(vertex.Position);
          bw.Write(vertexExtraInfo.Bone1Weight);
          bw.Write((byte) vertexExtraInfo.Bone1);
          bw.Write((byte) vertexExtraInfo.Bone2);
          bw.Write((short) 0);
          bw.Write(vertex.Normal);
          bw.Write(Vector3.Zero);
          bw.Write(vertex.TextureCoordinate);
          bw.Write(0);
          ++index1;
        }
        for (int index2 = 0; index2 < 4; ++index2)
        {
          foreach (short index3 in modelPiece.Indices)
            bw.Write(index3);
        }
        File.WriteAllBytes(filename, output.ToArray());
      }
    }
  }
}
