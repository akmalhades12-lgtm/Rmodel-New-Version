// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Tabs.GearToRyl
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using RYL_Model_Converter.Entity.Animation;
using RYL_Model_Converter.Entity.FileTypes;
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
  public class GearToRyl : BaseTab
  {
    private Model _attachmentImportOpenModel;
    private GCMDS _attachmentImportOpenGCMDS;
    private SkeletonPart _attachmentImportOpenSkeleton;
    private NewAttachmentSet _attachmentImportEditForm;
    private DeleteAttachment _attachmentImportDeleteForm;
    private bool _vertexesShowing = false;
    private IContainer components = (IContainer) null;
    private TableLayoutPanel tableLayoutPanel15;
    private TableLayoutPanel tableLayoutPanel16;
    private SelectionTreeView treeAttachmentImportTree;
    private Panel panel8;
    private GroupBox grpAttachmentImportPointsSelect;
    private GroupBox grpAttachmentImportMeshUpdate;
    private GroupBox grpAttachmentImportHolders;
    private NumericUpDown numAttachmentImportHandlersRotZ;
    private NumericUpDown numAttachmentImportHandlersRotY;
    private NumericUpDown numAttachmentImportHandlersRotX;
    private Label label9;
    private NumericUpDown numAttachmentImportHandlersPosZ;
    private NumericUpDown numAttachmentImportHandlersPosY;
    private NumericUpDown numAttachmentImportHandlersPosX;
    private Label label8;
    private ComboBox cmbAttachmentImportHandlersSkele;
    private Label label7;
    private ListBox lstAttachmentImportHolders;
    private TableLayoutPanel tableLayoutPanel18;
    private GroupBox groupBox19;
    private FileSelectionPanel lstAttachmentImportOut;
    private GroupBox groupBox22;
    private FileSelectionPanel lstAttachmentImportIn;
    private ContextMenuStrip menuAttachmentImport1;
    private ToolStripMenuItem menuAttachmentImportAdd;
    private ContextMenuStrip menuAttachmentImport2;
    private ToolStripMenuItem menuAttachmentImportChange;
    private ToolStripMenuItem menuAttachmentImportDelete;
    private Button btnRemoveHolder;
    private Button btnAddHolder;
    private Button btnUpdateHolder;
    private Label lblVertex2;
    private Label lblVertex1;
    private Label label2;
    private Label label1;
    private Button btnSelectVert2;
    private Button btnSelectVert1;
    private Button btnSaveMesh;

    public GearToRyl() => this.InitializeComponent();

    public override void AttachToConverter(Converter c)
    {
      base.AttachToConverter(c);
      this.Base.ModelViewer.vertexHandler.VertexSelected += new EventHandler(this.vertexHandler_VertexSelected);
    }

    public override void UpdateRylFolder()
    {
      this.lstAttachmentImportOut.Folder = this.Base.RylModelFolder;
    }

    public override void UpdateStudioExportFolder()
    {
      this.lstAttachmentImportIn.Folder = this.Base.StudioExportFolder;
    }

    public override void SwitchedTo() => this.OpenAttachmentImportModels();

    private void OpenAttachmentImportModels()
    {
      this.Base.ModelViewer.OpenModel(this._attachmentImportOpenModel);
      if (this._attachmentImportOpenGCMDS == null)
        return;
      this.Base.OpenRylModel(this._attachmentImportOpenGCMDS, (IEnumerable<string>) new string[3]
      {
        this._attachmentImportOpenGCMDS.DefaultOutfit,
        "FACE01",
        "HAIR01"
      }, addAsExtra: true);
    }

    private void lstAttachmentImportIn_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      if (this.lstAttachmentImportIn.Selection != null)
        this.Base.OpenColladaModel(Path.Combine(this.lstAttachmentImportIn.Folder, this.lstAttachmentImportIn.Selection));
      else
        this.Base.ModelViewer.OpenModel((Model) null);
      if (this._attachmentImportOpenGCMDS != null)
        this.Base.OpenRylModel(this._attachmentImportOpenGCMDS, (IEnumerable<string>) new string[3]
        {
          this._attachmentImportOpenGCMDS.DefaultOutfit,
          "FACE01",
          "HAIR01"
        }, addAsExtra: true);
      this._attachmentImportOpenModel = this.Base.ModelViewer.model;
      this.UpdateAttachmentImportStatus();
    }

    private void lstAttachmentImportOut_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      if (this.lstAttachmentImportOut.Selection == null)
      {
        this._attachmentImportOpenGCMDS = (GCMDS) null;
        this._attachmentImportOpenSkeleton = (SkeletonPart) null;
        this.Base.OpenRylModel((GCMDS) null, addAsExtra: true);
      }
      else
      {
        this._attachmentImportOpenGCMDS = new GCMDS(Path.Combine(this.lstAttachmentImportOut.Folder, this.lstAttachmentImportOut.Selection), CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
        this._attachmentImportOpenSkeleton = SkeletonKeyData.Load(Path.Combine(this.lstAttachmentImportOut.Folder, this._attachmentImportOpenGCMDS.SkeletonKey), CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.SkeyCrypto));
        this._attachmentImportOpenSkeleton.SetBonePositions();
        this.Base.OpenRylModel(this._attachmentImportOpenGCMDS, (IEnumerable<string>) new string[3]
        {
          this._attachmentImportOpenGCMDS.DefaultOutfit,
          "FACE01",
          "HAIR01"
        }, addAsExtra: true);
      }
      this.AttachmentImportPopulateTree();
      this.UpdateAttachmentImportStatus();
      this.OpenAttachmentImportHandlers();
    }

    private void AttachmentImportPopulateTree()
    {
      this.AttachmentPopulateTree((TreeView) this.treeAttachmentImportTree, this._attachmentImportOpenGCMDS, true);
    }

    private void UpdateAttachmentImportStatus()
    {
      this.grpAttachmentImportPointsSelect.Enabled = this._attachmentImportOpenModel != null;
      this.grpAttachmentImportMeshUpdate.Enabled = this._attachmentImportOpenModel != null && this._attachmentImportOpenGCMDS != null && this.treeAttachmentImportTree.SelectedNode is GearToRyl.AttachmentSetNode && (this.treeAttachmentImportTree.SelectedNode as GearToRyl.AttachmentSetNode).Set != null;
      this.treeAttachmentImportTree.Enabled = this._attachmentImportOpenGCMDS != null && this._attachmentImportOpenModel != null;
      this.grpAttachmentImportHolders.Enabled = this.treeAttachmentImportTree.Enabled && this.treeAttachmentImportTree.SelectedNode is GearToRyl.AttachmentSetNode;
      this.StopAttachmentImportVertSelection();
    }

    private void OpenAttachmentsetEditor(AttachmentSet change = null)
    {
      this._attachmentImportEditForm = new NewAttachmentSet((Form) this.Base);
      this._attachmentImportEditForm.Save += new Func<NewAttachmentSet, bool>(this.AttachmentsetEditorSave);
      this._attachmentImportEditForm.ModelName = Path.GetFileNameWithoutExtension(this.lstAttachmentImportOut.Selection);
      this._attachmentImportEditForm.AttachmentsFolder = this.Base.RylAttachmentMeshFolder;
      this._attachmentImportEditForm.TextureFolder = this.Base.RylModelTexturesFolder;
      this._attachmentImportEditForm.Changing = change;
      if (change == null)
        this._attachmentImportEditForm.Select((string) null, (string) null, (string) null, (string) null, 0);
      else
        this._attachmentImportEditForm.Select(change.Name, change.Mesh, change.Texture, change.BumpTexture, change.Type);
      this._attachmentImportEditForm.Show();
    }

    private void OpenAttachmentDelEditor(AttachmentSet set)
    {
      this._attachmentImportDeleteForm = new DeleteAttachment((Form) this.Base);
      this._attachmentImportDeleteForm.Save += new Func<DeleteAttachment, bool>(this._attachmentImportDeleteForm_Save);
      this._attachmentImportDeleteForm.Set = set;
      this._attachmentImportDeleteForm.MeshAvailable = !string.IsNullOrEmpty(set.Mesh) && File.Exists(Path.Combine(this.Base.RylAttachmentMeshFolder, set.Mesh));
      this._attachmentImportDeleteForm.TextureAvailable = !string.IsNullOrEmpty(set.Texture) && File.Exists(Path.Combine(this.Base.RylModelTexturesFolder, set.Texture));
      this._attachmentImportDeleteForm.BumpmapAvailable = !string.IsNullOrEmpty(set.BumpTexture) && File.Exists(Path.Combine(this.Base.RylModelTexturesFolder, set.BumpTexture));
      this._attachmentImportDeleteForm.Show();
    }

    private bool _attachmentImportDeleteForm_Save(DeleteAttachment arg)
    {
      DeleteAttachment importDeleteForm = this._attachmentImportDeleteForm;
      this._attachmentImportOpenGCMDS.AttachmentSets.Remove(importDeleteForm.Set);
      this.treeAttachmentImportTree.SelectedNode = this.treeAttachmentImportTree.SelectedNode.NextNode;
      try
      {
        if (importDeleteForm.DelMesh)
          File.Delete(Path.Combine(this.Base.RylAttachmentMeshFolder, importDeleteForm.Set.Mesh));
        if (importDeleteForm.DelTexture)
          File.Delete(Path.Combine(this.Base.RylModelTexturesFolder, importDeleteForm.Set.Texture));
        if (importDeleteForm.DelBumpmap)
          File.Delete(Path.Combine(this.Base.RylModelTexturesFolder, importDeleteForm.Set.BumpTexture));
        this._attachmentImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
        this.AttachmentImportPopulateTree();
        return true;
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
        return false;
      }
    }

    private bool AttachmentsetEditorSave(NewAttachmentSet sender)
    {
      NewAttachmentSet attachmentImportEditForm = this._attachmentImportEditForm;
      string caption = attachmentImportEditForm.Changing != null ? "Cannot change attachment set" : "Cannot add new attachment set";
      AttachmentSet changing = attachmentImportEditForm.Changing;
      if (changing == null)
      {
        changing = new AttachmentSet();
        this._attachmentImportOpenGCMDS.AttachmentSets.Add(changing);
      }
      if (string.IsNullOrWhiteSpace(attachmentImportEditForm.SetName))
      {
        int num = (int) MessageBox.Show((IWin32Window) this, "Set name not specified", caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        return false;
      }
      if (string.IsNullOrWhiteSpace(attachmentImportEditForm.SetTexName))
      {
        int num = (int) MessageBox.Show((IWin32Window) this, "Texture name not specified", caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        return false;
      }
      if (string.IsNullOrWhiteSpace(attachmentImportEditForm.SetMeshName))
      {
        int num = (int) MessageBox.Show((IWin32Window) this, "Mesh name not specified", caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        return false;
      }
      changing.Name = attachmentImportEditForm.SetName;
      changing.Texture = attachmentImportEditForm.SetTexName;
      changing.Mesh = attachmentImportEditForm.SetMeshName;
      changing.BumpTexture = attachmentImportEditForm.SetBumpName;
      changing.Type = attachmentImportEditForm.SetType;
      try
      {
        this._attachmentImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
        this.AttachmentImportPopulateTree();
        if (attachmentImportEditForm.Changing == null)
        {
          TreeNode node = (TreeNode) this.treeAttachmentImportTree.FindNode<GearToRyl.AttachmentSetNode>((Func<GearToRyl.AttachmentSetNode, bool>) (n => n.Set == changing));
          this.treeAttachmentImportTree.SelectedNode = node;
          node.EnsureVisible();
        }
        return true;
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
        return false;
      }
    }

    private void treeAttachmentImportTree_NodeMouseClick(
      object sender,
      TreeNodeMouseClickEventArgs e)
    {
      if (e.Button != MouseButtons.Right)
        return;
      this.treeAttachmentImportTree.SelectedNode = e.Node;
    }

    private void menuAttachmentImportAdd_Click(object sender, EventArgs e)
    {
      this.OpenAttachmentsetEditor();
    }

    private void menuAttachmentImportChange_Click(object sender, EventArgs e)
    {
      this.OpenAttachmentsetEditor((this.treeAttachmentImportTree.SelectedNode as GearToRyl.AttachmentSetNode).Set);
    }

    private void menuAttachmentImportDelete_Click(object sender, EventArgs e)
    {
      this.OpenAttachmentDelEditor((this.treeAttachmentImportTree.SelectedNode as GearToRyl.AttachmentSetNode).Set);
    }

    private void vertexHandler_VertexSelected(object sender, EventArgs e)
    {
      this.UpdateAttachmentImportSelectedPoints();
    }

    protected void UpdateAttachmentImportSelectedPoints()
    {
      if (this._attachmentImportOpenModel == null)
        return;
      if (this._attachmentImportOpenModel.Marker1.HasValue)
        this.lblVertex1.Text = this._attachmentImportOpenModel.Marker1.ToString();
      else
        this.lblVertex1.Text = "-";
      if (this._attachmentImportOpenModel.Marker2.HasValue)
        this.lblVertex2.Text = this._attachmentImportOpenModel.Marker2.ToString();
      else
        this.lblVertex2.Text = "-";
      this.StopAttachmentImportVertSelection();
    }

    private void btnSelectVert1_Click(object sender, EventArgs e)
    {
      int? enableSelecting = this.Base.ModelViewer.vertexHandler.EnableSelecting;
      if (enableSelecting.HasValue)
        this.StopAttachmentImportVertSelection();
      int? nullable = enableSelecting;
      int num = 1;
      if (nullable.GetValueOrDefault() == num & nullable.HasValue)
        return;
      this._vertexesShowing = this.Base.ModelViewer.Vertexes;
      this.Base.ModelViewer.Vertexes = true;
      this.Base.ModelViewer.vertexHandler.EnableSelecting = new int?(1);
      this.btnSelectVert1.Text = "Cancel";
    }

    private void btnSelectVert2_Click(object sender, EventArgs e)
    {
      int? enableSelecting = this.Base.ModelViewer.vertexHandler.EnableSelecting;
      if (enableSelecting.HasValue)
        this.StopAttachmentImportVertSelection();
      int? nullable = enableSelecting;
      int num = 2;
      if (nullable.GetValueOrDefault() == num & nullable.HasValue)
        return;
      this._vertexesShowing = this.Base.ModelViewer.Vertexes;
      this.Base.ModelViewer.Vertexes = true;
      this.Base.ModelViewer.vertexHandler.EnableSelecting = new int?(2);
      this.btnSelectVert2.Text = "Cancel";
    }

    private void StopAttachmentImportVertSelection()
    {
      if (!this.Base.ModelViewer.vertexHandler.EnableSelecting.HasValue)
        return;
      this.Base.ModelViewer.vertexHandler.EnableSelecting = new int?();
      this.btnSelectVert1.Text = this.btnSelectVert2.Text = "Select";
      this.Base.ModelViewer.Vertexes = this._vertexesShowing;
    }

    private void btnSaveMesh_Click(object sender, EventArgs e)
    {
      AttachmentMesh attachmentMesh1 = new AttachmentMesh();
      attachmentMesh1.Model = this._attachmentImportOpenModel;
      AttachmentMesh attachmentMesh2 = attachmentMesh1;
      try
      {
        string filename = Path.Combine(this.Base.RylAttachmentMeshFolder, (this.treeAttachmentImportTree.SelectedNode as GearToRyl.AttachmentSetNode).Set.Mesh);
        attachmentMesh2.Save(filename);
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
      }
    }

    private void treeAttachmentImportTree_AfterSelect(object sender, TreeViewEventArgs e)
    {
      this.OpenAttachmentImportHandlers();
      this.UpdateAttachmentImportSelectedPoints();
    }

    private void OpenAttachmentImportHandlers()
    {
      int selectedIndex = this.lstAttachmentImportHolders.SelectedIndex;
      this.lstAttachmentImportHolders.SuspendLayout();
      this.lstAttachmentImportHolders.Items.Clear();
      this.cmbAttachmentImportHandlersSkele.Items.Clear();
      if (this.treeAttachmentImportTree.SelectedNode is GearToRyl.AttachmentSetNode selectedNode)
      {
        this.cmbAttachmentImportHandlersSkele.Items.AddRange((object[]) this._attachmentImportOpenGCMDS.SkeletonParts.Select<KeyValuePair<string, int>, string>((Func<KeyValuePair<string, int>, string>) (x => x.Key)).ToArray<string>());
        this.lstAttachmentImportHolders.Items.AddRange((object[]) selectedNode.Set.Holders.ToArray());
        if (this.lstAttachmentImportHolders.Items.Count > selectedIndex)
          this.lstAttachmentImportHolders.SelectedIndex = selectedIndex;
      }
      this.lstAttachmentImportHolders.ResumeLayout();
      this.EditAttachmentImportHandler();
      this.UpdateAttachmentImportStatus();
    }

    private void EditAttachmentImportHandler()
    {
      int selectedIndex = this.lstAttachmentImportHolders.SelectedIndex;
      if (selectedIndex < 0)
      {
        this.cmbAttachmentImportHandlersSkele.SelectedIndex = -1;
        this.numAttachmentImportHandlersPosX.Value = 0M;
        this.numAttachmentImportHandlersPosY.Value = 0M;
        this.numAttachmentImportHandlersPosZ.Value = 0M;
        this.numAttachmentImportHandlersRotX.Value = 0M;
        this.numAttachmentImportHandlersRotY.Value = 0M;
        this.numAttachmentImportHandlersRotZ.Value = 0M;
      }
      else
      {
        AttachmentHolder holder = (this.treeAttachmentImportTree.SelectedNode as GearToRyl.AttachmentSetNode).Set.Holders[selectedIndex];
        this.cmbAttachmentImportHandlersSkele.SelectedItem = (object) holder.Skeleton;
        this.numAttachmentImportHandlersPosX.Value = (Decimal) holder.Position.X;
        this.numAttachmentImportHandlersPosY.Value = (Decimal) holder.Position.Y;
        this.numAttachmentImportHandlersPosZ.Value = (Decimal) holder.Position.Z;
        Vector3 degrees = holder.Rotation.ToEulerDirect().RadiansToDegrees();
        this.numAttachmentImportHandlersRotX.Value = (Decimal) degrees.X;
        this.numAttachmentImportHandlersRotY.Value = (Decimal) degrees.Y;
        this.numAttachmentImportHandlersRotZ.Value = (Decimal) degrees.Z;
        this.UpdateAttachmentPlacementFromManualInput();
      }
      this.cmbAttachmentImportHandlersSkele.Enabled = this.numAttachmentImportHandlersPosX.Enabled = this.numAttachmentImportHandlersPosY.Enabled = this.numAttachmentImportHandlersPosZ.Enabled = this.numAttachmentImportHandlersRotX.Enabled = this.numAttachmentImportHandlersRotY.Enabled = this.numAttachmentImportHandlersRotZ.Enabled = this.btnRemoveHolder.Enabled = this.btnUpdateHolder.Enabled = selectedIndex >= 0;
      this.StopAttachmentImportVertSelection();
    }

    private void UpdateAttachmentModelPosition(Quaternion rot, Vector3 pos)
    {
      Matrix matrix = Matrix.CreateFromQuaternion(rot) * Matrix.CreateTranslation(pos);
      if (!string.IsNullOrEmpty((string) this.cmbAttachmentImportHandlersSkele.SelectedItem) && this._attachmentImportOpenGCMDS.SkeletonParts.ContainsKey((string) this.cmbAttachmentImportHandlersSkele.SelectedItem))
      {
        int partId = this._attachmentImportOpenGCMDS.SkeletonParts[(string) this.cmbAttachmentImportHandlersSkele.SelectedItem];
        SkeletonPart nested = this._attachmentImportOpenSkeleton.FindNested<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts), (Func<SkeletonPart, bool>) (s => s.Id == partId));
        if (nested != null)
          matrix *= nested.World;
      }
      this._attachmentImportOpenModel.World = matrix;
    }

    private void lstAttachmentImportHolders_SelectedIndexChanged(object sender, EventArgs e)
    {
      this.EditAttachmentImportHandler();
    }

    private void UpdateAttachmentPlacementFromManualInput()
    {
      Vector3 pos = new Vector3((float) this.numAttachmentImportHandlersPosX.Value, (float) this.numAttachmentImportHandlersPosY.Value, (float) this.numAttachmentImportHandlersPosZ.Value);
      this.UpdateAttachmentModelPosition(new Vector3((float) this.numAttachmentImportHandlersRotX.Value, (float) this.numAttachmentImportHandlersRotY.Value, (float) this.numAttachmentImportHandlersRotZ.Value).DegreesToRadians().ToQuaternionDirect(), pos);
    }

    private void btnAddHolder_Click(object sender, EventArgs e)
    {
      GearToRyl.AttachmentSetNode selectedNode = this.treeAttachmentImportTree.SelectedNode as GearToRyl.AttachmentSetNode;
      selectedNode.Set.Holders.Add(new AttachmentHolder());
      this.OpenAttachmentImportHandlers();
      this.lstAttachmentImportHolders.SelectedIndex = selectedNode.Set.Holders.Count - 1;
    }

    private void btnRemoveHolder_Click(object sender, EventArgs e)
    {
      (this.treeAttachmentImportTree.SelectedNode as GearToRyl.AttachmentSetNode).Set.Holders.RemoveAt(this.lstAttachmentImportHolders.SelectedIndex);
      this._attachmentImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
      this.OpenAttachmentImportHandlers();
    }

    private void btnUpdateHolder_Click(object sender, EventArgs e)
    {
      if (this.cmbAttachmentImportHandlersSkele.SelectedIndex < 0)
      {
        int num = (int) MessageBox.Show((IWin32Window) this, "Skeleton joint not set", "Attachment set holder list", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
      }
      else
      {
        Vector3 vector3 = new Vector3((float) this.numAttachmentImportHandlersPosX.Value, (float) this.numAttachmentImportHandlersPosY.Value, (float) this.numAttachmentImportHandlersPosZ.Value);
        Quaternion quaternionDirect = new Vector3((float) this.numAttachmentImportHandlersRotX.Value, (float) this.numAttachmentImportHandlersRotY.Value, (float) this.numAttachmentImportHandlersRotZ.Value).DegreesToRadians().ToQuaternionDirect();
        AttachmentHolder holder = (this.treeAttachmentImportTree.SelectedNode as GearToRyl.AttachmentSetNode).Set.Holders[this.lstAttachmentImportHolders.SelectedIndex];
        holder.Position = vector3;
        holder.Rotation = quaternionDirect;
        holder.Skeleton = (string) this.cmbAttachmentImportHandlersSkele.SelectedItem;
        this._attachmentImportOpenGCMDS.Save(CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
        this.OpenAttachmentImportHandlers();
      }
    }

    private void numAttachmentImportHandlersRotX_ValueChanged(object sender, EventArgs e)
    {
      this.UpdateAttachmentPlacementFromManualInput();
    }

    private void numAttachmentImportHandlersRotY_ValueChanged(object sender, EventArgs e)
    {
      this.UpdateAttachmentPlacementFromManualInput();
    }

    private void numAttachmentImportHandlersRotZ_ValueChanged(object sender, EventArgs e)
    {
      this.UpdateAttachmentPlacementFromManualInput();
    }

    private void numAttachmentImportHandlersPosX_ValueChanged(object sender, EventArgs e)
    {
      this.UpdateAttachmentPlacementFromManualInput();
    }

    private void numAttachmentImportHandlersPosY_ValueChanged(object sender, EventArgs e)
    {
      this.UpdateAttachmentPlacementFromManualInput();
    }

    private void numAttachmentImportHandlersPosZ_ValueChanged(object sender, EventArgs e)
    {
      this.UpdateAttachmentPlacementFromManualInput();
    }

    private void cmbAttachmentImportHandlersSkele_SelectedIndexChanged(object sender, EventArgs e)
    {
      this.UpdateAttachmentPlacementFromManualInput();
    }

    private void AttachmentPopulateTree(TreeView tree, GCMDS gcmds, bool addMenus)
    {
      GearToRyl.AttachmentSetNode selectedNode = tree.SelectedNode as GearToRyl.AttachmentSetNode;
      GearToRyl.AttachmentSetNode attachmentSetNode = (GearToRyl.AttachmentSetNode) null;
      tree.SuspendLayout();
      tree.Nodes.Clear();
      if (gcmds != null)
      {
        TreeNode treeNode = tree.Nodes.Add("Attachment sets");
        if (addMenus)
          treeNode.ContextMenuStrip = this.menuAttachmentImport1;
        foreach (AttachmentSet attachmentSet in gcmds.AttachmentSets)
        {
          AttachmentSet set = attachmentSet;
          GearToRyl.AttachmentSetNode node = new GearToRyl.AttachmentSetNode(set, gcmds.DefaultAttachmentSets.Where<KeyValuePair<string, AttachmentSet>>((Func<KeyValuePair<string, AttachmentSet>, bool>) (x => x.Value == set)).Select<KeyValuePair<string, AttachmentSet>, string>((Func<KeyValuePair<string, AttachmentSet>, string>) (x => x.Key)).ToArray<string>());
          treeNode.Nodes.Add((TreeNode) node);
          if (addMenus)
            node.ContextMenuStrip = this.menuAttachmentImport2;
          if (selectedNode != null && selectedNode.Set == set)
            attachmentSetNode = node;
        }
        tree.Sort();
        treeNode.Expand();
      }
      tree.ResumeLayout();
      if (attachmentSetNode == null)
        return;
      tree.SelectedNode = (TreeNode) attachmentSetNode;
      attachmentSetNode.EnsureVisible();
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
      this.tableLayoutPanel15 = new TableLayoutPanel();
      this.tableLayoutPanel16 = new TableLayoutPanel();
      this.panel8 = new Panel();
      this.grpAttachmentImportPointsSelect = new GroupBox();
      this.lblVertex2 = new Label();
      this.lblVertex1 = new Label();
      this.label2 = new Label();
      this.label1 = new Label();
      this.btnSelectVert2 = new Button();
      this.btnSelectVert1 = new Button();
      this.grpAttachmentImportMeshUpdate = new GroupBox();
      this.btnSaveMesh = new Button();
      this.grpAttachmentImportHolders = new GroupBox();
      this.btnUpdateHolder = new Button();
      this.btnRemoveHolder = new Button();
      this.btnAddHolder = new Button();
      this.numAttachmentImportHandlersRotZ = new NumericUpDown();
      this.numAttachmentImportHandlersRotY = new NumericUpDown();
      this.numAttachmentImportHandlersRotX = new NumericUpDown();
      this.label9 = new Label();
      this.numAttachmentImportHandlersPosZ = new NumericUpDown();
      this.numAttachmentImportHandlersPosY = new NumericUpDown();
      this.numAttachmentImportHandlersPosX = new NumericUpDown();
      this.label8 = new Label();
      this.cmbAttachmentImportHandlersSkele = new ComboBox();
      this.label7 = new Label();
      this.lstAttachmentImportHolders = new ListBox();
      this.tableLayoutPanel18 = new TableLayoutPanel();
      this.groupBox19 = new GroupBox();
      this.treeAttachmentImportTree = new SelectionTreeView();
      this.lstAttachmentImportOut = new FileSelectionPanel();
      this.groupBox22 = new GroupBox();
      this.lstAttachmentImportIn = new FileSelectionPanel();
      this.menuAttachmentImport1 = new ContextMenuStrip(this.components);
      this.menuAttachmentImportAdd = new ToolStripMenuItem();
      this.menuAttachmentImport2 = new ContextMenuStrip(this.components);
      this.menuAttachmentImportChange = new ToolStripMenuItem();
      this.menuAttachmentImportDelete = new ToolStripMenuItem();
      this.tableLayoutPanel15.SuspendLayout();
      this.tableLayoutPanel16.SuspendLayout();
      this.panel8.SuspendLayout();
      this.grpAttachmentImportPointsSelect.SuspendLayout();
      this.grpAttachmentImportMeshUpdate.SuspendLayout();
      this.grpAttachmentImportHolders.SuspendLayout();
      this.numAttachmentImportHandlersRotZ.BeginInit();
      this.numAttachmentImportHandlersRotY.BeginInit();
      this.numAttachmentImportHandlersRotX.BeginInit();
      this.numAttachmentImportHandlersPosZ.BeginInit();
      this.numAttachmentImportHandlersPosY.BeginInit();
      this.numAttachmentImportHandlersPosX.BeginInit();
      this.tableLayoutPanel18.SuspendLayout();
      this.groupBox19.SuspendLayout();
      this.groupBox22.SuspendLayout();
      this.menuAttachmentImport1.SuspendLayout();
      this.menuAttachmentImport2.SuspendLayout();
      this.SuspendLayout();
      this.tableLayoutPanel15.ColumnCount = 1;
      this.tableLayoutPanel15.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
      this.tableLayoutPanel15.Controls.Add((Control) this.tableLayoutPanel16, 0, 1);
      this.tableLayoutPanel15.Controls.Add((Control) this.tableLayoutPanel18, 0, 0);
      this.tableLayoutPanel15.Dock = DockStyle.Fill;
      this.tableLayoutPanel15.Location = new System.Drawing.Point(0, 0);
      this.tableLayoutPanel15.Name = "tableLayoutPanel15";
      this.tableLayoutPanel15.RowCount = 2;
      this.tableLayoutPanel15.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
      this.tableLayoutPanel15.RowStyles.Add(new RowStyle(SizeType.Absolute, 220f));
      this.tableLayoutPanel15.Size = new Size(697, 690);
      this.tableLayoutPanel15.TabIndex = 2;
      this.tableLayoutPanel16.ColumnCount = 2;
      this.tableLayoutPanel16.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel16.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel16.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20f));
      this.tableLayoutPanel16.Controls.Add((Control) this.panel8, 1, 0);
      this.tableLayoutPanel16.Controls.Add((Control) this.grpAttachmentImportHolders, 0, 0);
      this.tableLayoutPanel16.Dock = DockStyle.Fill;
      this.tableLayoutPanel16.Location = new System.Drawing.Point(3, 193);
      this.tableLayoutPanel16.Name = "tableLayoutPanel16";
      this.tableLayoutPanel16.RowCount = 1;
      this.tableLayoutPanel16.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
      this.tableLayoutPanel16.Size = new Size(691, 494);
      this.tableLayoutPanel16.TabIndex = 3;
      this.panel8.Controls.Add((Control) this.grpAttachmentImportPointsSelect);
      this.panel8.Controls.Add((Control) this.grpAttachmentImportMeshUpdate);
      this.panel8.Dock = DockStyle.Fill;
      this.panel8.Location = new System.Drawing.Point(345, 0);
      this.panel8.Margin = new Padding(0);
      this.panel8.Name = "panel8";
      this.panel8.Size = new Size(346, 494);
      this.panel8.TabIndex = 17;
      this.grpAttachmentImportPointsSelect.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.grpAttachmentImportPointsSelect.Controls.Add((Control) this.lblVertex2);
      this.grpAttachmentImportPointsSelect.Controls.Add((Control) this.lblVertex1);
      this.grpAttachmentImportPointsSelect.Controls.Add((Control) this.label2);
      this.grpAttachmentImportPointsSelect.Controls.Add((Control) this.label1);
      this.grpAttachmentImportPointsSelect.Controls.Add((Control) this.btnSelectVert2);
      this.grpAttachmentImportPointsSelect.Controls.Add((Control) this.btnSelectVert1);
      this.grpAttachmentImportPointsSelect.Enabled = false;
      this.grpAttachmentImportPointsSelect.Location = new System.Drawing.Point(3, 3);
      this.grpAttachmentImportPointsSelect.Name = "grpAttachmentImportPointsSelect";
      this.grpAttachmentImportPointsSelect.Size = new Size(340, 85);
      this.grpAttachmentImportPointsSelect.TabIndex = 17;
      this.grpAttachmentImportPointsSelect.TabStop = false;
      this.grpAttachmentImportPointsSelect.Text = "Glow line";
      this.lblVertex2.AutoSize = true;
      this.lblVertex2.Location = new System.Drawing.Point(71, 50);
      this.lblVertex2.Name = "lblVertex2";
      this.lblVertex2.Size = new Size(13, 13);
      this.lblVertex2.TabIndex = 24;
      this.lblVertex2.Text = "0";
      this.lblVertex1.AutoSize = true;
      this.lblVertex1.Location = new System.Drawing.Point(71, 23);
      this.lblVertex1.Name = "lblVertex1";
      this.lblVertex1.Size = new Size(13, 13);
      this.lblVertex1.TabIndex = 23;
      this.lblVertex1.Text = "0";
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(16, 50);
      this.label2.Name = "label2";
      this.label2.Size = new Size(49, 13);
      this.label2.TabIndex = 22;
      this.label2.Text = "Vertex 2:";
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(16, 23);
      this.label1.Name = "label1";
      this.label1.Size = new Size(49, 13);
      this.label1.TabIndex = 21;
      this.label1.Text = "Vertex 1:";
      this.btnSelectVert2.Location = new System.Drawing.Point(108, 46);
      this.btnSelectVert2.Name = "btnSelectVert2";
      this.btnSelectVert2.Size = new Size(75, 21);
      this.btnSelectVert2.TabIndex = 20;
      this.btnSelectVert2.Text = "Select";
      this.btnSelectVert2.UseVisualStyleBackColor = true;
      this.btnSelectVert2.Click += new EventHandler(this.btnSelectVert2_Click);
      this.btnSelectVert1.Location = new System.Drawing.Point(108, 19);
      this.btnSelectVert1.Name = "btnSelectVert1";
      this.btnSelectVert1.Size = new Size(75, 21);
      this.btnSelectVert1.TabIndex = 19;
      this.btnSelectVert1.Text = "Select";
      this.btnSelectVert1.UseVisualStyleBackColor = true;
      this.btnSelectVert1.Click += new EventHandler(this.btnSelectVert1_Click);
      this.grpAttachmentImportMeshUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.grpAttachmentImportMeshUpdate.Controls.Add((Control) this.btnSaveMesh);
      this.grpAttachmentImportMeshUpdate.Enabled = false;
      this.grpAttachmentImportMeshUpdate.Location = new System.Drawing.Point(3, 94);
      this.grpAttachmentImportMeshUpdate.Name = "grpAttachmentImportMeshUpdate";
      this.grpAttachmentImportMeshUpdate.Size = new Size(340, 53);
      this.grpAttachmentImportMeshUpdate.TabIndex = 16;
      this.grpAttachmentImportMeshUpdate.TabStop = false;
      this.grpAttachmentImportMeshUpdate.Text = "Mesh";
      this.btnSaveMesh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnSaveMesh.Location = new System.Drawing.Point(259, 19);
      this.btnSaveMesh.Name = "btnSaveMesh";
      this.btnSaveMesh.Size = new Size(75, 21);
      this.btnSaveMesh.TabIndex = 18;
      this.btnSaveMesh.Text = "Import";
      this.btnSaveMesh.UseVisualStyleBackColor = true;
      this.btnSaveMesh.Click += new EventHandler(this.btnSaveMesh_Click);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.btnUpdateHolder);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.btnRemoveHolder);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.btnAddHolder);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.numAttachmentImportHandlersRotZ);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.numAttachmentImportHandlersRotY);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.numAttachmentImportHandlersRotX);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.label9);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.numAttachmentImportHandlersPosZ);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.numAttachmentImportHandlersPosY);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.numAttachmentImportHandlersPosX);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.label8);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.cmbAttachmentImportHandlersSkele);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.label7);
      this.grpAttachmentImportHolders.Controls.Add((Control) this.lstAttachmentImportHolders);
      this.grpAttachmentImportHolders.Dock = DockStyle.Fill;
      this.grpAttachmentImportHolders.Enabled = false;
      this.grpAttachmentImportHolders.Location = new System.Drawing.Point(3, 3);
      this.grpAttachmentImportHolders.Name = "grpAttachmentImportHolders";
      this.grpAttachmentImportHolders.Size = new Size(339, 488);
      this.grpAttachmentImportHolders.TabIndex = 19;
      this.grpAttachmentImportHolders.TabStop = false;
      this.grpAttachmentImportHolders.Text = "Holder list";
      this.btnUpdateHolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnUpdateHolder.Location = new System.Drawing.Point(258, 166);
      this.btnUpdateHolder.Name = "btnUpdateHolder";
      this.btnUpdateHolder.Size = new Size(75, 21);
      this.btnUpdateHolder.TabIndex = 17;
      this.btnUpdateHolder.Text = "Update";
      this.btnUpdateHolder.UseVisualStyleBackColor = true;
      this.btnUpdateHolder.Click += new EventHandler(this.btnUpdateHolder_Click);
      this.btnRemoveHolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnRemoveHolder.Location = new System.Drawing.Point(258, 46);
      this.btnRemoveHolder.Name = "btnRemoveHolder";
      this.btnRemoveHolder.Size = new Size(75, 21);
      this.btnRemoveHolder.TabIndex = 16;
      this.btnRemoveHolder.Text = "Remove";
      this.btnRemoveHolder.UseVisualStyleBackColor = true;
      this.btnRemoveHolder.Click += new EventHandler(this.btnRemoveHolder_Click);
      this.btnAddHolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnAddHolder.Location = new System.Drawing.Point(258, 19);
      this.btnAddHolder.Name = "btnAddHolder";
      this.btnAddHolder.Size = new Size(75, 21);
      this.btnAddHolder.TabIndex = 15;
      this.btnAddHolder.Text = "Add";
      this.btnAddHolder.UseVisualStyleBackColor = true;
      this.btnAddHolder.Click += new EventHandler(this.btnAddHolder_Click);
      this.numAttachmentImportHandlersRotZ.DecimalPlaces = 3;
      this.numAttachmentImportHandlersRotZ.Location = new System.Drawing.Point(203, 140);
      this.numAttachmentImportHandlersRotZ.Maximum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        0
      });
      this.numAttachmentImportHandlersRotZ.Minimum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        int.MinValue
      });
      this.numAttachmentImportHandlersRotZ.Name = "numAttachmentImportHandlersRotZ";
      this.numAttachmentImportHandlersRotZ.Size = new Size(66, 20);
      this.numAttachmentImportHandlersRotZ.TabIndex = 13;
      this.numAttachmentImportHandlersRotZ.ValueChanged += new EventHandler(this.numAttachmentImportHandlersRotZ_ValueChanged);
      this.numAttachmentImportHandlersRotY.DecimalPlaces = 3;
      this.numAttachmentImportHandlersRotY.Location = new System.Drawing.Point(131, 140);
      this.numAttachmentImportHandlersRotY.Maximum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        0
      });
      this.numAttachmentImportHandlersRotY.Minimum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        int.MinValue
      });
      this.numAttachmentImportHandlersRotY.Name = "numAttachmentImportHandlersRotY";
      this.numAttachmentImportHandlersRotY.Size = new Size(66, 20);
      this.numAttachmentImportHandlersRotY.TabIndex = 12;
      this.numAttachmentImportHandlersRotY.ValueChanged += new EventHandler(this.numAttachmentImportHandlersRotY_ValueChanged);
      this.numAttachmentImportHandlersRotX.DecimalPlaces = 3;
      this.numAttachmentImportHandlersRotX.Location = new System.Drawing.Point(59, 140);
      this.numAttachmentImportHandlersRotX.Maximum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        0
      });
      this.numAttachmentImportHandlersRotX.Minimum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        int.MinValue
      });
      this.numAttachmentImportHandlersRotX.Name = "numAttachmentImportHandlersRotX";
      this.numAttachmentImportHandlersRotX.Size = new Size(66, 20);
      this.numAttachmentImportHandlersRotX.TabIndex = 11;
      this.numAttachmentImportHandlersRotX.ValueChanged += new EventHandler(this.numAttachmentImportHandlersRotX_ValueChanged);
      this.label9.AutoSize = true;
      this.label9.Location = new System.Drawing.Point(9, 142);
      this.label9.Name = "label9";
      this.label9.Size = new Size(47, 13);
      this.label9.TabIndex = 10;
      this.label9.Text = "Rotation";
      this.numAttachmentImportHandlersPosZ.DecimalPlaces = 3;
      this.numAttachmentImportHandlersPosZ.Location = new System.Drawing.Point(203, 114);
      this.numAttachmentImportHandlersPosZ.Maximum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        0
      });
      this.numAttachmentImportHandlersPosZ.Minimum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        int.MinValue
      });
      this.numAttachmentImportHandlersPosZ.Name = "numAttachmentImportHandlersPosZ";
      this.numAttachmentImportHandlersPosZ.Size = new Size(66, 20);
      this.numAttachmentImportHandlersPosZ.TabIndex = 9;
      this.numAttachmentImportHandlersPosZ.ValueChanged += new EventHandler(this.numAttachmentImportHandlersPosZ_ValueChanged);
      this.numAttachmentImportHandlersPosY.DecimalPlaces = 3;
      this.numAttachmentImportHandlersPosY.Location = new System.Drawing.Point(131, 114);
      this.numAttachmentImportHandlersPosY.Maximum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        0
      });
      this.numAttachmentImportHandlersPosY.Minimum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        int.MinValue
      });
      this.numAttachmentImportHandlersPosY.Name = "numAttachmentImportHandlersPosY";
      this.numAttachmentImportHandlersPosY.Size = new Size(66, 20);
      this.numAttachmentImportHandlersPosY.TabIndex = 8;
      this.numAttachmentImportHandlersPosY.ValueChanged += new EventHandler(this.numAttachmentImportHandlersPosY_ValueChanged);
      this.numAttachmentImportHandlersPosX.DecimalPlaces = 3;
      this.numAttachmentImportHandlersPosX.Location = new System.Drawing.Point(59, 114);
      this.numAttachmentImportHandlersPosX.Maximum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        0
      });
      this.numAttachmentImportHandlersPosX.Minimum = new Decimal(new int[4]
      {
        9999999,
        0,
        0,
        int.MinValue
      });
      this.numAttachmentImportHandlersPosX.Name = "numAttachmentImportHandlersPosX";
      this.numAttachmentImportHandlersPosX.Size = new Size(66, 20);
      this.numAttachmentImportHandlersPosX.TabIndex = 7;
      this.numAttachmentImportHandlersPosX.ValueChanged += new EventHandler(this.numAttachmentImportHandlersPosX_ValueChanged);
      this.label8.AutoSize = true;
      this.label8.Location = new System.Drawing.Point(9, 116);
      this.label8.Name = "label8";
      this.label8.Size = new Size(44, 13);
      this.label8.TabIndex = 6;
      this.label8.Text = "Position";
      this.cmbAttachmentImportHandlersSkele.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbAttachmentImportHandlersSkele.FormattingEnabled = true;
      this.cmbAttachmentImportHandlersSkele.Location = new System.Drawing.Point(85, 87);
      this.cmbAttachmentImportHandlersSkele.Name = "cmbAttachmentImportHandlersSkele";
      this.cmbAttachmentImportHandlersSkele.Size = new Size(184, 21);
      this.cmbAttachmentImportHandlersSkele.TabIndex = 5;
      this.cmbAttachmentImportHandlersSkele.SelectedIndexChanged += new EventHandler(this.cmbAttachmentImportHandlersSkele_SelectedIndexChanged);
      this.label7.AutoSize = true;
      this.label7.Location = new System.Drawing.Point(9, 90);
      this.label7.Name = "label7";
      this.label7.Size = new Size(71, 13);
      this.label7.TabIndex = 4;
      this.label7.Text = "Skeleton joint";
      this.lstAttachmentImportHolders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.lstAttachmentImportHolders.FormattingEnabled = true;
      this.lstAttachmentImportHolders.Location = new System.Drawing.Point(6, 19);
      this.lstAttachmentImportHolders.Name = "lstAttachmentImportHolders";
      this.lstAttachmentImportHolders.Size = new Size(246, 56);
      this.lstAttachmentImportHolders.TabIndex = 0;
      this.lstAttachmentImportHolders.SelectedIndexChanged += new EventHandler(this.lstAttachmentImportHolders_SelectedIndexChanged);
      this.tableLayoutPanel18.ColumnCount = 2;
      this.tableLayoutPanel18.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel18.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel18.Controls.Add((Control) this.groupBox19, 1, 0);
      this.tableLayoutPanel18.Controls.Add((Control) this.groupBox22, 0, 0);
      this.tableLayoutPanel18.Dock = DockStyle.Fill;
      this.tableLayoutPanel18.Location = new System.Drawing.Point(0, 0);
      this.tableLayoutPanel18.Margin = new Padding(0);
      this.tableLayoutPanel18.Name = "tableLayoutPanel18";
      this.tableLayoutPanel18.RowCount = 1;
      this.tableLayoutPanel18.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
      this.tableLayoutPanel18.Size = new Size(697, 190);
      this.tableLayoutPanel18.TabIndex = 2;
      this.groupBox19.Controls.Add((Control) this.treeAttachmentImportTree);
      this.groupBox19.Controls.Add((Control) this.lstAttachmentImportOut);
      this.groupBox19.Dock = DockStyle.Fill;
      this.groupBox19.Location = new System.Drawing.Point(351, 3);
      this.groupBox19.Name = "groupBox19";
      this.groupBox19.Size = new Size(343, 184);
      this.groupBox19.TabIndex = 2;
      this.groupBox19.TabStop = false;
      this.groupBox19.Text = "RYL";
      this.treeAttachmentImportTree.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.treeAttachmentImportTree.Enabled = false;
      this.treeAttachmentImportTree.Location = new System.Drawing.Point(6, 136);
      this.treeAttachmentImportTree.Name = "treeAttachmentImportTree";
      this.treeAttachmentImportTree.Size = new Size(331, 42);
      this.treeAttachmentImportTree.TabIndex = 18;
      this.treeAttachmentImportTree.AfterSelect += new TreeViewEventHandler(this.treeAttachmentImportTree_AfterSelect);
      this.lstAttachmentImportOut.AllowNew = false;
      this.lstAttachmentImportOut.AllowNone = false;
      this.lstAttachmentImportOut.AllowNoneItem = "<none>";
      this.lstAttachmentImportOut.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.lstAttachmentImportOut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      this.lstAttachmentImportOut.Filter = "/pc_";
      this.lstAttachmentImportOut.Folder = (string) null;
      this.lstAttachmentImportOut.Folders = (string[]) null;
      this.lstAttachmentImportOut.Location = new System.Drawing.Point(3, 16);
      this.lstAttachmentImportOut.Name = "lstAttachmentImportOut";
      this.lstAttachmentImportOut.NewItemExtension = "";
      this.lstAttachmentImportOut.SearchPattern = "*.gcmds";
      this.lstAttachmentImportOut.Size = new Size(337, 114);
      this.lstAttachmentImportOut.TabIndex = 17;
      this.lstAttachmentImportOut.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstAttachmentImportOut_SelectionChanged);
      this.groupBox22.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.groupBox22.Controls.Add((Control) this.lstAttachmentImportIn);
      this.groupBox22.Location = new System.Drawing.Point(3, 3);
      this.groupBox22.Name = "groupBox22";
      this.groupBox22.Size = new Size(342, 184);
      this.groupBox22.TabIndex = 1;
      this.groupBox22.TabStop = false;
      this.groupBox22.Text = "Collada";
      this.lstAttachmentImportIn.AllowNew = false;
      this.lstAttachmentImportIn.AllowNone = true;
      this.lstAttachmentImportIn.AllowNoneItem = "<none>";
      this.lstAttachmentImportIn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.lstAttachmentImportIn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      this.lstAttachmentImportIn.Filter = "";
      this.lstAttachmentImportIn.Folder = (string) null;
      this.lstAttachmentImportIn.Folders = (string[]) null;
      this.lstAttachmentImportIn.Location = new System.Drawing.Point(10, 19);
      this.lstAttachmentImportIn.Name = "lstAttachmentImportIn";
      this.lstAttachmentImportIn.NewItemExtension = (string) null;
      this.lstAttachmentImportIn.SearchPattern = "*.dae";
      this.lstAttachmentImportIn.Size = new Size(326, 159);
      this.lstAttachmentImportIn.TabIndex = 0;
      this.lstAttachmentImportIn.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstAttachmentImportIn_SelectionChanged);
      this.menuAttachmentImport1.Items.AddRange(new ToolStripItem[1]
      {
        (ToolStripItem) this.menuAttachmentImportAdd
      });
      this.menuAttachmentImport1.Name = "menuAttachmentImport1";
      this.menuAttachmentImport1.Size = new Size(128, 26);
      this.menuAttachmentImportAdd.Name = "menuAttachmentImportAdd";
      this.menuAttachmentImportAdd.Size = new Size((int) sbyte.MaxValue, 22);
      this.menuAttachmentImportAdd.Text = "&Add new..";
      this.menuAttachmentImportAdd.Click += new EventHandler(this.menuAttachmentImportAdd_Click);
      this.menuAttachmentImport2.Items.AddRange(new ToolStripItem[2]
      {
        (ToolStripItem) this.menuAttachmentImportChange,
        (ToolStripItem) this.menuAttachmentImportDelete
      });
      this.menuAttachmentImport2.Name = "menuAttachmentImport2";
      this.menuAttachmentImport2.Size = new Size(122, 48);
      this.menuAttachmentImportChange.Name = "menuAttachmentImportChange";
      this.menuAttachmentImportChange.Size = new Size(121, 22);
      this.menuAttachmentImportChange.Text = "&Change..";
      this.menuAttachmentImportChange.Click += new EventHandler(this.menuAttachmentImportChange_Click);
      this.menuAttachmentImportDelete.Name = "menuAttachmentImportDelete";
      this.menuAttachmentImportDelete.Size = new Size(121, 22);
      this.menuAttachmentImportDelete.Text = "&Delete";
      this.menuAttachmentImportDelete.Click += new EventHandler(this.menuAttachmentImportDelete_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Controls.Add((Control) this.tableLayoutPanel15);
      this.Name = nameof (GearToRyl);
      this.Size = new Size(697, 690);
      this.tableLayoutPanel15.ResumeLayout(false);
      this.tableLayoutPanel16.ResumeLayout(false);
      this.panel8.ResumeLayout(false);
      this.grpAttachmentImportPointsSelect.ResumeLayout(false);
      this.grpAttachmentImportPointsSelect.PerformLayout();
      this.grpAttachmentImportMeshUpdate.ResumeLayout(false);
      this.grpAttachmentImportHolders.ResumeLayout(false);
      this.grpAttachmentImportHolders.PerformLayout();
      this.numAttachmentImportHandlersRotZ.EndInit();
      this.numAttachmentImportHandlersRotY.EndInit();
      this.numAttachmentImportHandlersRotX.EndInit();
      this.numAttachmentImportHandlersPosZ.EndInit();
      this.numAttachmentImportHandlersPosY.EndInit();
      this.numAttachmentImportHandlersPosX.EndInit();
      this.tableLayoutPanel18.ResumeLayout(false);
      this.groupBox19.ResumeLayout(false);
      this.groupBox22.ResumeLayout(false);
      this.menuAttachmentImport1.ResumeLayout(false);
      this.menuAttachmentImport2.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    private class AttachmentSetNode : TreeNode, IComparable<GearToRyl.AttachmentSetNode>
    {
      public string[] DefaultSlots;
      public AttachmentSet Set;

      public AttachmentSetNode(AttachmentSet pSet, string[] pDefault = null)
      {
        this.DefaultSlots = pDefault;
        this.Set = pSet;
        this.SelectedImageIndex = this.ImageIndex = 1;
        this.RefreshName();
      }

      public void RefreshName()
      {
        if (this.Set.Name != null && this.Set.Name.Length > 1)
          this.Text = this.Set.Name.Substring(0, 1).ToUpper() + this.Set.Name.Substring(1).ToLower();
        else
          this.Text = this.Set.Name;
        if (this.DefaultSlots == null || this.DefaultSlots.Length == 0)
          return;
        this.Text = this.Text + " (default " + string.Join(", ", ((IEnumerable<string>) this.DefaultSlots).Select<string, string>((Func<string, string>) (x => x.ToLower()))) + ")";
      }

      public int CompareTo(GearToRyl.AttachmentSetNode other) => this.Text.CompareTo(other.Text);
    }
  }
}
