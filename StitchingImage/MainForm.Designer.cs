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
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this._nudPreviewMp = new System.Windows.Forms.NumericUpDown();
            this._cmbCorner = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this._cmbRobotDir = new System.Windows.Forms.ComboBox();
            this._lblPreviewMp = new System.Windows.Forms.Label();
            this._lblSaveMode = new System.Windows.Forms.Label();
            this._cmbSaveMode = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.nudBeta = new System.Windows.Forms.NumericUpDown();
            this.nudAlpha = new System.Windows.Forms.NumericUpDown();
            this._btnSelectFolder = new System.Windows.Forms.Button();
            this._nudRow = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this._nudGap = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this._lblOutput = new System.Windows.Forms.Label();
            this._txtOutput = new System.Windows.Forms.TextBox();
            this.lbl_dir = new System.Windows.Forms.TextBox();
            this._btnOutputBrowse = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.IP_panel = new System.Windows.Forms.Panel();
            this.run_btn = new System.Windows.Forms.Button();
            this._cmbMatchMethod = new System.Windows.Forms.ComboBox();
            this._lblMatchMethod = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this._lblClusterOrder = new System.Windows.Forms.Label();
            this._cmbMode = new System.Windows.Forms.ComboBox();
            this._cmbClusterOrder = new System.Windows.Forms.ComboBox();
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
            this.LogtabPage = new System.Windows.Forms.TabPage();
            this.Log_ListBox = new System.Windows.Forms.ListBox();
            this.tabPage_config = new System.Windows.Forms.TabPage();
            this._configGrid = new StitchingImage.Stitch_Tools.ConfigGridControl();
            this.tagPageProtocol = new System.Windows.Forms.TabPage();
            this.protocolLayout = new System.Windows.Forms.TableLayoutPanel();
            this.groupAh01 = new System.Windows.Forms.GroupBox();
            this.ah01Layout = new System.Windows.Forms.TableLayoutPanel();
            this._lblAh01Sent = new System.Windows.Forms.Label();
            this._lblAh01Received = new System.Windows.Forms.Label();
            this._txtAh01Sent = new System.Windows.Forms.TextBox();
            this._txtAh01Received = new System.Windows.Forms.TextBox();
            this.groupIsp = new System.Windows.Forms.GroupBox();
            this.ispLayout = new System.Windows.Forms.TableLayoutPanel();
            this._lblIspSent = new System.Windows.Forms.Label();
            this._lblIspReceived = new System.Windows.Forms.Label();
            this._txtIspSent = new System.Windows.Forms.TextBox();
            this._txtIspReceived = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.tool_layout.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._nudPreviewMp)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBeta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlpha)).BeginInit();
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
            this.LogtabPage.SuspendLayout();
            this.tabPage_config.SuspendLayout();
            this.tagPageProtocol.SuspendLayout();
            this.protocolLayout.SuspendLayout();
            this.groupAh01.SuspendLayout();
            this.ah01Layout.SuspendLayout();
            this.groupIsp.SuspendLayout();
            this.ispLayout.SuspendLayout();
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
            this.splitMain.Size = new System.Drawing.Size(1594, 1056);
            this.splitMain.SplitterDistance = 345;
            this.splitMain.TabIndex = 0;
            // 
            // tool_layout
            // 
            this.tool_layout.ColumnCount = 3;
            this.tool_layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tool_layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tool_layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tool_layout.Controls.Add(this.tableLayoutPanel2, 2, 0);
            this.tool_layout.Controls.Add(this.tableLayoutPanel1, 1, 0);
            this.tool_layout.Controls.Add(this.IP_panel, 0, 0);
            this.tool_layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tool_layout.Location = new System.Drawing.Point(0, 0);
            this.tool_layout.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tool_layout.Name = "tool_layout";
            this.tool_layout.RowCount = 1;
            this.tool_layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tool_layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 346F));
            this.tool_layout.Size = new System.Drawing.Size(1594, 345);
            this.tool_layout.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.AutoScroll = true;
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableLayoutPanel2.Controls.Add(this._nudPreviewMp, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this._cmbCorner, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label5, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this._cmbRobotDir, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this._lblPreviewMp, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this._lblSaveMode, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this._cmbSaveMode, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.label4, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(1068, 6);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(520, 333);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // _nudPreviewMp
            // 
            this._nudPreviewMp.DecimalPlaces = 1;
            this._nudPreviewMp.Dock = System.Windows.Forms.DockStyle.Fill;
            this._nudPreviewMp.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this._nudPreviewMp.Location = new System.Drawing.Point(134, 188);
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
            this._nudPreviewMp.Size = new System.Drawing.Size(382, 31);
            this._nudPreviewMp.TabIndex = 15;
            this._nudPreviewMp.Value = new decimal(new int[] {
            100,
            0,
            0,
            65536});
            // 
            // _cmbCorner
            // 
            this._cmbCorner.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cmbCorner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbCorner.FormattingEnabled = true;
            this._cmbCorner.Items.AddRange(new object[] {
            "TopLeft",
            "TopRight",
            "BottomLeft",
            "BottomRight"});
            this._cmbCorner.Location = new System.Drawing.Point(136, 6);
            this._cmbCorner.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this._cmbCorner.Name = "_cmbCorner";
            this._cmbCorner.Size = new System.Drawing.Size(378, 33);
            this._cmbCorner.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 62);
            this.label5.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 25);
            this.label5.TabIndex = 10;
            this.label5.Text = "Robot Dir";
            // 
            // _cmbRobotDir
            // 
            this._cmbRobotDir.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cmbRobotDir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbRobotDir.FormattingEnabled = true;
            this._cmbRobotDir.Items.AddRange(new object[] {
            "Left",
            "Right",
            "Up",
            "Down"});
            this._cmbRobotDir.Location = new System.Drawing.Point(136, 68);
            this._cmbRobotDir.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this._cmbRobotDir.Name = "_cmbRobotDir";
            this._cmbRobotDir.Size = new System.Drawing.Size(378, 33);
            this._cmbRobotDir.TabIndex = 8;
            // 
            // _lblPreviewMp
            // 
            this._lblPreviewMp.AutoSize = true;
            this._lblPreviewMp.Location = new System.Drawing.Point(4, 186);
            this._lblPreviewMp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this._lblPreviewMp.Name = "_lblPreviewMp";
            this._lblPreviewMp.Size = new System.Drawing.Size(115, 50);
            this._lblPreviewMp.TabIndex = 16;
            this._lblPreviewMp.Text = "preview_mp";
            // 
            // _lblSaveMode
            // 
            this._lblSaveMode.AutoSize = true;
            this._lblSaveMode.Location = new System.Drawing.Point(4, 124);
            this._lblSaveMode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this._lblSaveMode.Name = "_lblSaveMode";
            this._lblSaveMode.Size = new System.Drawing.Size(111, 50);
            this._lblSaveMode.TabIndex = 14;
            this._lblSaveMode.Text = "save_mode";
            // 
            // _cmbSaveMode
            // 
            this._cmbSaveMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cmbSaveMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbSaveMode.FormattingEnabled = true;
            this._cmbSaveMode.Items.AddRange(new object[] {
            "Preview",
            "Full"});
            this._cmbSaveMode.Location = new System.Drawing.Point(136, 130);
            this._cmbSaveMode.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this._cmbSaveMode.Name = "_cmbSaveMode";
            this._cmbSaveMode.Size = new System.Drawing.Size(378, 33);
            this._cmbSaveMode.TabIndex = 13;
            this._cmbSaveMode.SelectedIndexChanged += new System.EventHandler(this.SaveModeChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 0);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 50);
            this.label4.TabIndex = 9;
            this.label4.Text = "Start Corner";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoScroll = true;
            this.tableLayoutPanel1.CausesValidation = false;
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.nudBeta, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.nudAlpha, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this._btnSelectFolder, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this._nudRow, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.label2, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this._nudGap, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this._lblOutput, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this._txtOutput, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbl_dir, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this._btnOutputBrowse, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label7, 2, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(537, 6);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(519, 333);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // nudBeta
            // 
            this.nudBeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudBeta.ImeMode = System.Windows.Forms.ImeMode.On;
            this.nudBeta.Location = new System.Drawing.Point(404, 188);
            this.nudBeta.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.nudBeta.Maximum = new decimal(new int[] {
            128,
            0,
            0,
            0});
            this.nudBeta.Minimum = new decimal(new int[] {
            128,
            0,
            0,
            -2147483648});
            this.nudBeta.Name = "nudBeta";
            this.nudBeta.Size = new System.Drawing.Size(148, 31);
            this.nudBeta.TabIndex = 17;
            // 
            // nudAlpha
            // 
            this.nudAlpha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudAlpha.Location = new System.Drawing.Point(164, 188);
            this.nudAlpha.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.nudAlpha.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudAlpha.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            -2147483648});
            this.nudAlpha.Name = "nudAlpha";
            this.nudAlpha.Size = new System.Drawing.Size(152, 31);
            this.nudAlpha.TabIndex = 16;
            this.nudAlpha.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // _btnSelectFolder
            // 
            this._btnSelectFolder.Location = new System.Drawing.Point(4, 2);
            this._btnSelectFolder.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._btnSelectFolder.Name = "_btnSelectFolder";
            this._btnSelectFolder.Size = new System.Drawing.Size(152, 48);
            this._btnSelectFolder.TabIndex = 0;
            this._btnSelectFolder.Text = "open Folder";
            this._btnSelectFolder.UseVisualStyleBackColor = true;
            this._btnSelectFolder.Click += new System.EventHandler(this.SelectFolderAndLoad);
            // 
            // _nudRow
            // 
            this._nudRow.DecimalPlaces = 2;
            this._nudRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._nudRow.ImeMode = System.Windows.Forms.ImeMode.On;
            this._nudRow.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this._nudRow.Location = new System.Drawing.Point(404, 126);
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
            this._nudRow.Size = new System.Drawing.Size(148, 31);
            this._nudRow.TabIndex = 4;
            this._nudRow.Value = new decimal(new int[] {
            60,
            0,
            0,
            131072});
            this._nudRow.ValueChanged += new System.EventHandler(this._nudRow_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(324, 124);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 62);
            this.label2.TabIndex = 3;
            this.label2.Text = "row_factor";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _nudGap
            // 
            this._nudGap.DecimalPlaces = 2;
            this._nudGap.Dock = System.Windows.Forms.DockStyle.Fill;
            this._nudGap.Increment = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            this._nudGap.Location = new System.Drawing.Point(164, 126);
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
            this._nudGap.Size = new System.Drawing.Size(152, 31);
            this._nudGap.TabIndex = 2;
            this._nudGap.Value = new decimal(new int[] {
            200,
            0,
            0,
            131072});
            this._nudGap.ValueChanged += new System.EventHandler(this._nudGap_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(4, 124);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 62);
            this.label1.TabIndex = 1;
            this.label1.Text = "gap_factor";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _lblOutput
            // 
            this._lblOutput.AutoSize = true;
            this._lblOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblOutput.Location = new System.Drawing.Point(4, 62);
            this._lblOutput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this._lblOutput.Name = "_lblOutput";
            this._lblOutput.Size = new System.Drawing.Size(152, 62);
            this._lblOutput.TabIndex = 10;
            this._lblOutput.Text = "Output";
            this._lblOutput.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtOutput
            // 
            this.tableLayoutPanel1.SetColumnSpan(this._txtOutput, 2);
            this._txtOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtOutput.Location = new System.Drawing.Point(164, 64);
            this._txtOutput.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._txtOutput.Name = "_txtOutput";
            this._txtOutput.Size = new System.Drawing.Size(232, 31);
            this._txtOutput.TabIndex = 11;
            // 
            // lbl_dir
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.lbl_dir, 3);
            this.lbl_dir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_dir.Location = new System.Drawing.Point(166, 6);
            this.lbl_dir.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lbl_dir.Name = "lbl_dir";
            this.lbl_dir.ReadOnly = true;
            this.lbl_dir.Size = new System.Drawing.Size(384, 31);
            this.lbl_dir.TabIndex = 13;
            // 
            // _btnOutputBrowse
            // 
            this._btnOutputBrowse.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnOutputBrowse.Location = new System.Drawing.Point(404, 64);
            this._btnOutputBrowse.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._btnOutputBrowse.Name = "_btnOutputBrowse";
            this._btnOutputBrowse.Size = new System.Drawing.Size(148, 58);
            this._btnOutputBrowse.TabIndex = 12;
            this._btnOutputBrowse.Text = "Browse";
            this._btnOutputBrowse.UseVisualStyleBackColor = true;
            this._btnOutputBrowse.Click += new System.EventHandler(this.SelectOutputFolder);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(6, 186);
            this.label6.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(148, 113);
            this.label6.TabIndex = 14;
            this.label6.Text = "Alpha";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(326, 186);
            this.label7.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 113);
            this.label7.TabIndex = 15;
            this.label7.Text = "Beta";
            // 
            // IP_panel
            // 
            this.IP_panel.AutoScroll = true;
            this.IP_panel.Controls.Add(this.run_btn);
            this.IP_panel.Controls.Add(this._cmbMatchMethod);
            this.IP_panel.Controls.Add(this._lblMatchMethod);
            this.IP_panel.Controls.Add(this.label3);
            this.IP_panel.Controls.Add(this._lblClusterOrder);
            this.IP_panel.Controls.Add(this._cmbMode);
            this.IP_panel.Controls.Add(this._cmbClusterOrder);
            this.IP_panel.Controls.Add(this._chkStartRTL);
            this.IP_panel.Controls.Add(this.cnt_btn);
            this.IP_panel.Controls.Add(this._chkInvertX);
            this.IP_panel.Controls.Add(this.tcp_txt);
            this.IP_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.IP_panel.Location = new System.Drawing.Point(6, 6);
            this.IP_panel.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.IP_panel.Name = "IP_panel";
            this.IP_panel.Size = new System.Drawing.Size(519, 333);
            this.IP_panel.TabIndex = 1;
            // 
            // run_btn
            // 
            this.run_btn.Location = new System.Drawing.Point(10, 200);
            this.run_btn.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.run_btn.Name = "run_btn";
            this.run_btn.Size = new System.Drawing.Size(150, 48);
            this.run_btn.TabIndex = 8;
            this.run_btn.Text = "Run";
            this.run_btn.UseVisualStyleBackColor = true;
            this.run_btn.Click += new System.EventHandler(this.run_btn_Click);
            // 
            // _cmbMatchMethod
            // 
            this._cmbMatchMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbMatchMethod.FormattingEnabled = true;
            this._cmbMatchMethod.Location = new System.Drawing.Point(84, 146);
            this._cmbMatchMethod.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this._cmbMatchMethod.Name = "_cmbMatchMethod";
            this._cmbMatchMethod.Size = new System.Drawing.Size(236, 33);
            this._cmbMatchMethod.TabIndex = 10;
            // 
            // _lblMatchMethod
            // 
            this._lblMatchMethod.AutoSize = true;
            this._lblMatchMethod.Location = new System.Drawing.Point(8, 146);
            this._lblMatchMethod.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this._lblMatchMethod.Name = "_lblMatchMethod";
            this._lblMatchMethod.Size = new System.Drawing.Size(71, 25);
            this._lblMatchMethod.TabIndex = 9;
            this._lblMatchMethod.Text = "Match";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 98);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 25);
            this.label3.TabIndex = 7;
            this.label3.Text = "Mode";
            // 
            // _lblClusterOrder
            // 
            this._lblClusterOrder.AutoSize = true;
            this._lblClusterOrder.Location = new System.Drawing.Point(220, 98);
            this._lblClusterOrder.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this._lblClusterOrder.Name = "_lblClusterOrder";
            this._lblClusterOrder.Size = new System.Drawing.Size(80, 25);
            this._lblClusterOrder.TabIndex = 16;
            this._lblClusterOrder.Text = "Cluster";
            // 
            // _cmbMode
            // 
            this._cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbMode.FormattingEnabled = true;
            this._cmbMode.Items.AddRange(new object[] {
            "Snake",
            "Branch",
            "BranchDown"});
            this._cmbMode.Location = new System.Drawing.Point(84, 98);
            this._cmbMode.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this._cmbMode.Name = "_cmbMode";
            this._cmbMode.Size = new System.Drawing.Size(120, 33);
            this._cmbMode.TabIndex = 6;
            // 
            // _cmbClusterOrder
            // 
            this._cmbClusterOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbClusterOrder.FormattingEnabled = true;
            this._cmbClusterOrder.Items.AddRange(new object[] {
            "Coordinates",
            "Position"});
            this._cmbClusterOrder.Location = new System.Drawing.Point(320, 98);
            this._cmbClusterOrder.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this._cmbClusterOrder.Name = "_cmbClusterOrder";
            this._cmbClusterOrder.Size = new System.Drawing.Size(176, 33);
            this._cmbClusterOrder.TabIndex = 17;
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
            this.tcp_txt.Size = new System.Drawing.Size(1978, 31);
            this.tcp_txt.TabIndex = 3;
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPage1);
            this.tabControlMain.Controls.Add(this.tabPage2);
            this.tabControlMain.Controls.Add(this.LogtabPage);
            this.tabControlMain.Controls.Add(this.tabPage_config);
            this.tabControlMain.Controls.Add(this.tagPageProtocol);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1594, 707);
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
            this.tabPage1.Size = new System.Drawing.Size(1578, 660);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Order Preview";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // _lblStatus
            // 
            this._lblStatus.AutoSize = true;
            this._lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._lblStatus.Location = new System.Drawing.Point(4, 633);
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
            this.splitOrderPrev.Size = new System.Drawing.Size(1570, 656);
            this.splitOrderPrev.SplitterDistance = 1130;
            this.splitOrderPrev.TabIndex = 0;
            // 
            // _canvas
            // 
            this._canvas.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this._canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this._canvas.Location = new System.Drawing.Point(0, 0);
            this._canvas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this._canvas.Name = "_canvas";
            this._canvas.Size = new System.Drawing.Size(1130, 656);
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
            this._lstGroups.Size = new System.Drawing.Size(436, 656);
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
            this.tabPage2.Size = new System.Drawing.Size(1578, 659);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Settup offset";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // _offsetPreview
            // 
            this._offsetPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._offsetPreview.Location = new System.Drawing.Point(4, 2);
            this._offsetPreview.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this._offsetPreview.Name = "_offsetPreview";
            this._offsetPreview.Size = new System.Drawing.Size(1570, 655);
            this._offsetPreview.TabIndex = 0;
            // 
            // LogtabPage
            // 
            this.LogtabPage.Controls.Add(this.Log_ListBox);
            this.LogtabPage.Location = new System.Drawing.Point(8, 39);
            this.LogtabPage.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.LogtabPage.Name = "LogtabPage";
            this.LogtabPage.Size = new System.Drawing.Size(1578, 659);
            this.LogtabPage.TabIndex = 2;
            this.LogtabPage.Text = "Logging";
            this.LogtabPage.UseVisualStyleBackColor = true;
            // 
            // Log_ListBox
            // 
            this.Log_ListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Log_ListBox.FormattingEnabled = true;
            this.Log_ListBox.ItemHeight = 25;
            this.Log_ListBox.Location = new System.Drawing.Point(0, 0);
            this.Log_ListBox.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Log_ListBox.Name = "Log_ListBox";
            this.Log_ListBox.Size = new System.Drawing.Size(1578, 659);
            this.Log_ListBox.TabIndex = 0;
            // 
            // tabPage_config
            // 
            this.tabPage_config.Controls.Add(this._configGrid);
            this.tabPage_config.Location = new System.Drawing.Point(8, 39);
            this.tabPage_config.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabPage_config.Name = "tabPage_config";
            this.tabPage_config.Size = new System.Drawing.Size(1578, 659);
            this.tabPage_config.TabIndex = 3;
            this.tabPage_config.Text = "Config";
            this.tabPage_config.UseVisualStyleBackColor = true;
            // 
            // _configGrid
            // 
            this._configGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._configGrid.Location = new System.Drawing.Point(0, 0);
            this._configGrid.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this._configGrid.Name = "_configGrid";
            this._configGrid.Size = new System.Drawing.Size(1578, 659);
            this._configGrid.TabIndex = 0;
            // 
            // tagPageProtocol
            // 
            this.tagPageProtocol.Controls.Add(this.protocolLayout);
            this.tagPageProtocol.Location = new System.Drawing.Point(8, 39);
            this.tagPageProtocol.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tagPageProtocol.Name = "tagPageProtocol";
            this.tagPageProtocol.Size = new System.Drawing.Size(1578, 659);
            this.tagPageProtocol.TabIndex = 4;
            this.tagPageProtocol.Text = "Protocol";
            this.tagPageProtocol.UseVisualStyleBackColor = true;
            // 
            // protocolLayout
            // 
            this.protocolLayout.ColumnCount = 2;
            this.protocolLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.protocolLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.protocolLayout.Controls.Add(this.groupAh01, 0, 0);
            this.protocolLayout.Controls.Add(this.groupIsp, 1, 0);
            this.protocolLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolLayout.Location = new System.Drawing.Point(0, 0);
            this.protocolLayout.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.protocolLayout.Name = "protocolLayout";
            this.protocolLayout.RowCount = 1;
            this.protocolLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.protocolLayout.Size = new System.Drawing.Size(1578, 659);
            this.protocolLayout.TabIndex = 0;
            // 
            // groupAh01
            // 
            this.groupAh01.Controls.Add(this.ah01Layout);
            this.groupAh01.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupAh01.Location = new System.Drawing.Point(6, 6);
            this.groupAh01.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.groupAh01.Name = "groupAh01";
            this.groupAh01.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.groupAh01.Size = new System.Drawing.Size(777, 647);
            this.groupAh01.TabIndex = 0;
            this.groupAh01.TabStop = false;
            this.groupAh01.Text = "AH01";
            // 
            // ah01Layout
            // 
            this.ah01Layout.ColumnCount = 2;
            this.ah01Layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.ah01Layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ah01Layout.Controls.Add(this._lblAh01Sent, 0, 0);
            this.ah01Layout.Controls.Add(this._lblAh01Received, 0, 1);
            this.ah01Layout.Controls.Add(this._txtAh01Sent, 1, 0);
            this.ah01Layout.Controls.Add(this._txtAh01Received, 1, 1);
            this.ah01Layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ah01Layout.Location = new System.Drawing.Point(6, 30);
            this.ah01Layout.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.ah01Layout.Name = "ah01Layout";
            this.ah01Layout.RowCount = 2;
            this.ah01Layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.ah01Layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.ah01Layout.Size = new System.Drawing.Size(765, 611);
            this.ah01Layout.TabIndex = 0;
            // 
            // _lblAh01Sent
            // 
            this._lblAh01Sent.AutoSize = true;
            this._lblAh01Sent.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblAh01Sent.Location = new System.Drawing.Point(6, 0);
            this._lblAh01Sent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this._lblAh01Sent.Name = "_lblAh01Sent";
            this._lblAh01Sent.Size = new System.Drawing.Size(128, 305);
            this._lblAh01Sent.TabIndex = 0;
            this._lblAh01Sent.Text = "Sent";
            this._lblAh01Sent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _lblAh01Received
            // 
            this._lblAh01Received.AutoSize = true;
            this._lblAh01Received.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblAh01Received.Location = new System.Drawing.Point(6, 305);
            this._lblAh01Received.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this._lblAh01Received.Name = "_lblAh01Received";
            this._lblAh01Received.Size = new System.Drawing.Size(128, 306);
            this._lblAh01Received.TabIndex = 1;
            this._lblAh01Received.Text = "Received";
            this._lblAh01Received.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtAh01Sent
            // 
            this._txtAh01Sent.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtAh01Sent.Location = new System.Drawing.Point(146, 6);
            this._txtAh01Sent.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this._txtAh01Sent.Multiline = true;
            this._txtAh01Sent.Name = "_txtAh01Sent";
            this._txtAh01Sent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtAh01Sent.Size = new System.Drawing.Size(613, 293);
            this._txtAh01Sent.TabIndex = 2;
            // 
            // _txtAh01Received
            // 
            this._txtAh01Received.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtAh01Received.Location = new System.Drawing.Point(146, 311);
            this._txtAh01Received.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this._txtAh01Received.Multiline = true;
            this._txtAh01Received.Name = "_txtAh01Received";
            this._txtAh01Received.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtAh01Received.Size = new System.Drawing.Size(613, 294);
            this._txtAh01Received.TabIndex = 3;
            // 
            // groupIsp
            // 
            this.groupIsp.Controls.Add(this.ispLayout);
            this.groupIsp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupIsp.Location = new System.Drawing.Point(795, 6);
            this.groupIsp.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.groupIsp.Name = "groupIsp";
            this.groupIsp.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.groupIsp.Size = new System.Drawing.Size(777, 647);
            this.groupIsp.TabIndex = 1;
            this.groupIsp.TabStop = false;
            this.groupIsp.Text = "ISP";
            // 
            // ispLayout
            // 
            this.ispLayout.ColumnCount = 2;
            this.ispLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.ispLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ispLayout.Controls.Add(this._lblIspSent, 0, 0);
            this.ispLayout.Controls.Add(this._lblIspReceived, 0, 1);
            this.ispLayout.Controls.Add(this._txtIspSent, 1, 0);
            this.ispLayout.Controls.Add(this._txtIspReceived, 1, 1);
            this.ispLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ispLayout.Location = new System.Drawing.Point(6, 30);
            this.ispLayout.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.ispLayout.Name = "ispLayout";
            this.ispLayout.RowCount = 2;
            this.ispLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.ispLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.ispLayout.Size = new System.Drawing.Size(765, 611);
            this.ispLayout.TabIndex = 0;
            // 
            // _lblIspSent
            // 
            this._lblIspSent.AutoSize = true;
            this._lblIspSent.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblIspSent.Location = new System.Drawing.Point(6, 0);
            this._lblIspSent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this._lblIspSent.Name = "_lblIspSent";
            this._lblIspSent.Size = new System.Drawing.Size(128, 305);
            this._lblIspSent.TabIndex = 0;
            this._lblIspSent.Text = "Sent";
            this._lblIspSent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _lblIspReceived
            // 
            this._lblIspReceived.AutoSize = true;
            this._lblIspReceived.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblIspReceived.Location = new System.Drawing.Point(6, 305);
            this._lblIspReceived.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this._lblIspReceived.Name = "_lblIspReceived";
            this._lblIspReceived.Size = new System.Drawing.Size(128, 306);
            this._lblIspReceived.TabIndex = 1;
            this._lblIspReceived.Text = "Received";
            this._lblIspReceived.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtIspSent
            // 
            this._txtIspSent.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtIspSent.Location = new System.Drawing.Point(146, 6);
            this._txtIspSent.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this._txtIspSent.Multiline = true;
            this._txtIspSent.Name = "_txtIspSent";
            this._txtIspSent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtIspSent.Size = new System.Drawing.Size(613, 293);
            this._txtIspSent.TabIndex = 2;
            // 
            // _txtIspReceived
            // 
            this._txtIspReceived.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtIspReceived.Location = new System.Drawing.Point(146, 311);
            this._txtIspReceived.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this._txtIspReceived.Multiline = true;
            this._txtIspReceived.Name = "_txtIspReceived";
            this._txtIspReceived.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtIspReceived.Size = new System.Drawing.Size(613, 294);
            this._txtIspReceived.TabIndex = 3;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1594, 1056);
            this.Controls.Add(this.splitMain);
            this.DoubleBuffered = true;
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
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._nudPreviewMp)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBeta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlpha)).EndInit();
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
            this.LogtabPage.ResumeLayout(false);
            this.tabPage_config.ResumeLayout(false);
            this.tagPageProtocol.ResumeLayout(false);
            this.protocolLayout.ResumeLayout(false);
            this.groupAh01.ResumeLayout(false);
            this.ah01Layout.ResumeLayout(false);
            this.ah01Layout.PerformLayout();
            this.groupIsp.ResumeLayout(false);
            this.ispLayout.ResumeLayout(false);
            this.ispLayout.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.TableLayoutPanel tool_layout;
        private System.Windows.Forms.Button _btnSelectFolder;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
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
        private System.Windows.Forms.Panel IP_panel;
        private System.Windows.Forms.Button cnt_btn;
        private System.Windows.Forms.TextBox tcp_txt;
        private System.Windows.Forms.ComboBox _cmbMode;
        private System.Windows.Forms.ComboBox _cmbClusterOrder;
        private System.Windows.Forms.ComboBox _cmbCorner;
        private System.Windows.Forms.ComboBox _cmbRobotDir;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label _lblClusterOrder;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button run_btn;
        private System.Windows.Forms.Label _lblMatchMethod;
        private System.Windows.Forms.ComboBox _cmbMatchMethod;
        private Stitch_Tools.OffsetPreviewControl _offsetPreview;
        private System.Windows.Forms.Label _lblPreviewMp;
        private System.Windows.Forms.NumericUpDown _nudPreviewMp;
        private System.Windows.Forms.Label _lblSaveMode;
        private System.Windows.Forms.ComboBox _cmbSaveMode;
        private System.Windows.Forms.Button _btnOutputBrowse;
        private System.Windows.Forms.TextBox _txtOutput;
        private System.Windows.Forms.Label _lblOutput;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TextBox lbl_dir;
        private System.Windows.Forms.TabPage LogtabPage;
        private System.Windows.Forms.ListBox Log_ListBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudBeta;
        private System.Windows.Forms.NumericUpDown nudAlpha;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TabPage tabPage_config;
        private Stitch_Tools.ConfigGridControl _configGrid;
        private System.Windows.Forms.TabPage tagPageProtocol;
        private System.Windows.Forms.TableLayoutPanel protocolLayout;
        private System.Windows.Forms.GroupBox groupAh01;
        private System.Windows.Forms.GroupBox groupIsp;
        private System.Windows.Forms.TableLayoutPanel ah01Layout;
        private System.Windows.Forms.Label _lblAh01Sent;
        private System.Windows.Forms.Label _lblAh01Received;
        private System.Windows.Forms.TextBox _txtAh01Sent;
        private System.Windows.Forms.TextBox _txtAh01Received;
        private System.Windows.Forms.TableLayoutPanel ispLayout;
        private System.Windows.Forms.Label _lblIspSent;
        private System.Windows.Forms.Label _lblIspReceived;
        private System.Windows.Forms.TextBox _txtIspSent;
        private System.Windows.Forms.TextBox _txtIspReceived;
    }
}
