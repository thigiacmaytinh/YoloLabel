using TGMTcontrols;

namespace YoloLabel
{
    partial class FormSegment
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSegment));
            this.lstImg = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.menu1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btn_copyImage = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_copyImgPath = new System.Windows.Forms.ToolStripMenuItem();
            this.lstPolygon = new System.Windows.Forms.ListBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.progressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.lblMessage = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerClear = new System.Windows.Forms.Timer(this.components);
            this.bgLoadFile = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timerLoading = new System.Windows.Forms.Timer(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.chk_drawLabel = new TGMTcontrols.SwitchButton();
            this.txt_classFile = new TGMTcontrols.BrowseFile();
            this.label5 = new System.Windows.Forms.Label();
            this.chk_sameDir = new System.Windows.Forms.CheckBox();
            this.txt_labelDir = new TGMTcontrols.BrowseDir();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_imageDir = new TGMTcontrols.BrowseDir();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_search = new TGMTcontrols.RoundedTextBox();
            this.cb_classes = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_search = new TGMTcontrols.DefaultButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btn_addClass = new TGMTcontrols.ImageButton();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menu_crop = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_about = new System.Windows.Forms.ToolStripMenuItem();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lstPoint = new System.Windows.Forms.ListBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btn_deletePoint = new TGMTcontrols.DefaultButton();
            this.txt_y = new System.Windows.Forms.NumericUpDown();
            this.txt_x = new System.Windows.Forms.NumericUpDown();
            this.panelPicture = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menu1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txt_y)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_x)).BeginInit();
            this.panelPicture.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lstImg
            // 
            this.lstImg.AllowDrop = true;
            this.lstImg.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.lstImg.ContextMenuStrip = this.menu1;
            this.lstImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstImg.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstImg.FullRowSelect = true;
            this.lstImg.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.lstImg.HideSelection = false;
            this.lstImg.Location = new System.Drawing.Point(0, 39);
            this.lstImg.MultiSelect = false;
            this.lstImg.Name = "lstImg";
            this.lstImg.Size = new System.Drawing.Size(346, 330);
            this.lstImg.TabIndex = 2;
            this.lstImg.TabStop = false;
            this.lstImg.UseCompatibleStateImageBehavior = false;
            this.lstImg.View = System.Windows.Forms.View.Details;
            this.lstImg.SelectedIndexChanged += new System.EventHandler(this.lstImg_SelectedIndexChanged);
            this.lstImg.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lstImg_KeyDown);
            this.lstImg.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstImg_MouseDoubleClick);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Width = 337;
            // 
            // menu1
            // 
            this.menu1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.menu1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menu1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btn_copyImage,
            this.btn_copyImgPath});
            this.menu1.Name = "_ctxtMnu";
            this.menu1.Size = new System.Drawing.Size(170, 56);
            // 
            // btn_copyImage
            // 
            this.btn_copyImage.Image = global::YoloLabel.Properties.Resources.double_select_16;
            this.btn_copyImage.Name = "btn_copyImage";
            this.btn_copyImage.Size = new System.Drawing.Size(169, 26);
            this.btn_copyImage.Text = "Copy image";
            this.btn_copyImage.Click += new System.EventHandler(this.btn_copyImage_Click);
            // 
            // btn_copyImgPath
            // 
            this.btn_copyImgPath.Image = global::YoloLabel.Properties.Resources.copy16;
            this.btn_copyImgPath.Name = "btn_copyImgPath";
            this.btn_copyImgPath.Size = new System.Drawing.Size(169, 26);
            this.btn_copyImgPath.Text = "Copy image path";
            this.btn_copyImgPath.Click += new System.EventHandler(this.btn_copyImgPath_Click);
            // 
            // lstPolygon
            // 
            this.lstPolygon.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lstPolygon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstPolygon.FormattingEnabled = true;
            this.lstPolygon.HorizontalScrollbar = true;
            this.lstPolygon.ItemHeight = 17;
            this.lstPolygon.Location = new System.Drawing.Point(0, 408);
            this.lstPolygon.Name = "lstPolygon";
            this.lstPolygon.ScrollAlwaysVisible = true;
            this.lstPolygon.Size = new System.Drawing.Size(346, 123);
            this.lstPolygon.TabIndex = 7;
            this.lstPolygon.TabStop = false;
            this.lstPolygon.SelectedIndexChanged += new System.EventHandler(this.lstPolygon_SelectedIndexChanged);
            this.lstPolygon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lstRect_KeyDown);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.progressBar1,
            this.lblMessage});
            this.statusStrip1.Location = new System.Drawing.Point(0, 660);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1308, 22);
            this.statusStrip1.TabIndex = 39;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // progressBar1
            // 
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(100, 16);
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(0, 17);
            // 
            // timerClear
            // 
            this.timerClear.Interval = 2000;
            this.timerClear.Tick += new System.EventHandler(this.timerClear_Tick);
            // 
            // bgLoadFile
            // 
            this.bgLoadFile.WorkerReportsProgress = true;
            this.bgLoadFile.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgLoadFile_DoWork);
            this.bgLoadFile.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgLoadFile_RunWorkerCompleted);
            // 
            // timer1
            // 
            this.timer1.Interval = 10;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timerLoading
            // 
            this.timerLoading.Interval = 50;
            this.timerLoading.Tick += new System.EventHandler(this.timerLoading_Tick);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.chk_drawLabel);
            this.panel1.Controls.Add(this.txt_classFile);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.chk_sameDir);
            this.panel1.Controls.Add(this.txt_labelDir);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txt_imageDir);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 27);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1308, 102);
            this.panel1.TabIndex = 40;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label6.Location = new System.Drawing.Point(869, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 19);
            this.label6.TabIndex = 17;
            this.label6.Text = "Draw label";
            // 
            // chk_drawLabel
            // 
            this.chk_drawLabel.BorderColor = System.Drawing.Color.LightGray;
            this.chk_drawLabel.Checked = true;
            this.chk_drawLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chk_drawLabel.Location = new System.Drawing.Point(825, 69);
            this.chk_drawLabel.Name = "chk_drawLabel";
            this.chk_drawLabel.Size = new System.Drawing.Size(38, 21);
            this.chk_drawLabel.TabIndex = 16;
            this.chk_drawLabel.Text = "switchButton1";
            this.chk_drawLabel.TextEnabled = true;
            this.chk_drawLabel.Click += new System.EventHandler(this.chk_drawLabel_Click);
            // 
            // txt_classFile
            // 
            this.txt_classFile.BackColor = System.Drawing.Color.Transparent;
            this.txt_classFile.BackgroundColor = System.Drawing.Color.White;
            this.txt_classFile.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_classFile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_classFile.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_classFile.Location = new System.Drawing.Point(101, 69);
            this.txt_classFile.Name = "txt_classFile";
            this.txt_classFile.Padding = new System.Windows.Forms.Padding(5);
            this.txt_classFile.Pattern = "Text file |*.txt;*.names";
            this.txt_classFile.Size = new System.Drawing.Size(545, 26);
            this.txt_classFile.TabIndex = 15;
            this.txt_classFile.TextChanged += new System.EventHandler(this.txt_classFile_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label5.Location = new System.Drawing.Point(12, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 19);
            this.label5.TabIndex = 14;
            this.label5.Text = "Classes file";
            // 
            // chk_sameDir
            // 
            this.chk_sameDir.AutoSize = true;
            this.chk_sameDir.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chk_sameDir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.chk_sameDir.Location = new System.Drawing.Point(652, 45);
            this.chk_sameDir.Name = "chk_sameDir";
            this.chk_sameDir.Size = new System.Drawing.Size(81, 23);
            this.chk_sameDir.TabIndex = 10;
            this.chk_sameDir.Text = "Same dir";
            this.chk_sameDir.UseVisualStyleBackColor = true;
            this.chk_sameDir.CheckedChanged += new System.EventHandler(this.chk_sameDir_CheckedChanged);
            // 
            // txt_labelDir
            // 
            this.txt_labelDir.BackColor = System.Drawing.Color.Transparent;
            this.txt_labelDir.BackgroundColor = System.Drawing.Color.White;
            this.txt_labelDir.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_labelDir.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_labelDir.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_labelDir.Location = new System.Drawing.Point(101, 38);
            this.txt_labelDir.Name = "txt_labelDir";
            this.txt_labelDir.Padding = new System.Windows.Forms.Padding(5);
            this.txt_labelDir.Size = new System.Drawing.Size(545, 26);
            this.txt_labelDir.TabIndex = 9;
            this.txt_labelDir.TextChanged += new System.EventHandler(this.txt_labelDir_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label3.Location = new System.Drawing.Point(12, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 19);
            this.label3.TabIndex = 8;
            this.label3.Text = "Label dir";
            // 
            // txt_imageDir
            // 
            this.txt_imageDir.BackColor = System.Drawing.Color.Transparent;
            this.txt_imageDir.BackgroundColor = System.Drawing.Color.White;
            this.txt_imageDir.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_imageDir.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_imageDir.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_imageDir.Location = new System.Drawing.Point(101, 6);
            this.txt_imageDir.Name = "txt_imageDir";
            this.txt_imageDir.Padding = new System.Windows.Forms.Padding(5);
            this.txt_imageDir.Size = new System.Drawing.Size(545, 26);
            this.txt_imageDir.TabIndex = 1;
            this.txt_imageDir.TextChanged += new System.EventHandler(this.txt_imageDir_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label1.Location = new System.Drawing.Point(12, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Image dir";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label4.Location = new System.Drawing.Point(8, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 19);
            this.label4.TabIndex = 13;
            this.label4.Text = "Search";
            // 
            // txt_search
            // 
            this.txt_search.BackColor = System.Drawing.Color.Transparent;
            this.txt_search.BackgroundColor = System.Drawing.Color.White;
            this.txt_search.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_search.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_search.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_search.Location = new System.Drawing.Point(60, 7);
            this.txt_search.Multiline = false;
            this.txt_search.Name = "txt_search";
            this.txt_search.NumberOnly = false;
            this.txt_search.Padding = new System.Windows.Forms.Padding(5);
            this.txt_search.Radius = 4;
            this.txt_search.Size = new System.Drawing.Size(245, 28);
            this.txt_search.TabIndex = 11;
            this.txt_search.TabStop = false;
            this.txt_search.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_search.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_search_KeyDown);
            // 
            // cb_classes
            // 
            this.cb_classes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_classes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cb_classes.FormattingEnabled = true;
            this.cb_classes.Location = new System.Drawing.Point(50, 7);
            this.cb_classes.Name = "cb_classes";
            this.cb_classes.Size = new System.Drawing.Size(255, 25);
            this.cb_classes.TabIndex = 3;
            this.cb_classes.SelectedIndexChanged += new System.EventHandler(this.cb_classes_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label2.Location = new System.Drawing.Point(2, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 19);
            this.label2.TabIndex = 2;
            this.label2.Text = "Class";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lstImg);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.lstPolygon);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 129);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(346, 531);
            this.panel2.TabIndex = 41;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.panel4.Controls.Add(this.btn_search);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Controls.Add(this.txt_search);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(346, 39);
            this.panel4.TabIndex = 12;
            // 
            // btn_search
            // 
            this.btn_search.Active1 = System.Drawing.Color.DodgerBlue;
            this.btn_search.Active2 = System.Drawing.Color.DeepSkyBlue;
            this.btn_search.BackColor = System.Drawing.Color.Transparent;
            this.btn_search.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btn_search.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_search.ForeColor = System.Drawing.Color.White;
            this.btn_search.Icon = global::YoloLabel.Properties.Resources.search_32;
            this.btn_search.ImageLocation = new System.Drawing.Point(0, 0);
            this.btn_search.ImageSize = new System.Drawing.Size(22, 22);
            this.btn_search.Inactive1 = System.Drawing.Color.DeepSkyBlue;
            this.btn_search.Inactive2 = System.Drawing.Color.DodgerBlue;
            this.btn_search.Location = new System.Drawing.Point(310, 5);
            this.btn_search.Name = "btn_search";
            this.btn_search.Radius = 6;
            this.btn_search.Size = new System.Drawing.Size(30, 30);
            this.btn_search.Stroke = 0;
            this.btn_search.StrokeColor = System.Drawing.Color.Gray;
            this.btn_search.TabIndex = 14;
            this.btn_search.Transparency = false;
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.cb_classes);
            this.panel3.Controls.Add(this.btn_addClass);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 369);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(346, 39);
            this.panel3.TabIndex = 8;
            // 
            // btn_addClass
            // 
            this.btn_addClass.BackColor = System.Drawing.Color.Transparent;
            this.btn_addClass.BackgroundImage = global::YoloLabel.Properties.Resources.add32x32;
            this.btn_addClass.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_addClass.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_addClass.ForeColor = System.Drawing.Color.White;
            this.btn_addClass.HoverImage = null;
            this.btn_addClass.Location = new System.Drawing.Point(311, 6);
            this.btn_addClass.Name = "btn_addClass";
            this.btn_addClass.Size = new System.Drawing.Size(25, 26);
            this.btn_addClass.TabIndex = 7;
            this.btn_addClass.Text = "imageButton1";
            this.btn_addClass.Click += new System.EventHandler(this.btn_addClass_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(225)))), ((int)(((byte)(243)))));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu_crop,
            this.btn_about});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1308, 27);
            this.menuStrip1.TabIndex = 42;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menu_crop
            // 
            this.menu_crop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.menu_crop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.menu_crop.Name = "menu_crop";
            this.menu_crop.Size = new System.Drawing.Size(114, 23);
            this.menu_crop.Text = "Crop polygon";
            this.menu_crop.Click += new System.EventHandler(this.menu_crop_Click);
            // 
            // btn_about
            // 
            this.btn_about.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_about.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.btn_about.Name = "btn_about";
            this.btn_about.Size = new System.Drawing.Size(62, 23);
            this.btn_about.Text = "About";
            this.btn_about.Click += new System.EventHandler(this.btn_about_Click);
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.lstPoint);
            this.panelRight.Controls.Add(this.panel5);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Location = new System.Drawing.Point(1108, 129);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(200, 531);
            this.panelRight.TabIndex = 45;
            // 
            // lstPoint
            // 
            this.lstPoint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstPoint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstPoint.FormattingEnabled = true;
            this.lstPoint.ItemHeight = 17;
            this.lstPoint.Location = new System.Drawing.Point(0, 63);
            this.lstPoint.Name = "lstPoint";
            this.lstPoint.Size = new System.Drawing.Size(200, 468);
            this.lstPoint.TabIndex = 44;
            this.lstPoint.SelectedIndexChanged += new System.EventHandler(this.lstPoint_SelectedIndexChanged);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panel5.Controls.Add(this.btn_deletePoint);
            this.panel5.Controls.Add(this.txt_y);
            this.panel5.Controls.Add(this.txt_x);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(200, 63);
            this.panel5.TabIndex = 45;
            // 
            // btn_deletePoint
            // 
            this.btn_deletePoint.Active1 = System.Drawing.Color.DodgerBlue;
            this.btn_deletePoint.Active2 = System.Drawing.Color.DeepSkyBlue;
            this.btn_deletePoint.BackColor = System.Drawing.Color.Transparent;
            this.btn_deletePoint.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btn_deletePoint.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_deletePoint.ForeColor = System.Drawing.Color.White;
            this.btn_deletePoint.Icon = global::YoloLabel.Properties.Resources.check_error_32;
            this.btn_deletePoint.ImageLocation = new System.Drawing.Point(0, 0);
            this.btn_deletePoint.ImageSize = new System.Drawing.Size(26, 26);
            this.btn_deletePoint.Inactive1 = System.Drawing.Color.Empty;
            this.btn_deletePoint.Inactive2 = System.Drawing.Color.Empty;
            this.btn_deletePoint.Location = new System.Drawing.Point(148, 11);
            this.btn_deletePoint.Name = "btn_deletePoint";
            this.btn_deletePoint.Radius = 4;
            this.btn_deletePoint.Size = new System.Drawing.Size(28, 28);
            this.btn_deletePoint.Stroke = 0;
            this.btn_deletePoint.StrokeColor = System.Drawing.Color.Gray;
            this.btn_deletePoint.TabIndex = 16;
            this.btn_deletePoint.Transparency = false;
            this.btn_deletePoint.Click += new System.EventHandler(this.btn_deletePoint_Click);
            // 
            // txt_y
            // 
            this.txt_y.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_y.Location = new System.Drawing.Point(81, 14);
            this.txt_y.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.txt_y.Name = "txt_y";
            this.txt_y.Size = new System.Drawing.Size(61, 25);
            this.txt_y.TabIndex = 1;
            this.txt_y.ValueChanged += new System.EventHandler(this.txt_y_ValueChanged);
            // 
            // txt_x
            // 
            this.txt_x.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_x.Location = new System.Drawing.Point(9, 14);
            this.txt_x.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.txt_x.Name = "txt_x";
            this.txt_x.Size = new System.Drawing.Size(61, 25);
            this.txt_x.TabIndex = 0;
            this.txt_x.ValueChanged += new System.EventHandler(this.txt_x_ValueChanged);
            // 
            // panelPicture
            // 
            this.panelPicture.Controls.Add(this.pictureBox1);
            this.panelPicture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPicture.Location = new System.Drawing.Point(346, 129);
            this.panelPicture.Name = "panelPicture";
            this.panelPicture.Size = new System.Drawing.Size(762, 531);
            this.panelPicture.TabIndex = 46;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(0, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(759, 499);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            this.pictureBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseClick);
            this.pictureBox1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDoubleClick);
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseUp);
            // 
            // FormSegment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(1308, 682);
            this.Controls.Add(this.panelPicture);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormSegment";
            this.Text = "Yolo Polygon";
            this.Load += new System.EventHandler(this.FormSegment_Load);
            this.SizeChanged += new System.EventHandler(this.FormSegment_SizeChanged);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormSegment_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.FormSegment_KeyUp);
            this.menu1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txt_y)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_x)).EndInit();
            this.panelPicture.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.ListView lstImg;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        internal System.Windows.Forms.ListBox lstPolygon;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripProgressBar progressBar1;
        private System.Windows.Forms.ToolStripStatusLabel lblMessage;
        private System.Windows.Forms.Timer timerClear;
        private System.ComponentModel.BackgroundWorker bgLoadFile;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timerLoading;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private BrowseDir txt_imageDir;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cb_classes;
        private ImageButton btn_addClass;
        private BrowseDir txt_labelDir;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chk_sameDir;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private RoundedTextBox txt_search;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menu_crop;
        private System.Windows.Forms.ToolStripMenuItem btn_about;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private BrowseFile txt_classFile;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.ListBox lstPoint;
        private System.Windows.Forms.Panel panel5;
        private DefaultButton btn_deletePoint;
        private System.Windows.Forms.NumericUpDown txt_y;
        private System.Windows.Forms.NumericUpDown txt_x;
        private System.Windows.Forms.Panel panelPicture;
        internal System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label6;
        private SwitchButton chk_drawLabel;
        private System.Windows.Forms.Panel panel4;
        private DefaultButton btn_search;
        private System.Windows.Forms.ContextMenuStrip menu1;
        private System.Windows.Forms.ToolStripMenuItem btn_copyImage;
        private System.Windows.Forms.ToolStripMenuItem btn_copyImgPath;
    }
}