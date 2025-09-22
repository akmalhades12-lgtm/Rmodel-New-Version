// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.FileSelectionPanel
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Popup
{
  [DefaultEvent("SelectionChanged")]
  public class FileSelectionPanel : UserControl
  {
    private string _folder;
    private string _multiFolderBase;
    private string[] _folders;
    private string _pattern = "";
    private string _filter = "";
    private bool _allowNew = true;
    private string[] _files;
    private bool _allowNone = false;
    private string _selection;
    private IContainer components = (IContainer) null;
    private WaterMarkTextBox txtFilter;
    private ListBox lstFiles;
    private ComboBox cmbFolders;
    private Button btnReload;

    public FileSelectionPanel()
    {
      this.InitializeComponent();
      this.AllowNoneItem = "<none>";
      this.ReloadFolderList();
    }

    public event Action<FileSelectionPanel, string> SelectionChanged;

    public string Folder
    {
      get => this._folder;
      set
      {
        if (value == this._folder)
          return;
        this._folder = value;
        this.ReloadFolder();
      }
    }

    public string[] Folders
    {
      get => this._folders;
      set
      {
        this._folders = value;
        this.ReloadFolderList();
      }
    }

    public string SearchPattern
    {
      get => this._pattern;
      set
      {
        if (value == this._folder)
          return;
        this._pattern = value;
        this.ReloadFolder();
      }
    }

    public bool AllowNew
    {
      get => this._allowNew;
      set
      {
        if (value == this._allowNew)
          return;
        this._allowNew = value;
        this.UpdateAllowNew();
      }
    }

    public string Filter
    {
      get => this._filter;
      set
      {
        if (this._filter == value)
          return;
        this._filter = value;
        this.ApplyFilter();
      }
    }

    public bool AllowNone
    {
      get => this._allowNone;
      set
      {
        if (this._allowNone == value)
          return;
        this._allowNone = value;
        this.ApplyAllowNone();
      }
    }

    public string AllowNoneItem { get; set; }

    public string NewItemExtension { get; set; }

    public void ReloadFolderList()
    {
      if (this._folders == null || this._folders.Length < 1)
      {
        if (!this.cmbFolders.Visible)
          return;
        this.cmbFolders.Visible = false;
        this.txtFilter.Top = 3;
        this.lstFiles.Top = 30;
        this.lstFiles.Height += 27;
        this.btnReload.Top = 33;
      }
      else
      {
        if (!this.cmbFolders.Visible)
        {
          this.cmbFolders.Visible = true;
          this.txtFilter.Top = 30;
          this.lstFiles.Top = 55;
          this.lstFiles.Height -= 27;
          this.btnReload.Top = 58;
        }
        this.cmbFolders.Items.Clear();
        this._multiFolderBase = ((IEnumerable<string>) this._folders).First<string>();
        foreach (string folder in this._folders)
        {
          for (int index = 0; index < Math.Max(folder.Length, this._multiFolderBase.Length); ++index)
          {
            if (!folder.StartsWith(this._multiFolderBase, StringComparison.CurrentCultureIgnoreCase))
              this._multiFolderBase = this._multiFolderBase.Substring(0, this._multiFolderBase.Length - 1);
          }
        }
        this.cmbFolders.Items.AddRange((object[]) ((IEnumerable<string>) this._folders).Select<string, string>((Func<string, string>) (x => x.Substring(this._multiFolderBase.Length))).ToArray<string>());
        this.cmbFolders.SelectedIndex = 0;
      }
    }

    public void ChangeSelectedFolderIndex(int index) => this.cmbFolders.SelectedIndex = index;

    public void ReloadFolder()
    {
      if (string.IsNullOrEmpty(this._folder))
        return;
      if (!Directory.Exists(this._folder))
      {
        this.lstFiles.BackColor = Color.LightPink;
      }
      else
      {
        this.lstFiles.BackColor = SystemColors.Window;
        this._files = ((IEnumerable<string>) Directory.GetFiles(this._folder, this._pattern, SearchOption.AllDirectories)).Select<string, string>((Func<string, string>) (x => x.Substring(this._folder.Length + 1))).ToArray<string>();
        this.ApplyFilter();
      }
    }

    private void UpdateAllowNew()
    {
      if (this._allowNew)
        this.txtFilter.WaterMarkText = "File list filter or new file name";
      else
        this.txtFilter.WaterMarkText = "File list filter";
    }

    private void ApplyFilter()
    {
      this.lstFiles.SuspendLayout();
      string selectedItem = (string) this.lstFiles.SelectedItem;
      this.lstFiles.Items.Clear();
      if (this._files != null && this._files.Length != 0)
      {
        foreach (string file in this._files)
        {
          if (this.filterMatch(file))
            this.lstFiles.Items.Add((object) file);
        }
        if (selectedItem != null && this.lstFiles.Items.Contains((object) selectedItem))
          this.lstFiles.SelectedItem = (object) selectedItem;
      }
      this.ApplyAllowNone();
      this.lstFiles.ResumeLayout();
      if (!(this.txtFilter.Text != this._filter))
        return;
      this.txtFilter.Text = this._filter;
    }

    private bool filterMatch(string file)
    {
      if (string.IsNullOrEmpty(this._filter) || file == "/")
        return true;
      if (this._filter.StartsWith("/") && this._filter.EndsWith("/") && this._filter.Length > 1)
        return file.ToLowerInvariant() == this._filter.Substring(1, this._filter.Length - 2).ToLowerInvariant();
      if (this._filter.StartsWith("/"))
        return file.ToLowerInvariant().StartsWith(this._filter.Substring(1).ToLowerInvariant());
      return this._filter.EndsWith("/") ? file.ToLowerInvariant().EndsWith(this._filter.Substring(0, this._filter.Length - 1).ToLowerInvariant()) : file.ToLowerInvariant().Contains(this._filter.ToLowerInvariant());
    }

    private void txtFilter_TextChanged(object sender, EventArgs e)
    {
      this.Filter = this.txtFilter.Text;
      if (!this.AllowNew)
        return;
      if (!string.IsNullOrWhiteSpace(this.Filter))
      {
        string name = string.IsNullOrEmpty(this.NewItemExtension) || this.Filter.ToLower().EndsWith(this.NewItemExtension.ToLower()) ? this.Filter : this.Filter + this.NewItemExtension;
        if (this.lstFiles.Items.OfType<string>().Contains<string>(name, (IEqualityComparer<string>) StringComparer.InvariantCultureIgnoreCase))
        {
          this.lstFiles.SelectedItem = (object) this.lstFiles.Items.OfType<string>().First<string>((Func<string, bool>) (x => x.ToLower() == name.ToLower()));
        }
        else
        {
          this.lstFiles.SelectedIndex = -1;
          this.SetSelection(name);
        }
      }
      else
        this.SetSelection((string) null);
    }

    private void lstFiles_SelectedIndexChanged(object sender, EventArgs e)
    {
      string selection = this.lstFiles.SelectedItem as string;
      if (selection == this.AllowNoneItem)
        selection = (string) null;
      this.SetSelection(selection);
    }

    private void SetSelection(string selection)
    {
      if (selection == "")
        selection = (string) null;
      if (!(selection != this._selection))
        return;
      this._selection = selection;
      if (this.SelectionChanged != null)
        this.SelectionChanged(this, selection);
    }

    public string Selection => this._selection;

    private void ApplyAllowNone()
    {
    }

    private void cmbFolders_SelectedIndexChanged(object sender, EventArgs e)
    {
      string selectedItem = (string) this.cmbFolders.SelectedItem;
      if (string.IsNullOrEmpty(selectedItem))
        this.Folder = this._multiFolderBase;
      else
        this.Folder = Path.Combine(this._multiFolderBase, selectedItem);
    }

    private void btnReload_Click(object sender, EventArgs e) => this.ReloadFolder();

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (FileSelectionPanel));
      this.lstFiles = new ListBox();
      this.cmbFolders = new ComboBox();
      this.btnReload = new Button();
      this.txtFilter = new WaterMarkTextBox();
      this.SuspendLayout();
      this.lstFiles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.lstFiles.FormattingEnabled = true;
      this.lstFiles.Location = new Point(3, 55);
      this.lstFiles.Name = "lstFiles";
      this.lstFiles.Size = new Size(380, 563);
      this.lstFiles.TabIndex = 1;
      this.lstFiles.SelectedIndexChanged += new EventHandler(this.lstFiles_SelectedIndexChanged);
      this.cmbFolders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.cmbFolders.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbFolders.FormattingEnabled = true;
      this.cmbFolders.Location = new Point(3, 3);
      this.cmbFolders.Name = "cmbFolders";
      this.cmbFolders.Size = new Size(380, 21);
      this.cmbFolders.TabIndex = 4;
      this.cmbFolders.SelectedIndexChanged += new EventHandler(this.cmbFolders_SelectedIndexChanged);
      this.btnReload.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnReload.BackColor = Color.White;
      this.btnReload.FlatStyle = FlatStyle.Flat;
      this.btnReload.ForeColor = Color.White;
      this.btnReload.Image = (Image) componentResourceManager.GetObject("btnReload.Image");
      this.btnReload.Location = new Point(338, 56);
      this.btnReload.Name = "btnReload";
      this.btnReload.Size = new Size(23, 23);
      this.btnReload.TabIndex = 5;
      this.btnReload.UseVisualStyleBackColor = false;
      this.btnReload.Click += new EventHandler(this.btnReload_Click);
      this.txtFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.txtFilter.Location = new Point(3, 30);
      this.txtFilter.Name = "txtFilter";
      this.txtFilter.Size = new Size(380, 20);
      this.txtFilter.TabIndex = 0;
      this.txtFilter.WaterMarkColor = Color.Gray;
      this.txtFilter.WaterMarkText = "File list filter";
      this.txtFilter.TextChanged += new EventHandler(this.txtFilter_TextChanged);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      this.Controls.Add((Control) this.btnReload);
      this.Controls.Add((Control) this.cmbFolders);
      this.Controls.Add((Control) this.txtFilter);
      this.Controls.Add((Control) this.lstFiles);
      this.Name = nameof (FileSelectionPanel);
      this.Size = new Size(386, 621);
      this.ResumeLayout(false);
      this.PerformLayout();
    }
  }
}
