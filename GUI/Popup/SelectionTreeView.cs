// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.SelectionTreeView
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Popup
{
  internal class SelectionTreeView : TreeView
  {
    private TreeNode _lastNode;

    public SelectionTreeView() => this.HideSelection = true;

    protected override void OnValidating(CancelEventArgs e)
    {
      base.OnValidating(e);
      if (this.SelectedNode == null)
        return;
      this.SelectedNode.BackColor = SystemColors.Highlight;
      this._lastNode = this.SelectedNode;
    }

    protected override void OnAfterSelect(TreeViewEventArgs e)
    {
      base.OnAfterSelect(e);
      if (this._lastNode != null)
        this._lastNode.BackColor = this.BackColor;
      if (this.SelectedNode == null)
        return;
      this.SelectedNode.BackColor = SystemColors.Highlight;
      this._lastNode = this.SelectedNode;
    }
  }
}
