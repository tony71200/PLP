namespace StitchingImage
{
    partial class MainForm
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
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.tool_layout = new System.Windows.Forms.TableLayoutPanel();
            this.manual_panel = new System.Windows.Forms.Panel();
            this._lblPreviewMp = new System.Windows.Forms.Label();
            this._nudPreviewMp = new System.Windows.Forms.NumericUpDown();
            this._lblSaveMode = new System.Windows.Forms.Label();
            this._cmbSaveMode = new System.Windows.Forms.ComboBox();
            this._btnOutputBrowse = new System.Windows.Forms.Button();
            this._txtOutput = new System.Windows.Forms.TextBox();
            this._lblOutput = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this._cmbRobotDir = new System.Windows.Forms.ComboBox();
            this._cmbCorner = new System.Windows.Forms.ComboBox();
            this._nudRow = new System.Windows.Forms.NumericUpDown();
            this._btnSelectFolder = new System.Windows.Forms.Button();
            this._nudGap = new System.Windows.Forms.NumericUpDown();
            this.lbl_dir = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.IP_panel = new System.Windows.Forms.Panel();
            this.run_btn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this._cmbMode = new System.Windows.Forms.ComboBox();
            this._chkStartRTL = new System.Windows.Forms.CheckBox();
            this.cnt_btn = new System.Windows.Forms.Button();
            this._chkInvertX = new System.Windows.Forms.CheckBox();
            this.tcp_txt = new System.Windows.Forms.TextBox();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this._lblStatus = new System.Windows.Forms.Label();
            this.splitOrderPrev = new System.Windows.Forms.SplitContainer();
            this._canvas = new StitchingImage.Stitch_Tools.PathCanvasControl();
            this._lstGroups = new System.Windows.Forms.ListBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this._offsetPreview = new StitchingImage.Stitch_Tools.OffsetPreviewControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this._lstLog = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.tool_layout.SuspendLayout();
            this.manual_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._nudPreviewMp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._nudRow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._nudGap)).BeginInit();
            this.IP_panel.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitOrderPrev)).BeginInit();
            this.splitOrderPrev.Panel1.SuspendLayout();
            this.splitOrderPrev.Panel2.SuspendLayout();
            this.splitOrderPrev.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 0);
            this.splitMain.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.tool_layout);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.splitMain.Panel2.Controls.Add(this.tabControlMain);
            this.splitMain.Size = new System.Drawing.Size(1502, 750);
            this.splitMain.SplitterDistance = 175;
            this.splitMain.TabIndex = 0;
            // 
            // tool_layout
            // 
            this.tool_layout.ColumnCount = 2;
            this.tool_layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tool_layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tool_layout.Controls.Add(this.manual_panel, 1, 0);
            this.tool_layout.Controls.Add(this.IP_panel, 0, 0);
            this.tool_layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tool_layout.Location = new System.Drawing.Point(0, 0);
            this.tool_layout.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tool_layout.Name = "tool_layout";
            this.tool_layout.RowCount = 1;
            this.tool_layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tool_layout.Size = new System.Drawing.Size(1502, 175);
            this.tool_layout.TabIndex = 0;
            // 
            // manual_panel
            // 
            this.manual_panel.AutoScroll = true;
            this.manual_panel.Controls.Add(this._lblPreviewMp);
            this.manual_panel.Controls.Add(this._nudPreviewMp);
            this.manual_panel.Controls.Add(this._lblSaveMode);
            this.manual_panel.Controls.Add(this._cmbSaveMode);
            this.manual_panel.Controls.Add(this._btnOutputBrowse);
            this.manual_panel.Controls.Add(this._txtOutput);
            this.manual_panel.Controls.Add(this._lblOutput);
            this.manual_panel.Controls.Add(this.label5);
            this.manual_panel.Controls.Add(this.label4);
            this.manual_panel.Controls.Add(this._cmbRobotDir);
            this.manual_panel.Controls.Add(this._cmbCorner);
            this.manual_panel.Controls.Add(this._nudRow);
            this.manual_panel.Controls.Add(this._btnSelectFolder);
            this.manual_panel.Controls.Add(this._nudGap);
            this.manual_panel.Controls.Add(this.lbl_dir);
            this.manual_panel.Controls.Add(this.label2);
            this.manual_panel.Controls.Add(this.label1);
            this.manual_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.manual_panel.Location = new System.Drawing.Point(757, 6);
            this.manual_panel.Margin = new System.Windows.Forms.Padding(6);
            this.manual_panel.Name = "manual_panel";
            this.manual_panel.Size = new System.Drawing.Size(739, 163);
            this.manual_panel.TabIndex = 0;
            // 
            // _lblPreviewMp
            // 
            this._lblPreviewMp.AutoSize = true;
            this._lblPreviewMp.Location = new System.Drawing.Point(4, 192);
            this._lblPreviewMp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this._lblPreviewMp.Name = "_lblPreviewMp";
            this._lblPreviewMp.Size = new System.Drawing.Size(123, 25);
            this._lblPreviewMp.TabIndex = 16;
            this._lblPreviewMp.Text = "preview_mp";
            // 
            // _nudPreviewMp
            // 
            this._nudPreviewMp.DecimalPlaces = 1;
            this._nudPreviewMp.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this._nudPreviewMp.Location = new System.Drawing.Point(168, 188);
            this._nudPreviewMp.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._nudPreviewMp.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this._nudPreviewMp.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this._nudPreviewMp.Name = "_nudPreviewMp";
            this._nudPreviewMp.Size = new System.Drawing.Size(100, 31);
            this._nudPreviewMp.TabIndex = 15;
            this._nudPreviewMp.Value = new decimal(new int[] {
            100,
            0,
            0,
            65536});
            // 
            // _lblSaveMode
            // 
            this._lblSaveMode.AutoSize = true;
            this._lblSaveMode.Location = new System.Drawing.Point(4, 154);
            this._lblSaveMode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this._lblSaveMode.Name = "_lblSaveMode";
            this._lblSaveMode.Size = new System.Drawing.Size(104, 25);
            this._lblSaveMode.TabIndex = 14;
            this._lblSaveMode.Text = "save_mode";
            // 
            // _cmbSaveMode
            // 
            this._cmbSaveMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbSaveMode.FormattingEnabled = true;
            this._cmbSaveMode.Items.AddRange(new object[] {
            "Preview",
            "Full"});
            this._cmbSaveMode.Location = new System.Drawing.Point(168, 148);
            this._cmbSaveMode.Margin = new System.Windows.Forms.Padding(6);
            this._cmbSaveMode.Name = "_cmbSaveMode";
            this._cmbSaveMode.Size = new System.Drawing.Size(238, 33);
            this._cmbSaveMode.TabIndex = 13;
            this._cmbSaveMode.SelectedIndexChanged += new System.EventHandler(this.SaveModeChanged);
            // 
            // _btnOutputBrowse
            // 
            this._btnOutputBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnOutputBrowse.Location = new System.Drawing.Point(604, 38);
            this._btnOutputBrowse.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._btnOutputBrowse.Name = "_btnOutputBrowse";
            this._btnOutputBrowse.Size = new System.Drawing.Size(125, 31);
            this._btnOutputBrowse.TabIndex = 12;
            this._btnOutputBrowse.Text = "Browse";
            this._btnOutputBrowse.UseVisualStyleBackColor = true;
            this._btnOutputBrowse.Click += new System.EventHandler(this.SelectOutputFolder);
            // 
            // _txtOutput
            // 
            this._txtOutput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txtOutput.Location = new System.Drawing.Point(168, 40);
            this._txtOutput.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._txtOutput.Name = "_txtOutput";
            this._txtOutput.Size = new System.Drawing.Size(426, 31);
            this._txtOutput.TabIndex = 11;
            // 
            // _lblOutput
            // 
            this._lblOutput.AutoSize = true;
            this._lblOutput.Location = new System.Drawing.Point(4, 44);
            this._lblOutput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this._lblOutput.Name = "_lblOutput";
            this._lblOutput.Size = new System.Drawing.Size(67, 25);
            this._lblOutput.TabIndex = 10;
            this._lblOutput.Text = "Output";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(345, 124);
            this.label5.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 25);
            this.label5.TabIndex = 10;
            this.label5.Text = "Robot Dir";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(341, 86);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(128, 25);
            this.label4.TabIndex = 9;
            this.label4.Text = "Start Corner";
            // 
            // _cmbRobotDir
            // 
            this._cmbRobotDir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbRobotDir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbRobotDir.FormattingEnabled = true;
            this._cmbRobotDir.Items.AddRange(new object[] {
            "Left",
            "Right",
            "Up",
            "Down"});
            this._cmbRobotDir.Location = new System.Drawing.Point(491, 118);
            this._cmbRobotDir.Margin = new System.Windows.Forms.Padding(6);
            this._cmbRobotDir.Name = "_cmbRobotDir";
            this._cmbRobotDir.Size = new System.Drawing.Size(238, 33);
            this._cmbRobotDir.TabIndex = 8;
            // 
            // _cmbCorner
            // 
            this._cmbCorner.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbCorner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbCorner.FormattingEnabled = true;
            this._cmbCorner.Items.AddRange(new object[] {
            "TopLeft",
            "TopRight",
            "BottomLeft",
            "BottomRight"});
            this._cmbCorner.Location = new System.Drawing.Point(491, 78);
            this._cmbCorner.Margin = new System.Windows.Forms.Padding(6);
            this._cmbCorner.Name = "_cmbCorner";
            this._cmbCorner.Size = new System.Drawing.Size(238, 33);
            this._cmbCorner.TabIndex = 7;
            // 
            // _nudRow
            // 
            this._nudRow.DecimalPlaces = 2;
            this._nudRow.ImeMode = System.Windows.Forms.ImeMode.On;
            this._nudRow.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this._nudRow.Location = new System.Drawing.Point(168, 114);
            this._nudRow.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._nudRow.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this._nudRow.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this._nudRow.Name = "_nudRow";
            this._nudRow.Size = new System.Drawing.Size(100, 31);
            this._nudRow.TabIndex = 4;
            this._nudRow.Value = new decimal(new int[] {
            60,
            0,
            0,
            131072});
            this._nudRow.ValueChanged += new System.EventHandler(this._nudRow_ValueChanged);
            // 
            // _btnSelectFolder
            // 
            this._btnSelectFolder.Location = new System.Drawing.Point(4, 2);
            this._btnSelectFolder.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._btnSelectFolder.Name = "_btnSelectFolder";
            this._btnSelectFolder.Size = new System.Drawing.Size(156, 31);
            this._btnSelectFolder.TabIndex = 0;
            this._btnSelectFolder.Text = "open Folder";
            this._btnSelectFolder.UseVisualStyleBackColor = true;
            this._btnSelectFolder.Click += new System.EventHandler(this.SelectFolderAndLoad);
            // 
            // _nudGap
            // 
            this._nudGap.DecimalPlaces = 2;
            this._nudGap.Increment = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            this._nudGap.Location = new System.Drawing.Point(168, 78);
            this._nudGap.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._nudGap.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this._nudGap.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this._nudGap.Name = "_nudGap";
            this._nudGap.Size = new System.Drawing.Size(100, 31);
            this._nudGap.TabIndex = 2;
            this._nudGap.Value = new decimal(new int[] {
            200,
            0,
            0,
            131072});
            this._nudGap.ValueChanged += new System.EventHandler(this._nudGap_ValueChanged);
            // 
            // lbl_dir
            // 
            this.lbl_dir.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_dir.Location = new System.Drawing.Point(168, 4);
            this.lbl_dir.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lbl_dir.Name = "lbl_dir";
            this.lbl_dir.ReadOnly = true;
            this.lbl_dir.Size = new System.Drawing.Size(563, 31);
            this.lbl_dir.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 118);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "row_factor";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 84);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "gap_factor";
            // 
            // IP_panel
            // 
            this.IP_panel.AutoScroll = true;
            this.IP_panel.Controls.Add(this.run_btn);
            this.IP_panel.Controls.Add(this.label3);
            this.IP_panel.Controls.Add(this._cmbMode);
            this.IP_panel.Controls.Add(this._chkStartRTL);
            this.IP_panel.Controls.Add(this.cnt_btn);
            this.IP_panel.Controls.Add(this._chkInvertX);
            this.IP_panel.Controls.Add(this.tcp_txt);
            this.IP_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.IP_panel.Location = new System.Drawing.Point(6, 6);
            this.IP_panel.Margin = new System.Windows.Forms.Padding(6);
            this.IP_panel.Name = "IP_panel";
            this.IP_panel.Size = new System.Drawing.Size(739, 163);
            this.IP_panel.TabIndex = 1;
            // 
            // run_btn
            // 
            this.run_btn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.run_btn.Location = new System.Drawing.Point(572, 93);
            this.run_btn.Margin = new System.Windows.Forms.Padding(6);
            this.run_btn.Name = "run_btn";
            this.run_btn.Size = new System.Drawing.Size(150, 48);
            this.run_btn.TabIndex = 8;
            this.run_btn.Text = "Run";
            this.run_btn.UseVisualStyleBackColor = true;
            this.run_btn.Click += new System.EventHandler(this.run_btn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 112);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 25);
            this.label3.TabIndex = 7;
            this.label3.Text = "Mode";
            // 
            // _cmbMode
            // 
            this._cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbMode.FormattingEnabled = true;
            this._cmbMode.Items.AddRange(new object[] {
            "Snake",
            "Branch"});
            this._cmbMode.Location = new System.Drawing.Point(216, 102);
            this._cmbMode.Margin = new System.Windows.Forms.Padding(6);
            this._cmbMode.Name = "_cmbMode";
            this._cmbMode.Size = new System.Drawing.Size(238, 33);
            this._cmbMode.TabIndex = 6;
            // 
            // _chkStartRTL
            // 
            this._chkStartRTL.AutoSize = true;
            this._chkStartRTL.Location = new System.Drawing.Point(216, 58);
            this._chkStartRTL.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._chkStartRTL.Name = "_chkStartRTL";
            this._chkStartRTL.Size = new System.Drawing.Size(329, 29);
            this._chkStartRTL.TabIndex = 5;
            this._chkStartRTL.Text = "Top row Right->Left (new law)";
            this._chkStartRTL.UseVisualStyleBackColor = true;
            this._chkStartRTL.CheckedChanged += new System.EventHandler(this._chkStartRTL_CheckedChanged);
            // 
            // cnt_btn
            // 
            this.cnt_btn.Location = new System.Drawing.Point(4, 4);
            this.cnt_btn.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.cnt_btn.Name = "cnt_btn";
            this.cnt_btn.Size = new System.Drawing.Size(156, 48);
            this.cnt_btn.TabIndex = 2;
            this.cnt_btn.Text = "TCP/IP";
            this.cnt_btn.UseVisualStyleBackColor = true;
            // 
            // _chkInvertX
            // 
            this._chkInvertX.AutoSize = true;
            this._chkInvertX.Checked = true;
            this._chkInvertX.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkInvertX.Location = new System.Drawing.Point(4, 58);
            this._chkInvertX.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._chkInvertX.Name = "_chkInvertX";
            this._chkInvertX.Size = new System.Drawing.Size(190, 29);
            this._chkInvertX.TabIndex = 0;
            this._chkInvertX.Text = "Invert X (x = -x)";
            this._chkInvertX.UseVisualStyleBackColor = true;
            this._chkInvertX.CheckedChanged += new System.EventHandler(this._chkInvertX_CheckedChanged);
            // 
            // tcp_txt
            // 
            this.tcp_txt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tcp_txt.Location = new System.Drawing.Point(168, 6);
            this.tcp_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tcp_txt.Name = "tcp_txt";
            this.tcp_txt.ReadOnly = true;
            this.tcp_txt.Size = new System.Drawing.Size(998, 31);
            this.tcp_txt.TabIndex = 3;
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPage1);
            this.tabControlMain.Controls.Add(this.tabPage2);
            this.tabControlMain.Controls.Add(this.tabPage3);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1502, 571);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this._lblStatus);
            this.tabPage1.Controls.Add(this.splitOrderPrev);
            this.tabPage1.Location = new System.Drawing.Point(8, 39);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage1.Size = new System.Drawing.Size(1486, 524);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Order Preview";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // _lblStatus
            // 
            this._lblStatus.AutoSize = true;
            this._lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._lblStatus.Location = new System.Drawing.Point(4, 497);
            this._lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this._lblStatus.Name = "_lblStatus";
            this._lblStatus.Size = new System.Drawing.Size(70, 25);
            this._lblStatus.TabIndex = 1;
            this._lblStatus.Text = "label3";
            this._lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // splitOrderPrev
            // 
            this.splitOrderPrev.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitOrderPrev.Location = new System.Drawing.Point(4, 2);
            this.splitOrderPrev.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.splitOrderPrev.Name = "splitOrderPrev";
            // 
            // splitOrderPrev.Panel1
            // 
            this.splitOrderPrev.Panel1.Controls.Add(this._canvas);
            this.splitOrderPrev.Panel1MinSize = 200;
            // 
            // splitOrderPrev.Panel2
            // 
            this.splitOrderPrev.Panel2.Controls.Add(this._lstGroups);
            this.splitOrderPrev.Panel2MinSize = 80;
            this.splitOrderPrev.Size = new System.Drawing.Size(1478, 520);
            this.splitOrderPrev.SplitterDistance = 1160;
            this.splitOrderPrev.TabIndex = 0;
            // 
            // _canvas
            // 
            this._canvas.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this._canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this._canvas.Location = new System.Drawing.Point(0, 0);
            this._canvas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this._canvas.Name = "_canvas";
            this._canvas.Size = new System.Drawing.Size(1160, 520);
            this._canvas.TabIndex = 0;
            // 
            // _lstGroups
            // 
            this._lstGroups.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lstGroups.FormattingEnabled = true;
            this._lstGroups.ItemHeight = 25;
            this._lstGroups.Location = new System.Drawing.Point(0, 0);
            this._lstGroups.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._lstGroups.Name = "_lstGroups";
            this._lstGroups.Size = new System.Drawing.Size(314, 520);
            this._lstGroups.TabIndex = 0;
            this._lstGroups.SelectedIndexChanged += new System.EventHandler(this.OnGroupSelected);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this._offsetPreview);
            this.tabPage2.Location = new System.Drawing.Point(8, 39);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage2.Size = new System.Drawing.Size(1486, 524);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Settup offset";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // _offsetPreview
            // 
            this._offsetPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._offsetPreview.Location = new System.Drawing.Point(4, 2);
            this._offsetPreview.Margin = new System.Windows.Forms.Padding(12);
            this._offsetPreview.Name = "_offsetPreview";
            this._offsetPreview.Size = new System.Drawing.Size(1478, 520);
            this._offsetPreview.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this._lstLog);
            this.tabPage3.Location = new System.Drawing.Point(8, 39);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage3.Size = new System.Drawing.Size(1486, 524);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Logging";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // _lstLog
            // 
            this._lstLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lstLog.FormattingEnabled = true;
            this._lstLog.ItemHeight = 25;
            this._lstLog.Location = new System.Drawing.Point(4, 2);
            this._lstLog.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._lstLog.Name = "_lstLog";
            this._lstLog.Size = new System.Drawing.Size(1478, 520);
            this._lstLog.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1502, 750);
            this.Controls.Add(this.splitMain);
            this.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Name = "MainForm";
            this.Text = "PLP";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.tool_layout.ResumeLayout(false);
            this.manual_panel.ResumeLayout(false);
            this.manual_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._nudPreviewMp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._nudRow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._nudGap)).EndInit();
            this.IP_panel.ResumeLayout(false);
            this.IP_panel.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.splitOrderPrev.Panel1.ResumeLayout(false);
            this.splitOrderPrev.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitOrderPrev)).EndInit();
            this.splitOrderPrev.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.TableLayoutPanel tool_layout;
        private System.Windows.Forms.Button _btnSelectFolder;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TextBox lbl_dir;
        private System.Windows.Forms.CheckBox _chkInvertX;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown _nudGap;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown _nudRow;
        private System.Windows.Forms.CheckBox _chkStartRTL;
        private System.Windows.Forms.SplitContainer splitOrderPrev;
        private System.Windows.Forms.ListBox _lstGroups;
        private Stitch_Tools.PathCanvasControl _canvas;
        private System.Windows.Forms.Label _lblStatus;
        private System.Windows.Forms.Panel manual_panel;
        private System.Windows.Forms.Panel IP_panel;
        private System.Windows.Forms.Button cnt_btn;
        private System.Windows.Forms.TextBox tcp_txt;
        private System.Windows.Forms.ComboBox _cmbMode;
        private System.Windows.Forms.ComboBox _cmbCorner;
        private System.Windows.Forms.ComboBox _cmbRobotDir;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button run_btn;
        private Stitch_Tools.OffsetPreviewControl _offsetPreview;
        private System.Windows.Forms.Label _lblPreviewMp;
        private System.Windows.Forms.NumericUpDown _nudPreviewMp;
        private System.Windows.Forms.Label _lblSaveMode;
        private System.Windows.Forms.ComboBox _cmbSaveMode;
        private System.Windows.Forms.Button _btnOutputBrowse;
        private System.Windows.Forms.TextBox _txtOutput;
        private System.Windows.Forms.Label _lblOutput;
        private System.Windows.Forms.ListBox _lstLog;
    }
}
