// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Converter
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using RYL_Model_Converter.Entity.Animation;
using RYL_Model_Converter.Entity.FileTypes;
using RYL_Model_Converter.GUI.Popup;
using RYL_Model_Converter.GUI.Tabs;
using RYL_Model_Converter.Model_Viewer;
using RYL_Model_Converter.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.Layout;

#nullable disable
namespace RYL_Model_Converter.GUI
{
  public class Converter : Form
  {
    private readonly List<BaseTab> tabs = new List<BaseTab>()
    {
      (BaseTab) new CharacterToCollada(),
      (BaseTab) new CharacterToRyl(),
      (BaseTab) new GearToCollada(),
      (BaseTab) new GearToRyl(),
      (BaseTab) new RYL_Model_Converter.GUI.Tabs.Settings()
    };
    private string _rylFolder;
    private string _studioImportFolder;
    private string _studioExportFolder;
    private bool _optionsRecursionLock = false;
    private const string rylModelRelativeFolder = "Character\\Data";
    private const string rylModelTexturesRelativeFolder = "Character\\Data\\Texture";
    private const string rylModelMeshRelativeFolder = "Character\\Data\\Mesh";
    private const string rylAttachmentMeshRelativeFolder = "Character\\Data\\Amesh";
    private const string rylModelAnimationRelativeFolder = "Character\\Data\\Ani";
    private const string rylObjectTextureRelativeFolder = "Texture\\Object";
    private const string rylOctreeRelativeFolder = "Octree";
    private EventHandler lastMenuClickHandler = (EventHandler) null;
    private IContainer components = (IContainer) null;
    private SplitContainer baseSplitter;
    private ViewerPanel modelViewer;
    private ImageList animationListImages;
    private MenuStrip menuStrip1;
    private ToolStripMenuItem staticObjectToolStripMenuItem;
    private ToolStripMenuItem gearr3amToolStripMenuItem;
    private ToolStripMenuItem characterToolStripMenuItem;
    private ToolStripMenuItem boundariesoctreeToolStripMenuItem;
    private ToolStripMenuItem toolStripMenuItem1;
    private ToolStripMenuItem rYLColladaToolStripMenuItem;
    private ToolStripMenuItem toolStripMenuItem2;
    private ToolStripMenuItem settingsToolStripMenuItem;
    private GroupBox mainPanel;

    public Converter()
    {
      this.InitializeComponent();
      this.tabs.ForEach((Action<BaseTab>) (t => t.AttachToConverter(this)));
      this.LoadConfig();
      this.UpdateTitle();
      this.rYLColladaToolStripMenuItem_Click((object) null, (EventArgs) null);
      this.staticObjectToolStripMenuItem.Visible = false;
      this.boundariesoctreeToolStripMenuItem.Visible = false;
      this.gearr3amToolStripMenuItem_Click((object) null, (EventArgs) null);
    }

    public Viewer ModelViewer => this.modelViewer.Viewer;

    public string RylFolder
    {
      get => this._rylFolder;
      set
      {
        if (value == "")
          value = (string) null;
        if (value == this._rylFolder)
          return;
        this._rylFolder = value;
        this.SaveConfig();
        this.tabs.ForEach((Action<BaseTab>) (t => t.UpdateRylFolder()));
      }
    }

    public string StudioImportFolder
    {
      get => this._studioImportFolder;
      set
      {
        if (value == "")
          value = (string) null;
        if (value == this._studioImportFolder)
          return;
        this._studioImportFolder = value;
        this.SaveConfig();
        this.tabs.ForEach((Action<BaseTab>) (t => t.UpdateStudioImportFolder()));
      }
    }

    public string StudioExportFolder
    {
      get => this._studioExportFolder;
      set
      {
        if (value == "")
          value = (string) null;
        if (value == this._studioExportFolder)
          return;
        this._studioExportFolder = value;
        this.SaveConfig();
        this.tabs.ForEach((Action<BaseTab>) (t => t.UpdateStudioExportFolder()));
      }
    }

    public string RylModelFolder
    {
      get
      {
        return this.RylFolder == null ? (string) null : Path.Combine(this.RylFolder, "Character\\Data");
      }
    }

    public string RylModelTexturesFolder
    {
      get
      {
        return this.RylFolder == null ? (string) null : Path.Combine(this.RylFolder, "Character\\Data\\Texture");
      }
    }

    public string RylModelMeshFolder
    {
      get
      {
        return this.RylFolder == null ? (string) null : Path.Combine(this.RylFolder, "Character\\Data\\Mesh");
      }
    }

