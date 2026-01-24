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
            this.button1 = new System.Windows.Forms.Button();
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
            this.previewHorizontal = new StitchingImage.Stitch_Tools.ImagePreviewControl();
            this.grpVertical = new System.Windows.Forms.GroupBox();
            this.previewVertical = new StitchingImage.Stitch_Tools.ImagePreviewControl();
            this.layoutMain.SuspendLayout();
            this.panelControls.SuspendLayout();
            this.groupBox_Rst.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox_Manual.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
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
            this.layoutMain.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.RowCount = 2;
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Size = new System.Drawing.Size(1656, 833);
            this.layoutMain.TabIndex = 0;
            // 
            // panelControls
            // 
            this.panelControls.Controls.Add(this.button1);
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
            this.panelControls.Location = new System.Drawing.Point(6, 6);
            this.panelControls.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(1644, 290);
            this.panelControls.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1454, 200);
            this.button1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(150, 48);
            this.button1.TabIndex = 37;
            this.button1.Text = "TestPharse";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_VMove
            // 
            this.btn_VMove.Location = new System.Drawing.Point(714, 117);
            this.btn_VMove.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btn_VMove.Name = "btn_VMove";
            this.btn_VMove.Size = new System.Drawing.Size(54, 48);
            this.btn_VMove.TabIndex = 36;
            this.btn_VMove.Text = "<-";
            this.btn_VMove.UseVisualStyleBackColor = true;
            this.btn_VMove.Click += new System.EventHandler(this.btn_VMove_Click);
            // 
            // btn_Hmove
            // 
            this.btn_Hmove.Location = new System.Drawing.Point(714, 56);
            this.btn_Hmove.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btn_Hmove.Name = "btn_Hmove";
            this.btn_Hmove.Size = new System.Drawing.Size(54, 48);
            this.btn_Hmove.TabIndex = 35;
            this.btn_Hmove.Text = "<-";
            this.btn_Hmove.UseVisualStyleBackColor = true;
            this.btn_Hmove.Click += new System.EventHandler(this.btn_Hmove_Click);
            // 
            // groupBox_Rst
            // 
            this.groupBox_Rst.Controls.Add(this.tableLayoutPanel2);
            this.groupBox_Rst.Location = new System.Drawing.Point(772, 15);
            this.groupBox_Rst.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.groupBox_Rst.Name = "groupBox_Rst";
            this.groupBox_Rst.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.groupBox_Rst.Size = new System.Drawing.Size(534, 167);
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
            this.tableLayoutPanel2.Location = new System.Drawing.Point(6, 38);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.Size = new System.Drawing.Size(522, 123);
            this.tableLayoutPanel2.TabIndex = 21;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 0);
            this.label6.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(109, 25);
            this.label6.TabIndex = 12;
            this.label6.Text = "Horizontal";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtVTheta
            // 
            this.txtVTheta.Location = new System.Drawing.Point(383, 49);
            this.txtVTheta.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtVTheta.Name = "txtVTheta";
            this.txtVTheta.ReadOnly = true;
            this.txtVTheta.Size = new System.Drawing.Size(116, 31);
            this.txtVTheta.TabIndex = 20;
            // 
            // txtVTy
            // 
            this.txtVTy.Location = new System.Drawing.Point(255, 49);
            this.txtVTy.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtVTy.Name = "txtVTy";
            this.txtVTy.ReadOnly = true;
            this.txtVTy.Size = new System.Drawing.Size(116, 31);
            this.txtVTy.TabIndex = 19;
            // 
            // txtVTx
            // 
            this.txtVTx.Location = new System.Drawing.Point(127, 49);
            this.txtVTx.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtVTx.Name = "txtVTx";
            this.txtVTx.ReadOnly = true;
            this.txtVTx.Size = new System.Drawing.Size(116, 31);
            this.txtVTx.TabIndex = 18;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 43);
            this.label7.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(84, 25);
            this.label7.TabIndex = 13;
            this.label7.Text = "Vertical";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtHTx
            // 
            this.txtHTx.Location = new System.Drawing.Point(127, 6);
            this.txtHTx.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtHTx.Name = "txtHTx";
            this.txtHTx.ReadOnly = true;
            this.txtHTx.Size = new System.Drawing.Size(116, 31);
            this.txtHTx.TabIndex = 15;
            // 
            // txtHTheta
            // 
            this.txtHTheta.Location = new System.Drawing.Point(383, 6);
            this.txtHTheta.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtHTheta.Name = "txtHTheta";
            this.txtHTheta.ReadOnly = true;
            this.txtHTheta.Size = new System.Drawing.Size(116, 31);
            this.txtHTheta.TabIndex = 17;
            // 
            // txtHTy
            // 
            this.txtHTy.Location = new System.Drawing.Point(255, 6);
            this.txtHTy.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtHTy.Name = "txtHTy";
            this.txtHTy.ReadOnly = true;
            this.txtHTy.Size = new System.Drawing.Size(116, 31);
            this.txtHTy.TabIndex = 16;
            // 
            // groupBox_Manual
            // 
            this.groupBox_Manual.AutoSize = true;
            this.groupBox_Manual.Controls.Add(this.tableLayoutPanel1);
            this.groupBox_Manual.Location = new System.Drawing.Point(428, 12);
            this.groupBox_Manual.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.groupBox_Manual.Name = "groupBox_Manual";
            this.groupBox_Manual.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.groupBox_Manual.Size = new System.Drawing.Size(280, 162);
            this.groupBox_Manual.TabIndex = 1;
            this.groupBox_Manual.TabStop = false;
            this.groupBox_Manual.Text = "Manual Tx/Ty";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.nudHTx, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.nudVTy, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.nudVTx, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.nudHTy, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(6, 30);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(268, 126);
            this.tableLayoutPanel1.TabIndex = 11;
            // 
            // nudHTx
            // 
            this.nudHTx.DecimalPlaces = 2;
            this.nudHTx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudHTx.Location = new System.Drawing.Point(6, 6);
            this.nudHTx.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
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
            this.nudHTx.Size = new System.Drawing.Size(126, 31);
            this.nudHTx.TabIndex = 7;
            // 
            // nudVTy
            // 
            this.nudVTy.DecimalPlaces = 2;
            this.nudVTy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudVTy.Location = new System.Drawing.Point(144, 49);
            this.nudVTy.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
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
            this.nudVTy.Size = new System.Drawing.Size(130, 31);
            this.nudVTy.TabIndex = 10;
            // 
            // nudVTx
            // 
            this.nudVTx.DecimalPlaces = 2;
            this.nudVTx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudVTx.Location = new System.Drawing.Point(6, 49);
            this.nudVTx.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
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
            this.nudVTx.Size = new System.Drawing.Size(126, 31);
            this.nudVTx.TabIndex = 9;
            // 
            // nudHTy
            // 
            this.nudHTy.DecimalPlaces = 2;
            this.nudHTy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudHTy.Location = new System.Drawing.Point(144, 6);
            this.nudHTy.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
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
            this.nudHTy.Size = new System.Drawing.Size(130, 31);
            this.nudHTy.TabIndex = 8;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(1450, 133);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(74, 25);
            this.lblStatus.TabIndex = 22;
            this.lblStatus.Text = "Ready";
            // 
            // btnRun
            // 
            this.btnRun.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRun.Location = new System.Drawing.Point(1454, 12);
            this.btnRun.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(184, 48);
            this.btnRun.TabIndex = 21;
            this.btnRun.Text = "Run Auto";
            this.btnRun.UseVisualStyleBackColor = true;
            // 
            // btnDebug
            // 
            this.btnDebug.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDebug.Location = new System.Drawing.Point(1454, 67);
            this.btnDebug.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnDebug.Name = "btnDebug";
            this.btnDebug.Size = new System.Drawing.Size(184, 48);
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
            this.cmbMode.Location = new System.Drawing.Point(160, 12);
            this.cmbMode.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.Size = new System.Drawing.Size(166, 33);
            this.cmbMode.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mode";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 79);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Horizontal";
            // 
            // cmbHorizontal
            // 
            this.cmbHorizontal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHorizontal.FormattingEnabled = true;
            this.cmbHorizontal.Location = new System.Drawing.Point(160, 71);
            this.cmbHorizontal.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbHorizontal.Name = "cmbHorizontal";
            this.cmbHorizontal.Size = new System.Drawing.Size(252, 33);
            this.cmbHorizontal.TabIndex = 3;
            // 
            // cmbVertical
            // 
            this.cmbVertical.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVertical.FormattingEnabled = true;
            this.cmbVertical.Location = new System.Drawing.Point(160, 125);
            this.cmbVertical.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbVertical.Name = "cmbVertical";
            this.cmbVertical.Size = new System.Drawing.Size(252, 33);
            this.cmbVertical.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 133);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "Vertical";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 200);
            this.label9.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(167, 25);
            this.label9.TabIndex = 23;
            this.label9.Text = "Robot Δ (dx, dy)";
            // 
            // txtHRobotDelta
            // 
            this.txtHRobotDelta.Location = new System.Drawing.Point(204, 188);
            this.txtHRobotDelta.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtHRobotDelta.Name = "txtHRobotDelta";
            this.txtHRobotDelta.ReadOnly = true;
            this.txtHRobotDelta.Size = new System.Drawing.Size(336, 31);
            this.txtHRobotDelta.TabIndex = 24;
            // 
            // txtVRobotDelta
            // 
            this.txtVRobotDelta.Location = new System.Drawing.Point(204, 237);
            this.txtVRobotDelta.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtVRobotDelta.Name = "txtVRobotDelta";
            this.txtVRobotDelta.ReadOnly = true;
            this.txtVRobotDelta.Size = new System.Drawing.Size(336, 31);
            this.txtVRobotDelta.TabIndex = 25;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(556, 200);
            this.label10.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(159, 25);
            this.label10.TabIndex = 26;
            this.label10.Text = "Robot Distance";
            // 
            // txtHRobotDist
            // 
            this.txtHRobotDist.Location = new System.Drawing.Point(720, 188);
            this.txtHRobotDist.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtHRobotDist.Name = "txtHRobotDist";
            this.txtHRobotDist.ReadOnly = true;
            this.txtHRobotDist.Size = new System.Drawing.Size(136, 31);
            this.txtHRobotDist.TabIndex = 27;
            // 
            // txtVRobotDist
            // 
            this.txtVRobotDist.Location = new System.Drawing.Point(720, 237);
            this.txtVRobotDist.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtVRobotDist.Name = "txtVRobotDist";
            this.txtVRobotDist.ReadOnly = true;
            this.txtVRobotDist.Size = new System.Drawing.Size(136, 31);
            this.txtVRobotDist.TabIndex = 28;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(872, 200);
            this.label11.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(126, 25);
            this.label11.TabIndex = 29;
            this.label11.Text = "Overlap (%)";
            // 
            // txtHOverlap
            // 
            this.txtHOverlap.Location = new System.Drawing.Point(1008, 188);
            this.txtHOverlap.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtHOverlap.Name = "txtHOverlap";
            this.txtHOverlap.ReadOnly = true;
            this.txtHOverlap.Size = new System.Drawing.Size(116, 31);
            this.txtHOverlap.TabIndex = 30;
            // 
            // txtVOverlap
            // 
            this.txtVOverlap.Location = new System.Drawing.Point(1008, 237);
            this.txtVOverlap.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtVOverlap.Name = "txtVOverlap";
            this.txtVOverlap.ReadOnly = true;
            this.txtVOverlap.Size = new System.Drawing.Size(116, 31);
            this.txtVOverlap.TabIndex = 31;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(1140, 200);
            this.label12.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(155, 25);
            this.label12.TabIndex = 32;
            this.label12.Text = "Match Time (s)";
            // 
            // txtHMatchTime
            // 
            this.txtHMatchTime.Location = new System.Drawing.Point(1304, 188);
            this.txtHMatchTime.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtHMatchTime.Name = "txtHMatchTime";
            this.txtHMatchTime.ReadOnly = true;
            this.txtHMatchTime.Size = new System.Drawing.Size(110, 31);
            this.txtHMatchTime.TabIndex = 33;
            // 
            // txtVMatchTime
            // 
            this.txtVMatchTime.Location = new System.Drawing.Point(1304, 237);
            this.txtVMatchTime.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtVMatchTime.Name = "txtVMatchTime";
            this.txtVMatchTime.ReadOnly = true;
            this.txtVMatchTime.Size = new System.Drawing.Size(110, 31);
            this.txtVMatchTime.TabIndex = 34;
            // 
            // splitPreview
            // 
            this.splitPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPreview.Location = new System.Drawing.Point(6, 308);
            this.splitPreview.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.splitPreview.Name = "splitPreview";
            // 
            // splitPreview.Panel1
            // 
            this.splitPreview.Panel1.Controls.Add(this.grpHorizontal);
            // 
            // splitPreview.Panel2
            // 
            this.splitPreview.Panel2.Controls.Add(this.grpVertical);
            this.splitPreview.Panel2MinSize = 100;
            this.splitPreview.Size = new System.Drawing.Size(1644, 519);
            this.splitPreview.SplitterDistance = 756;
            this.splitPreview.SplitterWidth = 8;
            this.splitPreview.TabIndex = 1;
            // 
            // grpHorizontal
            // 
            this.grpHorizontal.Controls.Add(this.previewHorizontal);
            this.grpHorizontal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHorizontal.Location = new System.Drawing.Point(0, 0);
            this.grpHorizontal.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpHorizontal.Name = "grpHorizontal";
            this.grpHorizontal.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpHorizontal.Size = new System.Drawing.Size(756, 519);
            this.grpHorizontal.TabIndex = 0;
            this.grpHorizontal.TabStop = false;
            this.grpHorizontal.Text = "Horizontal Preview";
            // 
            // previewHorizontal
            // 
            this.previewHorizontal.BackColor = System.Drawing.Color.DarkGray;
            this.previewHorizontal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewHorizontal.Location = new System.Drawing.Point(6, 30);
            this.previewHorizontal.ManualMode = false;
            this.previewHorizontal.ManualScaleToFull = 1D;
            this.previewHorizontal.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.previewHorizontal.Name = "previewHorizontal";
            this.previewHorizontal.Size = new System.Drawing.Size(744, 483);
            this.previewHorizontal.TabIndex = 0;
            // 
            // grpVertical
            // 
            this.grpVertical.Controls.Add(this.previewVertical);
            this.grpVertical.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpVertical.Location = new System.Drawing.Point(0, 0);
            this.grpVertical.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpVertical.Name = "grpVertical";
            this.grpVertical.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpVertical.Size = new System.Drawing.Size(880, 519);
            this.grpVertical.TabIndex = 1;
            this.grpVertical.TabStop = false;
            this.grpVertical.Text = "Vertical Preview";
            // 
            // previewVertical
            // 
            this.previewVertical.BackColor = System.Drawing.Color.DarkGray;
            this.previewVertical.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewVertical.Location = new System.Drawing.Point(6, 30);
            this.previewVertical.ManualMode = false;
            this.previewVertical.ManualScaleToFull = 1D;
            this.previewVertical.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.previewVertical.Name = "previewVertical";
            this.previewVertical.Size = new System.Drawing.Size(868, 483);
            this.previewVertical.TabIndex = 0;
            // 
            // OffsetPreviewControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutMain);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "OffsetPreviewControl";
            this.Size = new System.Drawing.Size(1656, 833);
            this.layoutMain.ResumeLayout(false);
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            this.groupBox_Rst.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.groupBox_Manual.ResumeLayout(false);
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
        private System.Windows.Forms.Button button1;
    }
}
