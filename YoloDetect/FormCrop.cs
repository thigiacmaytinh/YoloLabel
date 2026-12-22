using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TGMTcs;

namespace YoloLabel
{
    public partial class FormCrop : Form
    {
        string m_imageDir = "";
        string m_labelDir = "";
        string m_classFile = "";
        string _imageName = "";

        double m_scaleX = 0;
        double m_scaleY = 0;
        double m_aspect = 0;

        //Bitmap m_bmp;

        public enum Colision
        {
            None,
            NewRect,
            All,
            Top,
            Right,
            Bottom,
            Left,
            TopLeft,
            TopRight,
            BotLeft,
            BotRight
        }
        Colision m_colisionState = Colision.None;


        int ANCHOR_WIDTH = 6;

        Size m_distanceCurrentRectToMouse;
        Point m_currentRectBottomRight;
        Point m_currentPoint;
        Point m_startPoint;
        bool m_isMouseDown = false;
        
        int _imageIdx = -1;
        int _rectIdx = -1;


        Font myFont;
        SolidBrush redBrush = new SolidBrush(Color.FromArgb(255,1,228));
        SolidBrush blueBrush = new SolidBrush(Color.FromArgb(0,48,73));
        SolidBrush whiteBrush = new SolidBrush(Color.White);

        Pen pen_blue_thick = new Pen(Color.FromArgb(0, 48, 73), 2);
        Pen pen_red_thick = new Pen(Color.FromArgb(255,1, 228), 2);

        string[] m_classes;
        string m_saveDir = "";
        int m_lastSearchIndex = 0;
        string m_lastSearch = "";

        bool m_isTextboxFocused = false;