    public string RylAttachmentMeshFolder
    {
      get
      {
        return this.RylFolder == null ? (string) null : Path.Combine(this.RylFolder, "Character\\Data\\Amesh");
      }
    }

    public string RylModelAnimationFolder
    {
      get
      {
        return this.RylFolder == null ? (string) null : Path.Combine(this.RylFolder, "Character\\Data\\Ani");
      }
    }

    public string RylObjectTextureFolder
    {
      get
      {
        return this.RylFolder == null ? (string) null : Path.Combine(this.RylFolder, "Texture\\Object");
      }
    }

    public string RylOctreeFolder
    {
      get => this.RylFolder == null ? (string) null : Path.Combine(this.RylFolder, "Octree");
    }

    public void SaveConfig()
    {
      if (this._optionsRecursionLock)
        return;
      RYL_Model_Converter.Properties.Settings.Default.RylFolder = this.RylFolder;
      RYL_Model_Converter.Properties.Settings.Default.StudioImportFolder = this.StudioImportFolder;
      RYL_Model_Converter.Properties.Settings.Default.StudioExportFolder = this.StudioExportFolder;
      RYL_Model_Converter.Properties.Settings.Default.Save();
    }

    private void LoadConfig()
    {
      this._optionsRecursionLock = true;
      this.RylFolder = RYL_Model_Converter.Properties.Settings.Default.RylFolder;
      this.StudioImportFolder = RYL_Model_Converter.Properties.Settings.Default.StudioImportFolder;
      this.StudioExportFolder = RYL_Model_Converter.Properties.Settings.Default.StudioExportFolder;
      this.tabs.ForEach((Action<BaseTab>) (t => t.ConfigLoaded()));
      this._optionsRecursionLock = false;
    }

    private void UpdateTitle()
    {
      this.Text = Application.ProductName;
      this.Text += " Mini";
    }

    private void Converter_Resize(object sender, EventArgs e)
    {
      if (this.ModelViewer.Pause == (this.WindowState == FormWindowState.Minimized))
        return;
      this.ModelViewer.Pause = this.WindowState == FormWindowState.Minimized;
    }

    public void OpenColladaModel(string filename)
    {
      if (filename == null)
      {
        this.modelViewer.OpenModel((Model) null);
      }
      else
      {
        string currentDirectory = Directory.GetCurrentDirectory();
        try
        {
          Directory.SetCurrentDirectory(Path.GetDirectoryName(filename));
          AutodeskCollada autodeskCollada = new AutodeskCollada();
          autodeskCollada.Load(filename);
          this.modelViewer.OpenModel(autodeskCollada.Model);
          if (autodeskCollada.Model.Animations.Count > 0)
            autodeskCollada.Model.StartAnimate(autodeskCollada.Model.Animations.First<KeyValuePair<string, IEnumerable<AniControllerPack>>>().Key);
        }
        catch (Exception ex)
        {
          this.modelViewer.OpenModel((Model) null);
          this.HandleError(ex);
        }
        Directory.SetCurrentDirectory(currentDirectory);
      }
    }

    public void UpdateRylModel(Model model, IEnumerable<OutfitSet> outfitSets)
    {
      if (model == null)
        return;
      model.Parts.Clear();
      List<int> intList = new List<int>();
      foreach (OutfitSet outfitSet in outfitSets.OrderBy<OutfitSet, OutfitSet>((Func<OutfitSet, OutfitSet>) (o => o)).Reverse<OutfitSet>())
      {
        List<int> collection = new List<int>();
        foreach (OutfitSetItem outfitSetItem in outfitSet.Items)
        {
          LODMesh lodMesh = new LODMesh();
          lodMesh.Load(Path.Combine(this.RylModelMeshFolder, outfitSetItem.Mesh));
          if (lodMesh.Model.Parts.Single<ModelPiece>().Vertexes.Count >= 3 && (!lodMesh.Model.PartId.HasValue || !intList.Contains(lodMesh.Model.PartId.Value)))
          {
            ModelPiece part = lodMesh.Model.Parts.Single<ModelPiece>();
            part.Name = (outfitSet.Name + "/" + Path.GetFileNameWithoutExtension(outfitSetItem.Mesh)).ToLower();
            model.Parts.Add(part);
            part.Texture = outfitSetItem.Texture;
            model.InitOnePart(part);
            if (lodMesh.Model.PartId.HasValue)
              collection.Add(lodMesh.Model.PartId.Value);
          }
        }
        intList.AddRange((IEnumerable<int>) collection);
      }
    }

