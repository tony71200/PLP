namespace StitchingImage.Stitch_Tools
{
    partial class OffsetPreviewControl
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
            this.layoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btn_VMove = new System.Windows.Forms.Button();
            this.btn_Hmove = new System.Windows.Forms.Button();
            this.groupBox_Rst = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label6 = new System.Windows.Forms.Label();
            this.txtVTheta = new System.Windows.Forms.TextBox();
            this.txtVTy = new System.Windows.Forms.TextBox();
            this.txtVTx = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtHTx = new System.Windows.Forms.TextBox();
            this.txtHTheta = new System.Windows.Forms.TextBox();
            this.txtHTy = new System.Windows.Forms.TextBox();
            this.groupBox_Manual = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.labelAlpha = new System.Windows.Forms.Label();
            this.labelBeta = new System.Windows.Forms.Label();
            this.nudAlpha = new System.Windows.Forms.NumericUpDown();
            this.nudBeta = new System.Windows.Forms.NumericUpDown();
            this.nudHTx = new System.Windows.Forms.NumericUpDown();
            this.nudVTy = new System.Windows.Forms.NumericUpDown();
            this.nudVTx = new System.Windows.Forms.NumericUpDown();
            this.nudHTy = new System.Windows.Forms.NumericUpDown();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnDebug = new System.Windows.Forms.Button();
            this.cmbMode = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbHorizontal = new System.Windows.Forms.ComboBox();
            this.cmbVertical = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtHRobotDelta = new System.Windows.Forms.TextBox();
            this.txtVRobotDelta = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtHRobotDist = new System.Windows.Forms.TextBox();
            this.txtVRobotDist = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtHOverlap = new System.Windows.Forms.TextBox();
            this.txtVOverlap = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtHMatchTime = new System.Windows.Forms.TextBox();
            this.txtVMatchTime = new System.Windows.Forms.TextBox();
            this.splitPreview = new System.Windows.Forms.SplitContainer();
            this.grpHorizontal = new System.Windows.Forms.GroupBox();
            this.grpVertical = new System.Windows.Forms.GroupBox();
            this.previewHorizontal = new StitchingImage.Stitch_Tools.ImagePreviewControl();
            this.previewVertical = new StitchingImage.Stitch_Tools.ImagePreviewControl();
            this.layoutMain.SuspendLayout();
            this.panelControls.SuspendLayout();
            this.groupBox_Rst.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox_Manual.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBeta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHTx)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVTy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVTx)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHTy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitPreview)).BeginInit();
            this.splitPreview.Panel1.SuspendLayout();
            this.splitPreview.Panel2.SuspendLayout();
            this.splitPreview.SuspendLayout();
            this.grpHorizontal.SuspendLayout();
            this.grpVertical.SuspendLayout();
            this.SuspendLayout();
            // 
            // layoutMain
            // 
            this.layoutMain.ColumnCount = 1;
            this.layoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Controls.Add(this.panelControls, 0, 0);
            this.layoutMain.Controls.Add(this.splitPreview, 0, 1);
            this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMain.Location = new System.Drawing.Point(0, 0);
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.RowCount = 2;
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Size = new System.Drawing.Size(828, 400);
            this.layoutMain.TabIndex = 0;
            // 
            // panelControls
            // 
            this.panelControls.Controls.Add(this.btn_VMove);
            this.panelControls.Controls.Add(this.btn_Hmove);
            this.panelControls.Controls.Add(this.groupBox_Rst);
            this.panelControls.Controls.Add(this.groupBox_Manual);
            this.panelControls.Controls.Add(this.lblStatus);
            this.panelControls.Controls.Add(this.btnRun);
            this.panelControls.Controls.Add(this.btnDebug);
            this.panelControls.Controls.Add(this.cmbMode);
            this.panelControls.Controls.Add(this.label1);
            this.panelControls.Controls.Add(this.label2);
            this.panelControls.Controls.Add(this.cmbHorizontal);
            this.panelControls.Controls.Add(this.cmbVertical);
            this.panelControls.Controls.Add(this.label3);
            this.panelControls.Controls.Add(this.label9);
            this.panelControls.Controls.Add(this.txtHRobotDelta);
            this.panelControls.Controls.Add(this.txtVRobotDelta);
            this.panelControls.Controls.Add(this.label10);
            this.panelControls.Controls.Add(this.txtHRobotDist);
            this.panelControls.Controls.Add(this.txtVRobotDist);
            this.panelControls.Controls.Add(this.label11);
            this.panelControls.Controls.Add(this.txtHOverlap);
            this.panelControls.Controls.Add(this.txtVOverlap);
            this.panelControls.Controls.Add(this.label12);
            this.panelControls.Controls.Add(this.txtHMatchTime);
            this.panelControls.Controls.Add(this.txtVMatchTime);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControls.Location = new System.Drawing.Point(3, 3);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(822, 139);
            this.panelControls.TabIndex = 0;
            // 
            // btn_VMove
            // 
            this.btn_VMove.Location = new System.Drawing.Point(357, 56);
            this.btn_VMove.Name = "btn_VMove";
            this.btn_VMove.Size = new System.Drawing.Size(27, 23);
            this.btn_VMove.TabIndex = 36;
            this.btn_VMove.Text = "<-";
            this.btn_VMove.UseVisualStyleBackColor = true;
            this.btn_VMove.Click += new System.EventHandler(this.btn_VMove_Click);
            // 
            // btn_Hmove
            // 
            this.btn_Hmove.Location = new System.Drawing.Point(357, 27);
            this.btn_Hmove.Name = "btn_Hmove";
            this.btn_Hmove.Size = new System.Drawing.Size(27, 23);
            this.btn_Hmove.TabIndex = 35;
            this.btn_Hmove.Text = "<-";
            this.btn_Hmove.UseVisualStyleBackColor = true;
            this.btn_Hmove.Click += new System.EventHandler(this.btn_Hmove_Click);
            // 
            // groupBox_Rst
            // 
            this.groupBox_Rst.Controls.Add(this.tableLayoutPanel2);
            this.groupBox_Rst.Location = new System.Drawing.Point(386, 7);
            this.groupBox_Rst.Name = "groupBox_Rst";
            this.groupBox_Rst.Size = new System.Drawing.Size(267, 80);
            this.groupBox_Rst.TabIndex = 1;
            this.groupBox_Rst.TabStop = false;
            this.groupBox_Rst.Text = "Result Tx/Ty/Theta";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.Controls.Add(this.label6, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.txtVTheta, 3, 1);
            this.tableLayoutPanel2.Controls.Add(this.txtVTy, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.txtVTx, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.label7, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.txtHTx, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.txtHTheta, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.txtHTy, 2, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 18);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.Size = new System.Drawing.Size(261, 59);
            this.tableLayoutPanel2.TabIndex = 21;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(3, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 12);
            this.label6.TabIndex = 12;
            this.label6.Text = "Horizontal";
            // 
            // txtVTheta
            // 
            this.txtVTheta.Location = new System.Drawing.Point(195, 31);
            this.txtVTheta.Name = "txtVTheta";
            this.txtVTheta.ReadOnly = true;
            this.txtVTheta.Size = new System.Drawing.Size(60, 22);
            this.txtVTheta.TabIndex = 20;
            // 
            // txtVTy
            // 
            this.txtVTy.Location = new System.Drawing.Point(129, 31);
            this.txtVTy.Name = "txtVTy";
            this.txtVTy.ReadOnly = true;
            this.txtVTy.Size = new System.Drawing.Size(60, 22);
            this.txtVTy.TabIndex = 19;
            // 
            // txtVTx
            // 
            this.txtVTx.Location = new System.Drawing.Point(63, 31);
            this.txtVTx.Name = "txtVTx";
            this.txtVTx.ReadOnly = true;
            this.txtVTx.Size = new System.Drawing.Size(60, 22);
            this.txtVTx.TabIndex = 18;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(3, 28);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 12);
            this.label7.TabIndex = 13;
            this.label7.Text = "Vertical";
            // 
            // txtHTx
            // 
            this.txtHTx.Location = new System.Drawing.Point(63, 3);
            this.txtHTx.Name = "txtHTx";
            this.txtHTx.ReadOnly = true;
            this.txtHTx.Size = new System.Drawing.Size(60, 22);
            this.txtHTx.TabIndex = 15;
            // 
            // txtHTheta
            // 
            this.txtHTheta.Location = new System.Drawing.Point(195, 3);
            this.txtHTheta.Name = "txtHTheta";
            this.txtHTheta.ReadOnly = true;
            this.txtHTheta.Size = new System.Drawing.Size(60, 22);
            this.txtHTheta.TabIndex = 17;
            // 
            // txtHTy
            // 
            this.txtHTy.Location = new System.Drawing.Point(129, 3);
            this.txtHTy.Name = "txtHTy";
            this.txtHTy.ReadOnly = true;
            this.txtHTy.Size = new System.Drawing.Size(60, 22);
            this.txtHTy.TabIndex = 16;
            // 
            // groupBox_Manual
            // 
            this.groupBox_Manual.AutoSize = true;
            this.groupBox_Manual.Controls.Add(this.tableLayoutPanel1);
            this.groupBox_Manual.Location = new System.Drawing.Point(214, 6);
            this.groupBox_Manual.Name = "groupBox_Manual";
            this.groupBox_Manual.Size = new System.Drawing.Size(140, 120);
            this.groupBox_Manual.TabIndex = 1;
            this.groupBox_Manual.TabStop = false;
            this.groupBox_Manual.Text = "Manual Tx/Ty";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.labelAlpha, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelBeta, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.nudAlpha, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.nudBeta, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.nudHTx, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.nudVTy, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.nudVTx, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.nudHTy, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 18);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(134, 98);
            this.tableLayoutPanel1.TabIndex = 11;
            // 
            // labelAlpha
            // 
            this.labelAlpha.AutoSize = true;
            this.labelAlpha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelAlpha.Location = new System.Drawing.Point(3, 56);
            this.labelAlpha.Name = "labelAlpha";
            this.labelAlpha.Size = new System.Drawing.Size(63, 14);
            this.labelAlpha.TabIndex = 11;
            this.labelAlpha.Text = "Alpha";
            this.labelAlpha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelBeta
            // 
            this.labelBeta.AutoSize = true;
            this.labelBeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelBeta.Location = new System.Drawing.Point(3, 70);
            this.labelBeta.Name = "labelBeta";
            this.labelBeta.Size = new System.Drawing.Size(63, 28);
            this.labelBeta.TabIndex = 12;
            this.labelBeta.Text = "Beta";
            this.labelBeta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudAlpha
            // 
            this.nudAlpha.DecimalPlaces = 2;
            this.nudAlpha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudAlpha.Location = new System.Drawing.Point(72, 59);
            this.nudAlpha.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudAlpha.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            -2147483648});
            this.nudAlpha.Name = "nudAlpha";
            this.nudAlpha.Size = new System.Drawing.Size(65, 22);
            this.nudAlpha.TabIndex = 9;
            this.nudAlpha.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudBeta
            // 
            this.nudBeta.DecimalPlaces = 2;
            this.nudBeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudBeta.Location = new System.Drawing.Point(72, 73);
            this.nudBeta.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudBeta.Minimum = new decimal(new int[] {
            255,
            0,
            0,
            -2147483648});
            this.nudBeta.Name = "nudBeta";
            this.nudBeta.Size = new System.Drawing.Size(65, 22);
            this.nudBeta.TabIndex = 10;
            // 
            // nudHTx
            // 
            this.nudHTx.DecimalPlaces = 2;
            this.nudHTx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudHTx.Location = new System.Drawing.Point(3, 3);
            this.nudHTx.Maximum = new decimal(new int[] {
            200000,
            0,
            0,
            0});
            this.nudHTx.Minimum = new decimal(new int[] {
            200000,
            0,
            0,
            -2147483648});
            this.nudHTx.Name = "nudHTx";
            this.nudHTx.Size = new System.Drawing.Size(63, 22);
            this.nudHTx.TabIndex = 7;
            // 
            // nudVTy
            // 
            this.nudVTy.DecimalPlaces = 2;
            this.nudVTy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudVTy.Location = new System.Drawing.Point(72, 31);
            this.nudVTy.Maximum = new decimal(new int[] {
            200000,
            0,
            0,
            0});
            this.nudVTy.Minimum = new decimal(new int[] {
            200000,
            0,
            0,
            -2147483648});
            this.nudVTy.Name = "nudVTy";
            this.nudVTy.Size = new System.Drawing.Size(65, 22);
            this.nudVTy.TabIndex = 10;
            // 
            // nudVTx
            // 
            this.nudVTx.DecimalPlaces = 2;
            this.nudVTx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudVTx.Location = new System.Drawing.Point(3, 31);
            this.nudVTx.Maximum = new decimal(new int[] {
            200000,
            0,
            0,
            0});
            this.nudVTx.Minimum = new decimal(new int[] {
            200000,
            0,
            0,
            -2147483648});
            this.nudVTx.Name = "nudVTx";
            this.nudVTx.Size = new System.Drawing.Size(63, 22);
            this.nudVTx.TabIndex = 9;
            // 
            // nudHTy
            // 
            this.nudHTy.DecimalPlaces = 2;
            this.nudHTy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudHTy.Location = new System.Drawing.Point(72, 3);
            this.nudHTy.Maximum = new decimal(new int[] {
            200000,
            0,
            0,
            0});
            this.nudHTy.Minimum = new decimal(new int[] {
            200000,
            0,
            0,
            -2147483648});
            this.nudHTy.Name = "nudHTy";
            this.nudHTy.Size = new System.Drawing.Size(65, 22);
            this.nudHTy.TabIndex = 8;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(725, 38);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(35, 12);
            this.lblStatus.TabIndex = 22;
            this.lblStatus.Text = "Ready";
            // 
            // btnRun
            // 
            this.btnRun.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRun.Location = new System.Drawing.Point(727, 6);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(92, 23);
            this.btnRun.TabIndex = 21;
            this.btnRun.Text = "Run Auto";
            this.btnRun.UseVisualStyleBackColor = true;
            // 
            // btnDebug
            // 
            this.btnDebug.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDebug.Location = new System.Drawing.Point(727, 32);
            this.btnDebug.Name = "btnDebug";
            this.btnDebug.Size = new System.Drawing.Size(92, 23);
            this.btnDebug.TabIndex = 22;
            this.btnDebug.Text = "Debug";
            this.btnDebug.UseVisualStyleBackColor = true;
            // 
            // cmbMode
            // 
            this.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMode.FormattingEnabled = true;
            this.cmbMode.Items.AddRange(new object[] {
            "Auto",
            "Manual"});
            this.cmbMode.Location = new System.Drawing.Point(80, 6);
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.Size = new System.Drawing.Size(85, 20);
            this.cmbMode.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mode";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "Horizontal";
            // 
            // cmbHorizontal
            // 
            this.cmbHorizontal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHorizontal.FormattingEnabled = true;
            this.cmbHorizontal.Location = new System.Drawing.Point(80, 34);
            this.cmbHorizontal.Name = "cmbHorizontal";
            this.cmbHorizontal.Size = new System.Drawing.Size(128, 20);
            this.cmbHorizontal.TabIndex = 3;
            // 
            // cmbVertical
            // 
            this.cmbVertical.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVertical.FormattingEnabled = true;
            this.cmbVertical.Location = new System.Drawing.Point(80, 60);
            this.cmbVertical.Name = "cmbVertical";
            this.cmbVertical.Size = new System.Drawing.Size(128, 20);
            this.cmbVertical.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 5;
            this.label3.Text = "Vertical";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(3, 96);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(90, 12);
            this.label9.TabIndex = 23;
            this.label9.Text = "Robot Δ (dx, dy)";
            // 
            // txtHRobotDelta
            // 
            this.txtHRobotDelta.Location = new System.Drawing.Point(102, 90);
            this.txtHRobotDelta.Name = "txtHRobotDelta";
            this.txtHRobotDelta.ReadOnly = true;
            this.txtHRobotDelta.Size = new System.Drawing.Size(170, 22);
            this.txtHRobotDelta.TabIndex = 24;
            // 
            // txtVRobotDelta
            // 
            this.txtVRobotDelta.Location = new System.Drawing.Point(102, 114);
            this.txtVRobotDelta.Name = "txtVRobotDelta";
            this.txtVRobotDelta.ReadOnly = true;
            this.txtVRobotDelta.Size = new System.Drawing.Size(170, 22);
            this.txtVRobotDelta.TabIndex = 25;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(278, 96);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(76, 12);
            this.label10.TabIndex = 26;
            this.label10.Text = "Robot Distance";
            // 
            // txtHRobotDist
            // 
            this.txtHRobotDist.Location = new System.Drawing.Point(360, 90);
            this.txtHRobotDist.Name = "txtHRobotDist";
            this.txtHRobotDist.ReadOnly = true;
            this.txtHRobotDist.Size = new System.Drawing.Size(70, 22);
            this.txtHRobotDist.TabIndex = 27;
            // 
            // txtVRobotDist
            // 
            this.txtVRobotDist.Location = new System.Drawing.Point(360, 114);
            this.txtVRobotDist.Name = "txtVRobotDist";
            this.txtVRobotDist.ReadOnly = true;
            this.txtVRobotDist.Size = new System.Drawing.Size(70, 22);
            this.txtVRobotDist.TabIndex = 28;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(436, 96);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(62, 12);
            this.label11.TabIndex = 29;
            this.label11.Text = "Overlap (%)";
            // 
            // txtHOverlap
            // 
            this.txtHOverlap.Location = new System.Drawing.Point(504, 90);
            this.txtHOverlap.Name = "txtHOverlap";
            this.txtHOverlap.ReadOnly = true;
            this.txtHOverlap.Size = new System.Drawing.Size(60, 22);
            this.txtHOverlap.TabIndex = 30;
            // 
            // txtVOverlap
            // 
            this.txtVOverlap.Location = new System.Drawing.Point(504, 114);
            this.txtVOverlap.Name = "txtVOverlap";
            this.txtVOverlap.ReadOnly = true;
            this.txtVOverlap.Size = new System.Drawing.Size(60, 22);
            this.txtVOverlap.TabIndex = 31;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(570, 96);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(76, 12);
            this.label12.TabIndex = 32;
            this.label12.Text = "Match Time (s)";
            // 
            // txtHMatchTime
            // 
            this.txtHMatchTime.Location = new System.Drawing.Point(652, 90);
            this.txtHMatchTime.Name = "txtHMatchTime";
            this.txtHMatchTime.ReadOnly = true;
            this.txtHMatchTime.Size = new System.Drawing.Size(57, 22);
            this.txtHMatchTime.TabIndex = 33;
            // 
            // txtVMatchTime
            // 
            this.txtVMatchTime.Location = new System.Drawing.Point(652, 114);
            this.txtVMatchTime.Name = "txtVMatchTime";
            this.txtVMatchTime.ReadOnly = true;
            this.txtVMatchTime.Size = new System.Drawing.Size(57, 22);
            this.txtVMatchTime.TabIndex = 34;
            // 
            // splitPreview
            // 
            this.splitPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPreview.Location = new System.Drawing.Point(3, 148);
            this.splitPreview.Name = "splitPreview";
            // 
            // splitPreview.Panel1
            // 
            this.splitPreview.Panel1.Controls.Add(this.grpHorizontal);
            // 
            // splitPreview.Panel2
            // 
            this.splitPreview.Panel2.Controls.Add(this.grpVertical);
            this.splitPreview.Size = new System.Drawing.Size(822, 249);
            this.splitPreview.SplitterDistance = 378;
            this.splitPreview.TabIndex = 1;
            // 
            // grpHorizontal
            // 
            this.grpHorizontal.Controls.Add(this.previewHorizontal);
            this.grpHorizontal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHorizontal.Location = new System.Drawing.Point(0, 0);
            this.grpHorizontal.Name = "grpHorizontal";
            this.grpHorizontal.Size = new System.Drawing.Size(378, 249);
            this.grpHorizontal.TabIndex = 0;
            this.grpHorizontal.TabStop = false;
            this.grpHorizontal.Text = "Horizontal Preview";
            // 
            // grpVertical
            // 
            this.grpVertical.Controls.Add(this.previewVertical);
            this.grpVertical.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpVertical.Location = new System.Drawing.Point(0, 0);
            this.grpVertical.Name = "grpVertical";
            this.grpVertical.Size = new System.Drawing.Size(440, 249);
            this.grpVertical.TabIndex = 1;
            this.grpVertical.TabStop = false;
            this.grpVertical.Text = "Vertical Preview";
            // 
            // previewHorizontal
            // 
            this.previewHorizontal.BackColor = System.Drawing.Color.DarkGray;
            this.previewHorizontal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewHorizontal.Location = new System.Drawing.Point(3, 18);
            this.previewHorizontal.ManualMode = false;
            this.previewHorizontal.ManualScaleToFull = 1D;
            this.previewHorizontal.Name = "previewHorizontal";
            this.previewHorizontal.Size = new System.Drawing.Size(372, 228);
            this.previewHorizontal.TabIndex = 0;
            // 
            // previewVertical
            // 
            this.previewVertical.BackColor = System.Drawing.Color.DarkGray;
            this.previewVertical.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewVertical.Location = new System.Drawing.Point(3, 18);
            this.previewVertical.ManualMode = false;
            this.previewVertical.ManualScaleToFull = 1D;
            this.previewVertical.Name = "previewVertical";
            this.previewVertical.Size = new System.Drawing.Size(434, 228);
            this.previewVertical.TabIndex = 0;
            // 
            // OffsetPreviewControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutMain);
            this.Name = "OffsetPreviewControl";
            this.Size = new System.Drawing.Size(828, 400);
            this.layoutMain.ResumeLayout(false);
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            this.groupBox_Rst.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.groupBox_Manual.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBeta)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudHTx)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVTy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVTx)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHTy)).EndInit();
            this.splitPreview.Panel1.ResumeLayout(false);
            this.splitPreview.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPreview)).EndInit();
            this.splitPreview.ResumeLayout(false);
            this.grpHorizontal.ResumeLayout(false);
            this.grpVertical.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutMain;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnDebug;
        private System.Windows.Forms.ComboBox cmbMode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbHorizontal;
        private System.Windows.Forms.ComboBox cmbVertical;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudHTx;
        private System.Windows.Forms.NumericUpDown nudHTy;
        private System.Windows.Forms.NumericUpDown nudVTx;
        private System.Windows.Forms.NumericUpDown nudVTy;
        private System.Windows.Forms.Label labelAlpha;
        private System.Windows.Forms.Label labelBeta;
        private System.Windows.Forms.NumericUpDown nudAlpha;
        private System.Windows.Forms.NumericUpDown nudBeta;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtHTx;
        private System.Windows.Forms.TextBox txtHTy;
        private System.Windows.Forms.TextBox txtHTheta;
        private System.Windows.Forms.TextBox txtVTx;
        private System.Windows.Forms.TextBox txtVTy;
        private System.Windows.Forms.TextBox txtVTheta;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtHRobotDelta;
        private System.Windows.Forms.TextBox txtVRobotDelta;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtHRobotDist;
        private System.Windows.Forms.TextBox txtVRobotDist;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtHOverlap;
        private System.Windows.Forms.TextBox txtVOverlap;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtHMatchTime;
        private System.Windows.Forms.TextBox txtVMatchTime;
        private System.Windows.Forms.SplitContainer splitPreview;
        private System.Windows.Forms.GroupBox grpHorizontal;
        private ImagePreviewControl previewHorizontal;
        private System.Windows.Forms.GroupBox grpVertical;
        private ImagePreviewControl previewVertical;
        private System.Windows.Forms.GroupBox groupBox_Manual;
        private System.Windows.Forms.GroupBox groupBox_Rst;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btn_VMove;
        private System.Windows.Forms.Button btn_Hmove;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
    }
}