        List<Box> m_yoloRects = new List<Box>();
        List<string> _fileList = new List<string>();

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        public FormCrop()
        {
            InitializeComponent();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormCrop_Load(object sender, EventArgs e)
        {
            Control.CheckForIllegalCrossThreadCalls = false;


            txt_inputDir.Text = TGMTutil.CorrectPath(TGMTregistry.GetInstance().ReadString("txt_inputDir"));
            txt_labelDir.Text = TGMTutil.CorrectPath(TGMTregistry.GetInstance().ReadString(this.Name + "txt_labelDir"));
            m_labelDir = txt_labelDir.Text;
            txt_classFile.Text = TGMTregistry.GetInstance().ReadString("txt_classFile");
            txt_outputDir.Text = TGMTutil.CorrectPath(TGMTregistry.GetInstance().ReadString("txt_outputDir"));
            
            _imageIdx = TGMTregistry.GetInstance().ReadInt("imageIdx");


            this.KeyPreview = true;
            this.Text += " " + TGMTutil.GetVersion();

#if DEBUG
            this.Text += " (Debug)";
#endif
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_inputDir_TextChanged(object sender, EventArgs e)
        {
            if (txt_inputDir.Text == "")
                return;

            m_imageDir = TGMTutil.CorrectPath(txt_inputDir.Text);

            TGMTregistry.GetInstance().SaveValue("txt_inputDir", txt_inputDir.Text);            
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_labelDir_TextChanged(object sender, EventArgs e)
        {
            if (txt_labelDir.Text == "")
                return;

            m_labelDir = TGMTutil.CorrectPath(txt_labelDir.Text);

            TGMTregistry.GetInstance().SaveValue(this.Name + "txt_labelDir", txt_labelDir.Text);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_classFile_TextChanged(object sender, EventArgs e)
        {
            if (txt_classFile.Text == "")
                return;

            m_classFile = txt_classFile.Text;
            if(!File.Exists(m_classFile))
            {                
                return;
            }

            TGMTregistry.GetInstance().SaveValue("txt_classFile", txt_classFile.Text);
            m_classes = File.ReadAllLines(m_classFile);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_outputDir_TextChanged(object sender, EventArgs e)
        {
            if (txt_outputDir.Text == "")
                return;

            m_saveDir = TGMTutil.CorrectPath(txt_outputDir.Text);
            TGMTregistry.GetInstance().SaveValue("txt_outputDir", txt_outputDir.Text);
        }        

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void bgLoadFile_DoWork(object sender, DoWorkEventArgs e)
        {
            
            


            
        }

        void LoadImage()
        {
            if(!Directory.Exists(m_imageDir))
                return;

            var allowedExtensions = new[] { ".jpg", ".png", ".bmp", ".JPG", ".PNG", ".BMP" };
            _fileList = Directory.GetFiles(m_imageDir)
                .Where(file => allowedExtensions.Any(file.ToLower().EndsWith)).ToList();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void bgLoadFile_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            lbl_count.Text = "0/" + _fileList.Count;
            
            this.Enabled = true;
            timerLoading.Stop();
            progressBar1.Value = progressBar1.Minimum;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        
        private void workerCrop_DoWork(object sender, DoWorkEventArgs e)
        {
            string txtPath = "";

            try
            {
                for(int i=0; i< m_classes.Length; i++)
                {
                    string classDir = String.Format("{0}\\{1}.{2}\\", txt_outputDir.Text, i, m_classes[i]);
                    if (!Directory.Exists(classDir))
                        Directory.CreateDirectory(classDir);
                }
                Directory.CreateDirectory(txt_outputDir.Text + "\\background");
                LoadImage();

                int count = 0;
                int totalImage = _fileList.Count;
                int percentComplete = 0;

                for (int i = 0; i < totalImage; i++)
                {
                    string savePath = "";
                    string filePath = _fileList[i];
                    string fileName = Path.GetFileName(filePath);
                    string fileNameNoExt = Path.GetFileNameWithoutExtension(filePath);
                    txtPath = filePath.Replace(Path.GetExtension(filePath), ".txt");

                    Bitmap bmp = TGMTimage.LoadBitmapWithoutLock(filePath);

                    if (!File.Exists(txtPath))
                    {
                        savePath = $"{m_saveDir}background\\{fileNameNoExt}.jpg";
                        bmp.Save(savePath, ImageFormat.Jpeg);

                        percentComplete = (int)Math.Ceiling((float)i / (float)totalImage * 100);
                        workerCrop.ReportProgress(percentComplete);

                        continue;
                    }

                    string[] lines = File.ReadAllLines(txtPath);

                    if (lines.Length == 0)
                    {
                        savePath = $"{m_saveDir}background\\{fileNameNoExt}.jpg";
                        bmp.Save(savePath, ImageFormat.Jpeg);

                        percentComplete = (int)Math.Ceiling((float)i / (float)totalImage * 100);
                        workerCrop.ReportProgress(percentComplete);

                        continue;
                    }


                    for (int j = 0; j < lines.Length; j++)
                    {
                        string line = lines[j];
                        string[] elements = line.Split(' ');
                        if (elements.Length != 5)
                        {
                            savePath = $"{m_saveDir}background\\{fileNameNoExt}_{j}.jpg";
                            bmp.Save(savePath, ImageFormat.Jpeg);
                            continue;
                        }
                            

                        int classID = Convert.ToInt32(elements[0]);

                        if (classID >= m_classes.Length)
                        {
                            if (MessageBox.Show("File " + txtPath + " wrong class ID", "Open text file?", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {
                                Process.Start(txtPath);
                            }
                            return;
                        }
                        string className = m_classes[classID];



                        double cx = Convert.ToDouble(elements[1]);
                        double cy = Convert.ToDouble(elements[2]);
                        double w = Convert.ToDouble(elements[3]);
                        double h = Convert.ToDouble(elements[4]);
                        double x = cx - w / 2;
                        double y = cy - h / 2;

                        int ix = Convert.ToInt32(x * bmp.Width);
                        int iy = Convert.ToInt32(y * bmp.Height);
                        int iw = Convert.ToInt32(w * bmp.Width);
                        int ih = Convert.ToInt32(h * bmp.Height);


                        if (iw > bmp.Width || ih > bmp.Height || ix + iw > bmp.Width || iy + ih > bmp.Height)
                        {
                            if (MessageBox.Show("File " + txtPath + " wrong size", "Open text file?", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                            {
                                Process.Start(txtPath);
                            }
                            continue;
                        }

                        Rectangle cropRect = new Rectangle(ix, iy, iw, ih);
                        Bitmap cropBmp = TGMTimage.CropBitmap(bmp, cropRect);
                        savePath = String.Format("{0}{1}.{2}\\{3}_{4}.jpg", m_saveDir, classID, className, fileNameNoExt, j);
                        cropBmp.Save(savePath, ImageFormat.Jpeg);
                        cropBmp.Dispose();
                        cropBmp = null;
                        count++;
                    }

                    bmp.Dispose();
                    bmp = null;

                    percentComplete = (int)Math.Ceiling((float)i / (float)totalImage * 100);
                    workerCrop.ReportProgress(percentComplete);

                }
                e.Result = "Crop " + count + " objects on " + totalImage + " total image";
            }
            catch (Exception ex)
            {
                if(MessageBox.Show(ex.Message + "\n\r" + txtPath, "Open text file?", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                {
                    Process.Start(txtPath);
                }
            }
        }        

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void timerLoading_Tick(object sender, EventArgs e)
        {
            progressBar1.Value++;
            if (progressBar1.Value >= progressBar1.Maximum)
                progressBar1.Value = progressBar1.Minimum;
        }        

        ////////////////////////////////////////////////////////////////////////////////////////////////////////
        
        private void bgCrop_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
            lbl_count.Text = e.ProgressPercentage + "%";
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void bgCrop_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            progressBar1.Value = progressBar1.Minimum;
            //MessageBox.Show(e.Result.ToString(), "Crop success");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_crop_Click(object sender, EventArgs e)
        {
            workerCrop.RunWorkerAsync();
        }        
    }
}