    public void OpenRylModel(
      GCMDS gcmds,
      IEnumerable<string> outfitSets = null,
      bool force = false,
      bool addAsExtra = false)
    {
      if (addAsExtra)
        this.ModelViewer.extraModels.Clear();
      if (gcmds == null)
      {
        if (addAsExtra)
          return;
        this.modelViewer.OpenModel((Model) null);
      }
      else
      {
        try
        {
          Model model = new Model()
          {
            PartId = new int?(0),
            TexturesFolder = this.RylModelTexturesFolder
          };
          model.Skeleton = SkeletonKeyData.Load(Path.Combine(this.RylModelFolder, gcmds.SkeletonKey), CryptoStringReader.Read(RYL_Model_Converter.Properties.Settings.Default.SkeyCrypto));
          List<string> source = new List<string>();
          if (outfitSets != null)
            source.AddRange(outfitSets);
          else
            source.Add(gcmds.DefaultOutfit);
          foreach (string str in source.Reverse<string>())
          {
            string o = str;
            OutfitSet outfitSet = gcmds.OutfitSets.SingleOrDefault<OutfitSet>((Func<OutfitSet, bool>) (x => x.Name == o));
            if (outfitSet != null)
            {
              foreach (OutfitSetItem outfitSetItem in outfitSet.Items.Reverse<OutfitSetItem>())
              {
                LODMesh lodMesh = new LODMesh();
                lodMesh.Load(Path.Combine(this.RylModelMeshFolder, outfitSetItem.Mesh));
                if (lodMesh.Model.Parts.Single<ModelPiece>().Vertexes.Count >= 3)
                {
                  ModelPiece modelPiece = lodMesh.Model.Parts.Single<ModelPiece>();
                  modelPiece.Name = (outfitSet.Name + "/" + Path.GetFileNameWithoutExtension(outfitSetItem.Mesh)).ToLower();
                  model.Parts.Add(modelPiece);
                  modelPiece.Texture = outfitSetItem.Texture;
                }
              }
            }
            else if (force)
              throw new KeyNotFoundException(o + " outfit not found in gcmds");
          }
          if (addAsExtra)
            this.ModelViewer.AddModel(model);
          else
            this.modelViewer.OpenModel(model);
        }
        catch (Exception ex)
        {
          if (!addAsExtra)
            this.modelViewer.OpenModel((Model) null);
          this.HandleError(ex);
        }
      }
    }

    public void HandleError(Exception ex)
    {
      LogDetailView.Instance.AddInfo(ex.ToString());
      this.ModelViewer.DisplayError = ex.Message;
    }

    private void SwitchActiveTab(
      System.Type tabTypeA,
      System.Type tabTypeB,
      EventHandler clickHandler,
      ToolStripMenuItem menuItem)
    {
      this.lastMenuClickHandler = clickHandler;
      bool flag1 = this.rYLColladaToolStripMenuItem.Checked;
      bool flag2 = tabTypeA == tabTypeB;
      System.Type findType = flag1 ? tabTypeA : tabTypeB;
      BaseTab baseTab = this.tabs.Single<BaseTab>((Func<BaseTab, bool>) (t => t.GetType() == findType));
      baseTab.Dock = DockStyle.Fill;
      this.mainPanel.Text = flag2 ? menuItem.Text : menuItem.Text + " (" + this.rYLColladaToolStripMenuItem.Text + ")";
      foreach (ToolStripMenuItem toolStripMenuItem in (ArrangedElementCollection) this.menuStrip1.Items)
      {
        if (toolStripMenuItem != this.rYLColladaToolStripMenuItem && toolStripMenuItem != menuItem)
          toolStripMenuItem.BackColor = SystemColors.Control;
      }
      menuItem.BackColor = Color.LightPink;
      this.mainPanel.Controls.Clear();
      this.mainPanel.Controls.Add((Control) baseTab);
      baseTab.SwitchedTo();
    }

    private void staticObjectToolStripMenuItem_Click(object sender, EventArgs e)
    {
      this.SwitchActiveTab(typeof (StaticToCollada), typeof (StaticToRyl), new EventHandler(this.staticObjectToolStripMenuItem_Click), this.staticObjectToolStripMenuItem);
    }

