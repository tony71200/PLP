namespace StitchingImage
{
    partial class ProcessDialog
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._lblTitle = new System.Windows.Forms.Label();
            this._lblGroup = new System.Windows.Forms.Label();
            this._lblOrder = new System.Windows.Forms.Label();
            this._lblImages = new System.Windows.Forms.Label();
            this._lblElapsed = new System.Windows.Forms.Label();
            this._progressBar = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // _lblTitle
            // 
            this._lblTitle.AutoSize = true;
            this._lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this._lblTitle.Location = new System.Drawing.Point(18, 16);
            this._lblTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Size = new System.Drawing.Size(188, 29);
            this._lblTitle.TabIndex = 0;
            this._lblTitle.Text = "Stitching images";
            // 
            // _lblGroup
            // 
            this._lblGroup.AutoSize = true;
            this._lblGroup.Location = new System.Drawing.Point(20, 58);
            this._lblGroup.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this._lblGroup.Name = "_lblGroup";
            this._lblGroup.Size = new System.Drawing.Size(81, 25);
            this._lblGroup.TabIndex = 1;
            this._lblGroup.Text = "Group: -";
            // 
            // _lblOrder
            // 
            this._lblOrder.AutoSize = true;
            this._lblOrder.Location = new System.Drawing.Point(20, 93);
            this._lblOrder.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this._lblOrder.Name = "_lblOrder";
            this._lblOrder.Size = new System.Drawing.Size(85, 25);
            this._lblOrder.TabIndex = 2;
            this._lblOrder.Text = "Order: -";
            // 
            // _lblImages
            // 
            this._lblImages.AutoSize = true;
            this._lblImages.Location = new System.Drawing.Point(20, 128);
            this._lblImages.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this._lblImages.Name = "_lblImages";
            this._lblImages.Size = new System.Drawing.Size(90, 25);
            this._lblImages.TabIndex = 3;
            this._lblImages.Text = "Images: -";
            // 
            // _lblElapsed
            // 
            this._lblElapsed.AutoSize = true;
            this._lblElapsed.Location = new System.Drawing.Point(20, 163);
            this._lblElapsed.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this._lblElapsed.Name = "_lblElapsed";
            this._lblElapsed.Size = new System.Drawing.Size(98, 25);
            this._lblElapsed.TabIndex = 4;
            this._lblElapsed.Text = "Elapsed: -";
            // 
            // _progressBar
            // 
            this._progressBar.Location = new System.Drawing.Point(24, 204);
            this._progressBar.Margin = new System.Windows.Forms.Padding(6);
            this._progressBar.Name = "_progressBar";
            this._progressBar.Size = new System.Drawing.Size(564, 30);
            this._progressBar.TabIndex = 5;
            // 
            // ProcessDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(612, 252);
            this.Controls.Add(this._progressBar);
            this.Controls.Add(this._lblElapsed);
            this.Controls.Add(this._lblImages);
            this.Controls.Add(this._lblOrder);
            this.Controls.Add(this._lblGroup);
            this.Controls.Add(this._lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProcessDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Processing";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.Label _lblGroup;
        private System.Windows.Forms.Label _lblOrder;
        private System.Windows.Forms.Label _lblImages;
        private System.Windows.Forms.Label _lblElapsed;
        private System.Windows.Forms.ProgressBar _progressBar;
    }
}
