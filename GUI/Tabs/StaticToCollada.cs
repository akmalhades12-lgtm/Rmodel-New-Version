// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Tabs.StaticToCollada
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
  public class StaticToCollada : BaseTab
  {
    private Model _objectExportOpenModel;
    private const string rylObjectRelativeFolder = "Objects\\Object";
    private const string rylHouseRelativeFolder = "Objects\\House";
    private const string rylObjectsInstanceRelativeFolder = "Objects\\Instance";
    private const string rylObjectsNatureRelativeFolder = "Objects\\Natureobject";
    private IContainer components = (IContainer) null;
    private TableLayoutPanel tableLayoutPanel3;
    private TableLayoutPanel tableLayoutPanel6;
    private GroupBox groupBox7;
    private FileSelectionPanel lstObjectExportOut;
    private GroupBox groupBox4;
    private FileSelectionPanel lstObjectExportIn;
    private GroupBox grpObjectExportMeshUpdate;
    private Button btnSave;
    private Panel panel1;

    public StaticToCollada() => this.InitializeComponent();

    public override void UpdateRylFolder()
    {
      this.lstObjectExportIn.Folders = new string[4]
      {
        this.RylObjectFolder,
        this.RylHouseFolder,
        this.RylObjectsInstanceFolder,
        this.RylObjectsNatureFolder
      };
    }

    public override void UpdateStudioImportFolder()
    {
      this.lstObjectExportOut.Folder = this.Base.StudioImportFolder;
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
      this.Base.ModelViewer.OpenModel(this._objectExportOpenModel);
    }

    private void lstObjectExportIn_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      if (this.lstObjectExportIn.Selection == null)
      {
        this.Base.ModelViewer.OpenModel((Model) null);
      }
      else
      {
        try
        {
          NMesh nmesh = new NMesh();
          nmesh.Load(Path.Combine(this.lstObjectExportIn.Folder, this.lstObjectExportIn.Selection));
          nmesh.Model.TexturesFolder = this.Base.RylObjectTextureFolder;
          this.Base.ModelViewer.OpenModel(nmesh.Model);
        }
        catch (Exception ex)
        {
          this.Base.HandleError(ex);
          this.Base.ModelViewer.OpenModel((Model) null);
        }
      }
      this._objectExportOpenModel = this.Base.ModelViewer.model;
      this.UpdateObjectExportStatus();
    }

    private void lstObjectExportOut_SelectionChanged(FileSelectionPanel arg1, string arg2)
    {
      this.UpdateObjectExportStatus();
    }

    private void UpdateObjectExportStatus()
    {
      this.grpObjectExportMeshUpdate.Enabled = this._objectExportOpenModel != null && this.lstObjectExportOut.Selection != null;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      AutodeskCollada autodeskCollada1 = new AutodeskCollada();
      autodeskCollada1.Model = this._objectExportOpenModel;
      autodeskCollada1.ActiveAnimation = (string) null;
      AutodeskCollada autodeskCollada2 = autodeskCollada1;
      try
      {
        autodeskCollada2.Save(Path.Combine(this.lstObjectExportOut.Folder, this.lstObjectExportOut.Selection));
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
      this.tableLayoutPanel3 = new TableLayoutPanel();
      this.tableLayoutPanel6 = new TableLayoutPanel();
      this.panel1 = new Panel();
      this.grpObjectExportMeshUpdate = new GroupBox();
      this.btnSave = new Button();
      this.groupBox7 = new GroupBox();
      this.lstObjectExportOut = new FileSelectionPanel();
      this.groupBox4 = new GroupBox();
      this.lstObjectExportIn = new FileSelectionPanel();
      this.tableLayoutPanel3.SuspendLayout();
      this.tableLayoutPanel6.SuspendLayout();
      this.panel1.SuspendLayout();
      this.grpObjectExportMeshUpdate.SuspendLayout();
      this.groupBox7.SuspendLayout();
      this.groupBox4.SuspendLayout();
      this.SuspendLayout();
      this.tableLayoutPanel3.ColumnCount = 1;
      this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
      this.tableLayoutPanel3.Controls.Add((Control) this.tableLayoutPanel6, 0, 0);
      this.tableLayoutPanel3.Dock = DockStyle.Fill;
      this.tableLayoutPanel3.Location = new Point(0, 0);
      this.tableLayoutPanel3.Name = "tableLayoutPanel3";
      this.tableLayoutPanel3.RowCount = 1;
      this.tableLayoutPanel3.RowStyles.Add(new RowStyle());
      this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
      this.tableLayoutPanel3.Size = new Size(446, 581);
      this.tableLayoutPanel3.TabIndex = 2;
      this.tableLayoutPanel6.ColumnCount = 2;
      this.tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel6.Controls.Add((Control) this.panel1, 1, 0);
      this.tableLayoutPanel6.Controls.Add((Control) this.groupBox4, 0, 0);
      this.tableLayoutPanel6.Dock = DockStyle.Fill;
      this.tableLayoutPanel6.Location = new Point(3, 3);
      this.tableLayoutPanel6.Name = "tableLayoutPanel6";
      this.tableLayoutPanel6.RowCount = 1;
      this.tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
      this.tableLayoutPanel6.Size = new Size(440, 575);
      this.tableLayoutPanel6.TabIndex = 19;
      this.panel1.Controls.Add((Control) this.grpObjectExportMeshUpdate);
      this.panel1.Controls.Add((Control) this.groupBox7);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(223, 3);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(214, 569);
      this.panel1.TabIndex = 20;
      this.grpObjectExportMeshUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.grpObjectExportMeshUpdate.Controls.Add((Control) this.btnSave);
      this.grpObjectExportMeshUpdate.Enabled = false;
      this.grpObjectExportMeshUpdate.Location = new Point(3, 513);
      this.grpObjectExportMeshUpdate.Name = "grpObjectExportMeshUpdate";
      this.grpObjectExportMeshUpdate.Size = new Size(205, 53);
      this.grpObjectExportMeshUpdate.TabIndex = 19;
      this.grpObjectExportMeshUpdate.TabStop = false;
      this.grpObjectExportMeshUpdate.Text = "Model";
      this.btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnSave.Location = new Point(124, 19);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 21);
      this.btnSave.TabIndex = 20;
      this.btnSave.Text = "Export";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.groupBox7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.groupBox7.Controls.Add((Control) this.lstObjectExportOut);
      this.groupBox7.Location = new Point(3, 3);
      this.groupBox7.Name = "groupBox7";
      this.groupBox7.Size = new Size(208, 504);
      this.groupBox7.TabIndex = 2;
      this.groupBox7.TabStop = false;
      this.groupBox7.Text = "Collada";
      this.lstObjectExportOut.AllowNew = true;
      this.lstObjectExportOut.AllowNone = false;
      this.lstObjectExportOut.AllowNoneItem = "<none>";
      this.lstObjectExportOut.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.lstObjectExportOut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      this.lstObjectExportOut.Filter = "";
      this.lstObjectExportOut.Folder = (string) null;
      this.lstObjectExportOut.Folders = (string[]) null;
      this.lstObjectExportOut.Location = new Point(3, 16);
      this.lstObjectExportOut.Name = "lstObjectExportOut";
      this.lstObjectExportOut.NewItemExtension = ".dae";
      this.lstObjectExportOut.SearchPattern = "*.dae";
      this.lstObjectExportOut.Size = new Size(202, 482);
      this.lstObjectExportOut.TabIndex = 5;
      this.lstObjectExportOut.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstObjectExportOut_SelectionChanged);
      this.groupBox4.Controls.Add((Control) this.lstObjectExportIn);
      this.groupBox4.Dock = DockStyle.Fill;
      this.groupBox4.Location = new Point(3, 3);
      this.groupBox4.Name = "groupBox4";
      this.groupBox4.Size = new Size(214, 569);
      this.groupBox4.TabIndex = 1;
      this.groupBox4.TabStop = false;
      this.groupBox4.Text = "RYL";
      this.lstObjectExportIn.AllowNew = false;
      this.lstObjectExportIn.AllowNone = true;
      this.lstObjectExportIn.AllowNoneItem = "<none>";
      this.lstObjectExportIn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      this.lstObjectExportIn.Dock = DockStyle.Fill;
      this.lstObjectExportIn.Filter = "";
      this.lstObjectExportIn.Folder = (string) null;
      this.lstObjectExportIn.Folders = (string[]) null;
      this.lstObjectExportIn.Location = new Point(3, 16);
      this.lstObjectExportIn.Name = "lstObjectExportIn";
      this.lstObjectExportIn.NewItemExtension = (string) null;
      this.lstObjectExportIn.SearchPattern = "*.r3s";
      this.lstObjectExportIn.Size = new Size(208, 550);
      this.lstObjectExportIn.TabIndex = 4;
      this.lstObjectExportIn.SelectionChanged += new Action<FileSelectionPanel, string>(this.lstObjectExportIn_SelectionChanged);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Controls.Add((Control) this.tableLayoutPanel3);
      this.Name = nameof (StaticToCollada);
      this.Size = new Size(446, 581);
      this.tableLayoutPanel3.ResumeLayout(false);
      this.tableLayoutPanel6.ResumeLayout(false);
      this.panel1.ResumeLayout(false);
      this.grpObjectExportMeshUpdate.ResumeLayout(false);
      this.groupBox7.ResumeLayout(false);
      this.groupBox4.ResumeLayout(false);
      this.ResumeLayout(false);
    }
  }
}
