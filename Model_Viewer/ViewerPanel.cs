// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Model_Viewer.ViewerPanel
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.Model_Viewer
{
  public class ViewerPanel : UserControl
  {
    private IContainer components = (IContainer) null;
    private Viewer pnlViewer;
    private GroupBox groupBox1;
    private CheckBox chkVertex;
    private CheckBox chkBones;
    private CheckBox chkWireframe;
    private CheckBox chkOrbit;
    private CheckBox chkOrigin;
    private CheckBox chkAnimation;

    public Viewer Viewer => this.pnlViewer;

    public ViewerPanel()
    {
      this.InitializeComponent();
      this.chkVertex.Checked = this.pnlViewer.Vertexes;
      this.chkBones.Checked = this.pnlViewer.Bones;
      this.chkWireframe.Checked = this.pnlViewer.Wire;
      this.chkOrbit.Checked = this.pnlViewer.Orbit;
      this.chkOrigin.Checked = this.pnlViewer.IdentMesh;
      this.chkAnimation.Checked = this.pnlViewer.Animation;
    }

    internal void OpenModel(Model rylModel) => this.pnlViewer.OpenModel(rylModel);

    private void chkVertex_CheckedChanged(object sender, EventArgs e)
    {
      this.pnlViewer.Vertexes = this.chkVertex.Checked;
    }

    private void chkBones_CheckedChanged(object sender, EventArgs e)
    {
      this.pnlViewer.Bones = this.chkBones.Checked;
    }

    private void chkWireframe_CheckedChanged(object sender, EventArgs e)
    {
      this.pnlViewer.Wire = this.chkWireframe.Checked;
    }

    private void chkOrbit_CheckedChanged(object sender, EventArgs e)
    {
      this.pnlViewer.Orbit = this.chkOrbit.Checked;
    }

    private void chkOrigin_CheckedChanged(object sender, EventArgs e)
    {
      this.pnlViewer.IdentMesh = this.chkOrigin.Checked;
    }

    private void chkAnimation_CheckedChanged(object sender, EventArgs e)
    {
      this.pnlViewer.Animation = this.chkAnimation.Checked;
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.groupBox1 = new GroupBox();
      this.pnlViewer = new Viewer();
      this.chkVertex = new CheckBox();
      this.chkBones = new CheckBox();
      this.chkWireframe = new CheckBox();
      this.chkOrbit = new CheckBox();
      this.chkOrigin = new CheckBox();
      this.chkAnimation = new CheckBox();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      this.groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.groupBox1.Controls.Add((Control) this.pnlViewer);
      this.groupBox1.Location = new Point(0, 23);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new Size(448, 439);
      this.groupBox1.TabIndex = 3;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Model";
      this.pnlViewer.Animation = true;
      this.pnlViewer.Bones = false;
      this.pnlViewer.DisplayError = (string) null;
      this.pnlViewer.Dock = DockStyle.Fill;
      this.pnlViewer.IdentMesh = false;
      this.pnlViewer.Location = new Point(3, 16);
      this.pnlViewer.Name = "pnlViewer";
      this.pnlViewer.Orbit = true;
      this.pnlViewer.Pause = false;
      this.pnlViewer.Size = new Size(442, 420);
      this.pnlViewer.TabIndex = 2;
      this.pnlViewer.Text = "Model viewer";
      this.pnlViewer.Vertexes = false;
      this.pnlViewer.Wire = false;
      this.chkVertex.AutoSize = true;
      this.chkVertex.Location = new Point(3, 0);
      this.chkVertex.Name = "chkVertex";
      this.chkVertex.Size = new Size(56, 17);
      this.chkVertex.TabIndex = 4;
      this.chkVertex.Text = "Vertex";
      this.chkVertex.UseVisualStyleBackColor = true;
      this.chkVertex.CheckedChanged += new EventHandler(this.chkVertex_CheckedChanged);
      this.chkBones.AutoSize = true;
      this.chkBones.Location = new Point(65, 0);
      this.chkBones.Name = "chkBones";
      this.chkBones.Size = new Size(56, 17);
      this.chkBones.TabIndex = 5;
      this.chkBones.Text = "Bones";
      this.chkBones.UseVisualStyleBackColor = true;
      this.chkBones.CheckedChanged += new EventHandler(this.chkBones_CheckedChanged);
      this.chkWireframe.AutoSize = true;
      this.chkWireframe.Location = new Point((int) sbyte.MaxValue, 0);
      this.chkWireframe.Name = "chkWireframe";
      this.chkWireframe.Size = new Size(77, 17);
      this.chkWireframe.TabIndex = 6;
      this.chkWireframe.Text = "Wire frame";
      this.chkWireframe.UseVisualStyleBackColor = true;
      this.chkWireframe.CheckedChanged += new EventHandler(this.chkWireframe_CheckedChanged);
      this.chkOrbit.AutoSize = true;
      this.chkOrbit.Location = new Point(210, 0);
      this.chkOrbit.Name = "chkOrbit";
      this.chkOrbit.Size = new Size(48, 17);
      this.chkOrbit.TabIndex = 7;
      this.chkOrbit.Text = "Orbit";
      this.chkOrbit.UseVisualStyleBackColor = true;
      this.chkOrbit.CheckedChanged += new EventHandler(this.chkOrbit_CheckedChanged);
      this.chkOrigin.AutoSize = true;
      this.chkOrigin.Location = new Point(264, 0);
      this.chkOrigin.Name = "chkOrigin";
      this.chkOrigin.Size = new Size(53, 17);
      this.chkOrigin.TabIndex = 8;
      this.chkOrigin.Text = "Origin";
      this.chkOrigin.UseVisualStyleBackColor = true;
      this.chkOrigin.CheckedChanged += new EventHandler(this.chkOrigin_CheckedChanged);
      this.chkAnimation.AutoSize = true;
      this.chkAnimation.Location = new Point(323, 0);
      this.chkAnimation.Name = "chkAnimation";
      this.chkAnimation.Size = new Size(72, 17);
      this.chkAnimation.TabIndex = 9;
      this.chkAnimation.Text = "Animation";
      this.chkAnimation.UseVisualStyleBackColor = true;
      this.chkAnimation.CheckedChanged += new EventHandler(this.chkAnimation_CheckedChanged);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Controls.Add((Control) this.chkAnimation);
      this.Controls.Add((Control) this.chkOrigin);
      this.Controls.Add((Control) this.chkOrbit);
      this.Controls.Add((Control) this.chkWireframe);
      this.Controls.Add((Control) this.chkBones);
      this.Controls.Add((Control) this.chkVertex);
      this.Controls.Add((Control) this.groupBox1);
      this.Name = nameof (ViewerPanel);
      this.Padding = new Padding(0, 5, 0, 0);
      this.Size = new Size(448, 462);
      this.groupBox1.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();
    }
  }
}
