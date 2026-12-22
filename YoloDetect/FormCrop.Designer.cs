using TGMTcontrols;

namespace YoloLabel
{
    partial class FormCrop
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCrop));
            this.timerClear = new System.Windows.Forms.Timer(this.components);
            this.worker_loadFile = new System.ComponentModel.BackgroundWorker();
            this.workerCrop = new System.ComponentModel.BackgroundWorker();
            this.timerLoading = new System.Windows.Forms.Timer(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btn_crop = new TGMTcontrols.DefaultButton();
            this.txt_outputDir = new TGMTcontrols.BrowseDir();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_inputDir = new TGMTcontrols.BrowseDir();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_labelDir = new TGMTcontrols.BrowseDir();
            this.label2 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lbl_count = new System.Windows.Forms.Label();
            this.txt_classFile = new TGMTcontrols.BrowseFile();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // timerClear
            // 
            this.timerClear.Interval = 2000;
            // 
            // worker_loadFile
            // 
            this.worker_loadFile.WorkerReportsProgress = true;
            this.worker_loadFile.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgLoadFile_DoWork);
            this.worker_loadFile.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgLoadFile_RunWorkerCompleted);
            // 
            // workerCrop
            // 
            this.workerCrop.WorkerReportsProgress = true;
            this.workerCrop.DoWork += new System.ComponentModel.DoWorkEventHandler(this.workerCrop_DoWork);
            this.workerCrop.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgCrop_ProgressChanged);
            this.workerCrop.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgCrop_RunWorkerCompleted);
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
            // btn_crop
            // 
            this.btn_crop.Active1 = System.Drawing.Color.DodgerBlue;
            this.btn_crop.Active2 = System.Drawing.Color.DeepSkyBlue;
            this.btn_crop.BackColor = System.Drawing.Color.Transparent;
            this.btn_crop.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btn_crop.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_crop.ForeColor = System.Drawing.Color.White;
            this.btn_crop.Icon = global::YoloLabel.Properties.Resources.search_32;
            this.btn_crop.ImageLocation = new System.Drawing.Point(0, 0);
            this.btn_crop.ImageSize = new System.Drawing.Size(24, 24);
            this.btn_crop.Inactive1 = System.Drawing.Color.DeepSkyBlue;
            this.btn_crop.Inactive2 = System.Drawing.Color.DodgerBlue;
            this.btn_crop.Location = new System.Drawing.Point(286, 220);
            this.btn_crop.Name = "btn_crop";
            this.btn_crop.Radius = 6;
            this.btn_crop.Size = new System.Drawing.Size(101, 40);
            this.btn_crop.StrokeColor = System.Drawing.Color.Gray;
            this.btn_crop.TabIndex = 16;
            this.btn_crop.Text = "Crop";
            this.btn_crop.Transparency = false;
            this.btn_crop.Click += new System.EventHandler(this.btn_crop_Click);
            // 
            // txt_outputDir
            // 
            this.txt_outputDir.BackColor = System.Drawing.Color.Transparent;
            this.txt_outputDir.BackgroundColor = System.Drawing.Color.White;
            this.txt_outputDir.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_outputDir.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_outputDir.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_outputDir.Location = new System.Drawing.Point(101, 138);
            this.txt_outputDir.Name = "txt_outputDir";
            this.txt_outputDir.Padding = new System.Windows.Forms.Padding(5);
            this.txt_outputDir.Size = new System.Drawing.Size(564, 30);
            this.txt_outputDir.TabIndex = 9;
            this.txt_outputDir.TextChanged += new System.EventHandler(this.txt_outputDir_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label3.Location = new System.Drawing.Point(18, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 19);
            this.label3.TabIndex = 8;
            this.label3.Text = "Output dir";
            // 
            // txt_inputDir
            // 
            this.txt_inputDir.BackColor = System.Drawing.Color.Transparent;
            this.txt_inputDir.BackgroundColor = System.Drawing.Color.White;
            this.txt_inputDir.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_inputDir.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_inputDir.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_inputDir.Location = new System.Drawing.Point(101, 21);
            this.txt_inputDir.Name = "txt_inputDir";
            this.txt_inputDir.Padding = new System.Windows.Forms.Padding(5);
            this.txt_inputDir.Size = new System.Drawing.Size(564, 30);
            this.txt_inputDir.TabIndex = 1;
            this.txt_inputDir.TextChanged += new System.EventHandler(this.txt_inputDir_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label1.Location = new System.Drawing.Point(18, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Image dir";
            // 
            // txt_labelDir
            // 
            this.txt_labelDir.BackColor = System.Drawing.Color.Transparent;
            this.txt_labelDir.BackgroundColor = System.Drawing.Color.White;
            this.txt_labelDir.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_labelDir.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_labelDir.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_labelDir.Location = new System.Drawing.Point(101, 60);
            this.txt_labelDir.Name = "txt_labelDir";
            this.txt_labelDir.Padding = new System.Windows.Forms.Padding(5);
            this.txt_labelDir.Size = new System.Drawing.Size(564, 30);
            this.txt_labelDir.TabIndex = 41;
            this.txt_labelDir.TextChanged += new System.EventHandler(this.txt_labelDir_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label2.Location = new System.Drawing.Point(18, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 19);
            this.label2.TabIndex = 40;
            this.label2.Text = "Label dir";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(22, 180);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(643, 23);
            this.progressBar1.TabIndex = 42;
            // 
            // lbl_count
            // 
            this.lbl_count.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lbl_count.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.lbl_count.Location = new System.Drawing.Point(522, 210);
            this.lbl_count.Name = "lbl_count";
            this.lbl_count.Size = new System.Drawing.Size(143, 22);
            this.lbl_count.TabIndex = 43;
            this.lbl_count.Text = "0/0";
            this.lbl_count.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_classFile
            // 
            this.txt_classFile.BackColor = System.Drawing.Color.Transparent;
            this.txt_classFile.BackgroundColor = System.Drawing.Color.White;
            this.txt_classFile.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_classFile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_classFile.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_classFile.Location = new System.Drawing.Point(101, 99);
            this.txt_classFile.Name = "txt_classFile";
            this.txt_classFile.Padding = new System.Windows.Forms.Padding(5);
            this.txt_classFile.Pattern = "Text file |*.txt;*.names";
            this.txt_classFile.Size = new System.Drawing.Size(564, 30);
            this.txt_classFile.TabIndex = 45;
            this.txt_classFile.TextChanged += new System.EventHandler(this.txt_classFile_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label5.Location = new System.Drawing.Point(18, 105);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 19);
            this.label5.TabIndex = 44;
            this.label5.Text = "Classes file";
            // 
            // FormCrop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(686, 274);
            this.Controls.Add(this.txt_classFile);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lbl_count);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.txt_labelDir);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_crop);
            this.Controls.Add(this.txt_outputDir);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_inputDir);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCrop";
            this.Text = "Yolo Label";
            this.Load += new System.EventHandler(this.FormCrop_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timerClear;
        private System.ComponentModel.BackgroundWorker worker_loadFile;
        private System.ComponentModel.BackgroundWorker workerCrop;
        private System.Windows.Forms.Timer timerLoading;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label label1;
        private BrowseDir txt_inputDir;
        private BrowseDir txt_outputDir;
        private System.Windows.Forms.Label label3;
        private DefaultButton btn_crop;
        private BrowseDir txt_labelDir;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lbl_count;
        private BrowseFile txt_classFile;
        private System.Windows.Forms.Label label5;
    }
}