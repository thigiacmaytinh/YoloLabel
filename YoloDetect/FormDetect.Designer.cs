using TGMTcontrols;

namespace YoloLabel
{
    partial class FormDetect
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDetect));
            this.lstImg = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.menu1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btn_copyImage = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_copyImgPath = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_openImage = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_openInFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.lstRect = new System.Windows.Forms.ListBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.progressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.lblMessage = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerClear = new System.Windows.Forms.Timer(this.components);
            this.worker_loadFile = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timerLoading = new System.Windows.Forms.Timer(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.txt_classFile = new TGMTcontrols.BrowseFile();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_search = new TGMTcontrols.RoundedTextBox();
            this.chk_sameDir = new System.Windows.Forms.CheckBox();
            this.txt_labelDir = new TGMTcontrols.BrowseDir();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_imageDir = new TGMTcontrols.BrowseDir();
            this.label1 = new System.Windows.Forms.Label();
            this.cb_className = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findImageNoLabelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_crop = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_about = new System.Windows.Forms.ToolStripMenuItem();
            this.panelPicture = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_addClass = new TGMTcontrols.ImageButton();
            this.btn_search = new TGMTcontrols.DefaultButton();
            this.menu1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.menuStrip1.SuspendLayout();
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
            this.lstImg.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstImg.FullRowSelect = true;
            this.lstImg.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.lstImg.HideSelection = false;
            this.lstImg.Location = new System.Drawing.Point(0, 0);
            this.lstImg.MultiSelect = false;
            this.lstImg.Name = "lstImg";
            this.lstImg.Size = new System.Drawing.Size(346, 362);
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
            this.btn_copyImgPath,
            this.btn_openImage,
            this.btn_openInFolder});
            this.menu1.Name = "_ctxtMnu";
            this.menu1.Size = new System.Drawing.Size(166, 92);
            // 
            // btn_copyImage
            // 
            this.btn_copyImage.Name = "btn_copyImage";
            this.btn_copyImage.Size = new System.Drawing.Size(165, 22);
            this.btn_copyImage.Text = "Copy image";
            this.btn_copyImage.Click += new System.EventHandler(this.btn_copyImage_Click);
            // 
            // btn_copyImgPath
            // 
            this.btn_copyImgPath.Name = "btn_copyImgPath";
            this.btn_copyImgPath.Size = new System.Drawing.Size(165, 22);
            this.btn_copyImgPath.Text = "Copy image path";
            this.btn_copyImgPath.Click += new System.EventHandler(this.btn_copyImgPath_Click);
            // 
            // btn_openImage
            // 
            this.btn_openImage.Name = "btn_openImage";
            this.btn_openImage.Size = new System.Drawing.Size(165, 22);
            this.btn_openImage.Text = "Open image";
            this.btn_openImage.Click += new System.EventHandler(this.btn_openImage_Click);
            // 
            // btn_openInFolder
            // 
            this.btn_openInFolder.Name = "btn_openInFolder";
            this.btn_openInFolder.Size = new System.Drawing.Size(165, 22);
            this.btn_openInFolder.Text = "Open in folder";
            this.btn_openInFolder.Click += new System.EventHandler(this.btn_openInFolder_Click);
            // 
            // lstRect
            // 
            this.lstRect.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lstRect.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstRect.FormattingEnabled = true;
            this.lstRect.HorizontalScrollbar = true;
            this.lstRect.ItemHeight = 16;
            this.lstRect.Location = new System.Drawing.Point(0, 401);
            this.lstRect.Name = "lstRect";
            this.lstRect.ScrollAlwaysVisible = true;
            this.lstRect.Size = new System.Drawing.Size(346, 132);
            this.lstRect.TabIndex = 7;
            this.lstRect.TabStop = false;
            this.lstRect.SelectedIndexChanged += new System.EventHandler(this.lstRect_SelectedIndexChanged);
            this.lstRect.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lstRect_KeyDown);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.progressBar1,
            this.lblMessage});
            this.statusStrip1.Location = new System.Drawing.Point(0, 660);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1221, 22);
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
            // worker_loadFile
            // 
            this.worker_loadFile.WorkerReportsProgress = true;
            this.worker_loadFile.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgLoadFile_DoWork);
            this.worker_loadFile.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgLoadFile_RunWorkerCompleted);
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
            this.panel1.Controls.Add(this.btn_search);
            this.panel1.Controls.Add(this.txt_classFile);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txt_search);
            this.panel1.Controls.Add(this.chk_sameDir);
            this.panel1.Controls.Add(this.txt_labelDir);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txt_imageDir);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 25);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1221, 102);
            this.panel1.TabIndex = 40;
            // 
            // txt_classFile
            // 
            this.txt_classFile.BackColor = System.Drawing.Color.Transparent;
            this.txt_classFile.BackgroundColor = System.Drawing.Color.White;
            this.txt_classFile.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_classFile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_classFile.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_classFile.Location = new System.Drawing.Point(95, 69);
            this.txt_classFile.Name = "txt_classFile";
            this.txt_classFile.Padding = new System.Windows.Forms.Padding(5);
            this.txt_classFile.Pattern = "Text file |*.txt;*.names";
            this.txt_classFile.Size = new System.Drawing.Size(564, 26);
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
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label4.Location = new System.Drawing.Point(730, 13);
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
            this.txt_search.Location = new System.Drawing.Point(780, 7);
            this.txt_search.Multiline = false;
            this.txt_search.Name = "txt_search";
            this.txt_search.NumberOnly = false;
            this.txt_search.Padding = new System.Windows.Forms.Padding(5);
            this.txt_search.Radius = 4;
            this.txt_search.Size = new System.Drawing.Size(275, 30);
            this.txt_search.TabIndex = 11;
            this.txt_search.TabStop = false;
            this.txt_search.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_search.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_search_KeyUp);
            // 
            // chk_sameDir
            // 
            this.chk_sameDir.AutoSize = true;
            this.chk_sameDir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.chk_sameDir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.chk_sameDir.Location = new System.Drawing.Point(665, 40);
            this.chk_sameDir.Name = "chk_sameDir";
            this.chk_sameDir.Size = new System.Drawing.Size(125, 21);
            this.chk_sameDir.TabIndex = 10;
            this.chk_sameDir.Text = "Same image dir";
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
            this.txt_labelDir.Location = new System.Drawing.Point(95, 38);
            this.txt_labelDir.Name = "txt_labelDir";
            this.txt_labelDir.Padding = new System.Windows.Forms.Padding(5);
            this.txt_labelDir.Size = new System.Drawing.Size(564, 26);
            this.txt_labelDir.TabIndex = 9;
            this.txt_labelDir.TextChanged += new System.EventHandler(this.txt_labelDir_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label3.Location = new System.Drawing.Point(12, 40);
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
            this.txt_imageDir.Location = new System.Drawing.Point(95, 6);
            this.txt_imageDir.Name = "txt_imageDir";
            this.txt_imageDir.Padding = new System.Windows.Forms.Padding(5);
            this.txt_imageDir.Size = new System.Drawing.Size(564, 26);
            this.txt_imageDir.TabIndex = 1;
            this.txt_imageDir.TextChanged += new System.EventHandler(this.txt_imageDir_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label1.Location = new System.Drawing.Point(12, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Image dir";
            // 
            // cb_className
            // 
            this.cb_className.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_className.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cb_className.FormattingEnabled = true;
            this.cb_className.Location = new System.Drawing.Point(41, 7);
            this.cb_className.Name = "cb_className";
            this.cb_className.Size = new System.Drawing.Size(264, 24);
            this.cb_className.TabIndex = 3;
            this.cb_className.SelectedIndexChanged += new System.EventHandler(this.cb_className_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label2.Location = new System.Drawing.Point(2, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Class";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lstImg);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.lstRect);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 127);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(346, 533);
            this.panel2.TabIndex = 41;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.cb_className);
            this.panel3.Controls.Add(this.btn_addClass);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 362);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(346, 39);
            this.panel3.TabIndex = 8;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(225)))), ((int)(((byte)(243)))));
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolToolStripMenuItem,
            this.btn_crop,
            this.btn_about});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1221, 25);
            this.menuStrip1.TabIndex = 42;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolToolStripMenuItem
            // 
            this.toolToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.findImageNoLabelToolStripMenuItem});
            this.toolToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.toolToolStripMenuItem.Name = "toolToolStripMenuItem";
            this.toolToolStripMenuItem.Size = new System.Drawing.Size(47, 21);
            this.toolToolStripMenuItem.Text = "Tool";
            // 
            // findImageNoLabelToolStripMenuItem
            // 
            this.findImageNoLabelToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.findImageNoLabelToolStripMenuItem.Name = "findImageNoLabelToolStripMenuItem";
            this.findImageNoLabelToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.findImageNoLabelToolStripMenuItem.Text = "Find image no label";
            // 
            // btn_crop
            // 
            this.btn_crop.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_crop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.btn_crop.Name = "btn_crop";
            this.btn_crop.Size = new System.Drawing.Size(91, 21);
            this.btn_crop.Text = "Crop image";
            this.btn_crop.Click += new System.EventHandler(this.btn_crop_Click);
            // 
            // btn_about
            // 
            this.btn_about.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_about.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.btn_about.Name = "btn_about";
            this.btn_about.Size = new System.Drawing.Size(58, 21);
            this.btn_about.Text = "About";
            this.btn_about.Click += new System.EventHandler(this.btn_about_Click);
            // 
            // panelPicture
            // 
            this.panelPicture.Controls.Add(this.pictureBox1);
            this.panelPicture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPicture.Location = new System.Drawing.Point(346, 127);
            this.panelPicture.Name = "panelPicture";
            this.panelPicture.Size = new System.Drawing.Size(875, 533);
            this.panelPicture.TabIndex = 43;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(1, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(799, 499);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            this.pictureBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseClick);
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseUp);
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
            this.btn_search.ImageSize = new System.Drawing.Size(24, 24);
            this.btn_search.Inactive1 = System.Drawing.Color.DeepSkyBlue;
            this.btn_search.Inactive2 = System.Drawing.Color.DodgerBlue;
            this.btn_search.Location = new System.Drawing.Point(1061, 7);
            this.btn_search.Name = "btn_search";
            this.btn_search.Radius = 6;
            this.btn_search.Size = new System.Drawing.Size(85, 30);
            this.btn_search.Stroke = 0;
            this.btn_search.StrokeColor = System.Drawing.Color.Gray;
            this.btn_search.TabIndex = 16;
            this.btn_search.Text = "Search";
            this.btn_search.Transparency = false;
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // FormDetect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(1221, 682);
            this.Controls.Add(this.panelPicture);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormDetect";
            this.Text = "Yolo Label";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormMain_FormClosed);
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.SizeChanged += new System.EventHandler(this.FormMain_SizeChanged);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormMain_KeyDown);
            this.menu1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelPicture.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.ListView lstImg;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        internal System.Windows.Forms.ListBox lstRect;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripProgressBar progressBar1;
        private System.Windows.Forms.ToolStripStatusLabel lblMessage;
        private System.Windows.Forms.Timer timerClear;
        private System.ComponentModel.BackgroundWorker worker_loadFile;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timerLoading;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private BrowseDir txt_imageDir;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cb_className;
        private ImageButton btn_addClass;
        private BrowseDir txt_labelDir;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chk_sameDir;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private RoundedTextBox txt_search;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findImageNoLabelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem btn_about;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private BrowseFile txt_classFile;
        private DefaultButton btn_search;
        private System.Windows.Forms.Panel panelPicture;
        internal System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ToolStripMenuItem btn_crop;
        private System.Windows.Forms.ContextMenuStrip menu1;
        private System.Windows.Forms.ToolStripMenuItem btn_copyImage;
        private System.Windows.Forms.ToolStripMenuItem btn_copyImgPath;
        private System.Windows.Forms.ToolStripMenuItem btn_openImage;
        private System.Windows.Forms.ToolStripMenuItem btn_openInFolder;
    }
}