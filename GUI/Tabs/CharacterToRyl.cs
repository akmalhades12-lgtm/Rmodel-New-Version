// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Tabs.CharacterToRyl
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework.Graphics;
using RYL_Model_Converter.Entity.Animation;
using RYL_Model_Converter.Entity.FileTypes;
using RYL_Model_Converter.Enum;
using RYL_Model_Converter.GUI.Popup;
using RYL_Model_Converter.Model_Viewer;
using RYL_Model_Converter.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Tabs
{
  public class CharacterToRyl : BaseTab
  {
    private NewAnimation _modelImportEditAnimationForm;
    private RenameAnimation _modelImportRenameAnimationForm;
    private DeleteAnimation _modelImportDeleteAnimationForm;
    private NewOutfit _modelImportEditOutfitForm;
    private ChangeOutfitset _modelImportChangeOutfitSetForm;
    private DeleteOutfit _modelImportDeleteOutfitForm;
    private GCMDS _modelImportOpenGCMDS;
    private RYL_Model_Converter.Model_Viewer.Model _modelImportOpenModel;
    private IContainer components = (IContainer) null;
    private TableLayoutPanel tableModelImport;
    private TableLayoutPanel tableLayoutPanel1;
    private GroupBox groupBox1;
    private FileSelectionPanel lstModelImportIn;
    private GroupBox groupBox21;
    private FileSelectionPanel lstModelImportOut;
    private TableLayoutPanel tableLayoutPanel2;
    private SelectionTreeView treeModelImportOutfitOut;
    private SelectionTreeView treeModelImportOutfitIn;
    private ComboBox cmbModelImportOutfitType;
    private Label label10;
    private GroupBox grpModelImportSkeleton;
    private SelectionTreeView treeModelImportAnimations;
    private ContextMenuStrip menuModelImportAnimation1;
    private ToolStripMenuItem menuModelImportAnimationAdd;
    private ToolStripMenuItem menuModelImportAnimationDelete;
    private ToolStripMenuItem menuModelImportAnimationRename;
    private ContextMenuStrip menuModelImportAnimation2;
    private ToolStripMenuItem menuModelImportAnimationChange;
    private ToolStripMenuItem menuModelImportAnimationDelete2;
    private ContextMenuStrip menuModelImportAnimation3;
    private ToolStripMenuItem menuModelImportAnimationAdd2;
    private ContextMenuStrip menuModelImportAnimation4;
    private ToolStripMenuItem menuModelImportAnimationAdd3;
    private ToolStripMenuItem menuModelImportAnimationRename2;
    private ToolStripMenuItem menuModelImportAnimationDelete3;
    private ToolStripMenuItem menuModelImportAnimationDefault;
    private ContextMenuStrip menuModelImportMesh1;
    private ToolStripMenuItem menuModelImportMeshAddNewSet;
    private ContextMenuStrip menuModelImportMesh2;
    private ToolStripMenuItem menuModelImportMeshAddNewSetItem;
    private ToolStripMenuItem menuModelImportMeshSetAsDefault;
    private ToolStripMenuItem menuModelImportMeshRenameSet;
    private ToolStripMenuItem menuModelImportMeshDeleteSet;
    private ContextMenuStrip menuModelImportMesh3;
    private ToolStripMenuItem menuModelImportMeshChangeSetItem;
    private ToolStripMenuItem menuModelImportMeshDeleteSetItem;
    private GroupBox grpModelImportAnimation;
    private Button btnAnimationImport;
    private Panel panel1;
    private Label label1;
    private Button btnSkeletonImport;
    private Panel panel2;
    private GroupBox groupBox2;
    private Button btnMeshImport;
    private Label label2;

    public CharacterToRyl() => this.InitializeComponent();

    public override void UpdateRylFolder()
    {
      this.lstModelImportOut.Folder = this.Base.RylModelFolder;
    }

    public override void UpdateStudioExportFolder()
    {
      this.lstModelImportIn.Folder = this.Base.StudioExportFolder;
    }

    public override void SwitchedTo()
    {
      this.Base.ModelViewer.OpenModel(this._modelImportOpenModel);
    }

    private void lstModelImportIn_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      if (this.lstModelImportIn.Selection != null)
        this.Base.OpenColladaModel(Path.Combine(this.lstModelImportIn.Folder, this.lstModelImportIn.Selection));
      else
        this.Base.ModelViewer.OpenModel((RYL_Model_Converter.Model_Viewer.Model) null);
      this._modelImportOpenModel = this.Base.ModelViewer.model;
      this.ModelImportPopulateMeshes();
      this.ModelImportShowModelContent();
    }

    private void lstModelImportOut_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      if (this.lstModelImportOut.Selection == null)
        this._modelImportOpenGCMDS = (GCMDS) null;
      else if (this.lstModelImportOut.Selection != null && File.Exists(Path.Combine(this.lstModelImportOut.Folder, this.lstModelImportOut.Selection)))
        this._modelImportOpenGCMDS = new GCMDS(Path.Combine(this.lstModelImportOut.Folder, this.lstModelImportOut.Selection), CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
      else
        this._modelImportOpenGCMDS = new GCMDS()
        {
          FileName = Path.Combine(this.lstModelImportOut.Folder, this.lstModelImportOut.Selection)
        };
      this.ModelImportPopulateOutfits();
      this.ModelImportPopulateAnimations();
      this.ModelImportShowModelContent();
      this.treeModelImportAnimations.Enabled = this._modelImportOpenGCMDS != null;
    }

    private void ModelImportPopulateMeshes()
    {
      this.treeModelImportOutfitIn.SuspendLayout();
      this.treeModelImportOutfitIn.Nodes.Clear();
      if (this._modelImportOpenModel != null)
      {
        TreeNode treeNode = this.treeModelImportOutfitIn.Nodes.Add("Model meshes");
        foreach (ModelPiece part in this._modelImportOpenModel.Parts)
        {
          TreeNode node = (TreeNode) new CharacterToRyl.ModelPartNode(part);
          node.SelectedImageIndex = node.ImageIndex = 1;
          treeNode.Nodes.Add(node);
        }
        treeNode.Expand();
      }
      this.treeModelImportOutfitIn.ResumeLayout();
    }

    private void ModelImportPopulateOutfits()
    {
      this.treeModelImportOutfitOut.SuspendLayout();
      this.treeModelImportOutfitOut.Nodes.Clear();
      if (this._modelImportOpenGCMDS != null)
      {
        TreeNode treeNode = (TreeNode) null;
        TreeNode node1 = new TreeNode("Outfit sets")
        {
          ContextMenuStrip = this.menuModelImportMesh1,
          ImageIndex = 0,
          SelectedImageIndex = 0
        };
        this.treeModelImportOutfitOut.Nodes.Add(node1);
        foreach (OutfitSet outfitSet in this._modelImportOpenGCMDS.OutfitSets)
        {
          CharacterToRyl.OutfitsetNode outfitsetNode = new CharacterToRyl.OutfitsetNode(outfitSet, this._modelImportOpenGCMDS.DefaultOutfit == outfitSet.Name);
          outfitsetNode.ContextMenuStrip = this.menuModelImportMesh2;
          outfitsetNode.ImageIndex = 1;
          outfitsetNode.SelectedImageIndex = 1;
          CharacterToRyl.OutfitsetNode node2 = outfitsetNode;
          node1.Nodes.Add((TreeNode) node2);
          if (outfitSet.Name == this._modelImportOpenGCMDS.DefaultOutfit)
            treeNode = (TreeNode) node2;
          foreach (OutfitSetItem part in outfitSet.Items)
          {
            CharacterToRyl.OutfitItemNode outfitItemNode = new CharacterToRyl.OutfitItemNode(part);
            outfitItemNode.ContextMenuStrip = this.menuModelImportMesh3;
            outfitItemNode.ImageIndex = 2;
            outfitItemNode.SelectedImageIndex = 2;
            CharacterToRyl.OutfitItemNode node3 = outfitItemNode;
            node2.Nodes.Add((TreeNode) node3);
          }
        }
        node1.Expand();
        if (treeNode != null)
        {
          treeNode.EnsureVisible();
          treeNode.Expand();
        }
      }
      this.treeModelImportOutfitOut.ResumeLayout();
      this.cmbModelImportOutfitType.SuspendLayout();
      this.cmbModelImportOutfitType.Items.Clear();
      this.cmbModelImportOutfitType.Items.AddRange((object[]) BodyTypes.Types.Select<KeyValuePair<int, string>, LabelListItem<int>>((Func<KeyValuePair<int, string>, LabelListItem<int>>) (x => new LabelListItem<int>(x.Key, x.Value))).ToArray<LabelListItem<int>>());
      this.cmbModelImportOutfitType.SelectedIndex = 0;
      this.cmbModelImportOutfitType.ResumeLayout();
    }

    private void treeModelImportOutfitIn_AfterSelect(object sender, TreeViewEventArgs e)
    {
      if (this._modelImportOpenModel == null)
        return;
      if (!(this.treeModelImportOutfitIn.SelectedNode is CharacterToRyl.ModelPartNode selectedNode))
      {
        foreach (ModelPiece part in this._modelImportOpenModel.Parts)
          part.WireMode = false;
      }
      else
      {
        foreach (ModelPiece part in this._modelImportOpenModel.Parts)
          part.WireMode = part != selectedNode.Mesh;
        string[] nameSplit = selectedNode.Mesh.Name.Split('/');
        if (nameSplit.Length == 2)
        {
          CharacterToRyl.OutfitsetNode node = this.treeModelImportOutfitOut.FindNode<CharacterToRyl.OutfitsetNode>((Func<CharacterToRyl.OutfitsetNode, bool>) (x => x.Set.Name.ToLower() == nameSplit[0].ToLower()));
          if (node != null)
          {
            CharacterToRyl.OutfitItemNode outfitItemNode = node.Nodes.OfType<CharacterToRyl.OutfitItemNode>().SingleOrDefault<CharacterToRyl.OutfitItemNode>((Func<CharacterToRyl.OutfitItemNode, bool>) (x => Path.GetFileNameWithoutExtension(x.Mesh.Mesh).ToLower() == nameSplit[1].ToLower()));
            if (outfitItemNode != null)
            {
              this.treeModelImportOutfitOut.SelectedNode = (TreeNode) outfitItemNode;
              this.treeModelImportOutfitOut.SelectedNode.EnsureVisible();
            }
          }
        }
      }
      this.ModelImportShowModelContent();
    }

    private void treeModelImportOutfitOut_AfterSelect(object sender, TreeViewEventArgs e)
    {
      CharacterToRyl.OutfitItemNode selectedNode = this.treeModelImportOutfitOut.SelectedNode as CharacterToRyl.OutfitItemNode;
      int id = selectedNode == null ? 0 : (int) LODMesh.GetMeshType(Path.Combine(this.Base.RylModelMeshFolder, selectedNode.Mesh.Mesh));
      if (!BodyTypes.Types.ContainsKey(id))
        LogDetailView.Instance.AddInfo("Unknown body part id: " + id.ToString() + ". Contact support.");
      else
        this.cmbModelImportOutfitType.SelectedItem = (object) this.cmbModelImportOutfitType.Items.OfType<LabelListItem<int>>().Single<LabelListItem<int>>((Func<LabelListItem<int>, bool>) (x => x.Item == id));
      this.ModelImportShowModelContent();
    }

    private void treeModelImportOutfitOut_NodeMouseClick(
      object sender,
      TreeNodeMouseClickEventArgs e)
    {
      if (e.Button != MouseButtons.Right)
        return;
      this.treeModelImportOutfitOut.SelectedNode = e.Node;
    }

    private void btnMeshImport_Click(object sender, EventArgs e)
    {
      try
      {
        this.ModelImportUpdateMesh();
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
      }
    }

    private void btnSkeletonImport_Click(object sender, EventArgs e)
    {
      bool flag = this.btnSkeletonImport.Text == "Import";
      this.btnSkeletonImport.Text = !flag ? "Import" : "Sure?";
      if (flag)
        return;
      try
      {
        this.ModelImportUpdateSkeleton();
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
      }
    }

    private void ModelImportUpdateSkeleton()
    {
      SkeletonPart skeleton1 = this._modelImportOpenModel.Skeleton;
      SkeletonPart skeleton2 = skeleton1;
      GCMDS modelImportOpenGcmds = this._modelImportOpenGCMDS;
      if (!string.IsNullOrEmpty(modelImportOpenGcmds.SkeletonKey) && File.Exists(Path.Combine(this.Base.RylModelFolder, modelImportOpenGcmds.SkeletonKey)))
      {
        SkeletonPart skeletonPart = SkeletonKeyData.Load(Path.Combine(this.Base.RylModelFolder, modelImportOpenGcmds.SkeletonKey), CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.SkeyCrypto));
        IEnumerable<SkeletonPart> source = skeletonPart.UnNest<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (x => (IEnumerable<SkeletonPart>) x.SkeletonParts));
        Dictionary<int, int> runningRelatives = new Dictionary<int, int>();
        foreach (int num in source.Select<SkeletonPart, int>((Func<SkeletonPart, int>) (x => x.SkeletonGroup)).Distinct<int>())
        {
          int g = num;
          runningRelatives.Add(g, source.Where<SkeletonPart>((Func<SkeletonPart, bool>) (x => x.SkeletonGroup == g)).Max<SkeletonPart>((Func<SkeletonPart, int>) (x => x.RelativeId)) + 1);
        }
        skeleton2 = this.CreateMergedSkeleton(skeleton1, (SkeletonPart) null, skeletonPart, 0, runningRelatives, false);
      }
      if (string.IsNullOrEmpty(modelImportOpenGcmds.SkeletonKey))
        modelImportOpenGcmds.SkeletonKey = Path.GetFileNameWithoutExtension(this.lstModelImportOut.Selection) + ".skey";
      SkeletonKeyData.Save(skeleton2, Path.Combine(this.Base.RylModelFolder, modelImportOpenGcmds.SkeletonKey), CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.SkeyCrypto));
      modelImportOpenGcmds.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
    }

    private SkeletonPart CreateMergedSkeleton(
      SkeletonPart running,
      SkeletonPart existingParent,
      SkeletonPart existingFull,
      int parentGroup,
      Dictionary<int, int> runningRelatives,
      bool exisingWorlds)
    {
      SkeletonPart mergedSkeleton1 = new SkeletonPart();
      SkeletonPart existingParent1 = (SkeletonPart) null;
      if (existingParent != null)
        existingParent1 = existingParent.SkeletonParts.SingleOrDefault<SkeletonPart>((Func<SkeletonPart, bool>) (x => x.Name.ToLower().CleanForCollada() == running.Name.ToLower().CleanForCollada()));
      else if (existingFull != null)
        existingParent1 = existingFull.Name.ToLower().CleanForCollada() == running.Name.ToLower().CleanForCollada() ? existingFull : (SkeletonPart) null;
      SkeletonPart skeletonPart1 = existingParent1 == null ? running : existingParent1;
      if (exisingWorlds && existingParent1 == null)
        throw new Exception("Bone structure differences. Cannot find node \"" + running.Name + "\" from gcmds.");
      mergedSkeleton1.Name = skeletonPart1.Name;
      mergedSkeleton1.Id = running.Id;
      mergedSkeleton1.RelativeId = existingParent1 == null ? runningRelatives[parentGroup]++ : skeletonPart1.RelativeId;
      mergedSkeleton1.SkeletonGroup = existingParent1 == null ? parentGroup : skeletonPart1.SkeletonGroup;
      mergedSkeleton1.OrigWorld = !exisingWorlds || existingParent1 == null ? running.OrigWorld : existingParent1.OrigWorld;
      foreach (SkeletonPart skeletonPart2 in running.SkeletonParts)
      {
        SkeletonPart mergedSkeleton2 = this.CreateMergedSkeleton(skeletonPart2, existingParent1, (SkeletonPart) null, mergedSkeleton1.SkeletonGroup, runningRelatives, exisingWorlds);
        mergedSkeleton2.Parent = mergedSkeleton1;
        mergedSkeleton1.SkeletonParts.Add(mergedSkeleton2);
      }
      return mergedSkeleton1;
    }

    private void GetSkeletonIdMatching(
      Dictionary<int, int> dic,
      IEnumerable<SkeletonPart> running,
      IEnumerable<SkeletonPart> existing)
    {
      foreach (SkeletonPart skeletonPart1 in running)
      {
        SkeletonPart run = skeletonPart1;
        SkeletonPart skeletonPart2 = existing.SingleOrDefault<SkeletonPart>((Func<SkeletonPart, bool>) (x => x.Name.ToLower().CleanForCollada() == run.Name.ToLower().CleanForCollada()));
        if (skeletonPart2 == null)
          throw new Exception("Bone structure difference. Not found " + run.Name + " in existing bone structure.");
        dic.Add(run.Id, skeletonPart2.Id);
        if (run.SkeletonParts.Count != skeletonPart2.SkeletonParts.Count)
          throw new Exception("Bone structure difference. The exising bone " + skeletonPart2.Name + " has " + skeletonPart2.SkeletonParts.Count.ToString() + " child bones but the opened model same bone has " + run.SkeletonParts.Count.ToString() + " child bones.");
        this.GetSkeletonIdMatching(dic, (IEnumerable<SkeletonPart>) run.SkeletonParts, (IEnumerable<SkeletonPart>) skeletonPart2.SkeletonParts);
      }
    }

    private void ModelImportUpdateMesh()
    {
      CharacterToRyl.ModelPartNode selectedNode1 = this.treeModelImportOutfitIn.SelectedNode as CharacterToRyl.ModelPartNode;
      CharacterToRyl.OutfitItemNode selectedNode2 = this.treeModelImportOutfitOut.SelectedNode as CharacterToRyl.OutfitItemNode;
      LODMesh lodMesh1 = new LODMesh();
      lodMesh1.Model = new RYL_Model_Converter.Model_Viewer.Model()
      {
        PartId = new int?((this.cmbModelImportOutfitType.SelectedItem as LabelListItem<int>).Item)
      };
      LODMesh lodMesh2 = lodMesh1;
      ModelPiece modelPiece = new ModelPiece()
      {
        Texture = selectedNode1.Mesh.Texture,
        BumpTexture = selectedNode1.Mesh.BumpTexture
      };
      modelPiece.Vertexes.AddRange((IEnumerable<VertexPositionNormalTexture>) selectedNode1.Mesh.Vertexes);
      modelPiece.Indices.AddRange((IEnumerable<short>) selectedNode1.Mesh.Indices);
      GCMDS modelImportOpenGcmds = this._modelImportOpenGCMDS;
      Dictionary<int, int> dic = new Dictionary<int, int>();
      if (this._modelImportOpenModel.Skeleton == null || string.IsNullOrEmpty(modelImportOpenGcmds.SkeletonKey) || !File.Exists(Path.Combine(this.Base.RylModelFolder, modelImportOpenGcmds.SkeletonKey)))
        throw new Exception("Skeleton not found. Create it first before updating model parts.");
      SkeletonPart skeletonPart = SkeletonKeyData.Load(Path.Combine(this.Base.RylModelFolder, modelImportOpenGcmds.SkeletonKey), CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.SkeyCrypto));
      this.GetSkeletonIdMatching(dic, (IEnumerable<SkeletonPart>) new SkeletonPart[1]
      {
        this._modelImportOpenModel.Skeleton
      }, (IEnumerable<SkeletonPart>) new SkeletonPart[1]
      {
        skeletonPart
      });
      foreach (VertexExtraInfo vertexExtraInfo1 in selectedNode1.Mesh.VertexExtraInfo)
      {
        VertexExtraInfo vertexExtraInfo2 = new VertexExtraInfo()
        {
          Bone1 = dic[vertexExtraInfo1.Bone1],
          Bone2 = dic[vertexExtraInfo1.Bone2],
          Bone1Weight = vertexExtraInfo1.Bone1Weight
        };
        modelPiece.VertexExtraInfo.Add(vertexExtraInfo2);
      }
      lodMesh2.Model.Parts.Add(modelPiece);
      lodMesh2.Save(Path.Combine(this.Base.RylModelMeshFolder, selectedNode2.Mesh.Mesh));
    }

    private void ModelImportUpdateAnimation()
    {
      IEnumerable<string> source1 = this.ModelImportNodeAnimationFiles();
      SkeletonPart skeleton = this._modelImportOpenModel.Skeleton;
      GCMDS modelImportOpenGcmds = this._modelImportOpenGCMDS;
      Dictionary<int, int> runningRelatives = new Dictionary<int, int>();
      if (string.IsNullOrEmpty(modelImportOpenGcmds.SkeletonKey) || !File.Exists(Path.Combine(this.Base.RylModelFolder, modelImportOpenGcmds.SkeletonKey)))
        throw new Exception("Skeleton not found. Create it first before creating animations.");
      SkeletonPart skeletonPart1 = SkeletonKeyData.Load(Path.Combine(this.Base.RylModelFolder, modelImportOpenGcmds.SkeletonKey), CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.SkeyCrypto));
      IEnumerable<SkeletonPart> source2 = skeletonPart1.UnNest<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (x => (IEnumerable<SkeletonPart>) x.SkeletonParts));
      foreach (int num in source2.Select<SkeletonPart, int>((Func<SkeletonPart, int>) (x => x.SkeletonGroup)).Distinct<int>())
      {
        int g = num;
        runningRelatives.Add(g, source2.Where<SkeletonPart>((Func<SkeletonPart, bool>) (x => x.SkeletonGroup == g)).Max<SkeletonPart>((Func<SkeletonPart, int>) (x => x.RelativeId)) + 1);
      }
      SkeletonPart mergedSkeleton = this.CreateMergedSkeleton(skeleton, (SkeletonPart) null, skeletonPart1, 0, runningRelatives, true);
      mergedSkeleton.SetBonePositions();
      if (source1.Count<string>() != runningRelatives.Count)
        throw new Exception("Need " + runningRelatives.Count.ToString() + " file" + (runningRelatives.Count == 1 ? "" : "s") + " defined in the animation");
      KeyValuePair<string, IEnumerable<AniControllerPack>> keyValuePair = this._modelImportOpenModel.Animations.Single<KeyValuePair<string, IEnumerable<AniControllerPack>>>();
      keyValuePair = keyValuePair.Value.Count<AniControllerPack>() == 1 ? this._modelImportOpenModel.Animations.Single<KeyValuePair<string, IEnumerable<AniControllerPack>>>() : throw new Exception("Collada->ryl animations needs 1 animation strip. No more, no less.");
      AniControllerPack aniControllerPack1 = keyValuePair.Value.Single<AniControllerPack>();
      List<AniControllerPack> source3 = new List<AniControllerPack>();
      foreach (int key in runningRelatives.Keys)
      {
        int group = key;
        AniControllerPack aniControllerPack2 = new AniControllerPack()
        {
          Id = group
        };
        foreach (SkeletonPart skeletonPart2 in mergedSkeleton.UnNest<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts)).Where<SkeletonPart>((Func<SkeletonPart, bool>) (s => s.SkeletonGroup == group)))
        {
          AniController controller = aniControllerPack1.GetController(skeletonPart2.Id);
          if (controller != null)
          {
            aniControllerPack2.AddController(controller, skeletonPart2.RelativeId);
            int num = Math.Max(controller.Positions == null || controller.Positions.Count <= 0 ? 0 : (int) controller.Positions.Max<AniPosKey, short>((Func<AniPosKey, short>) (x => x.Tick)), controller.Rotations == null || controller.Rotations.Count <= 0 ? 0 : (int) controller.Rotations.Max<AniRotKey, short>((Func<AniRotKey, short>) (x => x.Tick)));
            if (num > aniControllerPack2.FrameCount)
              aniControllerPack2.FrameCount = num;
          }
        }
        source3.Add(aniControllerPack2);
      }
      List<string> doneFiles = new List<string>();
      foreach (string path2 in source1.Where<string>((Func<string, bool>) (x => File.Exists(Path.Combine(this.Base.RylModelAnimationFolder, x)))))
      {
        int group = (int) AniKeyPack.GetPackGroup(Path.Combine(this.Base.RylModelAnimationFolder, path2));
        AniControllerPack pack = source3.SingleOrDefault<AniControllerPack>((Func<AniControllerPack, bool>) (x => x.Id == group));
        if (pack != null)
        {
          source3.Remove(pack);
          AniKeyPack.Save(pack, Path.Combine(this.Base.RylModelAnimationFolder, path2));
          doneFiles.Add(path2);
        }
      }
      foreach (string path2 in source1.Where<string>((Func<string, bool>) (x => !doneFiles.Contains(x))))
      {
        Path.Combine(this.Base.RylModelAnimationFolder, path2);
        AniControllerPack pack = source3.First<AniControllerPack>();
        if (pack != null)
        {
          source3.Remove(pack);
          AniKeyPack.Save(pack, Path.Combine(this.Base.RylModelAnimationFolder, path2));
          doneFiles.Add(path2);
        }
      }
    }

    private void OpenModelImportOutfitEditor(OutfitSet set = null, OutfitSetItem item = null)
    {
      this._modelImportEditOutfitForm = new NewOutfit((Form) this.Base);
      this._modelImportEditOutfitForm.MeshFolder = this.Base.RylModelMeshFolder;
      this._modelImportEditOutfitForm.TextureFolder = this.Base.RylModelTexturesFolder;
      this._modelImportEditOutfitForm.Save += new Func<NewOutfit, bool>(this._modelImportEditOutfitForm_Save);
      this._modelImportEditOutfitForm.Changing = item;
      this._modelImportEditOutfitForm.LoadSetsFromGCMDS(this._modelImportOpenGCMDS);
      this._modelImportEditOutfitForm.Select(set == null ? (string) null : set.Name, item == null ? (string) null : item.Mesh, item == null ? (string) null : item.Texture, item == null ? (string) null : item.BumpTexture, set == null ? (string) null : set.LinkedSet, set == null ? (string) null : set.LinkedSlot);
      this._modelImportEditOutfitForm.Show();
    }

    private void OpenModelImportOutfitDelete(OutfitSet set, OutfitSetItem item = null)
    {
      this._modelImportDeleteOutfitForm = new DeleteOutfit((Form) this.Base);
      this._modelImportDeleteOutfitForm.Save += new Func<DeleteOutfit, bool>(this._modelImportDeleteOutfitForm_Save);
      this._modelImportDeleteOutfitForm.Set = set;
      this._modelImportDeleteOutfitForm.Item = item;
      this._modelImportDeleteOutfitForm.MeshAvailable = item == null ? set.Items.Sum<OutfitSetItem>((Func<OutfitSetItem, int>) (x => !string.IsNullOrEmpty(x.Mesh) && File.Exists(Path.Combine(this.Base.RylModelMeshFolder, x.Mesh)) ? 1 : 0)) : (string.IsNullOrEmpty(item.Mesh) ? 0 : (File.Exists(Path.Combine(this.Base.RylModelMeshFolder, item.Mesh)) ? 1 : 0));
      this._modelImportDeleteOutfitForm.TextureAvailable = item == null ? set.Items.Sum<OutfitSetItem>((Func<OutfitSetItem, int>) (x => !string.IsNullOrEmpty(x.Texture) && File.Exists(Path.Combine(this.Base.RylModelTexturesFolder, x.Texture)) ? 1 : 0)) : (string.IsNullOrEmpty(item.Texture) ? 0 : (File.Exists(Path.Combine(this.Base.RylModelTexturesFolder, item.Texture)) ? 1 : 0));
      this._modelImportDeleteOutfitForm.BumpmapAvailable = item == null ? set.Items.Sum<OutfitSetItem>((Func<OutfitSetItem, int>) (x => !string.IsNullOrEmpty(x.BumpTexture) && File.Exists(Path.Combine(this.Base.RylModelTexturesFolder, x.BumpTexture)) ? 1 : 0)) : (string.IsNullOrEmpty(item.BumpTexture) ? 0 : (File.Exists(Path.Combine(this.Base.RylModelTexturesFolder, item.BumpTexture)) ? 1 : 0));
      this._modelImportDeleteOutfitForm.Show();
    }

    private bool _modelImportEditOutfitForm_Save(NewOutfit arg)
    {
      NewOutfit f = this._modelImportEditOutfitForm;
      string caption = f.Changing != null ? "Changing outfit set" : "New outfit set";
      if (string.IsNullOrWhiteSpace(f.SetMeshName))
      {
        int num = (int) MessageBox.Show((IWin32Window) this, "Mesh filename not specified", caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        return false;
      }
      if (string.IsNullOrWhiteSpace(f.SetName))
      {
        int num = (int) MessageBox.Show((IWin32Window) this, "Set name not specified", caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        return false;
      }
      OutfitSetItem item = f.Changing;
      try
      {
        if (item != null)
          this._modelImportOpenGCMDS.OutfitSets.Single<OutfitSet>((Func<OutfitSet, bool>) (x => x.Items.Contains(item))).Items.Remove(item);
        else
          item = new OutfitSetItem();
        item.Texture = f.SetTexName == "" ? (string) null : f.SetTexName;
        item.Mesh = f.SetMeshName == "" ? (string) null : f.SetMeshName;
        item.BumpTexture = f.SetBumpName == "" ? (string) null : f.SetBumpName;
        OutfitSet outfitSet = this._modelImportOpenGCMDS.OutfitSets.SingleOrDefault<OutfitSet>((Func<OutfitSet, bool>) (x => x.Name.ToLower() == f.SetName.ToLower() && x.LinkedSet == f.SetLink && x.LinkedSlot == f.SetLinkType));
        if (outfitSet == null)
        {
          outfitSet = new OutfitSet()
          {
            Name = f.SetName.ToUpper(),
            LinkedSet = f.SetLink,
            LinkedSlot = f.SetLinkType
          };
          this._modelImportOpenGCMDS.OutfitSets.Add(outfitSet);
        }
        outfitSet.Items.Add(item);
        this._modelImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
        this.ModelImportPopulateOutfits();
        this.treeModelImportOutfitOut.SelectedNode = (TreeNode) this.treeModelImportOutfitOut.FindNode<CharacterToRyl.OutfitItemNode>((Func<CharacterToRyl.OutfitItemNode, bool>) (x => x.Mesh == item));
        return true;
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
        return false;
      }
    }

    private bool _modelImportDeleteOutfitForm_Save(DeleteOutfit arg)
    {
      DeleteOutfit deleteOutfitForm = this._modelImportDeleteOutfitForm;
      try
      {
        if (deleteOutfitForm.Item != null)
        {
          deleteOutfitForm.Set.Items.Remove(deleteOutfitForm.Item);
        }
        else
        {
          this._modelImportOpenGCMDS.OutfitSets.Remove(deleteOutfitForm.Set);
          if (this._modelImportOpenGCMDS.DefaultOutfit == deleteOutfitForm.Set.Name)
            this._modelImportOpenGCMDS.DefaultOutfit = (string) null;
        }
        this._modelImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
        OutfitSetItem[] outfitSetItemArray1;
        if (deleteOutfitForm.Item != null)
          outfitSetItemArray1 = new OutfitSetItem[1]
          {
            deleteOutfitForm.Item
          };
        else
          outfitSetItemArray1 = deleteOutfitForm.Set.Items.ToArray();
        OutfitSetItem[] outfitSetItemArray2 = outfitSetItemArray1;
        List<string> stringList = new List<string>();
        foreach (OutfitSetItem outfitSetItem in outfitSetItemArray2)
        {
          if (deleteOutfitForm.DelMesh && !string.IsNullOrEmpty(outfitSetItem.Mesh))
            stringList.Add(Path.Combine(this.Base.RylModelMeshFolder, outfitSetItem.Mesh));
          if (deleteOutfitForm.DelTexture && !string.IsNullOrEmpty(outfitSetItem.Texture))
            stringList.Add(Path.Combine(this.Base.RylModelTexturesFolder, outfitSetItem.Texture));
          if (deleteOutfitForm.DelBumpmap && !string.IsNullOrEmpty(outfitSetItem.BumpTexture))
            stringList.Add(Path.Combine(this.Base.RylModelTexturesFolder, outfitSetItem.BumpTexture));
        }
        foreach (string path in stringList)
        {
          if (File.Exists(path))
            File.Delete(path);
        }
        this.ModelImportPopulateOutfits();
        return true;
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
        return false;
      }
    }

    private bool _modelImportRenameMeshSetForm_Save(ChangeOutfitset arg)
    {
      ChangeOutfitset changeOutfitSetForm = this._modelImportChangeOutfitSetForm;
      CharacterToRyl.OutfitsetNode selectedNode = this.treeModelImportOutfitOut.SelectedNode as CharacterToRyl.OutfitsetNode;
      if (string.IsNullOrWhiteSpace(changeOutfitSetForm.ChangeName))
      {
        int num = (int) MessageBox.Show((IWin32Window) this, "Set name not specified", "Outfit set rename", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        return false;
      }
      selectedNode.Set.Name = changeOutfitSetForm.ChangeName;
      selectedNode.Set.LinkedSet = changeOutfitSetForm.ChangeLink;
      selectedNode.Set.LinkedSlot = changeOutfitSetForm.ChangeLinkType;
      try
      {
        this._modelImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
        return false;
      }
      selectedNode.RefreshName();
      return true;
    }

    private void menuModelImportMeshAddNewSet_Click(object sender, EventArgs e)
    {
      this.OpenModelImportOutfitEditor();
    }

    private void menuModelImportMeshAddNewSetItem_Click(object sender, EventArgs e)
    {
      this.OpenModelImportOutfitEditor((this.treeModelImportOutfitOut.SelectedNode as CharacterToRyl.OutfitsetNode).Set);
    }

    private void menuModelImportMeshSetAsDefault_Click(object sender, EventArgs e)
    {
      CharacterToRyl.OutfitsetNode selectedNode = this.treeModelImportOutfitOut.SelectedNode as CharacterToRyl.OutfitsetNode;
      this._modelImportOpenGCMDS.DefaultOutfit = selectedNode.Set.Name;
      this._modelImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
      foreach (TreeNode node in this.treeModelImportOutfitOut.Nodes)
      {
        foreach (CharacterToRyl.OutfitsetNode outfitsetNode in node.UnNest<TreeNode>((Func<TreeNode, IEnumerable<TreeNode>>) (x => x.Nodes.OfType<TreeNode>())).OfType<CharacterToRyl.OutfitsetNode>())
        {
          if (outfitsetNode.Default)
          {
            outfitsetNode.Default = false;
            outfitsetNode.RefreshName();
          }
        }
      }
      selectedNode.Default = true;
      selectedNode.RefreshName();
    }

    private void menuModelImportMeshRenameSet_Click(object sender, EventArgs e)
    {
      CharacterToRyl.OutfitsetNode selectedNode = this.treeModelImportOutfitOut.SelectedNode as CharacterToRyl.OutfitsetNode;
      this._modelImportChangeOutfitSetForm = new ChangeOutfitset((Form) this.Base);
      this._modelImportChangeOutfitSetForm.LoadSetsFromGCMDS(this._modelImportOpenGCMDS);
      this._modelImportChangeOutfitSetForm.ChangeName = selectedNode.Set.Name;
      this._modelImportChangeOutfitSetForm.ChangeLink = selectedNode.Set.LinkedSet;
      this._modelImportChangeOutfitSetForm.ChangeLinkType = selectedNode.Set.LinkedSlot;
      this._modelImportChangeOutfitSetForm.Save += new Func<ChangeOutfitset, bool>(this._modelImportRenameMeshSetForm_Save);
      this._modelImportChangeOutfitSetForm.Show();
    }

    private void menuModelImportMeshDeleteSet_Click(object sender, EventArgs e)
    {
      this.OpenModelImportOutfitDelete((this.treeModelImportOutfitOut.SelectedNode as CharacterToRyl.OutfitsetNode).Set);
    }

    private void menuModelImportMeshChangeSetItem_Click(object sender, EventArgs e)
    {
      CharacterToRyl.OutfitItemNode selectedNode = this.treeModelImportOutfitOut.SelectedNode as CharacterToRyl.OutfitItemNode;
      this.OpenModelImportOutfitEditor((selectedNode.Parent as CharacterToRyl.OutfitsetNode).Set, selectedNode.Mesh);
    }

    private void menuModelImportMeshDeleteSetItem_Click(object sender, EventArgs e)
    {
      CharacterToRyl.OutfitItemNode selectedNode = this.treeModelImportOutfitOut.SelectedNode as CharacterToRyl.OutfitItemNode;
      this.OpenModelImportOutfitDelete((selectedNode.Parent as CharacterToRyl.OutfitsetNode).Set, selectedNode.Mesh);
    }

    private void menuModelImportMesh2_Opening(object sender, CancelEventArgs e)
    {
      this.menuModelImportMeshSetAsDefault.Enabled = !(this.treeModelImportOutfitOut.SelectedNode as CharacterToRyl.OutfitsetNode).Default;
    }

    private void ModelImportPopulateAnimations()
    {
      this.treeModelImportAnimations.SuspendLayout();
      this.treeModelImportAnimations.Nodes.Clear();
      if (this._modelImportOpenGCMDS != null)
      {
        this.treeModelImportAnimations.Nodes.AddRange((TreeNode[]) this.ModelImportPopulateAnimations((IEnumerable<MotionSheet>) this._modelImportOpenGCMDS.MotionSheets, this._modelImportOpenGCMDS, true).ToArray());
        if (this.treeModelImportAnimations.Nodes.Count > 0)
        {
          this.treeModelImportAnimations.SelectedNode = (TreeNode) this.treeModelImportAnimations.Nodes.OfType<CharacterToRyl.MotionsheetNode>().First<CharacterToRyl.MotionsheetNode>();
          this.treeModelImportAnimations.SelectedNode.Expand();
        }
      }
      this.treeModelImportAnimations.ResumeLayout();
    }

    private List<CharacterToRyl.MotionsheetNode> ModelImportPopulateAnimations(
      IEnumerable<MotionSheet> sheets,
      GCMDS model,
      bool addMenus)
    {
      List<CharacterToRyl.MotionsheetNode> motionsheetNodeList = new List<CharacterToRyl.MotionsheetNode>();
      foreach (MotionSheet sheet in sheets)
      {
        CharacterToRyl.MotionsheetNode motionsheetNode = new CharacterToRyl.MotionsheetNode(sheet);
        if (addMenus)
          motionsheetNode.ContextMenuStrip = this.menuModelImportAnimation1;
        motionsheetNodeList.Add(motionsheetNode);
        foreach (MSMotion motion in sheet.Motions)
        {
          CharacterToRyl.MSMotionNode node1 = new CharacterToRyl.MSMotionNode(motion, sheet == model.DefaultMotionSheet && motion == model.DefaultMotion);
          if (addMenus)
            node1.ContextMenuStrip = this.menuModelImportAnimation4;
          motionsheetNode.Nodes.Add((TreeNode) node1);
          foreach (MSAnimation animation in motion.Animations)
          {
            CharacterToRyl.MSAnimationNode node2 = new CharacterToRyl.MSAnimationNode(animation);
            if (addMenus)
              node2.ContextMenuStrip = this.menuModelImportAnimation2;
            node1.Nodes.Add((TreeNode) node2);
          }
        }
        motionsheetNode.Nodes.AddRange((TreeNode[]) this.ModelImportPopulateAnimations((IEnumerable<MotionSheet>) sheet.SubSheets, model, addMenus).ToArray());
      }
      return motionsheetNodeList;
    }

    private void treeModelImportAnimations_NodeMouseClick(
      object sender,
      TreeNodeMouseClickEventArgs e)
    {
      if (e.Button != MouseButtons.Right)
        return;
      this.treeModelImportAnimations.SelectedNode = e.Node;
    }

    private void treeModelImportAnimations_AfterSelect(object sender, TreeViewEventArgs e)
    {
      this.ModelImportShowModelContent();
    }

    private void treeModelImportAnimations_MouseUp(object sender, MouseEventArgs e)
    {
      this.ModelImportShowModelContent();
    }

    private MSAnimation ModelImportOpenAnimation
    {
      get
      {
        return !(this.treeModelImportAnimations.SelectedNode is CharacterToRyl.MSAnimationNode selectedNode) ? (MSAnimation) null : selectedNode.Animation;
      }
    }

    private void OpenAnimationEditor(
      MotionSheet sheet,
      MSMotion motion,
      string[] filename,
      int chance,
      MSAnimation change = null)
    {
      this._modelImportEditAnimationForm = new NewAnimation((Form) this.Base);
      this._modelImportEditAnimationForm.Save += new Func<NewAnimation, bool>(this._modelImportEditAnimationForm_Save);
      this._modelImportEditAnimationForm.LoadModel(this._modelImportOpenGCMDS);
      this._modelImportEditAnimationForm.ModelName = Path.GetFileNameWithoutExtension(this.lstModelImportOut.Selection);
      this._modelImportEditAnimationForm.AnimationsFolder = this.Base.RylModelAnimationFolder;
      this._modelImportEditAnimationForm.Select(sheet, motion, filename, chance, change);
      this._modelImportEditAnimationForm.Show();
    }

    private void OpenAnimationDeletePanel(bool chk = false)
    {
      this._modelImportDeleteAnimationForm = new DeleteAnimation((Form) this.Base);
      this._modelImportDeleteAnimationForm.DeleteAllFiles = chk;
      this._modelImportDeleteAnimationForm.FileCount = this.ModelImportNodeAnimationFiles().Count<string>();
      this._modelImportDeleteAnimationForm.Save += new Func<DeleteAnimation, bool>(this._modelImportDeleteAnimationForm_Save);
      this._modelImportDeleteAnimationForm.Show();
    }

    private IEnumerable<string> ModelImportNodeAnimationFiles()
    {
      List<MSAnimation> msAnimationList = new List<MSAnimation>();
      TreeNode selectedNode = this.treeModelImportAnimations.SelectedNode;
      switch (selectedNode)
      {
        case CharacterToRyl.MotionsheetNode _:
          using (IEnumerator<MotionSheet> enumerator = (selectedNode as CharacterToRyl.MotionsheetNode).Sheet.UnNest<MotionSheet>((Func<MotionSheet, IEnumerable<MotionSheet>>) (s => (IEnumerable<MotionSheet>) s.SubSheets)).GetEnumerator())
          {
            while (enumerator.MoveNext())
            {
              foreach (MSMotion motion in enumerator.Current.Motions)
                msAnimationList.AddRange((IEnumerable<MSAnimation>) motion.Animations);
            }
            break;
          }
        case CharacterToRyl.MSMotionNode _:
          MSMotion motion1 = (selectedNode as CharacterToRyl.MSMotionNode).Motion;
          msAnimationList.AddRange((IEnumerable<MSAnimation>) motion1.Animations);
          break;
        case CharacterToRyl.MSAnimationNode _:
          MSAnimation animation = (selectedNode as CharacterToRyl.MSAnimationNode).Animation;
          msAnimationList.Add(animation);
          break;
      }
      List<string> source = new List<string>();
      foreach (MSAnimation msAnimation in msAnimationList)
        source.AddRange((IEnumerable<string>) msAnimation.Files);
      return source.Distinct<string>((IEqualityComparer<string>) StringComparer.InvariantCultureIgnoreCase);
    }

    private bool _modelImportDeleteAnimationForm_Save(DeleteAnimation arg)
    {
      TreeNode selectedNode = this.treeModelImportAnimations.SelectedNode;
      IEnumerable<string> strings = this.ModelImportNodeAnimationFiles();
      switch (selectedNode)
      {
        case CharacterToRyl.MotionsheetNode _:
          CharacterToRyl.MotionsheetNode node1 = selectedNode as CharacterToRyl.MotionsheetNode;
          MotionSheet sheet = node1.Sheet;
          if (sheet.Parent != null)
            sheet.Parent.SubSheets.Remove(sheet);
          else
            this._modelImportOpenGCMDS.MotionSheets.Remove(sheet);
          this._modelImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
          if (node1.Parent != null)
          {
            node1.Parent.Nodes.Remove((TreeNode) node1);
            break;
          }
          this.treeModelImportAnimations.Nodes.Remove((TreeNode) node1);
          break;
        case CharacterToRyl.MSMotionNode _:
          CharacterToRyl.MSMotionNode node2 = selectedNode as CharacterToRyl.MSMotionNode;
          (node2.Parent as CharacterToRyl.MotionsheetNode).Sheet.Motions.Remove(node2.Motion);
          this._modelImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
          node2.Parent.Nodes.Remove((TreeNode) node2);
          break;
        case CharacterToRyl.MSAnimationNode _:
          CharacterToRyl.MSAnimationNode node3 = selectedNode as CharacterToRyl.MSAnimationNode;
          (node3.Parent as CharacterToRyl.MSMotionNode).Motion.Animations.Remove(node3.Animation);
          this._modelImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
          node3.Parent.Nodes.Remove((TreeNode) node3);
          break;
      }
      if (arg != null && arg.DeleteAllFiles)
      {
        foreach (string path2 in strings)
        {
          string path = Path.Combine(this.Base.RylModelAnimationFolder, path2);
          if (File.Exists(path))
            File.Delete(path);
        }
      }
      return true;
    }

    private bool _modelImportEditAnimationForm_Save(NewAnimation obj)
    {
      NewAnimation f = this._modelImportEditAnimationForm;
      string caption = f.Changing != null ? "Cannot change animation" : "Cannot add new animation";
      if (string.IsNullOrWhiteSpace(f.SelectedFilename))
      {
        int num = (int) MessageBox.Show((IWin32Window) this, "Filename(s) not specified", caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        return false;
      }
      if (string.IsNullOrWhiteSpace(f.SelectedSheet))
      {
        int num = (int) MessageBox.Show((IWin32Window) this, "Motionsheet not selected/entered", caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        return false;
      }
      if (string.IsNullOrWhiteSpace(f.SelectedMotion))
      {
        int num = (int) MessageBox.Show((IWin32Window) this, "Motion name not selected/entered", caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        return false;
      }
      if (f.Changing != null)
        this._modelImportDeleteAnimationForm_Save((DeleteAnimation) null);
      MotionSheet motionSheet1 = (MotionSheet) null;
      foreach (MotionSheet motionSheet2 in this._modelImportOpenGCMDS.MotionSheets)
      {
        foreach (MotionSheet motionSheet3 in motionSheet2.UnNest<MotionSheet>((Func<MotionSheet, IEnumerable<MotionSheet>>) (x => (IEnumerable<MotionSheet>) x.SubSheets)))
        {
          if (motionSheet3.ToString().ToLower() == f.SelectedSheet.ToLower())
            motionSheet1 = motionSheet3;
        }
      }
      if (motionSheet1 == null)
      {
        string[] strArray = f.SelectedSheet.Split(new string[1]
        {
          "/"
        }, StringSplitOptions.RemoveEmptyEntries);
        MotionSheet motionSheet4 = (MotionSheet) null;
        foreach (string str in strArray)
        {
          string sName = str.Trim();
          List<MotionSheet> source = motionSheet4 == null ? this._modelImportOpenGCMDS.MotionSheets : motionSheet4.SubSheets;
          MotionSheet motionSheet5 = source.SingleOrDefault<MotionSheet>((Func<MotionSheet, bool>) (x => x.Name.ToLower() == sName.ToLower()));
          if (motionSheet5 == null)
          {
            motionSheet5 = new MotionSheet()
            {
              Name = sName,
              Parent = motionSheet4
            };
            source.Add(motionSheet5);
          }
          motionSheet4 = motionSheet5;
        }
        motionSheet1 = motionSheet4;
      }
      MSMotion msMotion = motionSheet1.Motions.SingleOrDefault<MSMotion>((Func<MSMotion, bool>) (x => x.Name.ToLower() == f.SelectedMotion.ToLower()));
      if (msMotion == null)
      {
        msMotion = new MSMotion()
        {
          Name = f.SelectedMotion
        };
        motionSheet1.Motions.Add(msMotion);
      }
      MSAnimation msAnimation = new MSAnimation()
      {
        Files = ((IEnumerable<string>) f.SelectedFilename.Split(new string[1]
        {
          ","
        }, StringSplitOptions.RemoveEmptyEntries)).Select<string, string>((Func<string, string>) (x => x.Trim())).ToList<string>(),
        Chance = f.SelectedChance
      };
      msMotion.Animations.Add(msAnimation);
      if (this._modelImportOpenGCMDS.DefaultMotionSheet == null || this._modelImportOpenGCMDS.DefaultMotion == null)
      {
        this._modelImportOpenGCMDS.DefaultMotionSheet = motionSheet1;
        this._modelImportOpenGCMDS.DefaultMotion = msMotion;
      }
      this._modelImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
      this.ModelImportPopulateAnimations();
      foreach (TreeNode node in this.treeModelImportAnimations.Nodes)
      {
        foreach (TreeNode treeNode in node.UnNest<TreeNode>((Func<TreeNode, IEnumerable<TreeNode>>) (x => x.Nodes.OfType<TreeNode>())))
        {
          if (treeNode is CharacterToRyl.MSAnimationNode && (treeNode as CharacterToRyl.MSAnimationNode).Animation == msAnimation)
            this.treeModelImportAnimations.SelectedNode = treeNode;
        }
      }
      return true;
    }

    private bool _modelImportRenameAnimationForm_Save(RenameAnimation obj)
    {
      TreeNode selectedNode = this.treeModelImportAnimations.SelectedNode;
      string changeName = obj.ChangeName;
      if (string.IsNullOrWhiteSpace(changeName))
      {
        int num = (int) MessageBox.Show((IWin32Window) this, "No new name entered", "Cannot rename", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        return false;
      }
      switch (selectedNode)
      {
        case CharacterToRyl.MotionsheetNode _:
          (selectedNode as CharacterToRyl.MotionsheetNode).Sheet.Name = changeName;
          (selectedNode as CharacterToRyl.MotionsheetNode).RefreshName();
          break;
        case CharacterToRyl.MSMotionNode _:
          (selectedNode as CharacterToRyl.MSMotionNode).Motion.Name = changeName;
          (selectedNode as CharacterToRyl.MSMotionNode).RefreshName();
          break;
      }
      this._modelImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
      return true;
    }

    private void btnAnimationImport_Click(object sender, EventArgs e)
    {
      try
      {
        this.ModelImportUpdateAnimation();
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
      }
    }

    private void menuModelImportAnimationAdd_Click(object sender, EventArgs e)
    {
      this.OpenAnimationEditor((this.treeModelImportAnimations.SelectedNode as CharacterToRyl.MotionsheetNode).Sheet, (MSMotion) null, (string[]) null, -1);
    }

    private void menuModelImportAnimationAdd2_Click(object sender, EventArgs e)
    {
      this.OpenAnimationEditor((MotionSheet) null, (MSMotion) null, (string[]) null, -1);
    }

    private void menuModelImportAnimationChange_Click(object sender, EventArgs e)
    {
      CharacterToRyl.MSAnimationNode selectedNode = this.treeModelImportAnimations.SelectedNode as CharacterToRyl.MSAnimationNode;
      CharacterToRyl.MSMotionNode parent = selectedNode.Parent as CharacterToRyl.MSMotionNode;
      this.OpenAnimationEditor((parent.Parent as CharacterToRyl.MotionsheetNode).Sheet, parent.Motion, selectedNode.Animation.Files.ToArray(), selectedNode.Animation.Chance, selectedNode.Animation);
    }

    private void menuModelImportAnimationDelete_Click(object sender, EventArgs e)
    {
      this.OpenAnimationDeletePanel();
    }

    private void menuModelImportAnimationDelete2_Click(object sender, EventArgs e)
    {
      this.OpenAnimationDeletePanel();
    }

    private void menuModelImportAnimationRename_Click(object sender, EventArgs e)
    {
      CharacterToRyl.MotionsheetNode selectedNode = this.treeModelImportAnimations.SelectedNode as CharacterToRyl.MotionsheetNode;
      this._modelImportRenameAnimationForm = new RenameAnimation((Form) this.Base);
      this._modelImportRenameAnimationForm.Save += new Func<RenameAnimation, bool>(this._modelImportRenameAnimationForm_Save);
      this._modelImportRenameAnimationForm.ChangeName = selectedNode.Sheet.Name;
      this._modelImportRenameAnimationForm.Show();
    }

    private void menuModelImportAnimationAdd3_Click(object sender, EventArgs e)
    {
      CharacterToRyl.MSMotionNode selectedNode = this.treeModelImportAnimations.SelectedNode as CharacterToRyl.MSMotionNode;
      this.OpenAnimationEditor((selectedNode.Parent as CharacterToRyl.MotionsheetNode).Sheet, selectedNode.Motion, (string[]) null, -1);
    }

    private void menuModelImportAnimationRename2_Click(object sender, EventArgs e)
    {
      CharacterToRyl.MSMotionNode selectedNode = this.treeModelImportAnimations.SelectedNode as CharacterToRyl.MSMotionNode;
      this._modelImportRenameAnimationForm = new RenameAnimation((Form) this.Base);
      this._modelImportRenameAnimationForm.Save += new Func<RenameAnimation, bool>(this._modelImportRenameAnimationForm_Save);
      this._modelImportRenameAnimationForm.ChangeName = selectedNode.Motion.Name;
      this._modelImportRenameAnimationForm.Show();
    }

    private void menuModelImportAnimationDelete3_Click(object sender, EventArgs e)
    {
      this.OpenAnimationDeletePanel();
    }

    private void menuModelImportAnimationDefault_Click(object sender, EventArgs e)
    {
      CharacterToRyl.MSMotionNode selectedNode = this.treeModelImportAnimations.SelectedNode as CharacterToRyl.MSMotionNode;
      MotionSheet sheet = (selectedNode.Parent as CharacterToRyl.MotionsheetNode).Sheet;
      MSMotion motion = selectedNode.Motion;
      this._modelImportOpenGCMDS.DefaultMotionSheet = sheet;
      this._modelImportOpenGCMDS.DefaultMotion = motion;
      this._modelImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
      foreach (TreeNode node in this.treeModelImportAnimations.Nodes)
      {
        foreach (TreeNode treeNode in node.UnNest<TreeNode>((Func<TreeNode, IEnumerable<TreeNode>>) (x => x.Nodes.OfType<TreeNode>())))
        {
          if (treeNode is CharacterToRyl.MSMotionNode && (treeNode as CharacterToRyl.MSMotionNode).Default)
          {
            (treeNode as CharacterToRyl.MSMotionNode).Default = false;
            (treeNode as CharacterToRyl.MSMotionNode).RefreshName();
          }
        }
      }
      selectedNode.Default = true;
      selectedNode.RefreshName();
    }

    private void menuModelImportAnimation4_Opening(object sender, CancelEventArgs e)
    {
      this.menuModelImportAnimationDefault.Enabled = !(this.treeModelImportAnimations.SelectedNode as CharacterToRyl.MSMotionNode).Default;
    }

    private void ModelImportShowModelContent()
    {
      bool flag1 = this._modelImportOpenModel != null && this._modelImportOpenModel.Skeleton != null && this._modelImportOpenModel.Animations.Count > 0 && this._modelImportOpenGCMDS != null && this.ModelImportOpenAnimation != null;
      bool flag2 = this._modelImportOpenModel != null && this._modelImportOpenModel.Skeleton != null && this._modelImportOpenGCMDS != null;
      this.btnAnimationImport.Enabled = flag1;
      this.btnSkeletonImport.Enabled = flag2;
      this.treeModelImportOutfitIn.Enabled = this._modelImportOpenModel != null && this._modelImportOpenModel.Parts.Count > 0;
      this.treeModelImportOutfitOut.Enabled = this._modelImportOpenGCMDS != null;
      this.btnMeshImport.Enabled = this.treeModelImportOutfitIn.Enabled && this.treeModelImportOutfitOut.Enabled && this.treeModelImportOutfitIn.SelectedNode is CharacterToRyl.ModelPartNode && this.treeModelImportOutfitOut.SelectedNode is CharacterToRyl.OutfitItemNode;
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new System.ComponentModel.Container();
      ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (CharacterToRyl));
      this.tableModelImport = new TableLayoutPanel();
      this.tableLayoutPanel1 = new TableLayoutPanel();
      this.groupBox1 = new GroupBox();
      this.lstModelImportIn = new FileSelectionPanel();
      this.groupBox21 = new GroupBox();
      this.lstModelImportOut = new FileSelectionPanel();
      this.panel1 = new Panel();
      this.grpModelImportAnimation = new GroupBox();
      this.btnAnimationImport = new Button();
      this.treeModelImportAnimations = new SelectionTreeView();
      this.grpModelImportSkeleton = new GroupBox();
      this.label1 = new Label();
      this.btnSkeletonImport = new Button();
      this.panel2 = new Panel();
      this.groupBox2 = new GroupBox();
      this.btnMeshImport = new Button();
      this.cmbModelImportOutfitType = new ComboBox();
      this.tableLayoutPanel2 = new TableLayoutPanel();
      this.treeModelImportOutfitIn = new SelectionTreeView();
      this.treeModelImportOutfitOut = new SelectionTreeView();
      this.label10 = new Label();
      this.menuModelImportMesh1 = new ContextMenuStrip(this.components);
      this.menuModelImportMeshAddNewSet = new ToolStripMenuItem();
      this.menuModelImportAnimation3 = new ContextMenuStrip(this.components);
      this.menuModelImportAnimationAdd2 = new ToolStripMenuItem();
      this.menuModelImportAnimation1 = new ContextMenuStrip(this.components);
      this.menuModelImportAnimationAdd = new ToolStripMenuItem();
      this.menuModelImportAnimationRename = new ToolStripMenuItem();
      this.menuModelImportAnimationDelete = new ToolStripMenuItem();
      this.menuModelImportAnimation2 = new ContextMenuStrip(this.components);
      this.menuModelImportAnimationChange = new ToolStripMenuItem();
      this.menuModelImportAnimationDelete2 = new ToolStripMenuItem();
      this.menuModelImportAnimation4 = new ContextMenuStrip(this.components);
      this.menuModelImportAnimationAdd3 = new ToolStripMenuItem();
      this.menuModelImportAnimationDefault = new ToolStripMenuItem();
      this.menuModelImportAnimationRename2 = new ToolStripMenuItem();
      this.menuModelImportAnimationDelete3 = new ToolStripMenuItem();
      this.menuModelImportMesh2 = new ContextMenuStrip(this.components);
      this.menuModelImportMeshAddNewSetItem = new ToolStripMenuItem();
      this.menuModelImportMeshSetAsDefault = new ToolStripMenuItem();
      this.menuModelImportMeshRenameSet = new ToolStripMenuItem();
      this.menuModelImportMeshDeleteSet = new ToolStripMenuItem();
      this.menuModelImportMesh3 = new ContextMenuStrip(this.components);
      this.menuModelImportMeshChangeSetItem = new ToolStripMenuItem();
      this.menuModelImportMeshDeleteSetItem = new ToolStripMenuItem();
      this.label2 = new Label();
      this.tableModelImport.SuspendLayout();
      this.tableLayoutPanel1.SuspendLayout();
      this.groupBox1.SuspendLayout();
      this.groupBox21.SuspendLayout();
      this.panel1.SuspendLayout();
      this.grpModelImportAnimation.SuspendLayout();
      this.grpModelImportSkeleton.SuspendLayout();
      this.panel2.SuspendLayout();
      this.groupBox2.SuspendLayout();
      this.tableLayoutPanel2.SuspendLayout();
      this.menuModelImportMesh1.SuspendLayout();
      this.menuModelImportAnimation3.SuspendLayout();
      this.menuModelImportAnimation1.SuspendLayout();
      this.menuModelImportAnimation2.SuspendLayout();
      this.menuModelImportAnimation4.SuspendLayout();
      this.menuModelImportMesh2.SuspendLayout();
      this.menuModelImportMesh3.SuspendLayout();
      this.SuspendLayout();
      componentResourceManager.ApplyResources((object) this.tableModelImport, "tableModelImport");
      this.tableModelImport.Controls.Add((Control) this.tableLayoutPanel1, 0, 0);
      this.tableModelImport.Controls.Add((Control) this.panel1, 0, 2);
      this.tableModelImport.Controls.Add((Control) this.panel2, 0, 1);
      this.tableModelImport.Name = "tableModelImport";
      componentResourceManager.ApplyResources((object) this.tableLayoutPanel1, "tableLayoutPanel1");
      this.tableLayoutPanel1.Controls.Add((Control) this.groupBox1, 0, 0);
      this.tableLayoutPanel1.Controls.Add((Control) this.groupBox21, 1, 0);
      this.tableLayoutPanel1.Name = "tableLayoutPanel1";
      componentResourceManager.ApplyResources((object) this.groupBox1, "groupBox1");
      this.groupBox1.Controls.Add((Control) this.lstModelImportIn);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.TabStop = false;
      this.lstModelImportIn.AllowNew = false;
      this.lstModelImportIn.AllowNone = true;
      this.lstModelImportIn.AllowNoneItem = "<none>";
      componentResourceManager.ApplyResources((object) this.lstModelImportIn, "lstModelImportIn");
      this.lstModelImportIn.Filter = "";
      this.lstModelImportIn.Folder = (string) null;
      this.lstModelImportIn.Folders = (string[]) null;
      this.lstModelImportIn.Name = "lstModelImportIn";
      this.lstModelImportIn.NewItemExtension = (string) null;
      this.lstModelImportIn.SearchPattern = "*.dae";
      this.lstModelImportIn.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstModelImportIn_SelectionChanged);
      this.groupBox21.Controls.Add((Control) this.lstModelImportOut);
      componentResourceManager.ApplyResources((object) this.groupBox21, "groupBox21");
      this.groupBox21.Name = "groupBox21";
      this.groupBox21.TabStop = false;
      this.lstModelImportOut.AllowNew = true;
      this.lstModelImportOut.AllowNone = false;
      this.lstModelImportOut.AllowNoneItem = "<none>";
      componentResourceManager.ApplyResources((object) this.lstModelImportOut, "lstModelImportOut");
      this.lstModelImportOut.Filter = "";
      this.lstModelImportOut.Folder = (string) null;
      this.lstModelImportOut.Folders = (string[]) null;
      this.lstModelImportOut.Name = "lstModelImportOut";
      this.lstModelImportOut.NewItemExtension = ".gcmds";
      this.lstModelImportOut.SearchPattern = "*.gcmds";
      this.lstModelImportOut.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstModelImportOut_SelectionChanged);
      this.panel1.Controls.Add((Control) this.grpModelImportAnimation);
      this.panel1.Controls.Add((Control) this.grpModelImportSkeleton);
      componentResourceManager.ApplyResources((object) this.panel1, "panel1");
      this.panel1.Name = "panel1";
      componentResourceManager.ApplyResources((object) this.grpModelImportAnimation, "grpModelImportAnimation");
      this.grpModelImportAnimation.Controls.Add((Control) this.btnAnimationImport);
      this.grpModelImportAnimation.Controls.Add((Control) this.treeModelImportAnimations);
      this.grpModelImportAnimation.Name = "grpModelImportAnimation";
      this.grpModelImportAnimation.TabStop = false;
      componentResourceManager.ApplyResources((object) this.btnAnimationImport, "btnAnimationImport");
      this.btnAnimationImport.Name = "btnAnimationImport";
      this.btnAnimationImport.UseVisualStyleBackColor = true;
      this.btnAnimationImport.Click += new EventHandler(this.btnAnimationImport_Click);
      componentResourceManager.ApplyResources((object) this.treeModelImportAnimations, "treeModelImportAnimations");
      this.treeModelImportAnimations.ContextMenuStrip = this.menuModelImportAnimation3;
      this.treeModelImportAnimations.Name = "treeModelImportAnimations";
      this.treeModelImportAnimations.AfterSelect += new TreeViewEventHandler(this.treeModelImportAnimations_AfterSelect);
      this.treeModelImportAnimations.NodeMouseClick += new TreeNodeMouseClickEventHandler(this.treeModelImportAnimations_NodeMouseClick);
      componentResourceManager.ApplyResources((object) this.grpModelImportSkeleton, "grpModelImportSkeleton");
      this.grpModelImportSkeleton.Controls.Add((Control) this.label1);
      this.grpModelImportSkeleton.Controls.Add((Control) this.btnSkeletonImport);
      this.grpModelImportSkeleton.Name = "grpModelImportSkeleton";
      this.grpModelImportSkeleton.TabStop = false;
      componentResourceManager.ApplyResources((object) this.label1, "label1");
      this.label1.Name = "label1";
      componentResourceManager.ApplyResources((object) this.btnSkeletonImport, "btnSkeletonImport");
      this.btnSkeletonImport.Name = "btnSkeletonImport";
      this.btnSkeletonImport.UseVisualStyleBackColor = true;
      this.btnSkeletonImport.Click += new EventHandler(this.btnSkeletonImport_Click);
      this.panel2.Controls.Add((Control) this.groupBox2);
      componentResourceManager.ApplyResources((object) this.panel2, "panel2");
      this.panel2.Name = "panel2";
      this.groupBox2.Controls.Add((Control) this.label2);
      this.groupBox2.Controls.Add((Control) this.btnMeshImport);
      this.groupBox2.Controls.Add((Control) this.cmbModelImportOutfitType);
      this.groupBox2.Controls.Add((Control) this.tableLayoutPanel2);
      this.groupBox2.Controls.Add((Control) this.label10);
      componentResourceManager.ApplyResources((object) this.groupBox2, "groupBox2");
      this.groupBox2.Name = "groupBox2";
      this.groupBox2.TabStop = false;
      componentResourceManager.ApplyResources((object) this.btnMeshImport, "btnMeshImport");
      this.btnMeshImport.Name = "btnMeshImport";
      this.btnMeshImport.UseVisualStyleBackColor = true;
      this.btnMeshImport.Click += new EventHandler(this.btnMeshImport_Click);
      componentResourceManager.ApplyResources((object) this.cmbModelImportOutfitType, "cmbModelImportOutfitType");
      this.cmbModelImportOutfitType.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbModelImportOutfitType.FormattingEnabled = true;
      this.cmbModelImportOutfitType.Name = "cmbModelImportOutfitType";
      componentResourceManager.ApplyResources((object) this.tableLayoutPanel2, "tableLayoutPanel2");
      this.tableLayoutPanel2.Controls.Add((Control) this.treeModelImportOutfitIn, 0, 0);
      this.tableLayoutPanel2.Controls.Add((Control) this.treeModelImportOutfitOut, 1, 0);
      this.tableLayoutPanel2.Name = "tableLayoutPanel2";
      componentResourceManager.ApplyResources((object) this.treeModelImportOutfitIn, "treeModelImportOutfitIn");
      this.treeModelImportOutfitIn.Name = "treeModelImportOutfitIn";
      this.treeModelImportOutfitIn.AfterSelect += new TreeViewEventHandler(this.treeModelImportOutfitIn_AfterSelect);
      componentResourceManager.ApplyResources((object) this.treeModelImportOutfitOut, "treeModelImportOutfitOut");
      this.treeModelImportOutfitOut.Name = "treeModelImportOutfitOut";
      this.treeModelImportOutfitOut.AfterSelect += new TreeViewEventHandler(this.treeModelImportOutfitOut_AfterSelect);
      this.treeModelImportOutfitOut.NodeMouseClick += new TreeNodeMouseClickEventHandler(this.treeModelImportOutfitOut_NodeMouseClick);
      componentResourceManager.ApplyResources((object) this.label10, "label10");
      this.label10.Name = "label10";
      this.menuModelImportMesh1.Items.AddRange(new ToolStripItem[1]
      {
        (ToolStripItem) this.menuModelImportMeshAddNewSet
      });
      this.menuModelImportMesh1.Name = "menuModelImportMesh1";
      componentResourceManager.ApplyResources((object) this.menuModelImportMesh1, "menuModelImportMesh1");
      this.menuModelImportMeshAddNewSet.Name = "menuModelImportMeshAddNewSet";
      componentResourceManager.ApplyResources((object) this.menuModelImportMeshAddNewSet, "menuModelImportMeshAddNewSet");
      this.menuModelImportMeshAddNewSet.Click += new EventHandler(this.menuModelImportMeshAddNewSet_Click);
      this.menuModelImportAnimation3.Items.AddRange(new ToolStripItem[1]
      {
        (ToolStripItem) this.menuModelImportAnimationAdd2
      });
      this.menuModelImportAnimation3.Name = "menuModelImportAnimation";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimation3, "menuModelImportAnimation3");
      this.menuModelImportAnimationAdd2.Name = "menuModelImportAnimationAdd2";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimationAdd2, "menuModelImportAnimationAdd2");
      this.menuModelImportAnimationAdd2.Click += new EventHandler(this.menuModelImportAnimationAdd2_Click);
      this.menuModelImportAnimation1.Items.AddRange(new ToolStripItem[3]
      {
        (ToolStripItem) this.menuModelImportAnimationAdd,
        (ToolStripItem) this.menuModelImportAnimationRename,
        (ToolStripItem) this.menuModelImportAnimationDelete
      });
      this.menuModelImportAnimation1.Name = "menuModelImportAnimation";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimation1, "menuModelImportAnimation1");
      this.menuModelImportAnimationAdd.Name = "menuModelImportAnimationAdd";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimationAdd, "menuModelImportAnimationAdd");
      this.menuModelImportAnimationAdd.Click += new EventHandler(this.menuModelImportAnimationAdd_Click);
      this.menuModelImportAnimationRename.Name = "menuModelImportAnimationRename";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimationRename, "menuModelImportAnimationRename");
      this.menuModelImportAnimationRename.Click += new EventHandler(this.menuModelImportAnimationRename_Click);
      this.menuModelImportAnimationDelete.Name = "menuModelImportAnimationDelete";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimationDelete, "menuModelImportAnimationDelete");
      this.menuModelImportAnimationDelete.Click += new EventHandler(this.menuModelImportAnimationDelete_Click);
      this.menuModelImportAnimation2.Items.AddRange(new ToolStripItem[2]
      {
        (ToolStripItem) this.menuModelImportAnimationChange,
        (ToolStripItem) this.menuModelImportAnimationDelete2
      });
      this.menuModelImportAnimation2.Name = "menuModelImportAnimation";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimation2, "menuModelImportAnimation2");
      this.menuModelImportAnimationChange.Name = "menuModelImportAnimationChange";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimationChange, "menuModelImportAnimationChange");
      this.menuModelImportAnimationChange.Click += new EventHandler(this.menuModelImportAnimationChange_Click);
      this.menuModelImportAnimationDelete2.Name = "menuModelImportAnimationDelete2";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimationDelete2, "menuModelImportAnimationDelete2");
      this.menuModelImportAnimationDelete2.Click += new EventHandler(this.menuModelImportAnimationDelete2_Click);
      this.menuModelImportAnimation4.Items.AddRange(new ToolStripItem[4]
      {
        (ToolStripItem) this.menuModelImportAnimationAdd3,
        (ToolStripItem) this.menuModelImportAnimationDefault,
        (ToolStripItem) this.menuModelImportAnimationRename2,
        (ToolStripItem) this.menuModelImportAnimationDelete3
      });
      this.menuModelImportAnimation4.Name = "menuModelImportAnimation";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimation4, "menuModelImportAnimation4");
      this.menuModelImportAnimation4.Opening += new CancelEventHandler(this.menuModelImportAnimation4_Opening);
      this.menuModelImportAnimationAdd3.Name = "menuModelImportAnimationAdd3";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimationAdd3, "menuModelImportAnimationAdd3");
      this.menuModelImportAnimationAdd3.Click += new EventHandler(this.menuModelImportAnimationAdd3_Click);
      this.menuModelImportAnimationDefault.Name = "menuModelImportAnimationDefault";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimationDefault, "menuModelImportAnimationDefault");
      this.menuModelImportAnimationDefault.Click += new EventHandler(this.menuModelImportAnimationDefault_Click);
      this.menuModelImportAnimationRename2.Name = "menuModelImportAnimationRename2";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimationRename2, "menuModelImportAnimationRename2");
      this.menuModelImportAnimationRename2.Click += new EventHandler(this.menuModelImportAnimationRename2_Click);
      this.menuModelImportAnimationDelete3.Name = "menuModelImportAnimationDelete3";
      componentResourceManager.ApplyResources((object) this.menuModelImportAnimationDelete3, "menuModelImportAnimationDelete3");
      this.menuModelImportAnimationDelete3.Click += new EventHandler(this.menuModelImportAnimationDelete3_Click);
      this.menuModelImportMesh2.Items.AddRange(new ToolStripItem[4]
      {
        (ToolStripItem) this.menuModelImportMeshAddNewSetItem,
        (ToolStripItem) this.menuModelImportMeshSetAsDefault,
        (ToolStripItem) this.menuModelImportMeshRenameSet,
        (ToolStripItem) this.menuModelImportMeshDeleteSet
      });
      this.menuModelImportMesh2.Name = "menuModelImportAnimation";
      componentResourceManager.ApplyResources((object) this.menuModelImportMesh2, "menuModelImportMesh2");
      this.menuModelImportMesh2.Opening += new CancelEventHandler(this.menuModelImportMesh2_Opening);
      this.menuModelImportMeshAddNewSetItem.Name = "menuModelImportMeshAddNewSetItem";
      componentResourceManager.ApplyResources((object) this.menuModelImportMeshAddNewSetItem, "menuModelImportMeshAddNewSetItem");
      this.menuModelImportMeshAddNewSetItem.Click += new EventHandler(this.menuModelImportMeshAddNewSetItem_Click);
      this.menuModelImportMeshSetAsDefault.Name = "menuModelImportMeshSetAsDefault";
      componentResourceManager.ApplyResources((object) this.menuModelImportMeshSetAsDefault, "menuModelImportMeshSetAsDefault");
      this.menuModelImportMeshSetAsDefault.Click += new EventHandler(this.menuModelImportMeshSetAsDefault_Click);
      this.menuModelImportMeshRenameSet.Name = "menuModelImportMeshRenameSet";
      componentResourceManager.ApplyResources((object) this.menuModelImportMeshRenameSet, "menuModelImportMeshRenameSet");
      this.menuModelImportMeshRenameSet.Click += new EventHandler(this.menuModelImportMeshRenameSet_Click);
      this.menuModelImportMeshDeleteSet.Name = "menuModelImportMeshDeleteSet";
      componentResourceManager.ApplyResources((object) this.menuModelImportMeshDeleteSet, "menuModelImportMeshDeleteSet");
      this.menuModelImportMeshDeleteSet.Click += new EventHandler(this.menuModelImportMeshDeleteSet_Click);
      this.menuModelImportMesh3.Items.AddRange(new ToolStripItem[2]
      {
        (ToolStripItem) this.menuModelImportMeshChangeSetItem,
        (ToolStripItem) this.menuModelImportMeshDeleteSetItem
      });
      this.menuModelImportMesh3.Name = "menuModelImportAnimation";
      componentResourceManager.ApplyResources((object) this.menuModelImportMesh3, "menuModelImportMesh3");
      this.menuModelImportMeshChangeSetItem.Name = "menuModelImportMeshChangeSetItem";
      componentResourceManager.ApplyResources((object) this.menuModelImportMeshChangeSetItem, "menuModelImportMeshChangeSetItem");
      this.menuModelImportMeshChangeSetItem.Click += new EventHandler(this.menuModelImportMeshChangeSetItem_Click);
      this.menuModelImportMeshDeleteSetItem.Name = "menuModelImportMeshDeleteSetItem";
      componentResourceManager.ApplyResources((object) this.menuModelImportMeshDeleteSetItem, "menuModelImportMeshDeleteSetItem");
      this.menuModelImportMeshDeleteSetItem.Click += new EventHandler(this.menuModelImportMeshDeleteSetItem_Click);
      componentResourceManager.ApplyResources((object) this.label2, "label2");
      this.label2.Name = "label2";
      componentResourceManager.ApplyResources((object) this, "$this");
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Controls.Add((Control) this.tableModelImport);
      this.Name = nameof (CharacterToRyl);
      this.tableModelImport.ResumeLayout(false);
      this.tableLayoutPanel1.ResumeLayout(false);
      this.groupBox1.ResumeLayout(false);
      this.groupBox21.ResumeLayout(false);
      this.panel1.ResumeLayout(false);
      this.grpModelImportAnimation.ResumeLayout(false);
      this.grpModelImportSkeleton.ResumeLayout(false);
      this.grpModelImportSkeleton.PerformLayout();
      this.panel2.ResumeLayout(false);
      this.groupBox2.ResumeLayout(false);
      this.groupBox2.PerformLayout();
      this.tableLayoutPanel2.ResumeLayout(false);
      this.menuModelImportMesh1.ResumeLayout(false);
      this.menuModelImportAnimation3.ResumeLayout(false);
      this.menuModelImportAnimation1.ResumeLayout(false);
      this.menuModelImportAnimation2.ResumeLayout(false);
      this.menuModelImportAnimation4.ResumeLayout(false);
      this.menuModelImportMesh2.ResumeLayout(false);
      this.menuModelImportMesh3.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    private class ModelPartNode : TreeNode
    {
      public ModelPiece Mesh;

      public ModelPartNode(ModelPiece part)
      {
        this.Mesh = part;
        this.RefreshName();
      }

      public void RefreshName() => this.Text = this.Mesh.Name.FirstUp();
    }

    private class OutfitItemNode : TreeNode
    {
      public OutfitSetItem Mesh;

      public OutfitItemNode(OutfitSetItem part)
      {
        this.Mesh = part;
        this.RefreshName();
      }

      public void RefreshName()
      {
        this.ForeColor = string.IsNullOrEmpty(this.Mesh.Texture) ? Color.Gray : Color.Black;
        this.Text = this.Mesh.Mesh + " " + this.Mesh.Texture;
      }
    }

    private class OutfitsetNode : TreeNode
    {
      public bool Default;
      public OutfitSet Set;

      public OutfitsetNode(OutfitSet pSet, bool pDefault)
      {
        this.Set = pSet;
        this.Default = pDefault;
        this.RefreshName();
      }

      public void RefreshName()
      {
        this.Text = this.Set.Name.FirstUp() + (this.Set.LinkedSet != null ? " link " + this.Set.LinkedSet.FirstUp() + (this.Set.LinkedSlot != null ? " " + this.Set.LinkedSlot.FirstUp() : "") : "");
        if (!this.Default)
          return;
        this.Text += " (default)";
      }
    }

    private class MotionsheetNode : TreeNode
    {
      public MotionSheet Sheet;

      public MotionsheetNode(MotionSheet pSheet)
      {
        this.Sheet = pSheet;
        this.SelectedImageIndex = this.ImageIndex = 0;
        this.RefreshName();
      }

      public void RefreshName()
      {
        if (this.Sheet.Name.Length > 1)
          this.Text = this.Sheet.Name.Substring(0, 1).ToUpper() + this.Sheet.Name.Substring(1).ToLower();
        else
          this.Text = this.Sheet.Name;
      }
    }

    private class MSMotionNode : TreeNode
    {
      public bool Default;
      public MSMotion Motion;

      public MSMotionNode(MSMotion pMotion, bool pDefault)
      {
        this.Motion = pMotion;
        this.Default = pDefault;
        this.SelectedImageIndex = this.ImageIndex = 1;
        this.RefreshName();
      }

      public void RefreshName()
      {
        if (this.Motion.Name.Length > 1)
          this.Text = this.Motion.Name.Substring(0, 1).ToUpper() + this.Motion.Name.Substring(1).ToLower();
        else
          this.Text = this.Motion.Name;
        if (!this.Default)
          return;
        this.Text += " (default)";
      }
    }

    private class MSAnimationNode : TreeNode
    {
      public MSAnimation Animation;

      public MSAnimationNode(MSAnimation pAnimation)
      {
        this.Animation = pAnimation;
        this.SelectedImageIndex = this.ImageIndex = 2;
        this.RefreshName();
      }

      public void RefreshName()
      {
        this.Text = string.Join(", ", (IEnumerable<string>) this.Animation.Files);
        if (this.Animation.Chance < 0)
          return;
        this.Text = this.Text + " (" + this.Animation.Chance.ToString() + ")";
      }
    }
  }
}