    private void gearr3amToolStripMenuItem_Click(object sender, EventArgs e)
    {
      this.SwitchActiveTab(typeof (GearToCollada), typeof (GearToRyl), new EventHandler(this.gearr3amToolStripMenuItem_Click), this.gearr3amToolStripMenuItem);
    }

    private void characterToolStripMenuItem_Click(object sender, EventArgs e)
    {
      this.SwitchActiveTab(typeof (CharacterToCollada), typeof (CharacterToRyl), new EventHandler(this.characterToolStripMenuItem_Click), this.characterToolStripMenuItem);
    }

    private void boundariesoctreeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      this.SwitchActiveTab(typeof (Boundary), typeof (Boundary), new EventHandler(this.boundariesoctreeToolStripMenuItem_Click), this.boundariesoctreeToolStripMenuItem);
    }

    private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      this.SwitchActiveTab(typeof (RYL_Model_Converter.GUI.Tabs.Settings), typeof (RYL_Model_Converter.GUI.Tabs.Settings), new EventHandler(this.settingsToolStripMenuItem_Click), this.settingsToolStripMenuItem);
    }

    private void rYLColladaToolStripMenuItem_Click(object sender, EventArgs e)
    {
      this.rYLColladaToolStripMenuItem.Checked = !this.rYLColladaToolStripMenuItem.Checked;
      this.rYLColladaToolStripMenuItem.Text = this.rYLColladaToolStripMenuItem.Checked ? "RYL->Collada" : "Collada->RYL";
      this.rYLColladaToolStripMenuItem.BackColor = this.rYLColladaToolStripMenuItem.Checked ? Color.LightSkyBlue : Color.LightGreen;
      if (this.lastMenuClickHandler == null)
        return;
      this.lastMenuClickHandler(sender, e);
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
      ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (Converter));
      this.baseSplitter = new SplitContainer();
      this.mainPanel = new GroupBox();
      this.animationListImages = new ImageList(this.components);
      this.menuStrip1 = new MenuStrip();
      this.staticObjectToolStripMenuItem = new ToolStripMenuItem();
      this.gearr3amToolStripMenuItem = new ToolStripMenuItem();
      this.characterToolStripMenuItem = new ToolStripMenuItem();
      this.boundariesoctreeToolStripMenuItem = new ToolStripMenuItem();
      this.toolStripMenuItem1 = new ToolStripMenuItem();
      this.rYLColladaToolStripMenuItem = new ToolStripMenuItem();
      this.toolStripMenuItem2 = new ToolStripMenuItem();
      this.settingsToolStripMenuItem = new ToolStripMenuItem();
      this.modelViewer = new ViewerPanel();
      this.baseSplitter.BeginInit();
      this.baseSplitter.Panel1.SuspendLayout();
      this.baseSplitter.Panel2.SuspendLayout();
      this.baseSplitter.SuspendLayout();
      this.menuStrip1.SuspendLayout();
      this.SuspendLayout();
      this.baseSplitter.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.baseSplitter.FixedPanel = FixedPanel.Panel1;
      this.baseSplitter.Location = new Point(0, 27);
      this.baseSplitter.Name = "baseSplitter";
      this.baseSplitter.Panel1.Controls.Add((Control) this.mainPanel);
      this.baseSplitter.Panel1.Padding = new Padding(5);
      this.baseSplitter.Panel2.Controls.Add((Control) this.modelViewer);
      this.baseSplitter.Panel2.Padding = new Padding(0, 0, 5, 5);
      this.baseSplitter.Size = new Size(1111, 728);
      this.baseSplitter.SplitterDistance = 684;
      this.baseSplitter.TabIndex = 0;
      this.mainPanel.Dock = DockStyle.Fill;
      this.mainPanel.Location = new Point(5, 5);
      this.mainPanel.Name = "mainPanel";
      this.mainPanel.Size = new Size(674, 718);
      this.mainPanel.TabIndex = 0;
      this.mainPanel.TabStop = false;
      this.mainPanel.Text = "mainPanel";
      this.animationListImages.ImageStream = (ImageListStreamer) componentResourceManager.GetObject("animationListImages.ImageStream");
      this.animationListImages.TransparentColor = Color.Transparent;
      this.animationListImages.Images.SetKeyName(0, "Glass-Box-Pictures.ico");
      this.animationListImages.Images.SetKeyName(1, "Public.ico");
      this.animationListImages.Images.SetKeyName(2, "script.ico");
      this.menuStrip1.Items.AddRange(new ToolStripItem[8]
      {
        (ToolStripItem) this.staticObjectToolStripMenuItem,
        (ToolStripItem) this.gearr3amToolStripMenuItem,
        (ToolStripItem) this.characterToolStripMenuItem,
        (ToolStripItem) this.boundariesoctreeToolStripMenuItem,
        (ToolStripItem) this.toolStripMenuItem1,
        (ToolStripItem) this.rYLColladaToolStripMenuItem,
        (ToolStripItem) this.toolStripMenuItem2,
        (ToolStripItem) this.settingsToolStripMenuItem
      });
      this.menuStrip1.Location = new Point(0, 0);
      this.menuStrip1.Name = "menuStrip1";
      this.menuStrip1.Size = new Size(1111, 24);
      this.menuStrip1.TabIndex = 9;
      this.menuStrip1.Text = "menuStrip1";
      this.staticObjectToolStripMenuItem.Name = "staticObjectToolStripMenuItem";
      this.staticObjectToolStripMenuItem.Size = new Size(110, 20);
      this.staticObjectToolStripMenuItem.Text = "Static object (r3s)";
      this.staticObjectToolStripMenuItem.Click += new EventHandler(this.staticObjectToolStripMenuItem_Click);
      this.gearr3amToolStripMenuItem.Name = "gearr3amToolStripMenuItem";
      this.gearr3amToolStripMenuItem.Size = new Size(82, 20);
      this.gearr3amToolStripMenuItem.Text = "Gear (z3am)";
      this.gearr3amToolStripMenuItem.Click += new EventHandler(this.gearr3amToolStripMenuItem_Click);
      this.characterToolStripMenuItem.Name = "characterToolStripMenuItem";
      this.characterToolStripMenuItem.Size = new Size(103, 20);
      this.characterToolStripMenuItem.Text = "Character (z3m)";
      this.characterToolStripMenuItem.Click += new EventHandler(this.characterToolStripMenuItem_Click);
      this.boundariesoctreeToolStripMenuItem.Name = "boundariesoctreeToolStripMenuItem";
      this.boundariesoctreeToolStripMenuItem.Size = new Size(98, 20);
      this.boundariesoctreeToolStripMenuItem.Text = "Boundary (oct)";
      this.boundariesoctreeToolStripMenuItem.Click += new EventHandler(this.boundariesoctreeToolStripMenuItem_Click);
      this.toolStripMenuItem1.Enabled = false;
      this.toolStripMenuItem1.Name = "toolStripMenuItem1";
      this.toolStripMenuItem1.Size = new Size(22, 20);
      this.toolStripMenuItem1.Text = "|";
      this.rYLColladaToolStripMenuItem.Name = "rYLColladaToolStripMenuItem";
      this.rYLColladaToolStripMenuItem.Size = new Size(98, 20);
      this.rYLColladaToolStripMenuItem.Text = "RYL -> Collada";
      this.rYLColladaToolStripMenuItem.Click += new EventHandler(this.rYLColladaToolStripMenuItem_Click);
      this.toolStripMenuItem2.Enabled = false;
      this.toolStripMenuItem2.Name = "toolStripMenuItem2";
      this.toolStripMenuItem2.Size = new Size(22, 20);
      this.toolStripMenuItem2.Text = "|";
      this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
      this.settingsToolStripMenuItem.Size = new Size(61, 20);
      this.settingsToolStripMenuItem.Text = "Settings";
      this.settingsToolStripMenuItem.Click += new EventHandler(this.settingsToolStripMenuItem_Click);
      this.modelViewer.Dock = DockStyle.Fill;
      this.modelViewer.Location = new Point(0, 0);
      this.modelViewer.Name = "modelViewer";
      this.modelViewer.Padding = new Padding(0, 5, 0, 0);
      this.modelViewer.Size = new Size(418, 723);
      this.modelViewer.TabIndex = 0;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(1111, 755);
      this.Controls.Add((Control) this.menuStrip1);
      this.Controls.Add((Control) this.baseSplitter);
      this.DoubleBuffered = true;
      this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
      this.MainMenuStrip = this.menuStrip1;
      this.Name = nameof (Converter);
      this.Text = nameof (Converter);
      this.Resize += new EventHandler(this.Converter_Resize);
      this.baseSplitter.Panel1.ResumeLayout(false);
      this.baseSplitter.Panel2.ResumeLayout(false);
      this.baseSplitter.EndInit();
      this.baseSplitter.ResumeLayout(false);
      this.menuStrip1.ResumeLayout(false);
      this.menuStrip1.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();
    }
  }
}
