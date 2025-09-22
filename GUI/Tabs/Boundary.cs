// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Tabs.Boundary
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using RYL_Model_Converter.Entity.FileTypes;
using RYL_Model_Converter.GUI.Popup;
using RYL_Model_Converter.Model_Viewer;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Tabs
{
  public class Boundary : BaseTab
  {
    private Model _objectImportOpenModel;
    private OctreeScene _openOctree;
    private const string rylObjectRelativeFolder = "Objects\\Object";
    private const string rylHouseRelativeFolder = "Objects\\House";
    private const string rylObjectsInstanceRelativeFolder = "Objects\\Instance";
    private const string rylObjectsNatureRelativeFolder = "Objects\\Natureobject";
    private IContainer components = (IContainer) null;
    private GroupBox grpHouseImportOctreeUpdate;
    private NumericUpDown numHouseImportOctreeExtraRoom;
    private Label label6;
    private NumericUpDown numHouseImportOctreeDepth;
    private Label label5;
    private GroupBox groupBox8;
    private FileSelectionPanel lstObjectImportOut;
    private ToolTip toolTip1;
    private Button btnUpdate;
    private Button btnPreview;
    private Button btnShow;

    public Boundary() => this.InitializeComponent();

    public override void ConfigLoaded()
    {
      this.numHouseImportOctreeDepth.Value = RYL_Model_Converter.Properties.Settings.Default.OctreeDepth;
      this.numHouseImportOctreeExtraRoom.Value = RYL_Model_Converter.Properties.Settings.Default.OctreeExtraRoom;
    }

    public override void UpdateRylFolder()
    {
      this.lstObjectImportOut.Folders = new string[4]
      {
        this.RylObjectFolder,
        this.RylHouseFolder,
        this.RylObjectsInstanceFolder,
        this.RylObjectsNatureFolder
      };
      this.lstObjectImportOut.ChangeSelectedFolderIndex(1);
    }

    public string RylObjectFolder
    {
      get
      {
        return this.Base.RylFolder == null ? (string) null : Path.Combine(this.Base.RylFolder, "Objects\\Object");
      }
    }

    public string RylHouseFolder
    {
      get
      {
        return this.Base.RylFolder == null ? (string) null : Path.Combine(this.Base.RylFolder, "Objects\\House");
      }
    }

    public string RylObjectsInstanceFolder
    {
      get
      {
        return this.Base.RylFolder == null ? (string) null : Path.Combine(this.Base.RylFolder, "Objects\\Instance");
      }
    }

    public string RylObjectsNatureFolder
    {
      get
      {
        return this.Base.RylFolder == null ? (string) null : Path.Combine(this.Base.RylFolder, "Objects\\Natureobject");
      }
    }

    public override void SwitchedTo()
    {
      this.Base.ModelViewer.OpenModel(this._objectImportOpenModel);
      if (this._openOctree == null)
        return;
      this.Base.ModelViewer.AddModel(this._openOctree.Model);
    }

    private void lstObjectImportOut_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      if (this.lstObjectImportOut.Selection == null)
      {
        this.Base.ModelViewer.OpenModel((Model) null);
      }
      else
      {
        try
        {
          NMesh nmesh = new NMesh();
          nmesh.Load(Path.Combine(this.lstObjectImportOut.Folder, this.lstObjectImportOut.Selection));
          nmesh.Model.TexturesFolder = this.Base.RylObjectTextureFolder;
          this.Base.ModelViewer.OpenModel(nmesh.Model);
        }
        catch (Exception ex)
        {
          this.Base.HandleError(ex);
          this.Base.ModelViewer.OpenModel((Model) null);
        }
      }
      this._objectImportOpenModel = this.Base.ModelViewer.model;
      this.UpdateObjectImportStatus();
      this.btnShow_Click((object) null, (EventArgs) null);
    }

    private void UpdateObjectImportStatus()
    {
      this.grpHouseImportOctreeUpdate.Enabled = this._objectImportOpenModel != null && this.lstObjectImportOut.Selection != null;
      this.grpHouseImportOctreeUpdate.BackColor = Color.Transparent;
    }

    private void numHouseImportOctreeDepth_ValueChanged(object sender, EventArgs e)
    {
      RYL_Model_Converter.Properties.Settings.Default.OctreeDepth = this.numHouseImportOctreeDepth.Value;
      this.Base.SaveConfig();
    }

    private void numHouseImportOctreeExtraRoom_ValueChanged(object sender, EventArgs e)
    {
      RYL_Model_Converter.Properties.Settings.Default.OctreeExtraRoom = this.numHouseImportOctreeExtraRoom.Value;
      this.Base.SaveConfig();
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
      if (string.IsNullOrEmpty(this.lstObjectImportOut.Selection))
        return;
      string path2 = Path.GetFileNameWithoutExtension(this.lstObjectImportOut.Selection) + ".oct";
      this.Base.UseWaitCursor = true;
      Application.DoEvents();
      try
      {
        OctreeScene.Save(Path.Combine(this.Base.RylOctreeFolder, path2), this._objectImportOpenModel, (int) this.numHouseImportOctreeDepth.Value, (float) this.numHouseImportOctreeExtraRoom.Value);
      }
      finally
      {
        this.Base.UseWaitCursor = false;
      }
      this.UpdateObjectImportStatus();
    }

    private void btnPreview_Click(object sender, EventArgs e)
    {
      this.Base.ModelViewer.extraModels.Clear();
      if (string.IsNullOrEmpty(this.lstObjectImportOut.Selection))
        return;
      this._openOctree = new OctreeScene();
      this.Base.UseWaitCursor = true;
      Application.DoEvents();
      try
      {
        this._openOctree.ApplyFromModel(this._objectImportOpenModel, (int) this.numHouseImportOctreeDepth.Value, (float) this.numHouseImportOctreeExtraRoom.Value);
      }
      finally
      {
        this.Base.UseWaitCursor = false;
      }
      this._openOctree.CreateModel();
      this.Base.ModelViewer.AddModel(this._openOctree.Model);
    }

    private void btnShow_Click(object sender, EventArgs e)
    {
      this.Base.ModelViewer.extraModels.Clear();
      if (string.IsNullOrEmpty(this.lstObjectImportOut.Selection))
        return;
      string str = Path.Combine(this.Base.RylOctreeFolder, Path.GetFileNameWithoutExtension(this.lstObjectImportOut.Selection) + ".oct");
      if (File.Exists(str))
      {
        this._openOctree = new OctreeScene();
        this._openOctree.Load(str);
        this.Base.ModelViewer.AddModel(this._openOctree.Model);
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
      this.components = (IContainer) new System.ComponentModel.Container();
      ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (Boundary));
      this.grpHouseImportOctreeUpdate = new GroupBox();
      this.btnShow = new Button();
      this.btnUpdate = new Button();
      this.btnPreview = new Button();
      this.numHouseImportOctreeExtraRoom = new NumericUpDown();
      this.label6 = new Label();
      this.numHouseImportOctreeDepth = new NumericUpDown();
      this.label5 = new Label();
      this.groupBox8 = new GroupBox();
      this.lstObjectImportOut = new FileSelectionPanel();
      this.toolTip1 = new ToolTip(this.components);
      this.grpHouseImportOctreeUpdate.SuspendLayout();
      this.numHouseImportOctreeExtraRoom.BeginInit();
      this.numHouseImportOctreeDepth.BeginInit();
      this.groupBox8.SuspendLayout();
      this.SuspendLayout();
      this.grpHouseImportOctreeUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.grpHouseImportOctreeUpdate.Controls.Add((Control) this.btnShow);
      this.grpHouseImportOctreeUpdate.Controls.Add((Control) this.btnUpdate);
      this.grpHouseImportOctreeUpdate.Controls.Add((Control) this.btnPreview);
      this.grpHouseImportOctreeUpdate.Controls.Add((Control) this.numHouseImportOctreeExtraRoom);
      this.grpHouseImportOctreeUpdate.Controls.Add((Control) this.label6);
      this.grpHouseImportOctreeUpdate.Controls.Add((Control) this.numHouseImportOctreeDepth);
      this.grpHouseImportOctreeUpdate.Controls.Add((Control) this.label5);
      this.grpHouseImportOctreeUpdate.Enabled = false;
      this.grpHouseImportOctreeUpdate.Location = new Point(3, 382);
      this.grpHouseImportOctreeUpdate.Name = "grpHouseImportOctreeUpdate";
      this.grpHouseImportOctreeUpdate.Size = new Size(322, 104);
      this.grpHouseImportOctreeUpdate.TabIndex = 23;
      this.grpHouseImportOctreeUpdate.TabStop = false;
      this.grpHouseImportOctreeUpdate.Text = "Boundingbox";
      this.btnShow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnShow.Location = new Point(198, 17);
      this.btnShow.Name = "btnShow";
      this.btnShow.Size = new Size(118, 23);
      this.btnShow.TabIndex = 18;
      this.btnShow.Text = "Show existing";
      this.btnShow.UseVisualStyleBackColor = true;
      this.btnShow.Click += new EventHandler(this.btnShow_Click);
      this.btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnUpdate.Location = new Point(198, 75);
      this.btnUpdate.Name = "btnUpdate";
      this.btnUpdate.Size = new Size(118, 23);
      this.btnUpdate.TabIndex = 17;
      this.btnUpdate.Text = "Generate && Save";
      this.btnUpdate.UseVisualStyleBackColor = true;
      this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);
      this.btnPreview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnPreview.Location = new Point(198, 46);
      this.btnPreview.Name = "btnPreview";
      this.btnPreview.Size = new Size(118, 23);
      this.btnPreview.TabIndex = 16;
      this.btnPreview.Text = "Generate && Show";
      this.btnPreview.UseVisualStyleBackColor = true;
      this.btnPreview.Click += new EventHandler(this.btnPreview_Click);
      this.numHouseImportOctreeExtraRoom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.numHouseImportOctreeExtraRoom.DecimalPlaces = 2;
      this.numHouseImportOctreeExtraRoom.Location = new Point(71, 45);
      this.numHouseImportOctreeExtraRoom.Maximum = new Decimal(new int[4]
      {
        1000,
        0,
        0,
        0
      });
      this.numHouseImportOctreeExtraRoom.Name = "numHouseImportOctreeExtraRoom";
      this.numHouseImportOctreeExtraRoom.Size = new Size(66, 20);
      this.numHouseImportOctreeExtraRoom.TabIndex = 14;
      this.numHouseImportOctreeExtraRoom.TextAlign = HorizontalAlignment.Right;
      this.toolTip1.SetToolTip((Control) this.numHouseImportOctreeExtraRoom, componentResourceManager.GetString("numHouseImportOctreeExtraRoom.ToolTip"));
      this.numHouseImportOctreeExtraRoom.Value = new Decimal(new int[4]
      {
        100,
        0,
        0,
        0
      });
      this.numHouseImportOctreeExtraRoom.ValueChanged += new EventHandler(this.numHouseImportOctreeExtraRoom_ValueChanged);
      this.label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.label6.AutoSize = true;
      this.label6.Location = new Point(6, 47);
      this.label6.Name = "label6";
      this.label6.Size = new Size(39, 13);
      this.label6.TabIndex = 13;
      this.label6.Text = "Margin";
      this.toolTip1.SetToolTip((Control) this.label6, componentResourceManager.GetString("label6.ToolTip"));
      this.numHouseImportOctreeDepth.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.numHouseImportOctreeDepth.Location = new Point(71, 19);
      this.numHouseImportOctreeDepth.Maximum = new Decimal(new int[4]
      {
        9,
        0,
        0,
        0
      });
      this.numHouseImportOctreeDepth.Minimum = new Decimal(new int[4]
      {
        1,
        0,
        0,
        0
      });
      this.numHouseImportOctreeDepth.Name = "numHouseImportOctreeDepth";
      this.numHouseImportOctreeDepth.Size = new Size(66, 20);
      this.numHouseImportOctreeDepth.TabIndex = 12;
      this.numHouseImportOctreeDepth.TextAlign = HorizontalAlignment.Right;
      this.toolTip1.SetToolTip((Control) this.numHouseImportOctreeDepth, componentResourceManager.GetString("numHouseImportOctreeDepth.ToolTip"));
      this.numHouseImportOctreeDepth.Value = new Decimal(new int[4]
      {
        4,
        0,
        0,
        0
      });
      this.numHouseImportOctreeDepth.ValueChanged += new EventHandler(this.numHouseImportOctreeDepth_ValueChanged);
      this.label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.label5.AutoSize = true;
      this.label5.Location = new Point(6, 21);
      this.label5.Name = "label5";
      this.label5.Size = new Size(44, 13);
      this.label5.TabIndex = 11;
      this.label5.Text = "Division";
      this.toolTip1.SetToolTip((Control) this.label5, componentResourceManager.GetString("label5.ToolTip"));
      this.groupBox8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.groupBox8.Controls.Add((Control) this.lstObjectImportOut);
      this.groupBox8.Location = new Point(3, 3);
      this.groupBox8.Name = "groupBox8";
      this.groupBox8.Size = new Size(325, 373);
      this.groupBox8.TabIndex = 24;
      this.groupBox8.TabStop = false;
      this.groupBox8.Text = "RYL";
      this.lstObjectImportOut.AllowNew = false;
      this.lstObjectImportOut.AllowNone = true;
      this.lstObjectImportOut.AllowNoneItem = "<none>";
      this.lstObjectImportOut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      this.lstObjectImportOut.Dock = DockStyle.Fill;
      this.lstObjectImportOut.Filter = "";
      this.lstObjectImportOut.Folder = (string) null;
      this.lstObjectImportOut.Folders = (string[]) null;
      this.lstObjectImportOut.Location = new Point(3, 16);
      this.lstObjectImportOut.Name = "lstObjectImportOut";
      this.lstObjectImportOut.NewItemExtension = ".r3s";
      this.lstObjectImportOut.SearchPattern = "*.r3s";
      this.lstObjectImportOut.Size = new Size(319, 354);
      this.lstObjectImportOut.TabIndex = 5;
      this.lstObjectImportOut.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstObjectImportOut_SelectionChanged);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Controls.Add((Control) this.groupBox8);
      this.Controls.Add((Control) this.grpHouseImportOctreeUpdate);
      this.Name = nameof (Boundary);
      this.Size = new Size(331, 489);
      this.grpHouseImportOctreeUpdate.ResumeLayout(false);
      this.grpHouseImportOctreeUpdate.PerformLayout();
      this.numHouseImportOctreeExtraRoom.EndInit();
      this.numHouseImportOctreeDepth.EndInit();
      this.groupBox8.ResumeLayout(false);
      this.ResumeLayout(false);
    }
  }
}
