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
            this._cmbScanDirection = new System.Windows.Forms.ComboBox();
            this._lblPreviewMp = new System.Windows.Forms.Label();
            this._lblSaveMode = new System.Windows.Forms.Label();
            this._cmbSaveMode = new System.Windows.Forms.ComboBox();
            this._lblScanDirection = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.nudBeta = new System.Windows.Forms.NumericUpDown();
            this.nudAlpha = new System.Windows.Forms.NumericUpDown();
            this._txtFilenamePattern = new System.Windows.Forms.TextBox();
            this._btnChangeFormat = new System.Windows.Forms.Button();
            this._btnReloadByPattern = new System.Windows.Forms.Button();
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
            this.label8 = new System.Windows.Forms.Label();
            this.num_node = new System.Windows.Forms.NumericUpDown();
            this.IP_panel = new System.Windows.Forms.Panel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this._btnOpenConfigLocation = new System.Windows.Forms.Button();
            this._cmbMatchMethod = new System.Windows.Forms.ComboBox();
            this._chkStartRTL = new System.Windows.Forms.CheckBox();
            this._chkLayoutZigzag = new System.Windows.Forms.CheckBox();
            this._lblArrangementHelp = new System.Windows.Forms.Label();
            this._lblFilenamePattern = new System.Windows.Forms.Label();
            this._lblFilenamePatternStatus = new System.Windows.Forms.Label();
            this._chkInvertX = new System.Windows.Forms.CheckBox();
            this.tcp_txt = new System.Windows.Forms.TextBox();
            this.cnt_btn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this._cmbTraversalMode = new System.Windows.Forms.ComboBox();
            this._lblClusterOrder = new System.Windows.Forms.Label();
            this._cmbClusterOrder = new System.Windows.Forms.ComboBox();
            this._lblMatchMethod = new System.Windows.Forms.Label();
            this.runAll_btn = new System.Windows.Forms.Button();
            this.runSelected_btn = new System.Windows.Forms.Button();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this._lblStatus = new System.Windows.Forms.Label();
            this.splitOrderPrev = new System.Windows.Forms.SplitContainer();
            this._canvas = new StitchingImage.Stitch_Tools.DesignControls.PathCanvasControl();
            this._lstGroups = new System.Windows.Forms.ListBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this._offsetPreview = new StitchingImage.Stitch_Tools.DesignControls.OffsetPreviewControl();
            this.tabPageOffsetCheck = new System.Windows.Forms.TabPage();
            this._externalOffsetPreview = new StitchingImage.Stitch_Tools.DesignControls.ExternalOffsetPreviewControl();
            this.LogtabPage = new System.Windows.Forms.TabPage();
            this.Log_ListBox = new System.Windows.Forms.ListBox();
            this.tabPage_config = new System.Windows.Forms.TabPage();
            this.splitConfig = new System.Windows.Forms.SplitContainer();
            this.groupSystemConfig = new System.Windows.Forms.GroupBox();
            this._systemConfigGrid = new StitchingImage.Stitch_Tools.DesignControls.ConfigGridControl();
            this.groupStitchConfig = new System.Windows.Forms.GroupBox();
            this._configGrid = new StitchingImage.Stitch_Tools.DesignControls.ConfigGridControl();
            this.tagPageProtocol = new System.Windows.Forms.TabPage();
            this.protocolLayout = new System.Windows.Forms.TableLayoutPanel();
            this.groupIsp = new System.Windows.Forms.GroupBox();
            this.ispLayout = new System.Windows.Forms.TableLayoutPanel();
            this._lblIspSent = new System.Windows.Forms.Label();
            this._lblIspReceived = new System.Windows.Forms.Label();
            this._lblIspData = new System.Windows.Forms.Label();
            this._lblIspStatus = new System.Windows.Forms.Label();
            this._txtIspSent = new System.Windows.Forms.TextBox();
            this._txtIspReceived = new System.Windows.Forms.TextBox();
            this._txtIspData = new System.Windows.Forms.TextBox();
            this._txtIspStatus = new System.Windows.Forms.TextBox();
            this.panelProtocolActions = new System.Windows.Forms.Panel();
            this._btnSendToAh01 = new System.Windows.Forms.Button();
            this._cmbProtocolSamples = new System.Windows.Forms.ComboBox();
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
            ((System.ComponentModel.ISupportInitialize)(this.num_node)).BeginInit();
            this.IP_panel.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitOrderPrev)).BeginInit();
            this.splitOrderPrev.Panel1.SuspendLayout();
            this.splitOrderPrev.Panel2.SuspendLayout();
            this.splitOrderPrev.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPageOffsetCheck.SuspendLayout();
            this.LogtabPage.SuspendLayout();
            this.tabPage_config.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitConfig)).BeginInit();
            this.splitConfig.Panel1.SuspendLayout();
            this.splitConfig.Panel2.SuspendLayout();
            this.splitConfig.SuspendLayout();
            this.groupSystemConfig.SuspendLayout();
            this.groupStitchConfig.SuspendLayout();
            this.tagPageProtocol.SuspendLayout();
            this.protocolLayout.SuspendLayout();
            this.groupIsp.SuspendLayout();
            this.ispLayout.SuspendLayout();
            this.panelProtocolActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 0);
            this.splitMain.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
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
            this.splitMain.Size = new System.Drawing.Size(797, 498);
            this.splitMain.SplitterDistance = 162;
            this.splitMain.SplitterWidth = 2;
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
            this.tool_layout.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.tool_layout.Name = "tool_layout";
            this.tool_layout.RowCount = 1;
            this.tool_layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tool_layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 162F));
            this.tool_layout.Size = new System.Drawing.Size(797, 162);
            this.tool_layout.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.AutoScroll = true;
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableLayoutPanel2.Controls.Add(this._nudPreviewMp, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this._cmbScanDirection, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this._lblPreviewMp, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this._lblSaveMode, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this._cmbSaveMode, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this._lblScanDirection, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(533, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(261, 156);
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
            this._nudPreviewMp.Location = new System.Drawing.Point(67, 61);
            this._nudPreviewMp.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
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
            this._nudPreviewMp.Size = new System.Drawing.Size(192, 22);
            this._nudPreviewMp.TabIndex = 15;
            this._nudPreviewMp.Value = new decimal(new int[] {
            100,
            0,
            0,
            65536});
            // 
            // _cmbScanDirection
            // 
            this._cmbScanDirection.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cmbScanDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbScanDirection.FormattingEnabled = true;
            this._cmbScanDirection.Items.AddRange(new object[] {
            "TopLeft -> Right",
            "TopLeft -> Down",
            "TopRight -> Left",
            "TopRight -> Down",
            "BottomLeft -> Right",
            "BottomLeft -> Up",
            "BottomRight -> Left",
            "BottomRight -> Up"});
            this._cmbScanDirection.Location = new System.Drawing.Point(68, 3);
            this._cmbScanDirection.Name = "_cmbScanDirection";
            this._cmbScanDirection.Size = new System.Drawing.Size(190, 20);
            this._cmbScanDirection.TabIndex = 18;
            // 
            // _lblPreviewMp
            // 
            this._lblPreviewMp.AutoSize = true;
            this._lblPreviewMp.Location = new System.Drawing.Point(2, 60);
            this._lblPreviewMp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this._lblPreviewMp.Name = "_lblPreviewMp";
            this._lblPreviewMp.Size = new System.Drawing.Size(57, 24);
            this._lblPreviewMp.TabIndex = 16;
            this._lblPreviewMp.Text = "preview_mp";
            // 
            // _lblSaveMode
            // 
            this._lblSaveMode.AutoSize = true;
            this._lblSaveMode.Location = new System.Drawing.Point(2, 30);
            this._lblSaveMode.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this._lblSaveMode.Name = "_lblSaveMode";
            this._lblSaveMode.Size = new System.Drawing.Size(57, 12);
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
            this._cmbSaveMode.Location = new System.Drawing.Point(68, 33);
            this._cmbSaveMode.Name = "_cmbSaveMode";
            this._cmbSaveMode.Size = new System.Drawing.Size(190, 20);
            this._cmbSaveMode.TabIndex = 13;
            this._cmbSaveMode.SelectedIndexChanged += new System.EventHandler(this.SaveModeChanged);
            // 
            // _lblScanDirection
            // 
            this._lblScanDirection.AutoSize = true;
            this._lblScanDirection.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblScanDirection.Location = new System.Drawing.Point(2, 0);
            this._lblScanDirection.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this._lblScanDirection.Name = "_lblScanDirection";
            this._lblScanDirection.Size = new System.Drawing.Size(61, 30);
            this._lblScanDirection.TabIndex = 17;
            this._lblScanDirection.Text = "Scan Dir";
            this._lblScanDirection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.CausesValidation = false;
            this.tableLayoutPanel1.ColumnCount = 6;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.Controls.Add(this.nudBeta, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.nudAlpha, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this._txtFilenamePattern, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this._btnChangeFormat, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this._btnReloadByPattern, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this._btnSelectFolder, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this._nudRow, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.label2, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this._nudGap, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this._lblOutput, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this._txtOutput, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbl_dir, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this._btnOutputBrowse, 5, 2);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label7, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.label8, 4, 4);
            this.tableLayoutPanel1.Controls.Add(this.num_node, 5, 4);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(268, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(259, 156);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // nudBeta
            // 
            this.nudBeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudBeta.ImeMode = System.Windows.Forms.ImeMode.On;
            this.nudBeta.Location = new System.Drawing.Point(131, 121);
            this.nudBeta.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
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
            this.nudBeta.Size = new System.Drawing.Size(39, 22);
            this.nudBeta.TabIndex = 17;
            // 
            // nudAlpha
            // 
            this.nudAlpha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudAlpha.Location = new System.Drawing.Point(45, 121);
            this.nudAlpha.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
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
            this.nudAlpha.Size = new System.Drawing.Size(39, 22);
            this.nudAlpha.TabIndex = 16;
            this.nudAlpha.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // _txtFilenamePattern
            // 
            this.tableLayoutPanel1.SetColumnSpan(this._txtFilenamePattern, 4);
            this._txtFilenamePattern.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtFilenamePattern.Location = new System.Drawing.Point(2, 1);
            this._txtFilenamePattern.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this._txtFilenamePattern.Name = "_txtFilenamePattern";
            this._txtFilenamePattern.Size = new System.Drawing.Size(168, 22);
            this._txtFilenamePattern.TabIndex = 19;
            // 
            // _btnChangeFormat
            // 
            this._btnChangeFormat.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnChangeFormat.Location = new System.Drawing.Point(174, 1);
            this._btnChangeFormat.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this._btnChangeFormat.Name = "_btnChangeFormat";
            this._btnChangeFormat.Size = new System.Drawing.Size(39, 28);
            this._btnChangeFormat.TabIndex = 20;
            this._btnChangeFormat.Text = "Change Format";
            this._btnChangeFormat.UseVisualStyleBackColor = true;
            // 
            // _btnReloadByPattern
            // 
            this._btnReloadByPattern.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnReloadByPattern.Location = new System.Drawing.Point(217, 1);
            this._btnReloadByPattern.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this._btnReloadByPattern.Name = "_btnReloadByPattern";
            this._btnReloadByPattern.Size = new System.Drawing.Size(40, 28);
            this._btnReloadByPattern.TabIndex = 21;
            this._btnReloadByPattern.Text = "Reload";
            this._btnReloadByPattern.UseVisualStyleBackColor = true;
            // 
            // _btnSelectFolder
            // 
            this._btnSelectFolder.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnSelectFolder.Location = new System.Drawing.Point(2, 31);
            this._btnSelectFolder.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this._btnSelectFolder.Name = "_btnSelectFolder";
            this._btnSelectFolder.Size = new System.Drawing.Size(39, 28);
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
            this._nudRow.Location = new System.Drawing.Point(131, 91);
            this._nudRow.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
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
            this._nudRow.Size = new System.Drawing.Size(39, 22);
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
            this.label2.Location = new System.Drawing.Point(88, 90);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 30);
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
            this._nudGap.Location = new System.Drawing.Point(45, 91);
            this._nudGap.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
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
            this._nudGap.Size = new System.Drawing.Size(39, 22);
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
            this.label1.Location = new System.Drawing.Point(2, 90);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 30);
            this.label1.TabIndex = 1;
            this.label1.Text = "gap_factor";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _lblOutput
            // 
            this._lblOutput.AutoSize = true;
            this._lblOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblOutput.Location = new System.Drawing.Point(2, 60);
            this._lblOutput.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this._lblOutput.Name = "_lblOutput";
            this._lblOutput.Size = new System.Drawing.Size(39, 30);
            this._lblOutput.TabIndex = 10;
            this._lblOutput.Text = "Output";
            this._lblOutput.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtOutput
            // 
            this.tableLayoutPanel1.SetColumnSpan(this._txtOutput, 4);
            this._txtOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtOutput.Location = new System.Drawing.Point(45, 61);
            this._txtOutput.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this._txtOutput.Name = "_txtOutput";
            this._txtOutput.Size = new System.Drawing.Size(168, 22);
            this._txtOutput.TabIndex = 11;
            // 
            // lbl_dir
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.lbl_dir, 5);
            this.lbl_dir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_dir.Location = new System.Drawing.Point(46, 33);
            this.lbl_dir.Name = "lbl_dir";
            this.lbl_dir.ReadOnly = true;
            this.lbl_dir.Size = new System.Drawing.Size(210, 22);
            this.lbl_dir.TabIndex = 13;
            // 
            // _btnOutputBrowse
            // 
            this._btnOutputBrowse.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnOutputBrowse.Location = new System.Drawing.Point(217, 61);
            this._btnOutputBrowse.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this._btnOutputBrowse.Name = "_btnOutputBrowse";
            this._btnOutputBrowse.Size = new System.Drawing.Size(40, 28);
            this._btnOutputBrowse.TabIndex = 12;
            this._btnOutputBrowse.Text = "Browse";
            this._btnOutputBrowse.UseVisualStyleBackColor = true;
            this._btnOutputBrowse.Click += new System.EventHandler(this.SelectOutputFolder);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(3, 120);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 36);
            this.label6.TabIndex = 14;
            this.label6.Text = "Alpha";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(89, 120);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 36);
            this.label7.TabIndex = 15;
            this.label7.Text = "Beta";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(175, 120);
            this.label8.Name = "label8";
            this.label8.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.label8.Size = new System.Drawing.Size(37, 36);
            this.label8.TabIndex = 18;
            this.label8.Text = "Items / row-col";
            // 
            // num_node
            // 
            this.num_node.Dock = System.Windows.Forms.DockStyle.Fill;
            this.num_node.Enabled = false;
            this.num_node.Location = new System.Drawing.Point(218, 123);
            this.num_node.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.num_node.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.num_node.Name = "num_node";
            this.num_node.Size = new System.Drawing.Size(38, 22);
            this.num_node.TabIndex = 19;
            this.num_node.Value = new decimal(new int[] {
            11,
            0,
            0,
            0});
            // 
            // IP_panel
            // 
            this.IP_panel.AutoScroll = true;
            this.IP_panel.Controls.Add(this.tableLayoutPanel3);
            this.IP_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.IP_panel.Location = new System.Drawing.Point(3, 3);
            this.IP_panel.Name = "IP_panel";
            this.IP_panel.Size = new System.Drawing.Size(259, 156);
            this.IP_panel.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.AutoScroll = true;
            this.tableLayoutPanel3.ColumnCount = 4;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.Controls.Add(this._lblFilenamePatternStatus, 0, 8);
            this.tableLayoutPanel3.Controls.Add(this._lblFilenamePattern, 0, 7);
            this.tableLayoutPanel3.Controls.Add(this.cnt_btn, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.tcp_txt, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this._chkInvertX, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this._cmbMatchMethod, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this._cmbTraversalMode, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this._chkStartRTL, 2, 1);
            this.tableLayoutPanel3.Controls.Add(this._lblClusterOrder, 2, 2);
            this.tableLayoutPanel3.Controls.Add(this._cmbClusterOrder, 3, 2);
            this.tableLayoutPanel3.Controls.Add(this._lblMatchMethod, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.runAll_btn, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.runSelected_btn, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this._btnOpenConfigLocation, 2, 4);
            this.tableLayoutPanel3.Controls.Add(this._chkLayoutZigzag, 0, 5);
            this.tableLayoutPanel3.Controls.Add(this._lblArrangementHelp, 0, 6);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 9;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.Size = new System.Drawing.Size(259, 156);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // _btnOpenConfigLocation
            // 
            this.tableLayoutPanel3.SetColumnSpan(this._btnOpenConfigLocation, 2);
            this._btnOpenConfigLocation.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnOpenConfigLocation.Location = new System.Drawing.Point(131, 97);
            this._btnOpenConfigLocation.Name = "_btnOpenConfigLocation";
            this._btnOpenConfigLocation.Size = new System.Drawing.Size(125, 23);
            this._btnOpenConfigLocation.TabIndex = 11;
            this._btnOpenConfigLocation.Text = "Open Location Config";
            this._btnOpenConfigLocation.UseVisualStyleBackColor = true;
            this._btnOpenConfigLocation.Click += new System.EventHandler(this.OpenConfigLocation);
            // 
            // _cmbMatchMethod
            // 
            this.tableLayoutPanel3.SetColumnSpan(this._cmbMatchMethod, 3);
            this._cmbMatchMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cmbMatchMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbMatchMethod.FormattingEnabled = true;
            this._cmbMatchMethod.Location = new System.Drawing.Point(67, 71);
            this._cmbMatchMethod.Name = "_cmbMatchMethod";
            this._cmbMatchMethod.Size = new System.Drawing.Size(189, 20);
            this._cmbMatchMethod.TabIndex = 10;
            // 
            // _chkStartRTL
            // 
            this._chkStartRTL.AutoSize = true;
            this.tableLayoutPanel3.SetColumnSpan(this._chkStartRTL, 2);
            this._chkStartRTL.Dock = System.Windows.Forms.DockStyle.Fill;
            this._chkStartRTL.Location = new System.Drawing.Point(130, 25);
            this._chkStartRTL.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this._chkStartRTL.Name = "_chkStartRTL";
            this._chkStartRTL.Size = new System.Drawing.Size(127, 16);
            this._chkStartRTL.TabIndex = 5;
            this._chkStartRTL.Text = "Top row Right->Left (new law)";
            this._chkStartRTL.UseVisualStyleBackColor = true;
            this._chkStartRTL.CheckedChanged += new System.EventHandler(this._chkStartRTL_CheckedChanged);
            // 
            // _chkLayoutZigzag
            // 
            this._chkLayoutZigzag.AutoSize = true;
            this._chkLayoutZigzag.Checked = true;
            this._chkLayoutZigzag.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tableLayoutPanel3.SetColumnSpan(this._chkLayoutZigzag, 4);
            this._chkLayoutZigzag.Dock = System.Windows.Forms.DockStyle.Fill;
            this._chkLayoutZigzag.Enabled = false;
            this._chkLayoutZigzag.Location = new System.Drawing.Point(3, 126);
            this._chkLayoutZigzag.Name = "_chkLayoutZigzag";
            this._chkLayoutZigzag.Size = new System.Drawing.Size(253, 16);
            this._chkLayoutZigzag.TabIndex = 18;
            this._chkLayoutZigzag.Text = "Layout may still snake/zigzag";
            this._chkLayoutZigzag.UseVisualStyleBackColor = true;
            // 
            // _lblArrangementHelp
            // 
            this._lblArrangementHelp.AutoSize = true;
            this.tableLayoutPanel3.SetColumnSpan(this._lblArrangementHelp, 4);
            this._lblArrangementHelp.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblArrangementHelp.Location = new System.Drawing.Point(3, 145);
            this._lblArrangementHelp.MaximumSize = new System.Drawing.Size(272, 0);
            this._lblArrangementHelp.Name = "_lblArrangementHelp";
            this._lblArrangementHelp.Size = new System.Drawing.Size(253, 24);
            this._lblArrangementHelp.TabIndex = 21;
            this._lblArrangementHelp.Text = "Layout order arranges lanes; traversal mode only chooses the stitching graph flow" +
    ".";
            // 
            // _lblFilenamePattern
            // 
            this._lblFilenamePattern.AutoSize = true;
            this.tableLayoutPanel3.SetColumnSpan(this._lblFilenamePattern, 4);
            this._lblFilenamePattern.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblFilenamePattern.Location = new System.Drawing.Point(3, 169);
            this._lblFilenamePattern.Name = "_lblFilenamePattern";
            this._lblFilenamePattern.Size = new System.Drawing.Size(253, 12);
            this._lblFilenamePattern.TabIndex = 19;
            this._lblFilenamePattern.Text = "Name format:";
            // 
            // _lblFilenamePatternStatus
            // 
            this._lblFilenamePatternStatus.AutoSize = true;
            this.tableLayoutPanel3.SetColumnSpan(this._lblFilenamePatternStatus, 4);
            this._lblFilenamePatternStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblFilenamePatternStatus.Location = new System.Drawing.Point(3, 181);
            this._lblFilenamePatternStatus.Name = "_lblFilenamePatternStatus";
            this._lblFilenamePatternStatus.Size = new System.Drawing.Size(253, 12);
            this._lblFilenamePatternStatus.TabIndex = 21;
            this._lblFilenamePatternStatus.Text = "Using default parser";
            // 
            // _chkInvertX
            // 
            this._chkInvertX.AutoSize = true;
            this._chkInvertX.Checked = true;
            this._chkInvertX.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tableLayoutPanel3.SetColumnSpan(this._chkInvertX, 2);
            this._chkInvertX.Dock = System.Windows.Forms.DockStyle.Fill;
            this._chkInvertX.Location = new System.Drawing.Point(2, 25);
            this._chkInvertX.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this._chkInvertX.Name = "_chkInvertX";
            this._chkInvertX.Size = new System.Drawing.Size(124, 16);
            this._chkInvertX.TabIndex = 0;
            this._chkInvertX.Text = "Invert X (x = -x)";
            this._chkInvertX.UseVisualStyleBackColor = true;
            this._chkInvertX.CheckedChanged += new System.EventHandler(this._chkInvertX_CheckedChanged);
            // 
            // tcp_txt
            // 
            this.tcp_txt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel3.SetColumnSpan(this.tcp_txt, 3);
            this.tcp_txt.Location = new System.Drawing.Point(66, 1);
            this.tcp_txt.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.tcp_txt.Name = "tcp_txt";
            this.tcp_txt.ReadOnly = true;
            this.tcp_txt.Size = new System.Drawing.Size(191, 22);
            this.tcp_txt.TabIndex = 3;
            // 
            // cnt_btn
            // 
            this.cnt_btn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cnt_btn.Location = new System.Drawing.Point(2, 1);
            this.cnt_btn.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.cnt_btn.Name = "cnt_btn";
            this.cnt_btn.Size = new System.Drawing.Size(60, 22);
            this.cnt_btn.TabIndex = 2;
            this.cnt_btn.Text = "TCP/IP";
            this.cnt_btn.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 12);
            this.label3.TabIndex = 7;
            this.label3.Text = "Traversal";
            // 
            // _cmbTraversalMode
            // 
            this._cmbTraversalMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbTraversalMode.FormattingEnabled = true;
            this._cmbTraversalMode.Items.AddRange(new object[] {
            "Zigzag traversal",
            "Branch traversal",
            "Branch Down traversal"});
            this._cmbTraversalMode.Location = new System.Drawing.Point(67, 45);
            this._cmbTraversalMode.Name = "_cmbTraversalMode";
            this._cmbTraversalMode.Size = new System.Drawing.Size(58, 20);
            this._cmbTraversalMode.TabIndex = 6;
            // 
            // _lblClusterOrder
            // 
            this._lblClusterOrder.AutoSize = true;
            this._lblClusterOrder.Location = new System.Drawing.Point(131, 42);
            this._lblClusterOrder.Name = "_lblClusterOrder";
            this._lblClusterOrder.Size = new System.Drawing.Size(38, 12);
            this._lblClusterOrder.TabIndex = 16;
            this._lblClusterOrder.Text = "Layout";
            // 
            // _cmbClusterOrder
            // 
            this._cmbClusterOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cmbClusterOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbClusterOrder.FormattingEnabled = true;
            this._cmbClusterOrder.Items.AddRange(new object[] {
            "Coordinates",
            "Position",
            "Manual Row",
            "Manual Column"});
            this._cmbClusterOrder.Location = new System.Drawing.Point(195, 45);
            this._cmbClusterOrder.Name = "_cmbClusterOrder";
            this._cmbClusterOrder.Size = new System.Drawing.Size(61, 20);
            this._cmbClusterOrder.TabIndex = 17;
            // 
            // _lblMatchMethod
            // 
            this._lblMatchMethod.AutoSize = true;
            this._lblMatchMethod.Location = new System.Drawing.Point(3, 68);
            this._lblMatchMethod.Name = "_lblMatchMethod";
            this._lblMatchMethod.Size = new System.Drawing.Size(34, 12);
            this._lblMatchMethod.TabIndex = 9;
            this._lblMatchMethod.Text = "Match";
            // 
            // runAll_btn
            // 
            this.runAll_btn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.runAll_btn.Location = new System.Drawing.Point(3, 97);
            this.runAll_btn.Name = "runAll_btn";
            this.runAll_btn.Size = new System.Drawing.Size(58, 23);
            this.runAll_btn.TabIndex = 8;
            this.runAll_btn.Text = "Run All";
            this.runAll_btn.UseVisualStyleBackColor = true;
            this.runAll_btn.Click += new System.EventHandler(this.runAll_btn_Click);
            // 
            // runSelected_btn
            // 
            this.runSelected_btn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.runSelected_btn.Location = new System.Drawing.Point(67, 97);
            this.runSelected_btn.Name = "runSelected_btn";
            this.runSelected_btn.Size = new System.Drawing.Size(58, 23);
            this.runSelected_btn.TabIndex = 18;
            this.runSelected_btn.Text = "Run Selected";
            this.runSelected_btn.UseVisualStyleBackColor = true;
            this.runSelected_btn.Click += new System.EventHandler(this.runSelected_btn_Click);
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPage1);
            this.tabControlMain.Controls.Add(this.tabPage2);
            this.tabControlMain.Controls.Add(this.tabPageOffsetCheck);
            this.tabControlMain.Controls.Add(this.LogtabPage);
            this.tabControlMain.Controls.Add(this.tabPage_config);
            this.tabControlMain.Controls.Add(this.tagPageProtocol);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(797, 334);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this._lblStatus);
            this.tabPage1.Controls.Add(this.splitOrderPrev);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.tabPage1.Size = new System.Drawing.Size(789, 308);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Order Preview";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // _lblStatus
            // 
            this._lblStatus.AutoSize = true;
            this._lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._lblStatus.Location = new System.Drawing.Point(2, 295);
            this._lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this._lblStatus.Name = "_lblStatus";
            this._lblStatus.Size = new System.Drawing.Size(33, 12);
            this._lblStatus.TabIndex = 1;
            this._lblStatus.Text = "label3";
            this._lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // splitOrderPrev
            // 
            this.splitOrderPrev.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitOrderPrev.Location = new System.Drawing.Point(2, 1);
            this.splitOrderPrev.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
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
            this.splitOrderPrev.Panel2MinSize = 40;
            this.splitOrderPrev.Size = new System.Drawing.Size(785, 306);
            this.splitOrderPrev.SplitterDistance = 565;
            this.splitOrderPrev.SplitterWidth = 2;
            this.splitOrderPrev.TabIndex = 0;
            // 
            // _canvas
            // 
            this._canvas.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this._canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this._canvas.Location = new System.Drawing.Point(0, 0);
            this._canvas.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this._canvas.Name = "_canvas";
            this._canvas.Size = new System.Drawing.Size(565, 306);
            this._canvas.TabIndex = 0;
            // 
            // _lstGroups
            // 
            this._lstGroups.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lstGroups.FormattingEnabled = true;
            this._lstGroups.ItemHeight = 12;
            this._lstGroups.Location = new System.Drawing.Point(0, 0);
            this._lstGroups.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this._lstGroups.Name = "_lstGroups";
            this._lstGroups.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this._lstGroups.Size = new System.Drawing.Size(218, 306);
            this._lstGroups.TabIndex = 0;
            this._lstGroups.SelectedIndexChanged += new System.EventHandler(this.OnGroupSelected);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this._offsetPreview);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.tabPage2.Size = new System.Drawing.Size(789, 308);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Settup offset";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // _offsetPreview
            // 
            this._offsetPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._offsetPreview.Location = new System.Drawing.Point(2, 1);
            this._offsetPreview.Margin = new System.Windows.Forms.Padding(6);
            this._offsetPreview.Name = "_offsetPreview";
            this._offsetPreview.Size = new System.Drawing.Size(785, 306);
            this._offsetPreview.TabIndex = 0;
            // 
            // tabPageOffsetCheck
            // 
            this.tabPageOffsetCheck.Controls.Add(this._externalOffsetPreview);
            this.tabPageOffsetCheck.Location = new System.Drawing.Point(4, 22);
            this.tabPageOffsetCheck.Name = "tabPageOffsetCheck";
            this.tabPageOffsetCheck.Padding = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.tabPageOffsetCheck.Size = new System.Drawing.Size(789, 308);
            this.tabPageOffsetCheck.TabIndex = 5;
            this.tabPageOffsetCheck.Text = "Offset External Check";
            this.tabPageOffsetCheck.UseVisualStyleBackColor = true;
            // 
            // _externalOffsetPreview
            // 
            this._externalOffsetPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._externalOffsetPreview.Location = new System.Drawing.Point(2, 1);
            this._externalOffsetPreview.Name = "_externalOffsetPreview";
            this._externalOffsetPreview.Size = new System.Drawing.Size(785, 306);
            this._externalOffsetPreview.TabIndex = 0;
            // 
            // LogtabPage
            // 
            this.LogtabPage.Controls.Add(this.Log_ListBox);
            this.LogtabPage.Location = new System.Drawing.Point(4, 22);
            this.LogtabPage.Name = "LogtabPage";
            this.LogtabPage.Size = new System.Drawing.Size(789, 308);
            this.LogtabPage.TabIndex = 2;
            this.LogtabPage.Text = "Logging";
            this.LogtabPage.UseVisualStyleBackColor = true;
            // 
            // Log_ListBox
            // 
            this.Log_ListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Log_ListBox.FormattingEnabled = true;
            this.Log_ListBox.HorizontalScrollbar = true;
            this.Log_ListBox.ItemHeight = 12;
            this.Log_ListBox.Location = new System.Drawing.Point(0, 0);
            this.Log_ListBox.Name = "Log_ListBox";
            this.Log_ListBox.Size = new System.Drawing.Size(789, 308);
            this.Log_ListBox.TabIndex = 0;
            // 
            // tabPage_config
            // 
            this.tabPage_config.Controls.Add(this.splitConfig);
            this.tabPage_config.Location = new System.Drawing.Point(4, 22);
            this.tabPage_config.Name = "tabPage_config";
            this.tabPage_config.Size = new System.Drawing.Size(789, 308);
            this.tabPage_config.TabIndex = 3;
            this.tabPage_config.Text = "Config";
            this.tabPage_config.UseVisualStyleBackColor = true;
            // 
            // splitConfig
            // 
            this.splitConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitConfig.Location = new System.Drawing.Point(0, 0);
            this.splitConfig.Name = "splitConfig";
            // 
            // splitConfig.Panel1
            // 
            this.splitConfig.Panel1.Controls.Add(this.groupSystemConfig);
            // 
            // splitConfig.Panel2
            // 
            this.splitConfig.Panel2.Controls.Add(this.groupStitchConfig);
            this.splitConfig.Size = new System.Drawing.Size(789, 308);
            this.splitConfig.SplitterDistance = 262;
            this.splitConfig.TabIndex = 0;
            // 
            // groupSystemConfig
            // 
            this.groupSystemConfig.Controls.Add(this._systemConfigGrid);
            this.groupSystemConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupSystemConfig.Location = new System.Drawing.Point(0, 0);
            this.groupSystemConfig.Name = "groupSystemConfig";
            this.groupSystemConfig.Size = new System.Drawing.Size(262, 308);
            this.groupSystemConfig.TabIndex = 0;
            this.groupSystemConfig.TabStop = false;
            this.groupSystemConfig.Text = "System Setting Config";
            // 
            // _systemConfigGrid
            // 
            this._systemConfigGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._systemConfigGrid.Location = new System.Drawing.Point(3, 18);
            this._systemConfigGrid.Name = "_systemConfigGrid";
            this._systemConfigGrid.Size = new System.Drawing.Size(256, 287);
            this._systemConfigGrid.TabIndex = 0;
            // 
            // groupStitchConfig
            // 
            this.groupStitchConfig.Controls.Add(this._configGrid);
            this.groupStitchConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupStitchConfig.Location = new System.Drawing.Point(0, 0);
            this.groupStitchConfig.Name = "groupStitchConfig";
            this.groupStitchConfig.Size = new System.Drawing.Size(523, 308);
            this.groupStitchConfig.TabIndex = 0;
            this.groupStitchConfig.TabStop = false;
            this.groupStitchConfig.Text = "Stitching Config";
            // 
            // _configGrid
            // 
            this._configGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._configGrid.Location = new System.Drawing.Point(3, 18);
            this._configGrid.Name = "_configGrid";
            this._configGrid.Size = new System.Drawing.Size(517, 287);
            this._configGrid.TabIndex = 0;
            // 
            // tagPageProtocol
            // 
            this.tagPageProtocol.Controls.Add(this.protocolLayout);
            this.tagPageProtocol.Location = new System.Drawing.Point(4, 22);
            this.tagPageProtocol.Name = "tagPageProtocol";
            this.tagPageProtocol.Size = new System.Drawing.Size(789, 308);
            this.tagPageProtocol.TabIndex = 4;
            this.tagPageProtocol.Text = "Protocol";
            this.tagPageProtocol.UseVisualStyleBackColor = true;
            // 
            // protocolLayout
            // 
            this.protocolLayout.ColumnCount = 1;
            this.protocolLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.protocolLayout.Controls.Add(this.groupIsp, 0, 0);
            this.protocolLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protocolLayout.Location = new System.Drawing.Point(0, 0);
            this.protocolLayout.Name = "protocolLayout";
            this.protocolLayout.RowCount = 1;
            this.protocolLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.protocolLayout.Size = new System.Drawing.Size(789, 308);
            this.protocolLayout.TabIndex = 0;
            // 
            // groupIsp
            // 
            this.groupIsp.Controls.Add(this.ispLayout);
            this.groupIsp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupIsp.Location = new System.Drawing.Point(3, 3);
            this.groupIsp.Name = "groupIsp";
            this.groupIsp.Size = new System.Drawing.Size(783, 302);
            this.groupIsp.TabIndex = 0;
            this.groupIsp.TabStop = false;
            this.groupIsp.Text = "ISP";
            // 
            // ispLayout
            // 
            this.ispLayout.ColumnCount = 2;
            this.ispLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 85F));
            this.ispLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ispLayout.Controls.Add(this._lblIspSent, 0, 0);
            this.ispLayout.Controls.Add(this._lblIspReceived, 0, 1);
            this.ispLayout.Controls.Add(this._lblIspData, 0, 2);
            this.ispLayout.Controls.Add(this._lblIspStatus, 0, 3);
            this.ispLayout.Controls.Add(this._txtIspSent, 1, 0);
            this.ispLayout.Controls.Add(this._txtIspReceived, 1, 1);
            this.ispLayout.Controls.Add(this._txtIspData, 1, 2);
            this.ispLayout.Controls.Add(this._txtIspStatus, 1, 3);
            this.ispLayout.Controls.Add(this.panelProtocolActions, 1, 4);
            this.ispLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ispLayout.Location = new System.Drawing.Point(3, 18);
            this.ispLayout.Name = "ispLayout";
            this.ispLayout.RowCount = 5;
            this.ispLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.ispLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.ispLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.ispLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16F));
            this.ispLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.ispLayout.Size = new System.Drawing.Size(777, 281);
            this.ispLayout.TabIndex = 0;
            // 
            // _lblIspSent
            // 
            this._lblIspSent.AutoSize = true;
            this._lblIspSent.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblIspSent.Location = new System.Drawing.Point(3, 0);
            this._lblIspSent.Name = "_lblIspSent";
            this._lblIspSent.Size = new System.Drawing.Size(79, 69);
            this._lblIspSent.TabIndex = 0;
            this._lblIspSent.Text = "Sent";
            this._lblIspSent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _lblIspReceived
            // 
            this._lblIspReceived.AutoSize = true;
            this._lblIspReceived.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblIspReceived.Location = new System.Drawing.Point(3, 69);
            this._lblIspReceived.Name = "_lblIspReceived";
            this._lblIspReceived.Size = new System.Drawing.Size(79, 69);
            this._lblIspReceived.TabIndex = 1;
            this._lblIspReceived.Text = "Received";
            this._lblIspReceived.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _lblIspData
            // 
            this._lblIspData.AutoSize = true;
            this._lblIspData.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblIspData.Location = new System.Drawing.Point(3, 138);
            this._lblIspData.Name = "_lblIspData";
            this._lblIspData.Size = new System.Drawing.Size(79, 69);
            this._lblIspData.TabIndex = 4;
            this._lblIspData.Text = "Data";
            this._lblIspData.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _lblIspStatus
            // 
            this._lblIspStatus.AutoSize = true;
            this._lblIspStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblIspStatus.Location = new System.Drawing.Point(3, 207);
            this._lblIspStatus.Name = "_lblIspStatus";
            this._lblIspStatus.Size = new System.Drawing.Size(79, 39);
            this._lblIspStatus.TabIndex = 5;
            this._lblIspStatus.Text = "Status";
            this._lblIspStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtIspSent
            // 
            this._txtIspSent.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtIspSent.Location = new System.Drawing.Point(88, 3);
            this._txtIspSent.Multiline = true;
            this._txtIspSent.Name = "_txtIspSent";
            this._txtIspSent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtIspSent.Size = new System.Drawing.Size(686, 63);
            this._txtIspSent.TabIndex = 2;
            // 
            // _txtIspReceived
            // 
            this._txtIspReceived.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtIspReceived.Location = new System.Drawing.Point(88, 72);
            this._txtIspReceived.Multiline = true;
            this._txtIspReceived.Name = "_txtIspReceived";
            this._txtIspReceived.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtIspReceived.Size = new System.Drawing.Size(686, 63);
            this._txtIspReceived.TabIndex = 3;
            // 
            // _txtIspData
            // 
            this._txtIspData.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtIspData.Location = new System.Drawing.Point(88, 141);
            this._txtIspData.Multiline = true;
            this._txtIspData.Name = "_txtIspData";
            this._txtIspData.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtIspData.Size = new System.Drawing.Size(686, 63);
            this._txtIspData.TabIndex = 6;
            // 
            // _txtIspStatus
            // 
            this._txtIspStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtIspStatus.Location = new System.Drawing.Point(88, 210);
            this._txtIspStatus.Multiline = true;
            this._txtIspStatus.Name = "_txtIspStatus";
            this._txtIspStatus.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtIspStatus.Size = new System.Drawing.Size(686, 33);
            this._txtIspStatus.TabIndex = 7;
            // 
            // panelProtocolActions
            // 
            this.panelProtocolActions.Controls.Add(this._btnSendToAh01);
            this.panelProtocolActions.Controls.Add(this._cmbProtocolSamples);
            this.panelProtocolActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelProtocolActions.Location = new System.Drawing.Point(88, 249);
            this.panelProtocolActions.Name = "panelProtocolActions";
            this.panelProtocolActions.Size = new System.Drawing.Size(686, 29);
            this.panelProtocolActions.TabIndex = 8;
            // 
            // _btnSendToAh01
            // 
            this._btnSendToAh01.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnSendToAh01.Location = new System.Drawing.Point(572, 2);
            this._btnSendToAh01.Name = "_btnSendToAh01";
            this._btnSendToAh01.Size = new System.Drawing.Size(110, 23);
            this._btnSendToAh01.TabIndex = 1;
            this._btnSendToAh01.Text = "Send to AH01";
            this._btnSendToAh01.UseVisualStyleBackColor = true;
            // 
            // _cmbProtocolSamples
            // 
            this._cmbProtocolSamples.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbProtocolSamples.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbProtocolSamples.FormattingEnabled = true;
            this._cmbProtocolSamples.Location = new System.Drawing.Point(3, 4);
            this._cmbProtocolSamples.Name = "_cmbProtocolSamples";
            this._cmbProtocolSamples.Size = new System.Drawing.Size(597, 20);
            this._cmbProtocolSamples.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(797, 498);
            this.Controls.Add(this.splitMain);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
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
            ((System.ComponentModel.ISupportInitialize)(this.num_node)).EndInit();
            this.IP_panel.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.splitOrderPrev.Panel1.ResumeLayout(false);
            this.splitOrderPrev.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitOrderPrev)).EndInit();
            this.splitOrderPrev.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPageOffsetCheck.ResumeLayout(false);
            this.LogtabPage.ResumeLayout(false);
            this.tabPage_config.ResumeLayout(false);
            this.splitConfig.Panel1.ResumeLayout(false);
            this.splitConfig.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitConfig)).EndInit();
            this.splitConfig.ResumeLayout(false);
            this.groupSystemConfig.ResumeLayout(false);
            this.groupStitchConfig.ResumeLayout(false);
            this.tagPageProtocol.ResumeLayout(false);
            this.protocolLayout.ResumeLayout(false);
            this.groupIsp.ResumeLayout(false);
            this.ispLayout.ResumeLayout(false);
            this.ispLayout.PerformLayout();
            this.panelProtocolActions.ResumeLayout(false);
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
        private Stitch_Tools.DesignControls.PathCanvasControl _canvas;
        private System.Windows.Forms.Label _lblStatus;
        private System.Windows.Forms.Panel IP_panel;
        private System.Windows.Forms.Button cnt_btn;
        private System.Windows.Forms.TextBox tcp_txt;
        private System.Windows.Forms.ComboBox _cmbTraversalMode;
        private System.Windows.Forms.ComboBox _cmbClusterOrder;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label _lblClusterOrder;
        private System.Windows.Forms.Button runAll_btn;
        private System.Windows.Forms.Label _lblMatchMethod;
        private System.Windows.Forms.ComboBox _cmbMatchMethod;
        private Stitch_Tools.DesignControls.OffsetPreviewControl _offsetPreview;
        private System.Windows.Forms.TabPage tabPageOffsetCheck;
        private Stitch_Tools.DesignControls.ExternalOffsetPreviewControl _externalOffsetPreview;
        private System.Windows.Forms.TextBox _txtFilenamePattern;
        private System.Windows.Forms.Button _btnChangeFormat;
        private System.Windows.Forms.Button _btnReloadByPattern;
        private System.Windows.Forms.Label _lblFilenamePattern;
        private System.Windows.Forms.Label _lblFilenamePatternStatus;
        private System.Windows.Forms.CheckBox _chkLayoutZigzag;
        private System.Windows.Forms.Label _lblArrangementHelp;
        private System.Windows.Forms.Label _lblPreviewMp;
        private System.Windows.Forms.NumericUpDown _nudPreviewMp;
        private System.Windows.Forms.Label _lblSaveMode;
        private System.Windows.Forms.ComboBox _cmbSaveMode;
        // [Codex] [Change time: 260318] [Add missing scan direction designer controls]
        private System.Windows.Forms.Label _lblScanDirection;
        private System.Windows.Forms.ComboBox _cmbScanDirection;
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
        private System.Windows.Forms.SplitContainer splitConfig;
        private System.Windows.Forms.GroupBox groupSystemConfig;
        private Stitch_Tools.DesignControls.ConfigGridControl _systemConfigGrid;
        private System.Windows.Forms.GroupBox groupStitchConfig;
        private Stitch_Tools.DesignControls.ConfigGridControl _configGrid;
        private System.Windows.Forms.Button _btnOpenConfigLocation;
        private System.Windows.Forms.TabPage tagPageProtocol;
        private System.Windows.Forms.TableLayoutPanel protocolLayout;
        private System.Windows.Forms.GroupBox groupIsp;
        private System.Windows.Forms.TableLayoutPanel ispLayout;
        private System.Windows.Forms.Label _lblIspSent;
        private System.Windows.Forms.Label _lblIspReceived;
        private System.Windows.Forms.Label _lblIspData;
        private System.Windows.Forms.Label _lblIspStatus;
        private System.Windows.Forms.TextBox _txtIspSent;
        private System.Windows.Forms.TextBox _txtIspReceived;
        private System.Windows.Forms.TextBox _txtIspData;
        private System.Windows.Forms.TextBox _txtIspStatus;
        private System.Windows.Forms.Panel panelProtocolActions;
        private System.Windows.Forms.ComboBox _cmbProtocolSamples;
        private System.Windows.Forms.Button _btnSendToAh01;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown num_node;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button runSelected_btn;
    }
}
