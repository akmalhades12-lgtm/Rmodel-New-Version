// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.Intersection
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using RYL_Model_Converter.Util;
using System;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  internal static class Intersection
  {
    public static int PolygonRay(
      Vector3 vecStart,
      Vector3 vecEnd,
      Vector3[] poly,
      out float interLens)
    {
      Vector3 b1 = (poly[1] - poly[0]).Square(poly[2] - poly[0]);
      b1.Normalize();
      if ((double) Math.Abs(b1.X) <= 9.99999993922529E-09 && (double) Math.Abs(b1.Y) <= 9.99999993922529E-09 && (double) Math.Abs(b1.Z) <= 9.99999993922529E-09)
      {
        interLens = 1000000f;
        return 0;
      }
      Vector3 vector3 = vecEnd - vecStart;
      vector3.Normalize();
      if ((double) Math.Abs((float) ((double) b1.X * (double) vector3.X + (double) b1.Y * (double) vector3.Y + (double) b1.Z * (double) vector3.Z)) < 9.99999993922529E-09)
      {
        interLens = 1000000f;
        return 0;
      }
      float num1 = (float) (((double) b1.X * (double) poly[0].X + (double) b1.Y * (double) poly[0].Y + (double) b1.Z * (double) poly[0].Z - ((double) b1.X * (double) vecStart.X + (double) b1.Y * (double) vecStart.Y + (double) b1.Z * (double) vecStart.Z)) / ((double) b1.X * (double) vector3.X + (double) b1.Y * (double) vector3.Y + (double) b1.Z * (double) vector3.Z));
      interLens = num1;
      if ((double) num1 < 0.0 || (double) (vecEnd - vecStart).GetLens() < (double) num1)
        return 0;
      Vector3 a = vecStart + vector3 * num1;
      long num2 = 0;
      long num3 = 0;
      Vector3 b2 = (poly[0] - poly[1]).Square(b1);
      b2.Normalize();
      float num4 = a.Distance(b2) - poly[1].Distance(b2);
      if ((double) num4 >= 1.0 / 1000.0)
        ++num2;
      if ((double) num4 <= -1.0 / 1000.0)
        ++num3;
      b2 = (poly[1] - poly[2]).Square(b1);
      b2.Normalize();
      float num5 = a.Distance(b2) - poly[2].Distance(b2);
      if ((double) num5 >= 1.0 / 1000.0)
        ++num2;
      if ((double) num5 <= -1.0 / 1000.0)
        ++num3;
      b2 = (poly[2] - poly[0]).Square(b1);
      b2.Normalize();
      float num6 = a.Distance(b2) - poly[0].Distance(b2);
      if ((double) num6 >= 1.0 / 1000.0)
        ++num2;
      if ((double) num6 <= -1.0 / 1000.0)
        ++num3;
      return num2 == 0L || num3 == 0L ? 1 : 0;
    }

    public static int PolygonToPolygon(Vector3[] vecPoly1, Vector3[] vecPoly2)
    {
      Vector3 a1 = (vecPoly1[1] - vecPoly1[0]).Square(vecPoly1[2] - vecPoly1[1]);
      Vector3 a2 = (vecPoly2[1] - vecPoly2[0]).Square(vecPoly2[2] - vecPoly2[1]);
      a1.Normalize();
      a2.Normalize();
      float[] numArray = new float[3]
      {
        a1.Distance(vecPoly2[0] - vecPoly1[0]),
        a1.Distance(vecPoly2[1] - vecPoly1[0]),
        a1.Distance(vecPoly2[2] - vecPoly1[0])
      };
      if ((double) numArray[0] > 0.0 && (double) numArray[1] > 0.0 && (double) numArray[2] > 0.0)
        return -1;
      if ((double) numArray[0] < 0.0 && (double) numArray[1] < 0.0 && (double) numArray[2] < 0.0)
        return -2;
      numArray[0] = a2.Distance(vecPoly1[0] - vecPoly2[0]);
      numArray[1] = a2.Distance(vecPoly1[1] - vecPoly2[0]);
      numArray[2] = a2.Distance(vecPoly1[2] - vecPoly2[0]);
      if ((double) numArray[0] > 0.0 && (double) numArray[1] > 0.0 && (double) numArray[2] > 0.0 || (double) numArray[0] < 0.0 && (double) numArray[1] < 0.0 && (double) numArray[2] < 0.0)
        return 0;
      float interLens = 0.0f;
      return Intersection.PolygonRay(vecPoly2[0], vecPoly2[1], vecPoly1, out interLens) == 1 && (double) (vecPoly2[0] - vecPoly2[1]).GetLens() >= (double) interLens || Intersection.PolygonRay(vecPoly2[1], vecPoly2[2], vecPoly1, out interLens) == 1 && (double) (vecPoly2[1] - vecPoly2[2]).GetLens() >= (double) interLens || Intersection.PolygonRay(vecPoly2[2], vecPoly2[0], vecPoly1, out interLens) == 1 && (double) (vecPoly2[2] - vecPoly2[0]).GetLens() >= (double) interLens || Intersection.PolygonRay(vecPoly1[0], vecPoly1[1], vecPoly2, out interLens) == 1 && (double) (vecPoly1[0] - vecPoly1[1]).GetLens() >= (double) interLens || Intersection.PolygonRay(vecPoly1[1], vecPoly1[2], vecPoly2, out interLens) == 1 && (double) (vecPoly1[1] - vecPoly1[2]).GetLens() >= (double) interLens || Intersection.PolygonRay(vecPoly1[2], vecPoly1[0], vecPoly2, out interLens) == 1 && (double) (vecPoly1[2] - vecPoly1[0]).GetLens() >= (double) interLens ? 1 : 0;
    }
  }
}
