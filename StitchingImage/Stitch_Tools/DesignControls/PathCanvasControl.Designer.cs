namespace StitchingImage.Stitch_Tools.DesignControls
{
    partial class PathCanvasControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.statusStripTraversal = new System.Windows.Forms.StatusStrip();
            this.statusLabelTraversal = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStripTraversal.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStripTraversal
            // 
            this.statusStripTraversal.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStripTraversal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabelTraversal});
            this.statusStripTraversal.Location = new System.Drawing.Point(0, 0);
            this.statusStripTraversal.Name = "statusStripTraversal";
            this.statusStripTraversal.Size = new System.Drawing.Size(150, 22);
            this.statusStripTraversal.SizingGrip = false;
            this.statusStripTraversal.TabIndex = 0;
            this.statusStripTraversal.Text = "statusStripTraversal";
            // 
            // statusLabelTraversal
            // 
            this.statusLabelTraversal.Name = "statusLabelTraversal";
            this.statusLabelTraversal.Size = new System.Drawing.Size(0, 17);
            // 
            // PathCanvasControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.Controls.Add(this.statusStripTraversal);
            this.Name = "PathCanvasControl";
            this.statusStripTraversal.ResumeLayout(false);
            this.statusStripTraversal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStripTraversal;
        private System.Windows.Forms.ToolStripStatusLabel statusLabelTraversal;
    }
}
