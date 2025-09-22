// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Tabs.Settings
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using RYL_Model_Converter.GUI.Popup;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Tabs
{
  public class Settings : BaseTab
  {
    private const string rylModelRelativeFolder = "Character\\Data";
    private const string rylModelTexturesRelativeFolder = "Character\\Data\\Texture";
    private const string rylModelMeshRelativeFolder = "Character\\Data\\Mesh";
    private const string rylAttachmentMeshRelativeFolder = "Character\\Data\\Amesh";
    private const string rylModelAnimationRelativeFolder = "Character\\Data\\Ani";
    private const string rylObjectRelativeFolder = "Objects\\Object";
    private const string rylHouseRelativeFolder = "Objects\\House";
    private const string rylObjectsInstanceRelativeFolder = "Objects\\Instance";
    private const string rylObjectsNatureRelativeFolder = "Objects\\Natureobject";
    private const string rylObjectTextureRelativeFolder = "Texture\\Object";
    private const string rylOctreeRelativeFolder = "Octree";
    private static string[] rylRelativeFolders = new string[11]
    {
      "Character\\Data",
      "Character\\Data\\Texture",
      "Character\\Data\\Mesh",
      "Character\\Data\\Amesh",
      "Character\\Data\\Ani",
      "Objects\\Object",
      "Objects\\House",
      "Objects\\Instance",
      "Objects\\Natureobject",
      "Texture\\Object",
      "Octree"
    };
    private IContainer components = (IContainer) null;
    private GroupBox groupBox11;
    private CryptoPanel cryptoSkey;
    private GroupBox groupBox6;
    private Button btnBrowse3dsmaxImportFolder;
    private TextBox txt3dsmaxImport;
    private GroupBox groupBox5;
    private Button btnBrowseRylFolder;
    private TextBox txtRylFolder;
    private FolderBrowserDialog folderBrowserDialog;
    private ToolTip toolTip1;
    private GroupBox groupBox1;
    private TextBox txtNotepad;

    public Settings() => this.InitializeComponent();

    public override void ConfigLoaded()
    {
      this.txtRylFolder.Text = this.Base.RylFolder;
      this.txt3dsmaxImport.Text = this.Base.StudioImportFolder;
      this.cryptoSkey.CryptoSerialized = RYL_Model_Converter.Properties.Settings.Default.SkeyCrypto;
      this.txtNotepad.Text = RYL_Model_Converter.Properties.Settings.Default.SettingsNotepad;
    }

    private void btnBrowseRylFolder_Click(object sender, EventArgs e)
    {
      this.folderBrowserDialog.SelectedPath = this.Base.RylFolder;
      this.folderBrowserDialog.Description = "Select RYL game client root folder";
      if (this.folderBrowserDialog.ShowDialog() != DialogResult.OK)
        return;
      this.txtRylFolder.Text = this.folderBrowserDialog.SelectedPath;
    }

    private void btnBrowse3dsmaxImportFolder_Click(object sender, EventArgs e)
    {
      this.folderBrowserDialog.SelectedPath = this.Base.StudioImportFolder;
      this.folderBrowserDialog.Description = "Select folder to take collada files from";
      if (this.folderBrowserDialog.ShowDialog() != DialogResult.OK)
        return;
      this.txt3dsmaxImport.Text = this.folderBrowserDialog.SelectedPath;
    }

    private void txtRylFolder_TextChanged(object sender, EventArgs e)
    {
      bool flag1 = Directory.Exists(this.txtRylFolder.Text);
      List<string> values = new List<string>();
      foreach (string rylRelativeFolder in Settings.rylRelativeFolders)
      {
        bool flag2 = Directory.Exists(Path.Combine(this.txtRylFolder.Text, rylRelativeFolder));
        flag1 &= flag2;
        if (!flag2)
          values.Add(rylRelativeFolder);
      }
      if (flag1)
      {
        if (this.txtRylFolder.BackColor != SystemColors.Window)
          this.txtRylFolder.BackColor = SystemColors.Window;
        this.Base.RylFolder = this.txtRylFolder.Text;
        this.toolTip1.SetToolTip((Control) this.txtRylFolder, "RYL Folder");
      }
      else
      {
        if (this.txtRylFolder.BackColor != Color.OrangeRed)
          this.txtRylFolder.BackColor = Color.OrangeRed;
        this.Base.RylFolder = (string) null;
        this.toolTip1.SetToolTip((Control) this.txtRylFolder, "RYL Folder needs to contain the following sub-folders:\r\n\t" + string.Join("\r\n\t", (IEnumerable<string>) values));
      }
    }

    private void txt3dsmaxImport_TextChanged(object sender, EventArgs e)
    {
      if (Directory.Exists(this.txt3dsmaxImport.Text))
      {
        if (this.txt3dsmaxImport.BackColor != SystemColors.Window)
          this.txt3dsmaxImport.BackColor = SystemColors.Window;
        this.Base.StudioImportFolder = this.txt3dsmaxImport.Text;
        this.Base.StudioExportFolder = this.txt3dsmaxImport.Text;
        this.toolTip1.SetToolTip((Control) this.txt3dsmaxImport, "Collada folder");
      }
      else
      {
        if (this.txt3dsmaxImport.BackColor != Color.OrangeRed)
          this.txt3dsmaxImport.BackColor = Color.OrangeRed;
        this.Base.StudioImportFolder = (string) null;
        this.Base.StudioExportFolder = (string) null;
        this.toolTip1.SetToolTip((Control) this.txt3dsmaxImport, "Collada folder must be an existing folder");
      }
    }

    private void cryptoSkey_Changed(CryptoPanel arg1)
    {
      if (this.cryptoSkey.IsValidValue)
      {
        RYL_Model_Converter.Properties.Settings.Default.SkeyCrypto = this.cryptoSkey.CryptoSerialized;
        RYL_Model_Converter.Properties.Settings.Default.GcmdsCrypto = this.cryptoSkey.CryptoSerialized;
        this.Base.SaveConfig();
        this.toolTip1.SetToolTip((Control) this.cryptoSkey.txtValue, "Key used for *.skey and *.gcmds files encryption");
      }
      else
        this.toolTip1.SetToolTip((Control) this.cryptoSkey.txtValue, "Invalid value");
    }

    private void txtNotepad_TextChanged(object sender, EventArgs e)
    {
      RYL_Model_Converter.Properties.Settings.Default.SettingsNotepad = this.txtNotepad.Text;
      this.Base.SaveConfig();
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
      this.groupBox11 = new GroupBox();
      this.cryptoSkey = new CryptoPanel();
      this.groupBox6 = new GroupBox();
      this.btnBrowse3dsmaxImportFolder = new Button();
      this.txt3dsmaxImport = new TextBox();
      this.groupBox5 = new GroupBox();
      this.btnBrowseRylFolder = new Button();
      this.txtRylFolder = new TextBox();
      this.folderBrowserDialog = new FolderBrowserDialog();
      this.toolTip1 = new ToolTip(this.components);
      this.groupBox1 = new GroupBox();
      this.txtNotepad = new TextBox();
      this.groupBox11.SuspendLayout();
      this.groupBox6.SuspendLayout();
      this.groupBox5.SuspendLayout();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      this.groupBox11.Controls.Add((Control) this.cryptoSkey);
      this.groupBox11.Location = new Point(3, 133);
      this.groupBox11.Name = "groupBox11";
      this.groupBox11.Size = new Size(387, 83);
      this.groupBox11.TabIndex = 6;
      this.groupBox11.TabStop = false;
      this.groupBox11.Text = "Cryptography key";
      this.cryptoSkey.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.cryptoSkey.Crypto = new byte[0];
      this.cryptoSkey.CryptoSerialized = "0,";
      this.cryptoSkey.CryptoType = 0;
      this.cryptoSkey.IsValidValue = true;
      this.cryptoSkey.Location = new Point(9, 25);
      this.cryptoSkey.Name = "cryptoSkey";
      this.cryptoSkey.Size = new Size(372, 52);
      this.cryptoSkey.TabIndex = 2;
      this.cryptoSkey.Changed += new Action<CryptoPanel>(this.cryptoSkey_Changed);
      this.groupBox6.Controls.Add((Control) this.btnBrowse3dsmaxImportFolder);
      this.groupBox6.Controls.Add((Control) this.txt3dsmaxImport);
      this.groupBox6.Location = new Point(3, 68);
      this.groupBox6.Name = "groupBox6";
      this.groupBox6.Size = new Size(387, 59);
      this.groupBox6.TabIndex = 5;
      this.groupBox6.TabStop = false;
      this.groupBox6.Text = "Collada folder";
      this.btnBrowse3dsmaxImportFolder.Location = new Point(304, 21);
      this.btnBrowse3dsmaxImportFolder.Name = "btnBrowse3dsmaxImportFolder";
      this.btnBrowse3dsmaxImportFolder.Size = new Size(77, 21);
      this.btnBrowse3dsmaxImportFolder.TabIndex = 1;
      this.btnBrowse3dsmaxImportFolder.Text = "Browse";
      this.btnBrowse3dsmaxImportFolder.UseVisualStyleBackColor = true;
      this.btnBrowse3dsmaxImportFolder.Click += new EventHandler(this.btnBrowse3dsmaxImportFolder_Click);
      this.txt3dsmaxImport.Location = new Point(9, 21);
      this.txt3dsmaxImport.Name = "txt3dsmaxImport";
      this.txt3dsmaxImport.Size = new Size(290, 20);
      this.txt3dsmaxImport.TabIndex = 0;
      this.toolTip1.SetToolTip((Control) this.txt3dsmaxImport, "Collada folder");
      this.txt3dsmaxImport.TextChanged += new EventHandler(this.txt3dsmaxImport_TextChanged);
      this.groupBox5.Controls.Add((Control) this.btnBrowseRylFolder);
      this.groupBox5.Controls.Add((Control) this.txtRylFolder);
      this.groupBox5.Location = new Point(3, 3);
      this.groupBox5.Name = "groupBox5";
      this.groupBox5.Size = new Size(387, 59);
      this.groupBox5.TabIndex = 4;
      this.groupBox5.TabStop = false;
      this.groupBox5.Text = "RYL folder";
      this.btnBrowseRylFolder.Location = new Point(304, 19);
      this.btnBrowseRylFolder.Name = "btnBrowseRylFolder";
      this.btnBrowseRylFolder.Size = new Size(77, 21);
      this.btnBrowseRylFolder.TabIndex = 1;
      this.btnBrowseRylFolder.Text = "Browse";
      this.btnBrowseRylFolder.UseVisualStyleBackColor = true;
      this.btnBrowseRylFolder.Click += new EventHandler(this.btnBrowseRylFolder_Click);
      this.txtRylFolder.Location = new Point(9, 19);
      this.txtRylFolder.Name = "txtRylFolder";
      this.txtRylFolder.Size = new Size(290, 20);
      this.txtRylFolder.TabIndex = 0;
      this.toolTip1.SetToolTip((Control) this.txtRylFolder, "RYL Folder");
      this.txtRylFolder.TextChanged += new EventHandler(this.txtRylFolder_TextChanged);
      this.folderBrowserDialog.ShowNewFolderButton = false;
      this.groupBox1.Controls.Add((Control) this.txtNotepad);
      this.groupBox1.Location = new Point(3, 222);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new Size(387, 292);
      this.groupBox1.TabIndex = 7;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Notepad";
      this.txtNotepad.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.txtNotepad.Location = new Point(9, 19);
      this.txtNotepad.Multiline = true;
      this.txtNotepad.Name = "txtNotepad";
      this.txtNotepad.Size = new Size(369, 264);
      this.txtNotepad.TabIndex = 0;
      this.txtNotepad.TextChanged += new EventHandler(this.txtNotepad_TextChanged);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Controls.Add((Control) this.groupBox1);
      this.Controls.Add((Control) this.groupBox11);
      this.Controls.Add((Control) this.groupBox6);
      this.Controls.Add((Control) this.groupBox5);
      this.Name = nameof (Settings);
      this.Size = new Size(403, 517);
      this.groupBox11.ResumeLayout(false);
      this.groupBox6.ResumeLayout(false);
      this.groupBox6.PerformLayout();
      this.groupBox5.ResumeLayout(false);
      this.groupBox5.PerformLayout();
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.ResumeLayout(false);
    }
  }
}
