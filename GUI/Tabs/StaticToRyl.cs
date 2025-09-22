// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Tabs.StaticToRyl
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
  public class StaticToRyl : BaseTab
  {
    private Model _objectImportOpenModel;
    private const string rylObjectRelativeFolder = "Objects\\Object";
    private const string rylHouseRelativeFolder = "Objects\\House";
    private const string rylObjectsInstanceRelativeFolder = "Objects\\Instance";
    private const string rylObjectsNatureRelativeFolder = "Objects\\Natureobject";
    private IContainer components = (IContainer) null;
    private TableLayoutPanel tableLayoutPanel7;
    private TableLayoutPanel tableLayoutPanel8;
    private GroupBox groupBox8;
    private FileSelectionPanel lstObjectImportOut;
    private GroupBox groupBox10;
    private FileSelectionPanel lstObjectImportIn;
    private GroupBox grpObjectImportMeshUpdate;
    private Panel panel1;
    private Button btnSave;

    public StaticToRyl() => this.InitializeComponent();

    public override void UpdateRylFolder()
    {
      this.lstObjectImportOut.Folders = new string[4]
      {
        this.RylObjectFolder,
        this.RylHouseFolder,
        this.RylObjectsInstanceFolder,
        this.RylObjectsNatureFolder
      };
    }

    public override void UpdateStudioExportFolder()
    {
      this.lstObjectImportIn.Folder = this.Base.StudioExportFolder;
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
    }

    private void lstObjectImportIn_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      if (this.lstObjectImportIn.Selection != null)
        this.Base.OpenColladaModel(Path.Combine(this.lstObjectImportIn.Folder, this.lstObjectImportIn.Selection));
      else
        this.Base.ModelViewer.OpenModel((Model) null);
      this._objectImportOpenModel = this.Base.ModelViewer.model;
      this.UpdateObjectImportStatus();
    }

    private void lstObjectImportOut_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      this.UpdateObjectImportStatus();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      NMesh nmesh1 = new NMesh();
      nmesh1.Model = this._objectImportOpenModel;
      nmesh1.IsCollision = false;
      nmesh1.IsLight = false;
      NMesh nmesh2 = nmesh1;
      try
      {
        string str = Path.Combine(this.lstObjectImportOut.Folder, this.lstObjectImportOut.Selection);
        string directoryName = Path.GetDirectoryName(str);
        if (!Directory.Exists(directoryName))
          Directory.CreateDirectory(directoryName);
        nmesh2.Save(str);
      }
      catch (Exception ex)
      {
        LogDetailView.Instance.AddInfo(ex.ToString());
      }
    }

    private void UpdateObjectImportStatus()
    {
      this.grpObjectImportMeshUpdate.Enabled = this._objectImportOpenModel != null && this.lstObjectImportOut.Selection != null;
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.tableLayoutPanel7 = new TableLayoutPanel();
      this.tableLayoutPanel8 = new TableLayoutPanel();
      this.panel1 = new Panel();
      this.grpObjectImportMeshUpdate = new GroupBox();
      this.btnSave = new Button();
      this.groupBox8 = new GroupBox();
      this.lstObjectImportOut = new FileSelectionPanel();
      this.groupBox10 = new GroupBox();
      this.lstObjectImportIn = new FileSelectionPanel();
      this.tableLayoutPanel7.SuspendLayout();
      this.tableLayoutPanel8.SuspendLayout();
      this.panel1.SuspendLayout();
      this.grpObjectImportMeshUpdate.SuspendLayout();
      this.groupBox8.SuspendLayout();
      this.groupBox10.SuspendLayout();
      this.SuspendLayout();
      this.tableLayoutPanel7.ColumnCount = 1;
      this.tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
      this.tableLayoutPanel7.Controls.Add((Control) this.tableLayoutPanel8, 0, 0);
      this.tableLayoutPanel7.Dock = DockStyle.Fill;
      this.tableLayoutPanel7.Location = new Point(0, 0);
      this.tableLayoutPanel7.Name = "tableLayoutPanel7";
      this.tableLayoutPanel7.RowCount = 1;
      this.tableLayoutPanel7.RowStyles.Add(new RowStyle());
      this.tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
      this.tableLayoutPanel7.Size = new Size(526, 573);
      this.tableLayoutPanel7.TabIndex = 3;
      this.tableLayoutPanel8.ColumnCount = 2;
      this.tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel8.Controls.Add((Control) this.panel1, 1, 0);
      this.tableLayoutPanel8.Controls.Add((Control) this.groupBox10, 0, 0);
      this.tableLayoutPanel8.Dock = DockStyle.Fill;
      this.tableLayoutPanel8.Location = new Point(3, 3);
      this.tableLayoutPanel8.Name = "tableLayoutPanel8";
      this.tableLayoutPanel8.RowCount = 1;
      this.tableLayoutPanel8.RowStyles.Add(new RowStyle());
      this.tableLayoutPanel8.Size = new Size(520, 567);
      this.tableLayoutPanel8.TabIndex = 19;
      this.panel1.Controls.Add((Control) this.grpObjectImportMeshUpdate);
      this.panel1.Controls.Add((Control) this.groupBox8);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(263, 3);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(254, 561);
      this.panel1.TabIndex = 5;
      this.grpObjectImportMeshUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.grpObjectImportMeshUpdate.Controls.Add((Control) this.btnSave);
      this.grpObjectImportMeshUpdate.Enabled = false;
      this.grpObjectImportMeshUpdate.Location = new Point(6, 505);
      this.grpObjectImportMeshUpdate.Name = "grpObjectImportMeshUpdate";
      this.grpObjectImportMeshUpdate.Size = new Size(245, 53);
      this.grpObjectImportMeshUpdate.TabIndex = 19;
      this.grpObjectImportMeshUpdate.TabStop = false;
      this.grpObjectImportMeshUpdate.Text = "Model";
      this.btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnSave.Location = new Point(164, 19);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 21);
      this.btnSave.TabIndex = 21;
      this.btnSave.Text = "Import";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.groupBox8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.groupBox8.Controls.Add((Control) this.lstObjectImportOut);
      this.groupBox8.Location = new Point(6, 3);
      this.groupBox8.Name = "groupBox8";
      this.groupBox8.Size = new Size(254, 496);
      this.groupBox8.TabIndex = 2;
      this.groupBox8.TabStop = false;
      this.groupBox8.Text = "RYL";
      this.lstObjectImportOut.AllowNew = true;
      this.lstObjectImportOut.AllowNone = false;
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
      this.lstObjectImportOut.Size = new Size(248, 477);
      this.lstObjectImportOut.TabIndex = 5;
      this.lstObjectImportOut.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstObjectImportOut_SelectionChanged);
      this.groupBox10.Controls.Add((Control) this.lstObjectImportIn);
      this.groupBox10.Dock = DockStyle.Fill;
      this.groupBox10.Location = new Point(3, 3);
      this.groupBox10.Name = "groupBox10";
      this.groupBox10.Size = new Size(254, 561);
      this.groupBox10.TabIndex = 1;
      this.groupBox10.TabStop = false;
      this.groupBox10.Text = "Collada";
      this.lstObjectImportIn.AllowNew = false;
      this.lstObjectImportIn.AllowNone = true;
      this.lstObjectImportIn.AllowNoneItem = "<none>";
      this.lstObjectImportIn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      this.lstObjectImportIn.Dock = DockStyle.Fill;
      this.lstObjectImportIn.Filter = "";
      this.lstObjectImportIn.Folder = (string) null;
      this.lstObjectImportIn.Folders = (string[]) null;
      this.lstObjectImportIn.Location = new Point(3, 16);
      this.lstObjectImportIn.Name = "lstObjectImportIn";
      this.lstObjectImportIn.NewItemExtension = (string) null;
      this.lstObjectImportIn.SearchPattern = "*.dae";
      this.lstObjectImportIn.Size = new Size(248, 542);
      this.lstObjectImportIn.TabIndex = 4;
      this.lstObjectImportIn.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstObjectImportIn_SelectionChanged);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Controls.Add((Control) this.tableLayoutPanel7);
      this.Name = nameof (StaticToRyl);
      this.Size = new Size(526, 573);
      this.tableLayoutPanel7.ResumeLayout(false);
      this.tableLayoutPanel8.ResumeLayout(false);
      this.panel1.ResumeLayout(false);
      this.grpObjectImportMeshUpdate.ResumeLayout(false);
      this.groupBox8.ResumeLayout(false);
      this.groupBox10.ResumeLayout(false);
      this.ResumeLayout(false);
    }
  }
}
