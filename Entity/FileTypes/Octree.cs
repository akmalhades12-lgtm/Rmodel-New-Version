// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.Octree
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using RYL_Model_Converter.Util;
using System.Collections.Generic;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  internal class Octree
  {
    public Octree[] Childs = new Octree[8];
    public Vector3 MaxBox;
    public Vector3 MinBox;
    public List<int> PolyIndicies = new List<int>();
    private static int[] BoxMoveX = new int[8]
    {
      1,
      0,
      1,
      0,
      1,
      0,
      1,
      0
    };
    private static int[] BoxMoveY = new int[8]
    {
      1,
      1,
      1,
      1,
      0,
      0,
      0,
      0
    };
    private static int[] BoxMoveZ = new int[8]
    {
      1,
      1,
      0,
      0,
      1,
      1,
      0,
      0
    };
    private static int[] BoxNormalEdges = new int[6]
    {
      0,
      2,
      0,
      3,
      0,
      6
    };
    private static int[][] BoxPolys = new int[11][]
    {
      new int[3]{ 0, 4, 5 },
      new int[3]{ 0, 5, 1 },
      new int[3]{ 2, 3, 7 },
      new int[3]{ 2, 7, 6 },
      new int[3]{ 0, 2, 6 },
      new int[3]{ 3, 1, 5 },
      new int[3]{ 3, 5, 7 },
      new int[3]{ 0, 1, 3 },
      new int[3]{ 0, 3, 2 },
      new int[3]{ 6, 7, 5 },
      new int[3]{ 6, 5, 4 }
    };

    public void CalcBox(List<Vector3[]> polys, float extraRoom)
    {
      if (polys.Count == 0)
        return;
      float x;
      float num1 = x = polys[0][0].X;
      float y;
      float num2 = y = polys[0][0].Y;
      float z;
      float num3 = z = polys[0][0].Z;
      for (int index1 = 0; index1 < polys.Count; ++index1)
      {
        for (int index2 = 0; index2 < 3; ++index2)
        {
          if ((double) num1 < (double) polys[index1][index2].X)
            num1 = polys[index1][index2].X;
          if ((double) num2 < (double) polys[index1][index2].Y)
            num2 = polys[index1][index2].Y;
          if ((double) num3 < (double) polys[index1][index2].Z)
            num3 = polys[index1][index2].Z;
          if ((double) x > (double) polys[index1][index2].X)
            x = polys[index1][index2].X;
          if ((double) y > (double) polys[index1][index2].Y)
            y = polys[index1][index2].Y;
          if ((double) z > (double) polys[index1][index2].Z)
            z = polys[index1][index2].Z;
        }
      }
      this.MaxBox.X = num1 + extraRoom;
      this.MaxBox.Y = num2 + extraRoom;
      this.MaxBox.Z = num3 + extraRoom;
      this.MinBox.X = x - extraRoom;
      this.MinBox.Y = y - extraRoom;
      this.MinBox.Z = z - extraRoom;
    }

    public void SplitNode(List<Vector3[]> polys, int depth)
    {
      if (depth == 0)
        return;
      float num1 = this.MaxBox.X - this.MinBox.X;
      float num2 = this.MaxBox.Y - this.MinBox.Y;
      float num3 = this.MaxBox.Z - this.MinBox.Z;
      for (int index1 = 0; index1 < 8; ++index1)
      {
        Octree octree = new Octree();
        Vector3[] vector3Array1 = new Vector3[8];
        for (int index2 = 0; index2 < 8; ++index2)
          vector3Array1[index2] = new Vector3()
          {
            X = (float) ((double) this.MinBox.X + (double) Octree.BoxMoveX[index1] * (double) num1 * 0.5 + (double) Octree.BoxMoveX[index2] * (double) num1 * 0.5),
            Y = (float) ((double) this.MinBox.Y + (double) Octree.BoxMoveY[index1] * (double) num2 * 0.5 + (double) Octree.BoxMoveY[index2] * (double) num2 * 0.5),
            Z = (float) ((double) this.MinBox.Z + (double) Octree.BoxMoveZ[index1] * (double) num3 * 0.5 + (double) Octree.BoxMoveZ[index2] * (double) num3 * 0.5)
          };
        octree.MinBox = vector3Array1[7];
        octree.MaxBox = vector3Array1[0];
        Vector3[] vector3Array2 = new Vector3[6]
        {
          (vector3Array1[4] - vector3Array1[0]).Square(vector3Array1[5] - vector3Array1[4]),
          (vector3Array1[3] - vector3Array1[2]).Square(vector3Array1[7] - vector3Array1[3]),
          (vector3Array1[2] - vector3Array1[0]).Square(vector3Array1[6] - vector3Array1[2]),
          (vector3Array1[1] - vector3Array1[3]).Square(vector3Array1[5] - vector3Array1[1]),
          (vector3Array1[1] - vector3Array1[0]).Square(vector3Array1[3] - vector3Array1[1]),
          (vector3Array1[7] - vector3Array1[6]).Square(vector3Array1[5] - vector3Array1[7])
        };
        for (int index3 = 0; index3 < vector3Array2.Length; ++index3)
          vector3Array2[index3].Normalize();
        for (int index4 = 0; index4 < polys.Count; ++index4)
        {
          bool flag = false;
          for (int index5 = 0; index5 < 3 && !flag; ++index5)
          {
            flag = true;
            for (int index6 = 0; index6 < 6 & flag; ++index6)
              flag = (double) vector3Array2[index6].Distance(polys[index4][index5] - vector3Array1[Octree.BoxNormalEdges[index6]]) > 0.0;
          }
          for (int index7 = 0; index7 < Octree.BoxPolys.Length && !flag; ++index7)
            flag = Intersection.PolygonToPolygon(polys[index4], new Vector3[3]
            {
              vector3Array1[Octree.BoxPolys[index7][0]],
              vector3Array1[Octree.BoxPolys[index7][1]],
              vector3Array1[Octree.BoxPolys[index7][2]]
            }) == 1;
          if (flag)
            octree.PolyIndicies.Add(index4);
        }
        if (octree.PolyIndicies.Count > 0)
        {
          octree.SplitNode(polys, depth - 1);
          this.Childs[index1] = octree;
        }
      }
      this.PolyIndicies.Clear();
    }
  }
}
