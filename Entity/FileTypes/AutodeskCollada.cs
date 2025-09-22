// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.AutodeskCollada
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RYL_Model_Converter.Entity.Animation;
using RYL_Model_Converter.FileTypes.Collada;
using RYL_Model_Converter.Model_Viewer;
using RYL_Model_Converter.Util;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  internal class AutodeskCollada : BaseFileType
  {
    private Grendgine_Collada collada = (Grendgine_Collada) null;
    public string ActiveAnimation = (string) null;
    public float FrameRate = 30f;
    private const string NS = "http://www.collada.org/2005/11/COLLADASchema";
    private static NumberFormatInfo DigitInfo = CultureInfo.InvariantCulture.NumberFormat;

    public override void Load(string filename)
    {
      this.Model = new RYL_Model_Converter.Model_Viewer.Model();
      this.collada = Grendgine_Collada.Grendgine_Load_File(filename);
      this.Validate();
      this.LoadObjects();
      this.LoadAnimations();
    }

    public void Load(byte[] file)
    {
      this.Model = new RYL_Model_Converter.Model_Viewer.Model();
      this.collada = Grendgine_Collada.Grendgine_Load_File(file);
      this.Validate();
      this.LoadObjects();
      this.LoadAnimations();
    }

    public override void Save(string filename)
    {
      this.collada = new Grendgine_Collada();
      this.WriteHeader();
      this.WriteSkeleton();
      this.WriteModel();
      this.WriteAnimations();
      Grendgine_Collada.Grendgine_Save_File(filename, this.collada);
    }

    private void Validate()
    {
      if (this.collada.Asset.Up_Axis != "Y_UP")
        throw new Exception("The upwards axis has to be Y");
    }

    private ModelPiece LoadMesh(Grendgine_Collada_Geometry geometry)
    {
      ModelPiece modelPiece = new ModelPiece();
            foreach (Grendgine_Collada_Input_Unshared input in ((IEnumerable<Grendgine_Collada_Input_Unshared>)geometry.Mesh.Vertices.Input).Where<Grendgine_Collada_Input_Unshared>((Func<Grendgine_Collada_Input_Unshared, bool>)(x => x.Semantic == Grendgine_Collada_Input_Semantic.POSITION)))
            {
                foreach (Vector3 position in this.LoadSource<Vector3>((IEnumerable<Grendgine_Collada_Source>)geometry.Mesh.Source, input))
                {
                    // Kopyasını oluştur ve değişiklikleri kopya üzerinde yap
                    Vector3 modifiedPosition = position;
                    modifiedPosition.Z = -modifiedPosition.Z;
                    modelPiece.Vertexes.Add(new VertexPositionNormalTexture(modifiedPosition, Vector3.Zero, new Vector2()));
                }
            }
      foreach (Grendgine_Collada_Triangles triangle in geometry.Mesh.Triangles)
      {
        int count = triangle.Count;
        int num = ((IEnumerable<Grendgine_Collada_Input_Shared>) triangle.Input).Max<Grendgine_Collada_Input_Shared>((Func<Grendgine_Collada_Input_Shared, int>) (x => x.Offset)) + 1;
        int[] numArray = triangle.P.Value();
        Grendgine_Collada_Input_Shared colladaInputShared = ((IEnumerable<Grendgine_Collada_Input_Shared>) triangle.Input).SingleOrDefault<Grendgine_Collada_Input_Shared>((Func<Grendgine_Collada_Input_Shared, bool>) (x => x.Semantic == Grendgine_Collada_Input_Semantic.VERTEX));
        Grendgine_Collada_Input_Shared input1 = ((IEnumerable<Grendgine_Collada_Input_Shared>) triangle.Input).SingleOrDefault<Grendgine_Collada_Input_Shared>((Func<Grendgine_Collada_Input_Shared, bool>) (x => x.Semantic == Grendgine_Collada_Input_Semantic.TEXCOORD));
        Grendgine_Collada_Input_Shared input2 = ((IEnumerable<Grendgine_Collada_Input_Shared>) triangle.Input).SingleOrDefault<Grendgine_Collada_Input_Shared>((Func<Grendgine_Collada_Input_Shared, bool>) (x => x.Semantic == Grendgine_Collada_Input_Semantic.NORMAL));
        Vector2[] vector2Array = (Vector2[]) null;
        Vector3[] vector3Array = (Vector3[]) null;
        if (input1 != null)
          vector2Array = this.LoadSource<Vector2>((IEnumerable<Grendgine_Collada_Source>) geometry.Mesh.Source, (Grendgine_Collada_Input_Unshared) input1);
        if (input2 != null)
          vector3Array = this.LoadSource<Vector3>((IEnumerable<Grendgine_Collada_Source>) geometry.Mesh.Source, (Grendgine_Collada_Input_Unshared) input2);
        for (int index1 = 0; index1 < count * 3; ++index1)
        {
          if (colladaInputShared != null)
          {
            short index2 = (short) numArray[index1 * num + colladaInputShared.Offset];
            modelPiece.Indices.Add(index2);
            VertexPositionNormalTexture vertex = modelPiece.Vertexes[(int) index2];
            if (input1 != null)
            {
              vertex.TextureCoordinate = vector2Array[numArray[index1 * num + input1.Offset]];
              vertex.TextureCoordinate.Y = 1f - vertex.TextureCoordinate.Y;
            }
            if (input2 != null)
              vertex.Normal = vector3Array[numArray[index1 * num + input2.Offset]];
            modelPiece.Vertexes[(int) index2] = vertex;
          }
        }
      }
      return modelPiece;
    }

    private SkeletonPart LoadSkeleton(Grendgine_Collada_Node root)
    {
      int id_baker = 0;
      return this.LoadSkeleton(root, ref id_baker);
    }

    private SkeletonPart LoadSkeleton(Grendgine_Collada_Node node, ref int id_baker)
    {
      SkeletonPart skeletonPart1 = new SkeletonPart();
      skeletonPart1.Name = node.Name;
      SkeletonPart skeletonPart2 = skeletonPart1;
      SkeletonPart skeletonPart3 = skeletonPart1;
      int num1 = id_baker++;
      int num2;
      int num3 = num2 = num1;
      skeletonPart3.RelativeId = num2;
      int num4 = num3;
      skeletonPart2.Id = num4;
      skeletonPart1.World = skeletonPart1.OrigWorld = this.ColladaStringToMatrix(((IEnumerable<Grendgine_Collada_Matrix>) node.Matrix).Single<Grendgine_Collada_Matrix>().Value());
      if (node.node != null)
      {
        foreach (Grendgine_Collada_Node node1 in node.node)
        {
          SkeletonPart skeletonPart4 = this.LoadSkeleton(node1, ref id_baker);
          skeletonPart1.SkeletonParts.Add(skeletonPart4);
          skeletonPart4.Parent = skeletonPart1;
        }
      }
      return skeletonPart1;
    }

    private void LoadAnimations()
    {
      if (this.collada.Library_Animations == null || this.collada.Library_Animations.Animation == null || this.collada.Library_Animations.Animation.Length == 0 || this.Model.Skeleton == null)
        return;
      Vector2 startAndEndTime = this.GetStartAndEndTime();
      float fps = this.GetFPS();
      int num = (int) (((double) startAndEndTime.Y - (double) startAndEndTime.X) * (double) fps);
      AniControllerPack pack = new AniControllerPack()
      {
        FrameCount = num,
        Id = 0
      };
      this.ActiveAnimation = "Take 1";
      this.Model.Animations.Add("Take 1", (IEnumerable<AniControllerPack>) new AniControllerPack[1]
      {
        pack
      });
      this.LoadAnimationsSub(pack, this.collada.Library_Animations.Animation, fps, startAndEndTime.X);
    }

    private void LoadAnimationsSub(
      AniControllerPack pack,
      Grendgine_Collada_Animation[] nodes,
      float fps,
      float start_time)
    {
      foreach (Grendgine_Collada_Animation node in nodes)
      {
        if (node.Animation != null)
          this.LoadAnimationsSub(pack, node.Animation, fps, start_time);
        if (node.Channel != null)
        {
          foreach (Grendgine_Collada_Channel grendgineColladaChannel in node.Channel)
          {
            Grendgine_Collada_Channel channel = grendgineColladaChannel;
            if (channel.Target.EndsWith("/matrix"))
            {
              SkeletonPart nested = this.Model.Skeleton.FindNested<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts), (Func<SkeletonPart, bool>) (s => s.Name == channel.Target.Substring(0, channel.Target.Length - "/matrix".Length)));
              if (nested != null)
              {
                Grendgine_Collada_Sampler grendgineColladaSampler = ((IEnumerable<Grendgine_Collada_Sampler>) node.Sampler).Single<Grendgine_Collada_Sampler>((Func<Grendgine_Collada_Sampler, bool>) (x => x.ID == channel.Source.Substring(1)));
                float[] numArray = this.LoadSource<float>((IEnumerable<Grendgine_Collada_Source>) node.Source, ((IEnumerable<Grendgine_Collada_Input_Unshared>) grendgineColladaSampler.Input).Single<Grendgine_Collada_Input_Unshared>((Func<Grendgine_Collada_Input_Unshared, bool>) (x => x.Semantic == Grendgine_Collada_Input_Semantic.INPUT)));
                Matrix[] matrixArray = this.LoadSource<Matrix>((IEnumerable<Grendgine_Collada_Source>) node.Source, ((IEnumerable<Grendgine_Collada_Input_Unshared>) grendgineColladaSampler.Input).Single<Grendgine_Collada_Input_Unshared>((Func<Grendgine_Collada_Input_Unshared, bool>) (x => x.Semantic == Grendgine_Collada_Input_Semantic.OUTPUT)));
                AniController cnt = new AniController();
                for (int index = 0; index < numArray.Length; ++index)
                {
                  short num = (short) Math.Round(((double) numArray[index] - (double) start_time) * (double) fps);
                  Matrix matrix = matrixArray[index];
                  if (nested == this.Model.Skeleton)
                    matrix *= Matrix.CreateScale(1f, 1f, -1f);
                  Vector3 scale;
                  Quaternion rotation;
                  Vector3 translation;
                  matrix.Decompose(out scale, out rotation, out translation);
                  cnt.Positions.Add(new AniPosKey()
                  {
                    Tick = num,
                    Pos = translation
                  });
                  cnt.Rotations.Add(new AniRotKey()
                  {
                    Tick = num,
                    Rot = rotation
                  });
                  cnt.Scales.Add(new AniScaleKey()
                  {
                    Tick = num,
                    Scale = scale
                  });
                }
                pack.AddController(cnt, nested.Id);
              }
            }
          }
        }
      }
    }

    private void LoadObjects()
    {
      string scene_url = this.collada.Scene.Visual_Scene.URL.Substring(1);
      Grendgine_Collada_Visual_Scene colladaVisualScene = ((IEnumerable<Grendgine_Collada_Visual_Scene>) this.collada.Library_Visual_Scene.Visual_Scene).Single<Grendgine_Collada_Visual_Scene>((Func<Grendgine_Collada_Visual_Scene, bool>) (x => x.ID == scene_url));
      foreach (Grendgine_Collada_Node grendgineColladaNode in colladaVisualScene.Node)
      {
        if (this.IsNodeSkeleton(grendgineColladaNode))
          this.Model.Skeleton = this.Model.Skeleton == null ? this.LoadSkeleton(grendgineColladaNode) : throw new Exception("Only one skeleton is supported");
      }
      if (this.Model.Skeleton != null)
      {
        this.Model.Skeleton.OrigWorld = this.Model.Skeleton.World = this.Model.Skeleton.World * Matrix.CreateScale(1f, 1f, -1f);
        this.Model.Skeleton.SetBonePositions();
      }
      foreach (Grendgine_Collada_Node node in colladaVisualScene.Node)
      {
        if (!this.IsNodeSkeleton(node))
        {
          if (node.Instance_Controller != null && node.Instance_Controller.Length == 1)
          {
            string sid = ((IEnumerable<Grendgine_Collada_Instance_Controller>) node.Instance_Controller).Single<Grendgine_Collada_Instance_Controller>().URL.Substring(1);
            Grendgine_Collada_Skin skin = ((IEnumerable<Grendgine_Collada_Controller>) this.collada.Library_Controllers.Controller).Single<Grendgine_Collada_Controller>((Func<Grendgine_Collada_Controller, bool>) (x => x.ID == sid)).Skin;
            Matrix bind_position = Matrix.Identity;
            if (skin.Bind_Shape_Matrix != null)
              bind_position = this.ColladaStringToMatrix(skin.Bind_Shape_Matrix.Value());
            ModelPiece mesh = this.LoadMesh(((IEnumerable<Grendgine_Collada_Geometry>) this.collada.Library_Geometries.Geometry).Single<Grendgine_Collada_Geometry>((Func<Grendgine_Collada_Geometry, bool>) (x => x.ID == skin._Source.Substring(1))));
            mesh.Name = node.Name;
            this.Model.Parts.Add(mesh);
            mesh.Indices.Reverse();
            this.ProcessBindMatrix(mesh, bind_position);
            this.AttachBoneWeights(skin, mesh);
            this.ProcessBoneMatrixes(skin, mesh);
            if (((IEnumerable<Grendgine_Collada_Instance_Controller>) node.Instance_Controller).Single<Grendgine_Collada_Instance_Controller>().Bind_Material != null && ((IEnumerable<Grendgine_Collada_Instance_Controller>) node.Instance_Controller).Single<Grendgine_Collada_Instance_Controller>().Bind_Material.Length != 0)
              this.LoadMaterial(mesh, ((IEnumerable<Grendgine_Collada_Bind_Material>) ((IEnumerable<Grendgine_Collada_Instance_Controller>) node.Instance_Controller).Single<Grendgine_Collada_Instance_Controller>().Bind_Material).Single<Grendgine_Collada_Bind_Material>());
          }
          else
          {
            if (node.Instance_Geometry == null || node.Instance_Geometry.Length != 1)
              throw new Exception("Unknown node in scene: " + node.Name);
            string sid = ((IEnumerable<Grendgine_Collada_Instance_Geometry>) node.Instance_Geometry).Single<Grendgine_Collada_Instance_Geometry>().URL.Substring(1);
            Matrix bind_position = Matrix.Identity;
            if (node.Matrix != null && node.Matrix.Length == 1)
              bind_position = this.ColladaStringToMatrix(((IEnumerable<Grendgine_Collada_Matrix>) node.Matrix).Single<Grendgine_Collada_Matrix>().Value());
            ModelPiece mesh = this.LoadMesh(((IEnumerable<Grendgine_Collada_Geometry>) this.collada.Library_Geometries.Geometry).Single<Grendgine_Collada_Geometry>((Func<Grendgine_Collada_Geometry, bool>) (x => x.ID == sid)));
            mesh.Name = node.Name;
            this.Model.Parts.Add(mesh);
            mesh.Indices.Reverse();
            this.ProcessBindMatrix(mesh, bind_position);
            if (((IEnumerable<Grendgine_Collada_Instance_Geometry>) node.Instance_Geometry).Single<Grendgine_Collada_Instance_Geometry>().Bind_Material != null && ((IEnumerable<Grendgine_Collada_Instance_Geometry>) node.Instance_Geometry).Single<Grendgine_Collada_Instance_Geometry>().Bind_Material.Length != 0)
              this.LoadMaterial(mesh, ((IEnumerable<Grendgine_Collada_Bind_Material>) ((IEnumerable<Grendgine_Collada_Instance_Geometry>) node.Instance_Geometry).Single<Grendgine_Collada_Instance_Geometry>().Bind_Material).Single<Grendgine_Collada_Bind_Material>());
          }
        }
      }
    }

    private void LoadMaterial(ModelPiece mesh, Grendgine_Collada_Bind_Material mat)
    {
      if (mat == null || mat.Technique_Common == null)
        return;
      foreach (Grendgine_Collada_Instance_Material_Geometry materialGeometry in mat.Technique_Common.Instance_Material)
      {
        string sid = materialGeometry.Target.Substring(1);
        string url = ((IEnumerable<Grendgine_Collada_Material>) this.collada.Library_Materials.Material).Single<Grendgine_Collada_Material>((Func<Grendgine_Collada_Material, bool>) (x => x.ID == sid)).Instance_Effect.URL.Substring(1);
        Grendgine_Collada_Effect_Technique_COMMON technique = ((IEnumerable<Grendgine_Collada_Profile_COMMON>) ((IEnumerable<Grendgine_Collada_Effect>) this.collada.Library_Effects.Effect).Single<Grendgine_Collada_Effect>((Func<Grendgine_Collada_Effect, bool>) (x => x.ID == url)).Profile_COMMON).Single<Grendgine_Collada_Profile_COMMON>().Technique;
        string tex = (string) null;
        try
        {
          if (technique.Phong != null)
            tex = technique.Phong.Diffuse.Texture.Texture;
          else if (technique.Blinn != null)
            tex = technique.Blinn.Diffuse.Texture.Texture;
          else if (technique.Lambert != null)
            tex = technique.Lambert.Diffuse.Texture.Texture;
        }
        catch (NullReferenceException ex)
        {
        }
        if (tex != null)
        {
          string str = ((IEnumerable<Grendgine_Collada_Image>) this.collada.Library_Images.Image).Single<Grendgine_Collada_Image>((Func<Grendgine_Collada_Image, bool>) (x => x.ID == tex)).Init_From.Value;
          string stringToUnescape = !(str.Substring(0, 7) != "file://") ? str.Substring(7) : throw new Exception("Only local files are supported as textures");
          mesh.Texture = Uri.UnescapeDataString(stringToUnescape);
        }
      }
    }

    private void ProcessBindMatrix(ModelPiece mesh, Matrix bind_position)
    {
      for (int index = 0; index < mesh.Vertexes.Count; ++index)
      {
        VertexPositionNormalTexture vertex = mesh.Vertexes[index];
        Vector3 vector3 = Vector3.Transform(vertex.Position, bind_position);
        vertex.Position = vector3;
        mesh.Vertexes[index] = vertex;
      }
    }

    private void AttachBoneWeights(Grendgine_Collada_Skin skin, ModelPiece mesh)
    {
      if (skin.Vertex_Weights == null)
        return;
      if (mesh.Vertexes.Count != skin.Vertex_Weights.Count)
        throw new Exception("Vertex weights count doesn't equal mesh vertex count");
      string[] strArray1 = this.LoadSource<string>((IEnumerable<Grendgine_Collada_Source>) skin.Source, (Grendgine_Collada_Input_Unshared) ((IEnumerable<Grendgine_Collada_Input_Shared>) skin.Vertex_Weights.Input).Single<Grendgine_Collada_Input_Shared>((Func<Grendgine_Collada_Input_Shared, bool>) (x => x.Semantic == Grendgine_Collada_Input_Semantic.JOINT)));
      float[] numArray1 = this.LoadSource<float>((IEnumerable<Grendgine_Collada_Source>) skin.Source, (Grendgine_Collada_Input_Unshared) ((IEnumerable<Grendgine_Collada_Input_Shared>) skin.Vertex_Weights.Input).Single<Grendgine_Collada_Input_Shared>((Func<Grendgine_Collada_Input_Shared, bool>) (x => x.Semantic == Grendgine_Collada_Input_Semantic.WEIGHT)));
      int[] numArray2 = skin.Vertex_Weights.VCount.Value();
      int[] numArray3 = skin.Vertex_Weights.V.Value();
      int num1 = 0;
      for (int index1 = 0; index1 < mesh.Vertexes.Count; ++index1)
      {
        VertexExtraInfo vertexExtraInfo1 = new VertexExtraInfo();
        mesh.VertexExtraInfo.Add(vertexExtraInfo1);
        Dictionary<int, float> source1 = new Dictionary<int, float>();
        for (int index2 = 0; index2 < numArray2[index1]; ++index2)
        {
          string[] strArray2 = strArray1;
          int[] numArray4 = numArray3;
          int index3 = num1;
          int num2 = index3 + 1;
          int index4 = numArray4[index3];
          string joint = strArray2[index4];
          float[] numArray5 = numArray1;
          int[] numArray6 = numArray3;
          int index5 = num2;
          num1 = index5 + 1;
          int index6 = numArray6[index5];
          float num3 = numArray5[index6];
          int id = this.Model.Skeleton.FindNested<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts), (Func<SkeletonPart, bool>) (s => s.Name == joint)).Id;
          source1.Add(id, num3);
        }
        KeyValuePair<int, float> keyValuePair1;
        if (source1.Count == 1)
        {
          VertexExtraInfo vertexExtraInfo2 = vertexExtraInfo1;
          keyValuePair1 = source1.Single<KeyValuePair<int, float>>();
          int key = keyValuePair1.Key;
          vertexExtraInfo2.Bone1 = key;
          vertexExtraInfo1.Bone1Weight = 1f;
        }
        else if (source1.Count == 2)
        {
          VertexExtraInfo vertexExtraInfo3 = vertexExtraInfo1;
          keyValuePair1 = source1.First<KeyValuePair<int, float>>();
          int key1 = keyValuePair1.Key;
          vertexExtraInfo3.Bone1 = key1;
          VertexExtraInfo vertexExtraInfo4 = vertexExtraInfo1;
          keyValuePair1 = source1.First<KeyValuePair<int, float>>();
          double num4 = (double) keyValuePair1.Value;
          vertexExtraInfo4.Bone1Weight = (float) num4;
          VertexExtraInfo vertexExtraInfo5 = vertexExtraInfo1;
          keyValuePair1 = source1.Last<KeyValuePair<int, float>>();
          int key2 = keyValuePair1.Key;
          vertexExtraInfo5.Bone2 = key2;
        }
        else
        {
          IOrderedEnumerable<KeyValuePair<int, float>> source2 = source1.OrderByDescending<KeyValuePair<int, float>, float>((Func<KeyValuePair<int, float>, float>) (kv => kv.Value));
          KeyValuePair<int, float> keyValuePair2 = source2.First<KeyValuePair<int, float>>();
          KeyValuePair<int, float> keyValuePair3 = source2.Skip<KeyValuePair<int, float>>(1).First<KeyValuePair<int, float>>();
          vertexExtraInfo1.Bone1 = keyValuePair2.Key;
          vertexExtraInfo1.Bone1Weight = keyValuePair2.Value / (keyValuePair2.Value + keyValuePair3.Value);
          vertexExtraInfo1.Bone2 = keyValuePair3.Key;
        }
      }
    }

    private void ProcessBoneMatrixes(Grendgine_Collada_Skin skin, ModelPiece mesh)
    {
      if (skin.Joints == null)
        return;
      string[] joints = this.LoadSource<string>((IEnumerable<Grendgine_Collada_Source>) skin.Source, ((IEnumerable<Grendgine_Collada_Input_Unshared>) skin.Joints.Input).Single<Grendgine_Collada_Input_Unshared>((Func<Grendgine_Collada_Input_Unshared, bool>) (x => x.Semantic == Grendgine_Collada_Input_Semantic.JOINT)));
      Matrix[] matrixArray = this.LoadSource<Matrix>((IEnumerable<Grendgine_Collada_Source>) skin.Source, ((IEnumerable<Grendgine_Collada_Input_Unshared>) skin.Joints.Input).Single<Grendgine_Collada_Input_Unshared>((Func<Grendgine_Collada_Input_Unshared, bool>) (x => x.Semantic == Grendgine_Collada_Input_Semantic.INV_BIND_MATRIX)));
      Dictionary<int, Matrix> dictionary = new Dictionary<int, Matrix>();
      for (int i = 0; i < joints.Length; i++)
      {
        int id = this.Model.Skeleton.FindNested<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts), (Func<SkeletonPart, bool>) (s => s.Name == joints[i])).Id;
        dictionary.Add(id, Matrix.CreateScale(1f, 1f, -1f) * matrixArray[i]);
      }
      for (int index = 0; index < mesh.VertexExtraInfo.Count; ++index)
      {
        VertexExtraInfo e = mesh.VertexExtraInfo[index];
        Matrix identity1 = Matrix.Identity;
        Matrix identity2 = Matrix.Identity;
        Vector3 position = mesh.Vertexes[index].Position;
        if (dictionary.ContainsKey(e.Bone1))
          identity1 = dictionary[e.Bone1];
        Matrix matrix1 = (double) e.Bone1Weight >= 1.0 || !dictionary.ContainsKey(e.Bone2) ? identity1 : dictionary[e.Bone2];
        Matrix matrix2 = identity1 * this.Model.Skeleton.FindNested<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts), (Func<SkeletonPart, bool>) (s => s.Id == e.Bone1)).World;
        Matrix matrix3 = matrix1 * this.Model.Skeleton.FindNested<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts), (Func<SkeletonPart, bool>) (s => s.Id == e.Bone2)).World;
        float bone1Weight = e.Bone1Weight;
        float num1 = 1f - bone1Weight;
        float num2 = (float) ((double) bone1Weight * (double) matrix2.M11 + (double) num1 * (double) matrix3.M11);
        float num3 = (float) ((double) bone1Weight * (double) matrix2.M21 + (double) num1 * (double) matrix3.M21);
        float num4 = (float) ((double) bone1Weight * (double) matrix2.M31 + (double) num1 * (double) matrix3.M31);
        float num5 = (float) ((double) bone1Weight * (double) matrix2.M41 + (double) num1 * (double) matrix3.M41);
        float x = (float) ((double) position.X * (double) num2 + (double) position.Y * (double) num3 + (double) position.Z * (double) num4) + num5;
        float num6 = (float) ((double) bone1Weight * (double) matrix2.M12 + (double) num1 * (double) matrix3.M12);
        float num7 = (float) ((double) bone1Weight * (double) matrix2.M22 + (double) num1 * (double) matrix3.M22);
        float num8 = (float) ((double) bone1Weight * (double) matrix2.M32 + (double) num1 * (double) matrix3.M32);
        float num9 = (float) ((double) bone1Weight * (double) matrix2.M42 + (double) num1 * (double) matrix3.M42);
        float y = (float) ((double) position.X * (double) num6 + (double) position.Y * (double) num7 + (double) position.Z * (double) num8) + num9;
        float num10 = (float) ((double) bone1Weight * (double) matrix2.M13 + (double) num1 * (double) matrix3.M13);
        float num11 = (float) ((double) bone1Weight * (double) matrix2.M23 + (double) num1 * (double) matrix3.M23);
        float num12 = (float) ((double) bone1Weight * (double) matrix2.M33 + (double) num1 * (double) matrix3.M33);
        float num13 = (float) ((double) bone1Weight * (double) matrix2.M43 + (double) num1 * (double) matrix3.M43);
        float z = (float) ((double) position.X * (double) num10 + (double) position.Y * (double) num11 + (double) position.Z * (double) num12) + num13;
        VertexPositionNormalTexture vertex = mesh.Vertexes[index] with
        {
          Position = new Vector3(x, y, z)
        };
        mesh.Vertexes[index] = vertex;
      }
    }

    private bool IsNodeSkeleton(Grendgine_Collada_Node node)
    {
      return (node.Instance_Controller == null || node.Instance_Controller.Length == 0) && node.Matrix != null && node.Matrix.Length == 1 && (node.Instance_Geometry == null || node.Instance_Geometry.Length == 0);
    }

    private float GetFPS()
    {
      foreach (Grendgine_Collada_Technique colladaTechnique in ((IEnumerable<Grendgine_Collada_Extra>) ((IEnumerable<Grendgine_Collada_Visual_Scene>) this.collada.Library_Visual_Scene.Visual_Scene).Single<Grendgine_Collada_Visual_Scene>().Extra).Single<Grendgine_Collada_Extra>().Technique)
      {
        foreach (XmlElement xmlElement in colladaTechnique.Data)
        {
          if (xmlElement.LocalName == "frame_rate")
            return float.Parse(xmlElement.InnerXml, (IFormatProvider) Program.NumberFormat);
        }
      }
      throw new Exception("frame_rate node not found");
    }

    private Vector2 GetStartAndEndTime()
    {
      float? nullable1 = new float?();
      float? nullable2 = new float?();
      foreach (Grendgine_Collada_Technique colladaTechnique in ((IEnumerable<Grendgine_Collada_Extra>) ((IEnumerable<Grendgine_Collada_Visual_Scene>) this.collada.Library_Visual_Scene.Visual_Scene).Single<Grendgine_Collada_Visual_Scene>().Extra).Single<Grendgine_Collada_Extra>().Technique)
      {
        foreach (XmlElement xmlElement in colladaTechnique.Data)
        {
          if (xmlElement.LocalName == "start_time")
            nullable1 = new float?(float.Parse(xmlElement.InnerXml, (IFormatProvider) Program.NumberFormat));
          if (xmlElement.LocalName == "end_time")
            nullable2 = new float?(float.Parse(xmlElement.InnerXml, (IFormatProvider) Program.NumberFormat));
        }
      }
      if (!nullable1.HasValue)
        throw new Exception("start_time node not found");
      if (!nullable2.HasValue)
        throw new Exception("end_time node not found");
      return new Vector2(nullable1.Value, nullable2.Value);
    }

    private Matrix ColladaStringToMatrix(float[] a, uint offset = 0)
    {
      return new Matrix(a[(int) offset], a[4 + (int) offset], a[8 + (int) offset], a[12 + (int) offset], a[1 + (int) offset], a[5 + (int) offset], a[9 + (int) offset], a[13 + (int) offset], a[2 + (int) offset], a[6 + (int) offset], a[10 + (int) offset], a[14 + (int) offset], a[3 + (int) offset], a[7 + (int) offset], a[11 + (int) offset], a[15 + (int) offset]);
    }

    private T[] LoadSource<T>(
      IEnumerable<Grendgine_Collada_Source> sources,
      Grendgine_Collada_Input_Unshared input)
    {
      if (input == null || sources == null)
        return (T[]) null;
      Grendgine_Collada_Source grendgineColladaSource = sources.Single<Grendgine_Collada_Source>((Func<Grendgine_Collada_Source, bool>) (x => x.ID == input.source.Substring(1)));
      uint count = grendgineColladaSource.Technique_Common.Accessor.Count;
      uint num = grendgineColladaSource.Technique_Common.Accessor.Stride;
      if (num < 1U)
        num = 1U;
      if (count < 1U)
        return new T[0];
      if (typeof (T) == typeof (string))
      {
        string[] strArray = grendgineColladaSource.Name_Array.Value();
        if ((long) count != (long) strArray.Length)
          throw new Exception("Name array corrupt. Are you using spaces in names?");
        List<string> source = new List<string>();
        for (uint index = 0; index < count; ++index)
          source.Add(strArray[(int) index * (int) num]);
        return source.OfType<T>().ToArray<T>();
      }
      float[] a = grendgineColladaSource.Float_Array.Value();
      List<object> source1 = new List<object>();
      for (uint index = 0; index < count; ++index)
      {
        if (typeof (T) == typeof (Vector3))
          source1.Add((object) new Vector3(a[(int) index * (int) num], a[(int) index * (int) num + 1], a[(int) index * (int) num + 2]));
        else if (typeof (T) == typeof (Vector2))
          source1.Add((object) new Vector2(a[(int) index * (int) num], a[(int) index * (int) num + 1]));
        else if (typeof (T) == typeof (float))
          source1.Add((object) a[(int) index * (int) num]);
        else if (typeof (T) == typeof (Matrix))
          source1.Add((object) this.ColladaStringToMatrix(a, index * num));
      }
      return source1.OfType<T>().ToArray<T>();
    }

    private void WriteAnimations()
    {
      if (string.IsNullOrEmpty(this.ActiveAnimation) || this.Model.Skeleton == null)
        return;
      IEnumerable<AniControllerPack> animation = this.Model.Animations[this.ActiveAnimation];
      List<Grendgine_Collada_Animation> colladaAnimationList1 = new List<Grendgine_Collada_Animation>();
      foreach (SkeletonPart skeletonPart in this.Model.Skeleton.UnNest<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts)))
      {
        SkeletonPart skele = skeletonPart;
        AniController controller = animation.Single<AniControllerPack>((Func<AniControllerPack, bool>) (x => x.Id == skele.SkeletonGroup)).GetController(skele.RelativeId);
        if (controller != null)
        {
          List<short> shortList = new List<short>();
          foreach (AniPosKey position in controller.Positions)
          {
            if (!shortList.Contains(position.Tick))
              shortList.Add(position.Tick);
          }
          foreach (AniRotKey rotation in controller.Rotations)
          {
            if (!shortList.Contains(rotation.Tick))
              shortList.Add(rotation.Tick);
          }
          foreach (AniScaleKey scale in controller.Scales)
          {
            if (!shortList.Contains(scale.Tick))
              shortList.Add(scale.Tick);
          }
          shortList.Sort();
          Vector3 scale1;
          Quaternion rotation1;
          Vector3 translation;
          skele.OrigWorld.Decompose(out scale1, out rotation1, out translation);
          List<float> times = new List<float>();
          List<Matrix> matrixes = new List<Matrix>();
          foreach (short frame in shortList)
          {
            float num = (float) frame / this.FrameRate;
            Vector3? nullable = controller.GetFramePos((float) frame);
            Vector3 position = nullable ?? translation;
            nullable = controller.GetFrameScale((float) frame);
            Vector3 scales = nullable ?? scale1;
            Quaternion quaternion = controller.GetFrameRot((float) frame) ?? rotation1;
            Matrix matrix = Matrix.CreateScale(scales) * Matrix.CreateFromQuaternion(quaternion) * Matrix.CreateTranslation(position);
            if (skele == this.Model.Skeleton)
              matrix *= Matrix.CreateScale(1f, 1f, -1f);
            times.Add(num);
            matrixes.Add(matrix);
          }
          string str = skele.Name.CleanForCollada();
          List<Grendgine_Collada_Animation> colladaAnimationList2 = colladaAnimationList1;
          Grendgine_Collada_Animation colladaAnimation1 = new Grendgine_Collada_Animation();
          colladaAnimation1.Name = str;
          colladaAnimation1.ID = str + "-anim";
          Grendgine_Collada_Animation colladaAnimation2 = colladaAnimation1;
          Grendgine_Collada_Animation[] colladaAnimationArray = new Grendgine_Collada_Animation[1];
          Grendgine_Collada_Animation colladaAnimation3 = new Grendgine_Collada_Animation();
          colladaAnimation3.Source = new Grendgine_Collada_Source[3]
          {
            this.WriteAnimTimesSource((IEnumerable<float>) times, str + "-Matrix-animation-input"),
            this.WriteAnimMatrixesSource((IEnumerable<Matrix>) matrixes, str + "-Matrix-animation-output-transform"),
            this.WriteAnimInterpolationSource(times.Count, str + "-Matrix-Interpolations")
          };
          Grendgine_Collada_Animation colladaAnimation4 = colladaAnimation3;
          Grendgine_Collada_Sampler[] grendgineColladaSamplerArray = new Grendgine_Collada_Sampler[1];
          Grendgine_Collada_Sampler grendgineColladaSampler = new Grendgine_Collada_Sampler();
          grendgineColladaSampler.ID = str + "-Matrix-animation-transform";
          grendgineColladaSampler.Input = new Grendgine_Collada_Input_Unshared[3]
          {
            new Grendgine_Collada_Input_Unshared()
            {
              Semantic = Grendgine_Collada_Input_Semantic.INPUT,
              source = "#" + str + "-Matrix-animation-input"
            },
            new Grendgine_Collada_Input_Unshared()
            {
              Semantic = Grendgine_Collada_Input_Semantic.OUTPUT,
              source = "#" + str + "-Matrix-animation-output-transform"
            },
            new Grendgine_Collada_Input_Unshared()
            {
              Semantic = Grendgine_Collada_Input_Semantic.INTERPOLATION,
              source = "#" + str + "-Matrix-Interpolations"
            }
          };
          grendgineColladaSamplerArray[0] = grendgineColladaSampler;
          colladaAnimation4.Sampler = grendgineColladaSamplerArray;
          colladaAnimation3.Channel = new Grendgine_Collada_Channel[1]
          {
            new Grendgine_Collada_Channel()
            {
              Source = "#" + str + "-Matrix-animation-transform",
              Target = str + "/matrix"
            }
          };
          colladaAnimationArray[0] = colladaAnimation3;
          colladaAnimation2.Animation = colladaAnimationArray;
          Grendgine_Collada_Animation colladaAnimation5 = colladaAnimation1;
          colladaAnimationList2.Add(colladaAnimation5);
        }
      }
      this.collada.Library_Animations = new Grendgine_Collada_Library_Animations()
      {
        Animation = colladaAnimationList1.ToArray()
      };
    }

    private Grendgine_Collada_Source WriteAnimInterpolationSource(int count, string name)
    {
      List<string> arr = new List<string>();
      for (int index = 0; index < count; ++index)
        arr.Add("LINEAR");
      Grendgine_Collada_Source grendgineColladaSource1 = new Grendgine_Collada_Source();
      grendgineColladaSource1.ID = name;
      Grendgine_Collada_Source grendgineColladaSource2 = grendgineColladaSource1;
      Grendgine_Collada_Name_Array colladaNameArray = new Grendgine_Collada_Name_Array();
      colladaNameArray.Count = count;
      colladaNameArray.ID = name + "-array";
      colladaNameArray.Value_Pre_Parse = this.ArrToString((IEnumerable<string>) arr);
      grendgineColladaSource2.Name_Array = colladaNameArray;
      Grendgine_Collada_Source grendgineColladaSource3 = grendgineColladaSource1;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource1 = new Grendgine_Collada_Technique_Common_Source();
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource2 = techniqueCommonSource1;
      Grendgine_Collada_Accessor grendgineColladaAccessor1 = new Grendgine_Collada_Accessor();
      grendgineColladaAccessor1.Count = (uint) count;
      grendgineColladaAccessor1.Source = "#" + name + "-array";
      grendgineColladaAccessor1.Param = new Grendgine_Collada_Param[1]
      {
        new Grendgine_Collada_Param() { Type = nameof (name) }
      };
      Grendgine_Collada_Accessor grendgineColladaAccessor2 = grendgineColladaAccessor1;
      techniqueCommonSource2.Accessor = grendgineColladaAccessor2;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource3 = techniqueCommonSource1;
      grendgineColladaSource3.Technique_Common = techniqueCommonSource3;
      return grendgineColladaSource1;
    }

    private Grendgine_Collada_Source WriteAnimMatrixesSource(
      IEnumerable<Matrix> matrixes,
      string name)
    {
      List<float> arr = new List<float>();
      foreach (Matrix matrix in matrixes)
        arr.AddRange((IEnumerable<float>) this.MatrixToFloats(matrix));
      Grendgine_Collada_Source grendgineColladaSource1 = new Grendgine_Collada_Source();
      grendgineColladaSource1.ID = name;
      Grendgine_Collada_Source grendgineColladaSource2 = grendgineColladaSource1;
      Grendgine_Collada_Float_Array colladaFloatArray = new Grendgine_Collada_Float_Array();
      colladaFloatArray.Count = matrixes.Count<Matrix>() * 16;
      colladaFloatArray.ID = name + "-array";
      colladaFloatArray.Value_As_String = this.FloatArrToString((IEnumerable<float>) arr);
      grendgineColladaSource2.Float_Array = colladaFloatArray;
      Grendgine_Collada_Source grendgineColladaSource3 = grendgineColladaSource1;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource1 = new Grendgine_Collada_Technique_Common_Source();
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource2 = techniqueCommonSource1;
      Grendgine_Collada_Accessor grendgineColladaAccessor1 = new Grendgine_Collada_Accessor();
      grendgineColladaAccessor1.Count = (uint) matrixes.Count<Matrix>();
      grendgineColladaAccessor1.Stride = 16U;
      grendgineColladaAccessor1.Source = "#" + name + "-array";
      grendgineColladaAccessor1.Param = new Grendgine_Collada_Param[1]
      {
        new Grendgine_Collada_Param() { Type = "float4x4" }
      };
      Grendgine_Collada_Accessor grendgineColladaAccessor2 = grendgineColladaAccessor1;
      techniqueCommonSource2.Accessor = grendgineColladaAccessor2;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource3 = techniqueCommonSource1;
      grendgineColladaSource3.Technique_Common = techniqueCommonSource3;
      return grendgineColladaSource1;
    }

    private Grendgine_Collada_Source WriteAnimTimesSource(IEnumerable<float> times, string name)
    {
      Grendgine_Collada_Source grendgineColladaSource1 = new Grendgine_Collada_Source();
      grendgineColladaSource1.ID = name;
      Grendgine_Collada_Source grendgineColladaSource2 = grendgineColladaSource1;
      Grendgine_Collada_Float_Array colladaFloatArray = new Grendgine_Collada_Float_Array();
      colladaFloatArray.Count = times.Count<float>();
      colladaFloatArray.ID = name + "-array";
      colladaFloatArray.Value_As_String = this.FloatArrToString(times);
      grendgineColladaSource2.Float_Array = colladaFloatArray;
      Grendgine_Collada_Source grendgineColladaSource3 = grendgineColladaSource1;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource1 = new Grendgine_Collada_Technique_Common_Source();
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource2 = techniqueCommonSource1;
      Grendgine_Collada_Accessor grendgineColladaAccessor1 = new Grendgine_Collada_Accessor();
      grendgineColladaAccessor1.Count = (uint) times.Count<float>();
      grendgineColladaAccessor1.Source = "#" + name + "-array";
      grendgineColladaAccessor1.Param = new Grendgine_Collada_Param[1]
      {
        new Grendgine_Collada_Param()
        {
          Type = "float",
          Name = "TIME"
        }
      };
      Grendgine_Collada_Accessor grendgineColladaAccessor2 = grendgineColladaAccessor1;
      techniqueCommonSource2.Accessor = grendgineColladaAccessor2;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource3 = techniqueCommonSource1;
      grendgineColladaSource3.Technique_Common = techniqueCommonSource3;
      return grendgineColladaSource1;
    }

    private void WriteHeader()
    {
      this.collada.Collada_Version = "1.4.1";
      Grendgine_Collada collada1 = this.collada;
      Grendgine_Collada_Asset grendgineColladaAsset1 = new Grendgine_Collada_Asset();
      grendgineColladaAsset1.Contributor = new Grendgine_Collada_Asset_Contributor[1]
      {
        new Grendgine_Collada_Asset_Contributor()
        {
          Author = "",
          Authoring_Tool = "RYL Model Converter",
          Comments = ""
        }
      };
      grendgineColladaAsset1.Created = DateTime.Now;
      grendgineColladaAsset1.Modified = DateTime.Now;
      grendgineColladaAsset1.Keywords = "";
      grendgineColladaAsset1.Revision = "";
      grendgineColladaAsset1.Subject = "";
      grendgineColladaAsset1.Title = "";
      grendgineColladaAsset1.Unit = new Grendgine_Collada_Asset_Unit()
      {
        Name = "centimeter",
        Meter = 0.0254
      };
      grendgineColladaAsset1.Up_Axis = "Y_UP";
      Grendgine_Collada_Asset grendgineColladaAsset2 = grendgineColladaAsset1;
      collada1.Asset = grendgineColladaAsset2;
      this.collada.Scene = new Grendgine_Collada_Scene()
      {
        Visual_Scene = new Grendgine_Collada_Instance_Visual_Scene()
        {
          URL = "#"
        }
      };
      XmlDocument xmlDocument = new XmlDocument();
      XmlElement node1 = xmlDocument.CreateNode(XmlNodeType.Element, "frame_rate", "http://www.collada.org/2005/11/COLLADASchema") as XmlElement;
      XmlElement node2 = xmlDocument.CreateNode(XmlNodeType.Element, "start_time", "http://www.collada.org/2005/11/COLLADASchema") as XmlElement;
      XmlElement node3 = xmlDocument.CreateNode(XmlNodeType.Element, "end_time", "http://www.collada.org/2005/11/COLLADASchema") as XmlElement;
      node1.InnerXml = this.Stringify(this.FrameRate);
      node2.InnerXml = this.Stringify(0.0f);
      if (!string.IsNullOrEmpty(this.ActiveAnimation))
        node3.InnerXml = this.Stringify((float) this.Model.Animations[this.ActiveAnimation].Max<AniControllerPack>((Func<AniControllerPack, int>) (x => x.FrameCount)) / this.FrameRate);
      else
        node3.InnerXml = this.Stringify(100f / this.FrameRate);
      Grendgine_Collada collada2 = this.collada;
      Grendgine_Collada_Library_Visual_Scenes libraryVisualScenes1 = new Grendgine_Collada_Library_Visual_Scenes();
      Grendgine_Collada_Library_Visual_Scenes libraryVisualScenes2 = libraryVisualScenes1;
      Grendgine_Collada_Visual_Scene[] colladaVisualSceneArray = new Grendgine_Collada_Visual_Scene[1];
      Grendgine_Collada_Visual_Scene colladaVisualScene1 = new Grendgine_Collada_Visual_Scene();
      colladaVisualScene1.ID = "";
      colladaVisualScene1.Name = "";
      Grendgine_Collada_Visual_Scene colladaVisualScene2 = colladaVisualScene1;
      Grendgine_Collada_Extra[] grendgineColladaExtraArray = new Grendgine_Collada_Extra[1];
      Grendgine_Collada_Extra grendgineColladaExtra = new Grendgine_Collada_Extra();
      grendgineColladaExtra.Technique = new Grendgine_Collada_Technique[2]
      {
        new Grendgine_Collada_Technique()
        {
          profile = "MAX3D",
          Data = new XmlElement[1]{ node1 }
        },
        new Grendgine_Collada_Technique()
        {
          profile = "FCOLLADA",
          Data = new XmlElement[2]{ node2, node3 }
        }
      };
      grendgineColladaExtraArray[0] = grendgineColladaExtra;
      colladaVisualScene2.Extra = grendgineColladaExtraArray;
      colladaVisualSceneArray[0] = colladaVisualScene1;
      libraryVisualScenes2.Visual_Scene = colladaVisualSceneArray;
      Grendgine_Collada_Library_Visual_Scenes libraryVisualScenes3 = libraryVisualScenes1;
      collada2.Library_Visual_Scene = libraryVisualScenes3;
    }

    private void WriteSkeleton()
    {
      Grendgine_Collada_Visual_Scene colladaVisualScene = ((IEnumerable<Grendgine_Collada_Visual_Scene>) this.collada.Library_Visual_Scene.Visual_Scene).Single<Grendgine_Collada_Visual_Scene>();
      colladaVisualScene.Node = new Grendgine_Collada_Node[0];
      if (this.Model.Skeleton == null)
        return;
      colladaVisualScene.Node = new List<Grendgine_Collada_Node>((IEnumerable<Grendgine_Collada_Node>) colladaVisualScene.Node)
      {
        this.WriteSubSkeleton(this.Model.Skeleton)
      }.ToArray();
    }

    private Grendgine_Collada_Node WriteSubSkeleton(SkeletonPart skele)
    {
      Matrix origWorld = skele.OrigWorld;
      if (skele == this.Model.Skeleton)
        origWorld *= Matrix.CreateScale(1f, 1f, -1f);
      Grendgine_Collada_Node grendgineColladaNode1 = new Grendgine_Collada_Node();
      grendgineColladaNode1.Name = skele.Name.CleanForCollada();
      grendgineColladaNode1.ID = skele.Name.CleanForCollada();
      grendgineColladaNode1.sID = skele.Name.CleanForCollada();
      grendgineColladaNode1.Type = Grendgine_Collada_Node_Type.JOINT;
      grendgineColladaNode1.Extra = new Grendgine_Collada_Extra[1]
      {
        new Grendgine_Collada_Extra()
        {
          Technique = new Grendgine_Collada_Technique[1]
          {
            this.CreateVisible()
          }
        }
      };
      grendgineColladaNode1.Matrix = new Grendgine_Collada_Matrix[1]
      {
        this.CreateMatrix(origWorld)
      };
      Grendgine_Collada_Node grendgineColladaNode2 = grendgineColladaNode1;
      if (skele.SkeletonParts.Count > 0)
      {
        List<Grendgine_Collada_Node> grendgineColladaNodeList = new List<Grendgine_Collada_Node>();
        foreach (SkeletonPart skeletonPart in skele.SkeletonParts)
          grendgineColladaNodeList.Add(this.WriteSubSkeleton(skeletonPart));
        grendgineColladaNode2.node = grendgineColladaNodeList.ToArray();
      }
      return grendgineColladaNode2;
    }

    private void WriteModel()
    {
      if (this.Model.Parts.Count <= 0)
        return;
      List<Grendgine_Collada_Geometry> grendgineColladaGeometryList = new List<Grendgine_Collada_Geometry>();
      List<Grendgine_Collada_Controller> colladaControllerList = new List<Grendgine_Collada_Controller>();
      List<Grendgine_Collada_Node> grendgineColladaNodeList = new List<Grendgine_Collada_Node>((IEnumerable<Grendgine_Collada_Node>) ((IEnumerable<Grendgine_Collada_Visual_Scene>) this.collada.Library_Visual_Scene.Visual_Scene).Single<Grendgine_Collada_Visual_Scene>().Node);
      int num = 0;
      foreach (ModelPiece part in this.Model.Parts)
      {
        ++num;
        string name = string.IsNullOrEmpty(part.Name) ? "Mesh_" + num.ToString() : part.Name;
        Grendgine_Collada_Mesh grendgineColladaMesh1 = new Grendgine_Collada_Mesh();
        Grendgine_Collada_Geometry grendgineColladaGeometry = new Grendgine_Collada_Geometry()
        {
          Name = name,
          ID = name + "-lib",
          Mesh = grendgineColladaMesh1
        };
        grendgineColladaGeometryList.Add(grendgineColladaGeometry);
        grendgineColladaMesh1.Source = new Grendgine_Collada_Source[3]
        {
          this.WritePositionSource(part, name),
          this.WriteUVSource(part, name),
          this.WriteNormalSource(part, name)
        };
        Grendgine_Collada_Mesh grendgineColladaMesh2 = grendgineColladaMesh1;
        Grendgine_Collada_Vertices grendgineColladaVertices1 = new Grendgine_Collada_Vertices();
        grendgineColladaVertices1.ID = name + "-VERTEX";
        grendgineColladaVertices1.Input = new Grendgine_Collada_Input_Unshared[1]
        {
          new Grendgine_Collada_Input_Unshared()
          {
            Semantic = Grendgine_Collada_Input_Semantic.POSITION,
            source = "#" + name + "-POSITION"
          }
        };
        Grendgine_Collada_Vertices grendgineColladaVertices2 = grendgineColladaVertices1;
        grendgineColladaMesh2.Vertices = grendgineColladaVertices2;
        List<int> arr = new List<int>();
        for (int index1 = part.Indices.Count - 1; index1 >= 0; --index1)
        {
          short index2 = part.Indices[index1];
          arr.Add((int) index2);
          arr.Add((int) index2);
          arr.Add((int) index2);
        }
        Grendgine_Collada_Mesh grendgineColladaMesh3 = grendgineColladaMesh1;
        Grendgine_Collada_Triangles[] colladaTrianglesArray = new Grendgine_Collada_Triangles[1];
        Grendgine_Collada_Triangles colladaTriangles1 = new Grendgine_Collada_Triangles();
        colladaTriangles1.Count = part.Indices.Count / 3;
        Grendgine_Collada_Triangles colladaTriangles2 = colladaTriangles1;
        Grendgine_Collada_Input_Shared[] colladaInputSharedArray = new Grendgine_Collada_Input_Shared[3];
        Grendgine_Collada_Input_Shared colladaInputShared1 = new Grendgine_Collada_Input_Shared();
        colladaInputShared1.Semantic = Grendgine_Collada_Input_Semantic.VERTEX;
        colladaInputShared1.source = "#" + name + "-VERTEX";
        colladaInputShared1.Offset = 0;
        colladaInputSharedArray[0] = colladaInputShared1;
        Grendgine_Collada_Input_Shared colladaInputShared2 = new Grendgine_Collada_Input_Shared();
        colladaInputShared2.Semantic = Grendgine_Collada_Input_Semantic.NORMAL;
        colladaInputShared2.source = "#" + name + "-Normal0";
        colladaInputShared2.Offset = 1;
        colladaInputSharedArray[1] = colladaInputShared2;
        Grendgine_Collada_Input_Shared colladaInputShared3 = new Grendgine_Collada_Input_Shared();
        colladaInputShared3.Semantic = Grendgine_Collada_Input_Semantic.TEXCOORD;
        colladaInputShared3.source = "#" + name + "-UV0";
        colladaInputShared3.Offset = 2;
        colladaInputShared3.Set = 0;
        colladaInputSharedArray[2] = colladaInputShared3;
        colladaTriangles2.Input = colladaInputSharedArray;
        colladaTriangles1.P = new Grendgine_Collada_Int_Array_String()
        {
          Value_As_String = this.IntArrToString((IEnumerable<int>) arr)
        };
        colladaTrianglesArray[0] = colladaTriangles1;
        grendgineColladaMesh3.Triangles = colladaTrianglesArray;
        if (this.Model.Skeleton != null)
        {
          List<int> intList = new List<int>();
          foreach (VertexExtraInfo vertexExtraInfo in part.VertexExtraInfo)
          {
            if ((double) vertexExtraInfo.Bone1Weight > 0.0 && !intList.Contains(vertexExtraInfo.Bone1))
              intList.Add(vertexExtraInfo.Bone1);
            if ((double) vertexExtraInfo.Bone1Weight < 1.0 && !intList.Contains(vertexExtraInfo.Bone2))
              intList.Add(vertexExtraInfo.Bone2);
          }
          Grendgine_Collada_Skin grendgineColladaSkin1 = new Grendgine_Collada_Skin();
          grendgineColladaSkin1._Source = "#" + name + "-lib";
          grendgineColladaSkin1.Source = new Grendgine_Collada_Source[2]
          {
            this.WriteJointSource((IEnumerable<int>) intList, name + "Controller"),
            this.WriteJointMatrixesSource((IEnumerable<int>) intList, name + "Controller")
          };
          Grendgine_Collada_Skin grendgineColladaSkin2 = grendgineColladaSkin1;
          Grendgine_Collada_Joints grendgineColladaJoints1 = new Grendgine_Collada_Joints();
          grendgineColladaJoints1.Input = new Grendgine_Collada_Input_Unshared[2]
          {
            new Grendgine_Collada_Input_Unshared()
            {
              Semantic = Grendgine_Collada_Input_Semantic.JOINT,
              source = "#" + name + "Controller-Joints"
            },
            new Grendgine_Collada_Input_Unshared()
            {
              Semantic = Grendgine_Collada_Input_Semantic.INV_BIND_MATRIX,
              source = "#" + name + "Controller-Matrices"
            }
          };
          Grendgine_Collada_Joints grendgineColladaJoints2 = grendgineColladaJoints1;
          grendgineColladaSkin2.Joints = grendgineColladaJoints2;
          Grendgine_Collada_Skin skin = grendgineColladaSkin1;
          this.WriteWeights(part, skin, intList, name);
          Grendgine_Collada_Controller colladaController = new Grendgine_Collada_Controller()
          {
            ID = name + "Controller",
            Skin = skin
          };
          colladaControllerList.Add(colladaController);
        }
        Grendgine_Collada_Node grendgineColladaNode1 = new Grendgine_Collada_Node();
        grendgineColladaNode1.Name = name;
        grendgineColladaNode1.ID = name;
        grendgineColladaNode1.sID = name;
        grendgineColladaNode1.Extra = new Grendgine_Collada_Extra[1]
        {
          new Grendgine_Collada_Extra()
          {
            Technique = new Grendgine_Collada_Technique[1]
            {
              this.CreateVisible()
            }
          }
        };
        Grendgine_Collada_Node grendgineColladaNode2 = grendgineColladaNode1;
        Grendgine_Collada_Instance_Controller[] instanceControllerArray;
        if (this.Model.Skeleton != null)
          instanceControllerArray = new Grendgine_Collada_Instance_Controller[1]
          {
            new Grendgine_Collada_Instance_Controller()
            {
              URL = "#" + name + "Controller",
              Bind_Material = this.WriteTexture(part)
            }
          };
        else
          instanceControllerArray = (Grendgine_Collada_Instance_Controller[]) null;
        grendgineColladaNode2.Instance_Controller = instanceControllerArray;
        Grendgine_Collada_Node grendgineColladaNode3 = grendgineColladaNode1;
        Grendgine_Collada_Instance_Geometry[] instanceGeometryArray;
        if (this.Model.Skeleton == null)
          instanceGeometryArray = new Grendgine_Collada_Instance_Geometry[1]
          {
            new Grendgine_Collada_Instance_Geometry()
            {
              URL = "#" + name + "-lib",
              Bind_Material = this.WriteTexture(part)
            }
          };
        else
          instanceGeometryArray = (Grendgine_Collada_Instance_Geometry[]) null;
        grendgineColladaNode3.Instance_Geometry = instanceGeometryArray;
        Grendgine_Collada_Node grendgineColladaNode4 = grendgineColladaNode1;
        grendgineColladaNodeList.Add(grendgineColladaNode4);
      }
      this.collada.Library_Geometries = new Grendgine_Collada_Library_Geometries()
      {
        Geometry = grendgineColladaGeometryList.ToArray()
      };
      ((IEnumerable<Grendgine_Collada_Visual_Scene>) this.collada.Library_Visual_Scene.Visual_Scene).Single<Grendgine_Collada_Visual_Scene>().Node = grendgineColladaNodeList.ToArray();
      if (colladaControllerList.Count > 0)
        this.collada.Library_Controllers = new Grendgine_Collada_Library_Controllers()
        {
          Controller = colladaControllerList.ToArray()
        };
    }

    private Grendgine_Collada_Bind_Material[] WriteTexture(ModelPiece mesh)
    {
      string stringToEscape = string.IsNullOrEmpty(mesh.LastTextureFullPath) ? mesh.Texture : mesh.LastTextureFullPath;
      if (string.IsNullOrEmpty(stringToEscape))
        return (Grendgine_Collada_Bind_Material[]) null;
      if (this.collada.Library_Images == null)
        this.collada.Library_Images = new Grendgine_Collada_Library_Images()
        {
          Image = new Grendgine_Collada_Image[0]
        };
      int num = this.collada.Library_Images.Image.Length + 1;
      string str1 = "Map #" + num.ToString();
      this.collada.Library_Images.Image = new List<Grendgine_Collada_Image>((IEnumerable<Grendgine_Collada_Image>) this.collada.Library_Images.Image)
      {
        new Grendgine_Collada_Image()
        {
          Name = str1,
          ID = str1 + "-image",
          Init_From = new Grendgine_Collada_Init_From()
          {
            Value = "file://" + Uri.EscapeDataString(stringToEscape)
          }
        }
      }.ToArray();
      if (this.collada.Library_Effects == null)
        this.collada.Library_Effects = new Grendgine_Collada_Library_Effects()
        {
          Effect = new Grendgine_Collada_Effect[0]
        };
      num = this.collada.Library_Effects.Effect.Length + 1;
      string str2 = "_" + num.ToString() + " - Default";
      Grendgine_Collada_Effect grendgineColladaEffect1 = new Grendgine_Collada_Effect();
      grendgineColladaEffect1.Name = str2;
      grendgineColladaEffect1.ID = str2 + "-fx";
      Grendgine_Collada_Effect grendgineColladaEffect2 = grendgineColladaEffect1;
      Grendgine_Collada_Profile_COMMON[] colladaProfileCommonArray = new Grendgine_Collada_Profile_COMMON[1];
      Grendgine_Collada_Profile_COMMON colladaProfileCommon = new Grendgine_Collada_Profile_COMMON();
      Grendgine_Collada_Effect_Technique_COMMON effectTechniqueCommon = new Grendgine_Collada_Effect_Technique_COMMON();
      effectTechniqueCommon.sID = "standard";
      effectTechniqueCommon.Phong = new Grendgine_Collada_Phong()
      {
        Diffuse = new Grendgine_Collada_FX_Common_Color_Or_Texture_Type()
        {
          Texture = new Grendgine_Collada_Texture()
          {
            TexCoord = "CHANNEL0",
            Texture = str1 + "-image"
          }
        }
      };
      colladaProfileCommon.Technique = effectTechniqueCommon;
      colladaProfileCommonArray[0] = colladaProfileCommon;
      grendgineColladaEffect2.Profile_COMMON = colladaProfileCommonArray;
      this.collada.Library_Effects.Effect = new List<Grendgine_Collada_Effect>((IEnumerable<Grendgine_Collada_Effect>) this.collada.Library_Effects.Effect)
      {
        grendgineColladaEffect1
      }.ToArray();
      if (this.collada.Library_Materials == null)
        this.collada.Library_Materials = new Grendgine_Collada_Library_Materials()
        {
          Material = new Grendgine_Collada_Material[0]
        };
      this.collada.Library_Materials.Material = new List<Grendgine_Collada_Material>((IEnumerable<Grendgine_Collada_Material>) this.collada.Library_Materials.Material)
      {
        new Grendgine_Collada_Material()
        {
          Name = str2,
          ID = str2,
          Instance_Effect = new Grendgine_Collada_Instance_Effect()
          {
            URL = "#" + str2 + "-fx"
          }
        }
      }.ToArray();
      Grendgine_Collada_Bind_Material[] colladaBindMaterialArray = new Grendgine_Collada_Bind_Material[1];
      Grendgine_Collada_Bind_Material colladaBindMaterial1 = new Grendgine_Collada_Bind_Material();
      Grendgine_Collada_Bind_Material colladaBindMaterial2 = colladaBindMaterial1;
      Grendgine_Collada_Technique_Common_Bind_Material commonBindMaterial1 = new Grendgine_Collada_Technique_Common_Bind_Material();
      commonBindMaterial1.Instance_Material = new Grendgine_Collada_Instance_Material_Geometry[1]
      {
        new Grendgine_Collada_Instance_Material_Geometry()
        {
          Target = "#" + str2,
          Symbol = str2
        }
      };
      Grendgine_Collada_Technique_Common_Bind_Material commonBindMaterial2 = commonBindMaterial1;
      colladaBindMaterial2.Technique_Common = commonBindMaterial2;
      colladaBindMaterialArray[0] = colladaBindMaterial1;
      return colladaBindMaterialArray;
    }

    private void WriteWeights(
      ModelPiece mesh,
      Grendgine_Collada_Skin skin,
      List<int> joint_ids,
      string name)
    {
      List<float> weights = new List<float>();
      List<int> arr1 = new List<int>();
      List<int> arr2 = new List<int>();
      foreach (VertexExtraInfo vertexExtraInfo in mesh.VertexExtraInfo)
      {
        int num = 0;
        if ((double) vertexExtraInfo.Bone1Weight > 0.0)
        {
          arr2.Add(joint_ids.IndexOf(vertexExtraInfo.Bone1));
          arr2.Add(weights.Count);
          weights.Add(vertexExtraInfo.Bone1Weight);
          ++num;
        }
        if ((double) vertexExtraInfo.Bone1Weight < 1.0 && vertexExtraInfo.Bone2 != vertexExtraInfo.Bone1)
        {
          arr2.Add(joint_ids.IndexOf(vertexExtraInfo.Bone2));
          arr2.Add(weights.Count);
          weights.Add(1f - vertexExtraInfo.Bone1Weight);
          ++num;
        }
        arr1.Add(num);
      }
      skin.Source = new List<Grendgine_Collada_Source>((IEnumerable<Grendgine_Collada_Source>) skin.Source)
      {
        this.WriteWeightsSource((IEnumerable<float>) weights, name + "Controller")
      }.ToArray();
      Grendgine_Collada_Skin grendgineColladaSkin = skin;
      Grendgine_Collada_Vertex_Weights colladaVertexWeights1 = new Grendgine_Collada_Vertex_Weights();
      colladaVertexWeights1.Count = mesh.VertexExtraInfo.Count;
      Grendgine_Collada_Vertex_Weights colladaVertexWeights2 = colladaVertexWeights1;
      Grendgine_Collada_Input_Shared[] colladaInputSharedArray = new Grendgine_Collada_Input_Shared[2];
      Grendgine_Collada_Input_Shared colladaInputShared1 = new Grendgine_Collada_Input_Shared();
      colladaInputShared1.Semantic = Grendgine_Collada_Input_Semantic.JOINT;
      colladaInputShared1.source = "#" + name + "Controller-Joints";
      colladaInputShared1.Offset = 0;
      colladaInputSharedArray[0] = colladaInputShared1;
      Grendgine_Collada_Input_Shared colladaInputShared2 = new Grendgine_Collada_Input_Shared();
      colladaInputShared2.Semantic = Grendgine_Collada_Input_Semantic.WEIGHT;
      colladaInputShared2.source = "#" + name + "Controller-Weights";
      colladaInputShared2.Offset = 1;
      colladaInputSharedArray[1] = colladaInputShared2;
      colladaVertexWeights2.Input = colladaInputSharedArray;
      colladaVertexWeights1.VCount = new Grendgine_Collada_Int_Array_String()
      {
        Value_As_String = this.IntArrToString((IEnumerable<int>) arr1)
      };
      colladaVertexWeights1.V = new Grendgine_Collada_Int_Array_String()
      {
        Value_As_String = this.IntArrToString((IEnumerable<int>) arr2)
      };
      Grendgine_Collada_Vertex_Weights colladaVertexWeights3 = colladaVertexWeights1;
      grendgineColladaSkin.Vertex_Weights = colladaVertexWeights3;
    }

    private Grendgine_Collada_Source WriteWeightsSource(IEnumerable<float> weights, string name)
    {
      Grendgine_Collada_Source grendgineColladaSource1 = new Grendgine_Collada_Source();
      grendgineColladaSource1.ID = name + "-Weights";
      Grendgine_Collada_Source grendgineColladaSource2 = grendgineColladaSource1;
      Grendgine_Collada_Float_Array colladaFloatArray = new Grendgine_Collada_Float_Array();
      colladaFloatArray.Count = weights.Count<float>();
      colladaFloatArray.ID = name + "-Weights-array";
      colladaFloatArray.Value_As_String = this.FloatArrToString(weights);
      grendgineColladaSource2.Float_Array = colladaFloatArray;
      Grendgine_Collada_Source grendgineColladaSource3 = grendgineColladaSource1;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource1 = new Grendgine_Collada_Technique_Common_Source();
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource2 = techniqueCommonSource1;
      Grendgine_Collada_Accessor grendgineColladaAccessor1 = new Grendgine_Collada_Accessor();
      grendgineColladaAccessor1.Count = (uint) weights.Count<float>();
      grendgineColladaAccessor1.Source = "#" + name + "-Weights-array";
      grendgineColladaAccessor1.Param = new Grendgine_Collada_Param[1]
      {
        new Grendgine_Collada_Param() { Type = "float" }
      };
      Grendgine_Collada_Accessor grendgineColladaAccessor2 = grendgineColladaAccessor1;
      techniqueCommonSource2.Accessor = grendgineColladaAccessor2;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource3 = techniqueCommonSource1;
      grendgineColladaSource3.Technique_Common = techniqueCommonSource3;
      return grendgineColladaSource1;
    }

    private Grendgine_Collada_Source WriteJointMatrixesSource(IEnumerable<int> joints, string name)
    {
      List<float> arr = new List<float>();
      foreach (int joint1 in joints)
      {
        int joint = joint1;
        Matrix m = Matrix.CreateScale(1f, 1f, -1f) * Matrix.Invert(this.Model.Skeleton.FindNested<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts), (Func<SkeletonPart, bool>) (s => s.Id == joint)).World);
        arr.AddRange((IEnumerable<float>) this.MatrixToFloats(m));
      }
      Grendgine_Collada_Source grendgineColladaSource1 = new Grendgine_Collada_Source();
      grendgineColladaSource1.ID = name + "-Matrices";
      Grendgine_Collada_Source grendgineColladaSource2 = grendgineColladaSource1;
      Grendgine_Collada_Float_Array colladaFloatArray = new Grendgine_Collada_Float_Array();
      colladaFloatArray.Count = joints.Count<int>() * 16;
      colladaFloatArray.ID = name + "-Matrices-array";
      colladaFloatArray.Value_As_String = this.FloatArrToString((IEnumerable<float>) arr);
      grendgineColladaSource2.Float_Array = colladaFloatArray;
      Grendgine_Collada_Source grendgineColladaSource3 = grendgineColladaSource1;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource1 = new Grendgine_Collada_Technique_Common_Source();
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource2 = techniqueCommonSource1;
      Grendgine_Collada_Accessor grendgineColladaAccessor1 = new Grendgine_Collada_Accessor();
      grendgineColladaAccessor1.Count = (uint) joints.Count<int>();
      grendgineColladaAccessor1.Stride = 16U;
      grendgineColladaAccessor1.Source = "#" + name + "-Matrices-array";
      grendgineColladaAccessor1.Param = new Grendgine_Collada_Param[1]
      {
        new Grendgine_Collada_Param() { Type = "float4x4" }
      };
      Grendgine_Collada_Accessor grendgineColladaAccessor2 = grendgineColladaAccessor1;
      techniqueCommonSource2.Accessor = grendgineColladaAccessor2;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource3 = techniqueCommonSource1;
      grendgineColladaSource3.Technique_Common = techniqueCommonSource3;
      return grendgineColladaSource1;
    }

    private Grendgine_Collada_Source WriteJointSource(IEnumerable<int> joints, string name)
    {
      Grendgine_Collada_Source grendgineColladaSource1 = new Grendgine_Collada_Source();
      grendgineColladaSource1.ID = name + "-Joints";
      Grendgine_Collada_Source grendgineColladaSource2 = grendgineColladaSource1;
      Grendgine_Collada_Name_Array colladaNameArray = new Grendgine_Collada_Name_Array();
      colladaNameArray.Count = joints.Count<int>();
      colladaNameArray.ID = name + "-Joints-array";
      colladaNameArray.Value_Pre_Parse = this.ArrToString(joints.Select<int, string>((Func<int, string>) (i => this.Model.Skeleton.FindNested<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts), (Func<SkeletonPart, bool>) (s => s.Id == i)).Name.CleanForCollada())));
      grendgineColladaSource2.Name_Array = colladaNameArray;
      Grendgine_Collada_Source grendgineColladaSource3 = grendgineColladaSource1;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource1 = new Grendgine_Collada_Technique_Common_Source();
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource2 = techniqueCommonSource1;
      Grendgine_Collada_Accessor grendgineColladaAccessor1 = new Grendgine_Collada_Accessor();
      grendgineColladaAccessor1.Count = (uint) joints.Count<int>();
      grendgineColladaAccessor1.Source = "#" + name + "-Joints-array";
      grendgineColladaAccessor1.Param = new Grendgine_Collada_Param[1]
      {
        new Grendgine_Collada_Param() { Type = nameof (name) }
      };
      Grendgine_Collada_Accessor grendgineColladaAccessor2 = grendgineColladaAccessor1;
      techniqueCommonSource2.Accessor = grendgineColladaAccessor2;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource3 = techniqueCommonSource1;
      grendgineColladaSource3.Technique_Common = techniqueCommonSource3;
      return grendgineColladaSource1;
    }

    private Grendgine_Collada_Source WriteNormalSource(ModelPiece mesh, string name)
    {
      List<float> arr = new List<float>();
      foreach (VertexPositionNormalTexture vertex in mesh.Vertexes)
      {
        arr.Add(vertex.Normal.X);
        arr.Add(vertex.Normal.Y);
        arr.Add(vertex.Normal.Z);
      }
      Grendgine_Collada_Source grendgineColladaSource1 = new Grendgine_Collada_Source();
      grendgineColladaSource1.ID = name + "-Normal0";
      Grendgine_Collada_Source grendgineColladaSource2 = grendgineColladaSource1;
      Grendgine_Collada_Float_Array colladaFloatArray = new Grendgine_Collada_Float_Array();
      colladaFloatArray.Count = mesh.Vertexes.Count * 3;
      colladaFloatArray.ID = name + "-Normal0-array";
      colladaFloatArray.Value_As_String = this.FloatArrToString((IEnumerable<float>) arr);
      grendgineColladaSource2.Float_Array = colladaFloatArray;
      Grendgine_Collada_Source grendgineColladaSource3 = grendgineColladaSource1;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource1 = new Grendgine_Collada_Technique_Common_Source();
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource2 = techniqueCommonSource1;
      Grendgine_Collada_Accessor grendgineColladaAccessor1 = new Grendgine_Collada_Accessor();
      grendgineColladaAccessor1.Count = (uint) mesh.Vertexes.Count;
      grendgineColladaAccessor1.Stride = 3U;
      grendgineColladaAccessor1.Source = "#" + name + "-Normal0-array";
      grendgineColladaAccessor1.Param = new Grendgine_Collada_Param[3]
      {
        new Grendgine_Collada_Param() { Name = "X", Type = "float" },
        new Grendgine_Collada_Param() { Name = "Y", Type = "float" },
        new Grendgine_Collada_Param() { Name = "Z", Type = "float" }
      };
      Grendgine_Collada_Accessor grendgineColladaAccessor2 = grendgineColladaAccessor1;
      techniqueCommonSource2.Accessor = grendgineColladaAccessor2;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource3 = techniqueCommonSource1;
      grendgineColladaSource3.Technique_Common = techniqueCommonSource3;
      return grendgineColladaSource1;
    }

    private Grendgine_Collada_Source WritePositionSource(ModelPiece mesh, string name)
    {
      List<float> arr = new List<float>();
      foreach (VertexPositionNormalTexture vertex in mesh.Vertexes)
      {
        arr.Add(vertex.Position.X);
        arr.Add(vertex.Position.Y);
        arr.Add(-vertex.Position.Z);
      }
      Grendgine_Collada_Source grendgineColladaSource1 = new Grendgine_Collada_Source();
      grendgineColladaSource1.ID = name + "-POSITION";
      Grendgine_Collada_Source grendgineColladaSource2 = grendgineColladaSource1;
      Grendgine_Collada_Float_Array colladaFloatArray = new Grendgine_Collada_Float_Array();
      colladaFloatArray.Count = mesh.Vertexes.Count * 3;
      colladaFloatArray.ID = name + "-POSITION-array";
      colladaFloatArray.Value_As_String = this.FloatArrToString((IEnumerable<float>) arr);
      grendgineColladaSource2.Float_Array = colladaFloatArray;
      Grendgine_Collada_Source grendgineColladaSource3 = grendgineColladaSource1;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource1 = new Grendgine_Collada_Technique_Common_Source();
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource2 = techniqueCommonSource1;
      Grendgine_Collada_Accessor grendgineColladaAccessor1 = new Grendgine_Collada_Accessor();
      grendgineColladaAccessor1.Count = (uint) mesh.Vertexes.Count;
      grendgineColladaAccessor1.Stride = 3U;
      grendgineColladaAccessor1.Source = "#" + name + "-POSITION-array";
      grendgineColladaAccessor1.Param = new Grendgine_Collada_Param[3]
      {
        new Grendgine_Collada_Param() { Name = "X", Type = "float" },
        new Grendgine_Collada_Param() { Name = "Y", Type = "float" },
        new Grendgine_Collada_Param() { Name = "Z", Type = "float" }
      };
      Grendgine_Collada_Accessor grendgineColladaAccessor2 = grendgineColladaAccessor1;
      techniqueCommonSource2.Accessor = grendgineColladaAccessor2;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource3 = techniqueCommonSource1;
      grendgineColladaSource3.Technique_Common = techniqueCommonSource3;
      return grendgineColladaSource1;
    }

    private Grendgine_Collada_Source WriteUVSource(ModelPiece mesh, string name)
    {
      List<float> arr = new List<float>();
      foreach (VertexPositionNormalTexture vertex in mesh.Vertexes)
      {
        arr.Add(vertex.TextureCoordinate.X);
        arr.Add(1f - vertex.TextureCoordinate.Y);
      }
      Grendgine_Collada_Source grendgineColladaSource1 = new Grendgine_Collada_Source();
      grendgineColladaSource1.ID = name + "-UV0";
      Grendgine_Collada_Source grendgineColladaSource2 = grendgineColladaSource1;
      Grendgine_Collada_Float_Array colladaFloatArray = new Grendgine_Collada_Float_Array();
      colladaFloatArray.Count = mesh.Vertexes.Count * 2;
      colladaFloatArray.ID = name + "-UV0-array";
      colladaFloatArray.Value_As_String = this.FloatArrToString((IEnumerable<float>) arr);
      grendgineColladaSource2.Float_Array = colladaFloatArray;
      Grendgine_Collada_Source grendgineColladaSource3 = grendgineColladaSource1;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource1 = new Grendgine_Collada_Technique_Common_Source();
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource2 = techniqueCommonSource1;
      Grendgine_Collada_Accessor grendgineColladaAccessor1 = new Grendgine_Collada_Accessor();
      grendgineColladaAccessor1.Count = (uint) mesh.Vertexes.Count;
      grendgineColladaAccessor1.Stride = 2U;
      grendgineColladaAccessor1.Source = "#" + name + "-UV0-array";
      grendgineColladaAccessor1.Param = new Grendgine_Collada_Param[2]
      {
        new Grendgine_Collada_Param() { Name = "S", Type = "float" },
        new Grendgine_Collada_Param() { Name = "T", Type = "float" }
      };
      Grendgine_Collada_Accessor grendgineColladaAccessor2 = grendgineColladaAccessor1;
      techniqueCommonSource2.Accessor = grendgineColladaAccessor2;
      Grendgine_Collada_Technique_Common_Source techniqueCommonSource3 = techniqueCommonSource1;
      grendgineColladaSource3.Technique_Common = techniqueCommonSource3;
      return grendgineColladaSource1;
    }

    private string IntArrToString(IEnumerable<int> arr)
    {
      return this.ArrToString(arr.Select<int, string>((Func<int, string>) (x => this.Stringify(x))));
    }

    private string FloatArrToString(IEnumerable<float> arr)
    {
      return this.ArrToString(arr.Select<float, string>((Func<float, string>) (x => this.Stringify(x))));
    }

    private Grendgine_Collada_Matrix CreateMatrix(Matrix m)
    {
      Grendgine_Collada_Matrix matrix = new Grendgine_Collada_Matrix();
      matrix.sID = "matrix";
      matrix.Value_As_String = this.FloatArrToString((IEnumerable<float>) this.MatrixToFloats(m));
      return matrix;
    }

    private float[] MatrixToFloats(Matrix m)
    {
      return new float[16]
      {
        m.M11,
        m.M21,
        m.M31,
        m.M41,
        m.M12,
        m.M22,
        m.M32,
        m.M42,
        m.M13,
        m.M23,
        m.M33,
        m.M43,
        m.M14,
        m.M24,
        m.M34,
        m.M44
      };
    }

    private string ArrToString(IEnumerable<string> arr) => string.Join(" ", arr.ToArray<string>());

    private string Stringify(int obj)
    {
      return string.Format((IFormatProvider) Program.NumberFormat, "{0}", (object) obj);
    }

    private string Stringify(float obj)
    {
      return string.Format((IFormatProvider) Program.NumberFormat, "{0:0.000000}", (object) obj);
    }

    private Grendgine_Collada_Technique CreateVisible()
    {
      XmlElement node = new XmlDocument().CreateNode(XmlNodeType.Element, "visibility", "http://www.collada.org/2005/11/COLLADASchema") as XmlElement;
      node.InnerXml = "1.000000";
      return new Grendgine_Collada_Technique()
      {
        profile = "FCOLLADA",
        Data = new XmlElement[1]{ node }
      };
    }
  }
}
