// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.OctreeScene
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RYL_Model_Converter.Model_Viewer;
using RYL_Model_Converter.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  internal class OctreeScene : BaseFileType
  {
    public Color Color = Color.BlueViolet;
    public Octree Octree;
    private List<Vector3[]> Polygons = new List<Vector3[]>();

    public override void Load(string filename)
    {
      using (MemoryStream input = new MemoryStream(File.ReadAllBytes(filename)))
      {
        BinaryReader br = new BinaryReader((Stream) input);
        int num = br.ReadInt32();
        this.Polygons.Clear();
        for (int index = 0; index < num; ++index)
          this.Polygons.Add(new Vector3[3]
          {
            br.ReadVector3(),
            br.ReadVector3(),
            br.ReadVector3()
          });
        this.Octree = this.LoadOctree(br);
      }
      this.CreateModel();
    }

    public void CreateModel()
    {
      this.Model = new RYL_Model_Converter.Model_Viewer.Model();
      ModelPiece part = new ModelPiece() { LineList = true };
      this.Model.Parts.Add(part);
      this.AddOctreeAsModel(part, this.Octree);
    }

    private void AddOctreeAsModel(ModelPiece part, Octree tree)
    {
      int count = part.ColoredVertexes.Count;
      if (tree.PolyIndicies.Count > 0)
      {
        part.ColoredVertexes.Add(new VertexPositionColor(new Vector3(tree.MaxBox.X, tree.MaxBox.Y, tree.MaxBox.Z), this.Color));
        part.ColoredVertexes.Add(new VertexPositionColor(new Vector3(tree.MinBox.X, tree.MaxBox.Y, tree.MaxBox.Z), this.Color));
        part.ColoredVertexes.Add(new VertexPositionColor(new Vector3(tree.MaxBox.X, tree.MaxBox.Y, tree.MinBox.Z), this.Color));
        part.ColoredVertexes.Add(new VertexPositionColor(new Vector3(tree.MinBox.X, tree.MaxBox.Y, tree.MinBox.Z), this.Color));
        part.ColoredVertexes.Add(new VertexPositionColor(new Vector3(tree.MaxBox.X, tree.MinBox.Y, tree.MaxBox.Z), this.Color));
        part.ColoredVertexes.Add(new VertexPositionColor(new Vector3(tree.MinBox.X, tree.MinBox.Y, tree.MaxBox.Z), this.Color));
        part.ColoredVertexes.Add(new VertexPositionColor(new Vector3(tree.MaxBox.X, tree.MinBox.Y, tree.MinBox.Z), this.Color));
        part.ColoredVertexes.Add(new VertexPositionColor(new Vector3(tree.MinBox.X, tree.MinBox.Y, tree.MinBox.Z), this.Color));
        part.Indices.Add((short) count);
        part.Indices.Add((short) (count + 1));
        part.Indices.Add((short) (count + 1));
        part.Indices.Add((short) (count + 3));
        part.Indices.Add((short) (count + 3));
        part.Indices.Add((short) (count + 2));
        part.Indices.Add((short) (count + 2));
        part.Indices.Add((short) count);
        part.Indices.Add((short) (count + 4));
        part.Indices.Add((short) (count + 5));
        part.Indices.Add((short) (count + 5));
        part.Indices.Add((short) (count + 7));
        part.Indices.Add((short) (count + 7));
        part.Indices.Add((short) (count + 6));
        part.Indices.Add((short) (count + 6));
        part.Indices.Add((short) (count + 4));
        part.Indices.Add((short) count);
        part.Indices.Add((short) (count + 4));
        part.Indices.Add((short) (count + 1));
        part.Indices.Add((short) (count + 5));
        part.Indices.Add((short) (count + 3));
        part.Indices.Add((short) (count + 7));
        part.Indices.Add((short) (count + 2));
        part.Indices.Add((short) (count + 6));
      }
      foreach (Octree child in tree.Childs)
      {
        if (child != null)
          this.AddOctreeAsModel(part, child);
      }
    }

    private Octree LoadOctree(BinaryReader br)
    {
      Octree octree = new Octree();
      byte num1 = br.ReadByte();
      octree.MaxBox = br.ReadVector3();
      octree.MinBox = br.ReadVector3();
      int num2 = br.ReadInt32();
      for (int index = 0; index < num2; ++index)
        octree.PolyIndicies.Add(br.ReadInt32());
      for (int index = 0; index < 8; ++index)
      {
        if (((int) num1 & 1 << index) > 0)
          octree.Childs[index] = this.LoadOctree(br);
      }
      return octree;
    }

    public static void Save(string filename, RYL_Model_Converter.Model_Viewer.Model model, int depth, float extraRoom)
    {
      OctreeScene octreeScene = new OctreeScene();
      octreeScene.ApplyFromModel(model, depth, extraRoom);
      octreeScene.Save(filename);
    }

    public override void Save(string filename)
    {
      using (MemoryStream output = new MemoryStream())
      {
        BinaryWriter bw = new BinaryWriter((Stream) output);
        bw.Write(this.Polygons.Count);
        foreach (Vector3[] polygon in this.Polygons)
        {
          bw.Write(polygon[0]);
          bw.Write(polygon[1]);
          bw.Write(polygon[2]);
        }
        this.WriteOctree(this.Octree, bw);
        File.WriteAllBytes(filename, output.ToArray());
      }
    }

    private void WriteOctree(Octree tree, BinaryWriter bw)
    {
      int num = 0;
      for (int index = 0; index < 8; ++index)
      {
        if (tree.Childs[index] != null)
          num |= 1 << index;
      }
      bw.Write((byte) num);
      bw.Write(tree.MaxBox);
      bw.Write(tree.MinBox);
      bw.Write(tree.PolyIndicies.Count);
      foreach (int polyIndicy in tree.PolyIndicies)
        bw.Write(polyIndicy);
      for (int index = 0; index < 8; ++index)
      {
        if (tree.Childs[index] != null)
          this.WriteOctree(tree.Childs[index], bw);
      }
    }

    public void ApplyFromModel(RYL_Model_Converter.Model_Viewer.Model model, int depth, float extraRoom)
    {
      this.Polygons.Clear();
      foreach (ModelPiece part in model.Parts)
      {
        for (int index = 0; index < part.Indices.Count / 3; ++index)
          this.AddPoly(new Vector3[3]
          {
            part.Vertexes[(int) part.Indices[index * 3]].Position,
            part.Vertexes[(int) part.Indices[index * 3 + 1]].Position,
            part.Vertexes[(int) part.Indices[index * 3 + 2]].Position
          });
      }
      this.GenerateOctree(depth, extraRoom);
    }

    public void AddPoly(Vector3[] verts)
    {
      if (verts == null)
        throw new ArgumentNullException();
      if (verts.Length != 3)
        throw new ArgumentOutOfRangeException(nameof (verts), "A poly consist of 3 vertex positions");
      this.Polygons.Add(((IEnumerable<Vector3>) verts).ToArray<Vector3>());
    }

    public void GenerateOctree(int depth, float extraRoom)
    {
      this.Octree = new Octree();
      for (int index = 0; index < this.Polygons.Count; ++index)
        this.Octree.PolyIndicies.Add(index);
      this.Octree.CalcBox(this.Polygons, extraRoom);
      this.Octree.SplitNode(this.Polygons, depth - 1);
    }
  }
}
