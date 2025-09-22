// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Tabs.CharacterToCollada
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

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
  public class CharacterToCollada : BaseTab
  {
    private Model _modelExportOpenModel;
    private IContainer components = (IContainer) null;
    private TableLayoutPanel tableModelExport;
    private TableLayoutPanel tableLayoutPanel5;
    private Panel panel2;
    private GroupBox grpModelExportUpdate;
    private GroupBox groupBox9;
    private FileSelectionPanel lstModelExportOut;
    private GroupBox groupBox14;
    private SelectionTreeView treeModelExportAnimations;
    private TableLayoutPanel tableLayoutPanel4;
    private GroupBox groupBox20;
    private SelectionTreeView treeModelExportOutfitsets;
    private GroupBox groupBox3;
    private FileSelectionPanel lstModelExportIn;
    private Button btnSave;
    private Label label1;

    public CharacterToCollada() => this.InitializeComponent();

    public override void UpdateRylFolder()
    {
      this.lstModelExportIn.Folder = this.Base.RylModelFolder;
    }

    public override void UpdateStudioImportFolder()
    {
      this.lstModelExportOut.Folder = this.Base.StudioImportFolder;
    }

    public override void SwitchedTo()
    {
      this.Base.ModelViewer.OpenModel(this._modelExportOpenModel);
    }

    private void lstModelExportIn_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      try
      {
        GCMDS gcmds = string.IsNullOrEmpty(this.lstModelExportIn.Selection) ? (GCMDS) null : new GCMDS(Path.Combine(this.Base.RylModelFolder, this.lstModelExportIn.Selection), CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto));
        this.Base.OpenRylModel(gcmds);
        this.ModelExportPopulateAnimations(gcmds);
        this.ModelExportPopulateOutfitsets(gcmds);
        this.UpdateModelExportLinkVisibility();
        this._modelExportOpenModel = this.Base.ModelViewer.model;
        this.treeModelExportOutfitsets_AfterCheck((object) null, (TreeViewEventArgs) null);
        this.ModelExportOpenActiveAnimation();
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
      }
    }

    private void treeModelExportAnimations_AfterSelect(object sender, TreeViewEventArgs e)
    {
      this.ModelExportOpenActiveAnimation();
    }

    private void ModelExportOpenActiveAnimation()
    {
      if (this._modelExportOpenModel == null)
        return;
      this._modelExportOpenModel.ResetAnimation();
      try
      {

                CharacterToCollada.MSAnimationNode msAnimationNode = null;

                if (!(this.treeModelExportAnimations.SelectedNode is CharacterToCollada.MSAnimationNode node)
                    && this.treeModelExportAnimations.SelectedNode is CharacterToCollada.MSMotionNode selectedNode)
                {
                    msAnimationNode = selectedNode.Nodes.OfType<CharacterToCollada.MSAnimationNode>().FirstOrDefault();
                }

                if (msAnimationNode != null)
                    return;

                CharacterToCollada.MSMotionNode parent = msAnimationNode.Parent as CharacterToCollada.MSMotionNode;
        AniControllerPack[] array = msAnimationNode.Animation.Files.Select<string, AniControllerPack>((Func<string, AniControllerPack>) (x => AniKeyPack.Load(Path.Combine(this.Base.RylModelAnimationFolder, x)))).ToArray<AniControllerPack>();
        this._modelExportOpenModel.Animations.Clear();
        this._modelExportOpenModel.Animations.Add(parent.Motion.Name, (IEnumerable<AniControllerPack>) array);
        this._modelExportOpenModel.StartAnimate(parent.Motion.Name);
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
      }
    }

    private void ModelExportPopulateAnimations(GCMDS gcmds)
    {
      this.treeModelExportAnimations.SuspendLayout();
      this.treeModelExportAnimations.Nodes.Clear();
      if (gcmds != null)
      {
        this.treeModelExportAnimations.Nodes.AddRange((TreeNode[]) this.ModelImportPopulateAnimations((IEnumerable<MotionSheet>) gcmds.MotionSheets, gcmds).ToArray());
        if (this.treeModelExportAnimations.Nodes.Count > 0)
        {
          CharacterToCollada.MotionsheetNode motionsheetNode = this.treeModelExportAnimations.Nodes.OfType<CharacterToCollada.MotionsheetNode>().First<CharacterToCollada.MotionsheetNode>();
          motionsheetNode.Expand();
          CharacterToCollada.MSMotionNode msMotionNode = motionsheetNode.Nodes.OfType<CharacterToCollada.MSMotionNode>().FirstOrDefault<CharacterToCollada.MSMotionNode>((Func<CharacterToCollada.MSMotionNode, bool>) (m => m.Default));
          this.treeModelExportAnimations.SelectedNode = msMotionNode != null ? (TreeNode) msMotionNode : (TreeNode) motionsheetNode;
        }
      }
      this.treeModelExportAnimations.ResumeLayout();
    }

    private void ModelExportPopulateOutfitsets(GCMDS gcmds)
    {
      this.treeModelExportOutfitsets.SuspendLayout();
      this.treeModelExportOutfitsets.Nodes.Clear();
      if (gcmds != null)
      {
        TreeNode node1 = new TreeNode("Outfit sets");
        node1.Checked = true;
        this.treeModelExportOutfitsets.Nodes.Add(node1);
        foreach (OutfitSet outfitSet in gcmds.OutfitSets)
        {
          CharacterToCollada.OutfitsetNode node2 = new CharacterToCollada.OutfitsetNode(outfitSet, gcmds.DefaultOutfit == outfitSet.Name);
          node2.SelectedImageIndex = node2.ImageIndex = 1;
          node2.Checked = gcmds.DefaultOutfit == outfitSet.Name || outfitSet.Name == "HAIR01" || outfitSet.Name == "FACE01";
          node1.Nodes.Add((TreeNode) node2);
        }
        node1.Expand();
      }
      this.treeModelExportOutfitsets.ResumeLayout();
    }

    private void treeModelExportOutfitsets_AfterCheck(object sender, TreeViewEventArgs e)
    {
      try
      {
        this.Base.UpdateRylModel(this._modelExportOpenModel, this.treeModelExportOutfitsets.FindNodes<CharacterToCollada.OutfitsetNode>((Func<CharacterToCollada.OutfitsetNode, bool>) (n => n.Checked)).Select<CharacterToCollada.OutfitsetNode, OutfitSet>((Func<CharacterToCollada.OutfitsetNode, OutfitSet>) (x => x.Set)));
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
      }
    }

    private void lstModelExportOut_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      this.UpdateModelExportLinkVisibility();
    }

    private void UpdateModelExportLinkVisibility()
    {
      this.grpModelExportUpdate.Enabled = !string.IsNullOrEmpty(this.lstModelExportOut.Selection) && this._modelExportOpenModel != null;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      AutodeskCollada autodeskCollada1 = new AutodeskCollada();
      autodeskCollada1.Model = this._modelExportOpenModel;
      autodeskCollada1.ActiveAnimation = this._modelExportOpenModel.ongoingAnimation == null ? (string) null : this._modelExportOpenModel.Animations.Single<KeyValuePair<string, IEnumerable<AniControllerPack>>>((Func<KeyValuePair<string, IEnumerable<AniControllerPack>>, bool>) (x => x.Value == this._modelExportOpenModel.ongoingAnimation)).Key;
      AutodeskCollada autodeskCollada2 = autodeskCollada1;
      try
      {
        autodeskCollada2.Save(Path.Combine(this.lstModelExportOut.Folder, this.lstModelExportOut.Selection));
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
      }
    }

    private List<CharacterToCollada.MotionsheetNode> ModelImportPopulateAnimations(
      IEnumerable<MotionSheet> sheets,
      GCMDS model)
    {
      List<CharacterToCollada.MotionsheetNode> motionsheetNodeList = new List<CharacterToCollada.MotionsheetNode>();
      foreach (MotionSheet sheet in sheets)
      {
        CharacterToCollada.MotionsheetNode n = new CharacterToCollada.MotionsheetNode(sheet);
        motionsheetNodeList.Add(n);
        foreach (MSMotion motion in sheet.Motions)
        {
          CharacterToCollada.MSMotionNode node1 = new CharacterToCollada.MSMotionNode(motion, sheet == model.DefaultMotionSheet && motion == model.DefaultMotion);
          n.Nodes.Add((TreeNode) node1);
          foreach (MSAnimation animation in motion.Animations)
          {
            CharacterToCollada.MSAnimationNode node2 = new CharacterToCollada.MSAnimationNode(animation);
            node1.Nodes.Add((TreeNode) node2);
          }
        }
        n.Nodes.AddRange((TreeNode[]) this.ModelImportPopulateAnimations((IEnumerable<MotionSheet>) sheet.SubSheets, model).ToArray());
        this.RefreshNodeNames((TreeNode) n);
      }
      return motionsheetNodeList;
    }

    private void RefreshNodeNames(TreeNode n)
    {
      switch (n)
      {
        case CharacterToCollada.MotionsheetNode _:
          ((CharacterToCollada.MotionsheetNode) n).RefreshName();
          break;
        case CharacterToCollada.MSMotionNode _:
          ((CharacterToCollada.MSMotionNode) n).RefreshName();
          break;
        case CharacterToCollada.MSAnimationNode _:
          ((CharacterToCollada.MSAnimationNode) n).RefreshName();
          break;
      }
      foreach (TreeNode node in n.Nodes)
        this.RefreshNodeNames(node);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.tableModelExport = new TableLayoutPanel();
      this.tableLayoutPanel5 = new TableLayoutPanel();
      this.panel2 = new Panel();
      this.label1 = new Label();
      this.grpModelExportUpdate = new GroupBox();
      this.btnSave = new Button();
      this.groupBox9 = new GroupBox();
      this.lstModelExportOut = new FileSelectionPanel();
      this.groupBox14 = new GroupBox();
      this.treeModelExportAnimations = new SelectionTreeView();
      this.tableLayoutPanel4 = new TableLayoutPanel();
      this.groupBox20 = new GroupBox();
      this.treeModelExportOutfitsets = new SelectionTreeView();
      this.groupBox3 = new GroupBox();
      this.lstModelExportIn = new FileSelectionPanel();
      this.tableModelExport.SuspendLayout();
      this.tableLayoutPanel5.SuspendLayout();
      this.panel2.SuspendLayout();
      this.grpModelExportUpdate.SuspendLayout();
      this.groupBox9.SuspendLayout();
      this.groupBox14.SuspendLayout();
      this.tableLayoutPanel4.SuspendLayout();
      this.groupBox20.SuspendLayout();
      this.groupBox3.SuspendLayout();
      this.SuspendLayout();
      this.tableModelExport.ColumnCount = 1;
      this.tableModelExport.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
      this.tableModelExport.Controls.Add((Control) this.tableLayoutPanel5, 0, 1);
      this.tableModelExport.Controls.Add((Control) this.tableLayoutPanel4, 0, 0);
      this.tableModelExport.Dock = DockStyle.Fill;
      this.tableModelExport.Location = new Point(0, 0);
      this.tableModelExport.Name = "tableModelExport";
      this.tableModelExport.RowCount = 2;
      this.tableModelExport.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
      this.tableModelExport.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
      this.tableModelExport.Size = new Size(528, 553);
      this.tableModelExport.TabIndex = 2;
      this.tableLayoutPanel5.ColumnCount = 3;
      this.tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100f));
      this.tableLayoutPanel5.Controls.Add((Control) this.panel2, 2, 0);
      this.tableLayoutPanel5.Controls.Add((Control) this.groupBox9, 1, 0);
      this.tableLayoutPanel5.Controls.Add((Control) this.groupBox14, 0, 0);
      this.tableLayoutPanel5.Dock = DockStyle.Fill;
      this.tableLayoutPanel5.Location = new Point(0, 276);
      this.tableLayoutPanel5.Margin = new Padding(0);
      this.tableLayoutPanel5.Name = "tableLayoutPanel5";
      this.tableLayoutPanel5.RowCount = 1;
      this.tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
      this.tableLayoutPanel5.Size = new Size(528, 277);
      this.tableLayoutPanel5.TabIndex = 3;
      this.panel2.Controls.Add((Control) this.label1);
      this.panel2.Controls.Add((Control) this.grpModelExportUpdate);
      this.panel2.Dock = DockStyle.Fill;
      this.panel2.Location = new Point(428, 0);
      this.panel2.Margin = new Padding(0);
      this.panel2.Name = "panel2";
      this.panel2.Size = new Size(100, 277);
      this.panel2.TabIndex = 19;
      this.label1.AutoSize = true;
      this.label1.Location = new Point(7, 49);
      this.label1.Name = "label1";
      this.label1.Size = new Size(79, 117);
      this.label1.TabIndex = 17;
      this.label1.Text = "FBX Importer\r\nneeds to set\r\nAnimation>\r\nExtra Options>\r\nFill Timeline\r\n\r\nwhen exporting\r\nanimations to\r\n3ds max";
      this.grpModelExportUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.grpModelExportUpdate.Controls.Add((Control) this.btnSave);
      this.grpModelExportUpdate.Enabled = false;
      this.grpModelExportUpdate.Location = new Point(3, 3);
      this.grpModelExportUpdate.Name = "grpModelExportUpdate";
      this.grpModelExportUpdate.Size = new Size(94, 43);
      this.grpModelExportUpdate.TabIndex = 16;
      this.grpModelExportUpdate.TabStop = false;
      this.grpModelExportUpdate.Text = "Model";
      this.btnSave.Location = new Point(43, 15);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(45, 22);
      this.btnSave.TabIndex = 17;
      this.btnSave.Text = "Export";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.groupBox9.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.groupBox9.Controls.Add((Control) this.lstModelExportOut);
      this.groupBox9.Location = new Point(217, 3);
      this.groupBox9.Name = "groupBox9";
      this.groupBox9.Size = new Size(208, 271);
      this.groupBox9.TabIndex = 1;
      this.groupBox9.TabStop = false;
      this.groupBox9.Text = "Collada";
      this.lstModelExportOut.AllowNew = true;
      this.lstModelExportOut.AllowNone = false;
      this.lstModelExportOut.AllowNoneItem = "<none>";
      this.lstModelExportOut.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.lstModelExportOut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      this.lstModelExportOut.Filter = "";
      this.lstModelExportOut.Folder = (string) null;
      this.lstModelExportOut.Folders = (string[]) null;
      this.lstModelExportOut.Location = new Point(10, 19);
      this.lstModelExportOut.Name = "lstModelExportOut";
      this.lstModelExportOut.NewItemExtension = ".dae";
      this.lstModelExportOut.SearchPattern = "*.dae";
      this.lstModelExportOut.Size = new Size(192, 252);
      this.lstModelExportOut.TabIndex = 0;
      this.lstModelExportOut.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstModelExportOut_SelectionChanged);
      this.groupBox14.Controls.Add((Control) this.treeModelExportAnimations);
      this.groupBox14.Dock = DockStyle.Fill;
      this.groupBox14.Location = new Point(3, 3);
      this.groupBox14.Name = "groupBox14";
      this.groupBox14.Size = new Size(208, 271);
      this.groupBox14.TabIndex = 20;
      this.groupBox14.TabStop = false;
      this.groupBox14.Text = "Animation";
      this.treeModelExportAnimations.Dock = DockStyle.Fill;
      this.treeModelExportAnimations.Location = new Point(3, 16);
      this.treeModelExportAnimations.Name = "treeModelExportAnimations";
      this.treeModelExportAnimations.Size = new Size(202, 252);
      this.treeModelExportAnimations.TabIndex = 21;
      this.treeModelExportAnimations.AfterSelect += new TreeViewEventHandler(this.treeModelExportAnimations_AfterSelect);
      this.tableLayoutPanel4.ColumnCount = 2;
      this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel4.Controls.Add((Control) this.groupBox20, 1, 0);
      this.tableLayoutPanel4.Controls.Add((Control) this.groupBox3, 0, 0);
      this.tableLayoutPanel4.Dock = DockStyle.Fill;
      this.tableLayoutPanel4.Location = new Point(3, 3);
      this.tableLayoutPanel4.Name = "tableLayoutPanel4";
      this.tableLayoutPanel4.RowCount = 1;
      this.tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel4.Size = new Size(522, 270);
      this.tableLayoutPanel4.TabIndex = 4;
      this.groupBox20.Controls.Add((Control) this.treeModelExportOutfitsets);
      this.groupBox20.Dock = DockStyle.Fill;
      this.groupBox20.Location = new Point(264, 3);
      this.groupBox20.Name = "groupBox20";
      this.groupBox20.Size = new Size((int) byte.MaxValue, 264);
      this.groupBox20.TabIndex = 21;
      this.groupBox20.TabStop = false;
      this.groupBox20.Text = "Outfit set";
      this.treeModelExportOutfitsets.CheckBoxes = true;
      this.treeModelExportOutfitsets.Dock = DockStyle.Fill;
      this.treeModelExportOutfitsets.Location = new Point(3, 16);
      this.treeModelExportOutfitsets.Name = "treeModelExportOutfitsets";
      this.treeModelExportOutfitsets.Size = new Size(249, 245);
      this.treeModelExportOutfitsets.TabIndex = 21;
      this.treeModelExportOutfitsets.AfterCheck += new TreeViewEventHandler(this.treeModelExportOutfitsets_AfterCheck);
      this.groupBox3.Controls.Add((Control) this.lstModelExportIn);
      this.groupBox3.Dock = DockStyle.Fill;
      this.groupBox3.Location = new Point(3, 3);
      this.groupBox3.Name = "groupBox3";
      this.groupBox3.Size = new Size((int) byte.MaxValue, 264);
      this.groupBox3.TabIndex = 1;
      this.groupBox3.TabStop = false;
      this.groupBox3.Text = "RYL";
      this.lstModelExportIn.AllowNew = false;
      this.lstModelExportIn.AllowNone = false;
      this.lstModelExportIn.AllowNoneItem = "<none>";
      this.lstModelExportIn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      this.lstModelExportIn.Dock = DockStyle.Fill;
      this.lstModelExportIn.Filter = "";
      this.lstModelExportIn.Folder = (string) null;
      this.lstModelExportIn.Folders = (string[]) null;
      this.lstModelExportIn.Location = new Point(3, 16);
      this.lstModelExportIn.Name = "lstModelExportIn";
      this.lstModelExportIn.NewItemExtension = ".gcmds";
      this.lstModelExportIn.SearchPattern = "*.gcmds";
      this.lstModelExportIn.Size = new Size(249, 245);
      this.lstModelExportIn.TabIndex = 17;
      this.lstModelExportIn.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstModelExportIn_SelectionChanged);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Controls.Add((Control) this.tableModelExport);
      this.Name = nameof (CharacterToCollada);
      this.Size = new Size(528, 553);
      this.tableModelExport.ResumeLayout(false);
      this.tableLayoutPanel5.ResumeLayout(false);
      this.panel2.ResumeLayout(false);
      this.panel2.PerformLayout();
      this.grpModelExportUpdate.ResumeLayout(false);
      this.groupBox9.ResumeLayout(false);
      this.groupBox14.ResumeLayout(false);
      this.tableLayoutPanel4.ResumeLayout(false);
      this.groupBox20.ResumeLayout(false);
      this.groupBox3.ResumeLayout(false);
      this.ResumeLayout(false);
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
        if (this.Default)
          this.Text += " (default)";
        if (this.Nodes.Count == 1)
          return;
        this.Text = this.Text + " (" + this.Nodes.Count.ToString() + " animations)";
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
        this.Text = this.Text + " (chance " + this.Animation.Chance.ToString() + ")";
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
  }
}
