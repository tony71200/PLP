namespace AH01Simulator
{
    partial class Simulator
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
            this.lbl_host = new System.Windows.Forms.Label();
            this._txtHost = new System.Windows.Forms.TextBox();
            this._btnConnect = new System.Windows.Forms.Button();
            this._txtPort = new System.Windows.Forms.TextBox();
            this.lbl_port = new System.Windows.Forms.Label();
            this._root = new System.Windows.Forms.TableLayoutPanel();
            this.tb_connect = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.grp_simulate = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this._cbCases = new System.Windows.Forms.ComboBox();
            this._btnSendCase = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this._rtbSent = new System.Windows.Forms.RichTextBox();
            this._dgvParams = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this._rtbReceived = new System.Windows.Forms.RichTextBox();
            this._statusStrip = new System.Windows.Forms.StatusStrip();
            this._lblDot = new System.Windows.Forms.ToolStripStatusLabel();
            this._lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this._root.SuspendLayout();
            this.tb_connect.SuspendLayout();
            this.grp_simulate.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._dgvParams)).BeginInit();
            this.groupBox2.SuspendLayout();
            this._statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_host
            // 
            this.lbl_host.AutoSize = true;
            this.lbl_host.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_host.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lbl_host.Location = new System.Drawing.Point(3, 0);
            this.lbl_host.Name = "lbl_host";
            this.lbl_host.Size = new System.Drawing.Size(49, 33);
            this.lbl_host.TabIndex = 0;
            this.lbl_host.Text = "Host: ";
            this.lbl_host.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _txtHost
            // 
            this._txtHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtHost.Location = new System.Drawing.Point(58, 3);
            this._txtHost.Name = "_txtHost";
            this._txtHost.Size = new System.Drawing.Size(88, 22);
            this._txtHost.TabIndex = 1;
            this._txtHost.Text = "127.0.0.1";
            // 
            // _btnConnect
            // 
            this._btnConnect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnConnect.Location = new System.Drawing.Point(420, 3);
            this._btnConnect.Name = "_btnConnect";
            this._btnConnect.Size = new System.Drawing.Size(75, 23);
            this._btnConnect.TabIndex = 2;
            this._btnConnect.Text = "Connect";
            this._btnConnect.UseVisualStyleBackColor = true;
            this._btnConnect.Click += new System.EventHandler(this._btnConnect_Click);
            // 
            // _txtPort
            // 
            this._txtPort.Location = new System.Drawing.Point(197, 3);
            this._txtPort.Name = "_txtPort";
            this._txtPort.Size = new System.Drawing.Size(84, 22);
            this._txtPort.TabIndex = 3;
            this._txtPort.Text = "7000";
            // 
            // lbl_port
            // 
            this.lbl_port.AutoSize = true;
            this.lbl_port.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_port.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lbl_port.Location = new System.Drawing.Point(152, 0);
            this.lbl_port.Name = "lbl_port";
            this.lbl_port.Size = new System.Drawing.Size(39, 33);
            this.lbl_port.TabIndex = 4;
            this.lbl_port.Text = "Port: ";
            this.lbl_port.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _root
            // 
            this._root.ColumnCount = 1;
            this._root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._root.Controls.Add(this.tb_connect, 0, 0);
            this._root.Controls.Add(this.grp_simulate, 0, 1);
            this._root.Controls.Add(this.groupBox1, 0, 2);
            this._root.Controls.Add(this.groupBox2, 0, 3);
            this._root.Dock = System.Windows.Forms.DockStyle.Fill;
            this._root.Location = new System.Drawing.Point(0, 0);
            this._root.Name = "_root";
            this._root.Padding = new System.Windows.Forms.Padding(10);
            this._root.RowCount = 4;
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 146F));
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this._root.Size = new System.Drawing.Size(524, 450);
            this._root.TabIndex = 2;
            // 
            // tb_connect
            // 
            this.tb_connect.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.tb_connect.ColumnCount = 6;
            this.tb_connect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tb_connect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tb_connect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tb_connect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tb_connect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tb_connect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tb_connect.Controls.Add(this._btnConnect, 5, 0);
            this.tb_connect.Controls.Add(this._txtPort, 3, 0);
            this.tb_connect.Controls.Add(this.lbl_port, 2, 0);
            this.tb_connect.Controls.Add(this.lbl_host, 0, 0);
            this.tb_connect.Controls.Add(this._txtHost, 1, 0);
            this.tb_connect.Controls.Add(this.panel2, 4, 0);
            this.tb_connect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tb_connect.Location = new System.Drawing.Point(13, 13);
            this.tb_connect.Name = "tb_connect";
            this.tb_connect.RowCount = 1;
            this.tb_connect.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tb_connect.Size = new System.Drawing.Size(498, 33);
            this.tb_connect.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(287, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(88, 27);
            this.panel2.TabIndex = 5;
            // 
            // grp_simulate
            // 
            this.grp_simulate.Controls.Add(this.tableLayoutPanel1);
            this.grp_simulate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grp_simulate.Location = new System.Drawing.Point(13, 52);
            this.grp_simulate.Name = "grp_simulate";
            this.grp_simulate.Size = new System.Drawing.Size(498, 66);
            this.grp_simulate.TabIndex = 1;
            this.grp_simulate.TabStop = false;
            this.grp_simulate.Text = "Simulate Case";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.tableLayoutPanel1.Controls.Add(this._cbCases, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this._btnSendCase, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 18);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(492, 45);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // _cbCases
            // 
            this._cbCases.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cbCases.FormattingEnabled = true;
            this._cbCases.Location = new System.Drawing.Point(3, 3);
            this._cbCases.Name = "_cbCases";
            this._cbCases.Size = new System.Drawing.Size(370, 20);
            this._cbCases.TabIndex = 0;
            this._cbCases.SelectedIndexChanged += new System.EventHandler(this._cbCases_SelectedIndexChanged);
            // 
            // _btnSendCase
            // 
            this._btnSendCase.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnSendCase.Location = new System.Drawing.Point(414, 3);
            this._btnSendCase.Name = "_btnSendCase";
            this._btnSendCase.Size = new System.Drawing.Size(75, 23);
            this._btnSendCase.TabIndex = 1;
            this._btnSendCase.Text = "Send";
            this._btnSendCase.UseVisualStyleBackColor = true;
            this._btnSendCase.Click += new System.EventHandler(this._btnSendCase_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.splitContainer1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(13, 124);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(498, 140);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Send logger";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(3, 18);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this._rtbSent);
            this.splitContainer1.Panel1MinSize = 200;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this._dgvParams);
            this.splitContainer1.Panel2MinSize = 220;
            this.splitContainer1.Size = new System.Drawing.Size(492, 119);
            this.splitContainer1.SplitterDistance = 260;
            this.splitContainer1.TabIndex = 0;
            // 
            // _rtbSent
            // 
            this._rtbSent.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rtbSent.Location = new System.Drawing.Point(0, 0);
            this._rtbSent.Name = "_rtbSent";
            this._rtbSent.ReadOnly = true;
            this._rtbSent.Size = new System.Drawing.Size(260, 119);
            this._rtbSent.TabIndex = 0;
            this._rtbSent.Text = "";
            this._rtbSent.WordWrap = false;
            // 
            // _dgvParams
            // 
            this._dgvParams.AllowUserToAddRows = false;
            this._dgvParams.AllowUserToDeleteRows = false;
            this._dgvParams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._dgvParams.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this._dgvParams.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._dgvParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this._dgvParams.Location = new System.Drawing.Point(0, 0);
            this._dgvParams.MultiSelect = false;
            this._dgvParams.Name = "_dgvParams";
            this._dgvParams.RowHeadersVisible = false;
            this._dgvParams.RowTemplate.Height = 24;
            this._dgvParams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this._dgvParams.Size = new System.Drawing.Size(228, 119);
            this._dgvParams.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this._rtbReceived);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(13, 270);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(498, 167);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Received logger";
            // 
            // _rtbReceived
            // 
            this._rtbReceived.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rtbReceived.Location = new System.Drawing.Point(3, 18);
            this._rtbReceived.Name = "_rtbReceived";
            this._rtbReceived.ReadOnly = true;
            this._rtbReceived.Size = new System.Drawing.Size(492, 146);
            this._rtbReceived.TabIndex = 0;
            this._rtbReceived.Text = "";
            this._rtbReceived.WordWrap = false;
            // 
            // _statusStrip
            // 
            this._statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._lblDot,
            this._lblStatus});
            this._statusStrip.Location = new System.Drawing.Point(0, 425);
            this._statusStrip.Name = "_statusStrip";
            this._statusStrip.Size = new System.Drawing.Size(524, 25);
            this._statusStrip.SizingGrip = false;
            this._statusStrip.TabIndex = 3;
            this._statusStrip.Text = "statusStrip1";
            // 
            // _lblDot
            // 
            this._lblDot.BackColor = System.Drawing.SystemColors.Control;
            this._lblDot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._lblDot.Name = "_lblDot";
            this._lblDot.Padding = new System.Windows.Forms.Padding(6, 3, 6, 2);
            this._lblDot.Size = new System.Drawing.Size(26, 20);
            this._lblDot.Text = "●";
            // 
            // _lblStatus
            // 
            this._lblStatus.Name = "_lblStatus";
            this._lblStatus.Size = new System.Drawing.Size(79, 20);
            this._lblStatus.Text = "Disconnected";
            // 
            // Simulator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(524, 450);
            this.Controls.Add(this._statusStrip);
            this.Controls.Add(this._root);
            this.Name = "Simulator";
            this.Text = "AH01 Simulator - WinForms (.NET Framework 4.8)";
            this._root.ResumeLayout(false);
            this.tb_connect.ResumeLayout(false);
            this.tb_connect.PerformLayout();
            this.grp_simulate.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._dgvParams)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this._statusStrip.ResumeLayout(false);
            this._statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox _txtPort;
        private System.Windows.Forms.Button _btnConnect;
        private System.Windows.Forms.TextBox _txtHost;
        private System.Windows.Forms.Label lbl_host;
        private System.Windows.Forms.Label lbl_port;
        private System.Windows.Forms.TableLayoutPanel _root;
        private System.Windows.Forms.TableLayoutPanel tb_connect;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox grp_simulate;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ComboBox _cbCases;
        private System.Windows.Forms.Button _btnSendCase;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.RichTextBox _rtbSent;
        private System.Windows.Forms.DataGridView _dgvParams;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RichTextBox _rtbReceived;
        private System.Windows.Forms.StatusStrip _statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel _lblDot;
        private System.Windows.Forms.ToolStripStatusLabel _lblStatus;
    }
}

