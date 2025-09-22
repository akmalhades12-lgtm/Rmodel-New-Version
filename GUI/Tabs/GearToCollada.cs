// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Tabs.GearToCollada
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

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
  public class GearToCollada : BaseTab
  {
    private Model _attachmentExportOpenModel;
    private IContainer components = (IContainer) null;
    private GroupBox groupBox17;
    private FileSelectionPanel lstAttachmentExportOut;
    private GroupBox groupBox18;
    private SelectionTreeView treeAttachmentExportTree;
    private FileSelectionPanel lstAttachmentExportIn;
    private TableLayoutPanel tableLayoutPanel1;
    private Panel panel1;
    private GroupBox grpAttachmentExportMeshUpdate;
    private Button btnSave;
    private GroupBox grpAttachmentImportPointsSelect;
    private Label lblVertex2;
    private Label lblVertex1;
    private Label label2;
    private Label label1;

    public GearToCollada() => this.InitializeComponent();

    public override void UpdateRylFolder()
    {
      this.lstAttachmentExportIn.Folder = this.Base.RylModelFolder;
    }

    public override void UpdateStudioImportFolder()
    {
      this.lstAttachmentExportOut.Folder = this.Base.StudioImportFolder;
    }

    public override void SwitchedTo()
    {
      if (this._attachmentExportOpenModel != null)
        this.Base.ModelViewer.OpenModel(this._attachmentExportOpenModel);
      else
        this.OpenRYLModel();
    }

    private void OpenRYLModel(GCMDS gcmds = null)
    {
      gcmds = gcmds != null ? gcmds : (string.IsNullOrEmpty(this.lstAttachmentExportIn.Selection) ? (GCMDS) null : new GCMDS(Path.Combine(this.Base.RylModelFolder, this.lstAttachmentExportIn.Selection), CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto)));
      this.Base.OpenRylModel(gcmds, (IEnumerable<string>) new string[3]
      {
        gcmds != null ? gcmds.DefaultOutfit : "",
        "FACE01",
        "HAIR01"
      });
    }

    private void lstAttachmentExportIn_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      try
      {
        GCMDS gcmds = string.IsNullOrEmpty(this.lstAttachmentExportIn.Selection) ? (GCMDS) null : new GCMDS(Path.Combine(this.Base.RylModelFolder, this.lstAttachmentExportIn.Selection), CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
        this.OpenRYLModel(gcmds);
        this.AttachmentPopulateTree((TreeView) this.treeAttachmentExportTree, gcmds);
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
      }
      this._attachmentExportOpenModel = (Model) null;
      this.UpdateAttachmentExportStatus();
    }

    private void AttachmentPopulateTree(TreeView tree, GCMDS gcmds)
    {
      GearToCollada.AttachmentSetNode selectedNode = tree.SelectedNode as GearToCollada.AttachmentSetNode;
      GearToCollada.AttachmentSetNode attachmentSetNode = (GearToCollada.AttachmentSetNode) null;
      tree.SuspendLayout();
      tree.Nodes.Clear();
      if (gcmds != null)
      {
        TreeNode treeNode = tree.Nodes.Add("Attachment sets");
        foreach (AttachmentSet attachmentSet in gcmds.AttachmentSets)
        {
          AttachmentSet set = attachmentSet;
          GearToCollada.AttachmentSetNode node = new GearToCollada.AttachmentSetNode(set, gcmds.DefaultAttachmentSets.Where<KeyValuePair<string, AttachmentSet>>((Func<KeyValuePair<string, AttachmentSet>, bool>) (x => x.Value == set)).Select<KeyValuePair<string, AttachmentSet>, string>((Func<KeyValuePair<string, AttachmentSet>, string>) (x => x.Key)).ToArray<string>());
          treeNode.Nodes.Add((TreeNode) node);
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

    private void treeAttachmentExportTree_AfterSelect(object sender, TreeViewEventArgs e)
    {
      GearToCollada.AttachmentSetNode node = e.Node as GearToCollada.AttachmentSetNode;
      try
      {
        if (node == null)
        {
          this.OpenRYLModel();
          this._attachmentExportOpenModel = (Model) null;
        }
        else
        {
          string filename = Path.Combine(this.Base.RylAttachmentMeshFolder, node.Set.Mesh);
          AttachmentMesh attachmentMesh = new AttachmentMesh();
          attachmentMesh.Load(filename);
          attachmentMesh.Model.TexturesFolder = this.Base.RylModelTexturesFolder;
          ModelPiece modelPiece = attachmentMesh.Model.Parts.Single<ModelPiece>();
          modelPiece.Texture = node.Set.Texture;
          modelPiece.BumpTexture = node.Set.BumpTexture;
          this.Base.ModelViewer.OpenModel(attachmentMesh.Model);
          this._attachmentExportOpenModel = this.Base.ModelViewer.model;
        }
      }
      catch (Exception ex)
      {
        this.Base.ModelViewer.OpenModel((Model) null);
        LogDetailView.Instance.AddInfo(ex.ToString());
        this._attachmentExportOpenModel = (Model) null;
      }
      this.UpdateAttachmentExportStatus();
    }

    private void lstAttachmentExportOut_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      this.UpdateAttachmentExportStatus();
    }

    private void UpdateAttachmentExportStatus()
    {
      this.grpAttachmentExportMeshUpdate.Enabled = this._attachmentExportOpenModel != null && this.lstAttachmentExportOut.Selection != null;
      this.UpdateAttachmentExportSelectedPoints();
    }

    protected void UpdateAttachmentExportSelectedPoints()
    {
      if (this._attachmentExportOpenModel == null)
      {
        this.grpAttachmentImportPointsSelect.Enabled = false;
        this.lblVertex1.Text = this.lblVertex2.Text = "-";
      }
      else
      {
        this.grpAttachmentImportPointsSelect.Enabled = true;
        if (this._attachmentExportOpenModel.Marker1.HasValue)
          this.lblVertex1.Text = this._attachmentExportOpenModel.Marker1.ToString();
        else
          this.lblVertex1.Text = "-";
        if (this._attachmentExportOpenModel.Marker2.HasValue)
          this.lblVertex2.Text = this._attachmentExportOpenModel.Marker2.ToString();
        else
          this.lblVertex2.Text = "-";
      }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      AutodeskCollada autodeskCollada1 = new AutodeskCollada();
      autodeskCollada1.Model = this._attachmentExportOpenModel;
      autodeskCollada1.ActiveAnimation = (string) null;
      AutodeskCollada autodeskCollada2 = autodeskCollada1;
      try
      {
        autodeskCollada2.Save(Path.Combine(this.lstAttachmentExportOut.Folder, this.lstAttachmentExportOut.Selection));
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
      }
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.groupBox17 = new GroupBox();
      this.lstAttachmentExportOut = new FileSelectionPanel();
      this.groupBox18 = new GroupBox();
      this.treeAttachmentExportTree = new SelectionTreeView();
      this.lstAttachmentExportIn = new FileSelectionPanel();
      this.tableLayoutPanel1 = new TableLayoutPanel();
      this.panel1 = new Panel();
      this.grpAttachmentExportMeshUpdate = new GroupBox();
      this.btnSave = new Button();
      this.grpAttachmentImportPointsSelect = new GroupBox();
      this.lblVertex2 = new Label();
      this.lblVertex1 = new Label();
      this.label2 = new Label();
      this.label1 = new Label();
      this.groupBox17.SuspendLayout();
      this.groupBox18.SuspendLayout();
      this.tableLayoutPanel1.SuspendLayout();
      this.panel1.SuspendLayout();
      this.grpAttachmentExportMeshUpdate.SuspendLayout();
      this.grpAttachmentImportPointsSelect.SuspendLayout();
      this.SuspendLayout();
      this.groupBox17.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.groupBox17.Controls.Add((Control) this.lstAttachmentExportOut);
      this.groupBox17.Location = new Point(3, 0);
      this.groupBox17.Name = "groupBox17";
      this.groupBox17.Size = new Size(298, 522);
      this.groupBox17.TabIndex = 1;
      this.groupBox17.TabStop = false;
      this.groupBox17.Text = "Collada";
      this.lstAttachmentExportOut.AllowNew = true;
      this.lstAttachmentExportOut.AllowNone = false;
      this.lstAttachmentExportOut.AllowNoneItem = "<none>";
      this.lstAttachmentExportOut.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.lstAttachmentExportOut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      this.lstAttachmentExportOut.Filter = "";
      this.lstAttachmentExportOut.Folder = (string) null;
      this.lstAttachmentExportOut.Folders = (string[]) null;
      this.lstAttachmentExportOut.Location = new Point(10, 19);
      this.lstAttachmentExportOut.Name = "lstAttachmentExportOut";
      this.lstAttachmentExportOut.NewItemExtension = ".dae";
      this.lstAttachmentExportOut.SearchPattern = "*.dae";
      this.lstAttachmentExportOut.Size = new Size(282, 497);
      this.lstAttachmentExportOut.TabIndex = 0;
      this.lstAttachmentExportOut.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstAttachmentExportOut_SelectionChanged);
      this.groupBox18.Controls.Add((Control) this.treeAttachmentExportTree);
      this.groupBox18.Controls.Add((Control) this.lstAttachmentExportIn);
      this.groupBox18.Dock = DockStyle.Fill;
      this.groupBox18.Location = new Point(3, 3);
      this.groupBox18.Name = "groupBox18";
      this.groupBox18.Size = new Size(304, 664);
      this.groupBox18.TabIndex = 1;
      this.groupBox18.TabStop = false;
      this.groupBox18.Text = "RYL";
      this.treeAttachmentExportTree.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.treeAttachmentExportTree.Location = new Point(9, 139);
      this.treeAttachmentExportTree.Name = "treeAttachmentExportTree";
      this.treeAttachmentExportTree.Size = new Size(286, 519);
      this.treeAttachmentExportTree.TabIndex = 18;
      this.treeAttachmentExportTree.AfterSelect += new TreeViewEventHandler(this.treeAttachmentExportTree_AfterSelect);
      this.lstAttachmentExportIn.AllowNew = false;
      this.lstAttachmentExportIn.AllowNone = false;
      this.lstAttachmentExportIn.AllowNoneItem = "<none>";
      this.lstAttachmentExportIn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.lstAttachmentExportIn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      this.lstAttachmentExportIn.Filter = "/pc_";
      this.lstAttachmentExportIn.Folder = (string) null;
      this.lstAttachmentExportIn.Folders = (string[]) null;
      this.lstAttachmentExportIn.Location = new Point(6, 19);
      this.lstAttachmentExportIn.Name = "lstAttachmentExportIn";
      this.lstAttachmentExportIn.NewItemExtension = "";
      this.lstAttachmentExportIn.SearchPattern = "*.gcmds";
      this.lstAttachmentExportIn.Size = new Size(292, 114);
      this.lstAttachmentExportIn.TabIndex = 16;
      this.lstAttachmentExportIn.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstAttachmentExportIn_SelectionChanged);
      this.tableLayoutPanel1.ColumnCount = 2;
      this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel1.Controls.Add((Control) this.groupBox18, 0, 0);
      this.tableLayoutPanel1.Controls.Add((Control) this.panel1, 1, 0);
      this.tableLayoutPanel1.Dock = DockStyle.Fill;
      this.tableLayoutPanel1.Location = new Point(0, 0);
      this.tableLayoutPanel1.Name = "tableLayoutPanel1";
      this.tableLayoutPanel1.RowCount = 1;
      this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel1.Size = new Size(620, 670);
      this.tableLayoutPanel1.TabIndex = 2;
      this.panel1.Controls.Add((Control) this.grpAttachmentImportPointsSelect);
      this.panel1.Controls.Add((Control) this.grpAttachmentExportMeshUpdate);
      this.panel1.Controls.Add((Control) this.groupBox17);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(313, 3);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(304, 664);
      this.panel1.TabIndex = 2;
      this.grpAttachmentExportMeshUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.grpAttachmentExportMeshUpdate.Controls.Add((Control) this.btnSave);
      this.grpAttachmentExportMeshUpdate.Location = new Point(3, 609);
      this.grpAttachmentExportMeshUpdate.Name = "grpAttachmentExportMeshUpdate";
      this.grpAttachmentExportMeshUpdate.Size = new Size(298, 49);
      this.grpAttachmentExportMeshUpdate.TabIndex = 2;
      this.grpAttachmentExportMeshUpdate.TabStop = false;
      this.grpAttachmentExportMeshUpdate.Text = "Mesh";
      this.btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnSave.Location = new Point(217, 19);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 21);
      this.btnSave.TabIndex = 21;
      this.btnSave.Text = "Export";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.grpAttachmentImportPointsSelect.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.grpAttachmentImportPointsSelect.Controls.Add((Control) this.lblVertex2);
      this.grpAttachmentImportPointsSelect.Controls.Add((Control) this.lblVertex1);
      this.grpAttachmentImportPointsSelect.Controls.Add((Control) this.label2);
      this.grpAttachmentImportPointsSelect.Controls.Add((Control) this.label1);
      this.grpAttachmentImportPointsSelect.Enabled = false;
      this.grpAttachmentImportPointsSelect.Location = new Point(3, 528);
      this.grpAttachmentImportPointsSelect.Name = "grpAttachmentImportPointsSelect";
      this.grpAttachmentImportPointsSelect.Size = new Size(298, 75);
      this.grpAttachmentImportPointsSelect.TabIndex = 18;
      this.grpAttachmentImportPointsSelect.TabStop = false;
      this.grpAttachmentImportPointsSelect.Text = "Glow line";
      this.lblVertex2.AutoSize = true;
      this.lblVertex2.Location = new Point(71, 50);
      this.lblVertex2.Name = "lblVertex2";
      this.lblVertex2.Size = new Size(13, 13);
      this.lblVertex2.TabIndex = 24;
      this.lblVertex2.Text = "0";
      this.lblVertex1.AutoSize = true;
      this.lblVertex1.Location = new Point(71, 23);
      this.lblVertex1.Name = "lblVertex1";
      this.lblVertex1.Size = new Size(13, 13);
      this.lblVertex1.TabIndex = 23;
      this.lblVertex1.Text = "0";
      this.label2.AutoSize = true;
      this.label2.Location = new Point(16, 50);
      this.label2.Name = "label2";
      this.label2.Size = new Size(49, 13);
      this.label2.TabIndex = 22;
      this.label2.Text = "Vertex 2:";
      this.label1.AutoSize = true;
      this.label1.Location = new Point(16, 23);
      this.label1.Name = "label1";
      this.label1.Size = new Size(49, 13);
      this.label1.TabIndex = 21;
      this.label1.Text = "Vertex 1:";
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Controls.Add((Control) this.tableLayoutPanel1);
      this.Name = nameof (GearToCollada);
      this.Size = new Size(620, 670);
      this.groupBox17.ResumeLayout(false);
      this.groupBox18.ResumeLayout(false);
      this.tableLayoutPanel1.ResumeLayout(false);
      this.panel1.ResumeLayout(false);
      this.grpAttachmentExportMeshUpdate.ResumeLayout(false);
      this.grpAttachmentImportPointsSelect.ResumeLayout(false);
      this.grpAttachmentImportPointsSelect.PerformLayout();
      this.ResumeLayout(false);
    }

    private class AttachmentSetNode : TreeNode, IComparable<GearToCollada.AttachmentSetNode>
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

      public int CompareTo(GearToCollada.AttachmentSetNode other)
      {
        return this.Text.CompareTo(other.Text);
      }
    }
  }
}
