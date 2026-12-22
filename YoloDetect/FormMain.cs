using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
    public partial class FormMain : Form
    {
        string m_imageDir = "";
        string m_labelDir = "";
        string m_classFile = "";
        string _imageName = "";
        string _imagePath = "";

        double m_scaleX = 0;
        double m_scaleY = 0;
        double m_aspect = 0;

        Bitmap m_bmp;

        Colision m_colisionState = Colision.None;


        int ANCHOR_WIDTH = 8;
        Size ANCHOR_SIZE;
        Size m_distanceCurrentRectToMouse;
        Point m_currentRectBottomRight;
        Point m_currentPoint;
        Point m_startPoint;
        bool m_isMouseDown = false;
        
        int _imageIdx = -1;
        int _rectIdx = -1;
        int _candidateRectIdx = -1;


        Font myFont;
        SolidBrush redBrush = new SolidBrush(Color.FromArgb(211, 31, 52));
        SolidBrush pinkBrush = new SolidBrush(Color.FromArgb(255,1,228));
        SolidBrush blueBrush = new SolidBrush(Color.FromArgb(0,48,73));
        SolidBrush limeBrush = new SolidBrush(Color.FromArgb(0, 176, 236));
        SolidBrush whiteBrush = new SolidBrush(Color.White);

        Pen pen_red_thick = new Pen(Color.FromArgb(211, 31, 52), 2);
        Pen pen_blue_thick = new Pen(Color.FromArgb(0, 48, 73), 2);
        Pen pen_lime_thick = new Pen(Color.FromArgb(0,176,236), 2);
        Pen pen_pink_thick = new Pen(Color.FromArgb(255,1, 228), 2);
        

        string[] m_classes;
        int m_lastSearchIndex = 0;
        string m_lastSearch = "";

        bool m_isTextboxFocused = false;

        List<Box> _boxes = new List<Box>();

        bool _isDeleting = false;
        bool _drawLabel = true;
        bool _inited = false;

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        public FormMain()
        {
            InitializeComponent();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormMain_Load(object sender, EventArgs e)
        {
            Control.CheckForIllegalCrossThreadCalls = false;
            ANCHOR_SIZE = new Size(ANCHOR_WIDTH, ANCHOR_WIDTH);

            LoadOption();

            txt_classFile.Text = TGMTregistry.GetInstance().ReadString("txt_classFile");
            txt_imageDir.Text = TGMTutil.CorrectPath(TGMTregistry.GetInstance().ReadString("txt_imageDir"));
            txt_labelDir.Text = TGMTutil.CorrectPath(TGMTregistry.GetInstance().ReadString("txt_labelDir"));
            _imageIdx = TGMTregistry.GetInstance().ReadInt("imageIdx");
            chk_sameDir.Checked = TGMTregistry.GetInstance().ReadBool("chk_sameDir");

            _drawLabel = TGMTregistry.GetInstance().ReadBool("drawLabel", _drawLabel);
            chk_drawLabel.Checked = _drawLabel;

            this.KeyPreview = true;
            this.Text += " " + TGMTutil.GetVersion();

#if DEBUG
            this.Text += " *";
#endif
            _inited = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormMain_SizeChanged(object sender, EventArgs e)
        {
            AdjustSize();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (m_isTextboxFocused)
                return;

            if (e.KeyCode == Keys.Tab)
            {
                if (lstRect.Items.Count > 0)
                {
                    if (lstRect.SelectedIndex == -1)
                    {
                        lstRect.SelectedIndex = 0;
                    }
                    else
                    {
                        int nextIndex = lstRect.SelectedIndex + 1;
                        if (nextIndex >= lstRect.Items.Count)
                            nextIndex = 0;
                        lstRect.SelectedIndex = nextIndex;
                        _rectIdx = nextIndex;
                    }
                }
            }
            else if (e.KeyCode == Keys.Delete)
            {
                if(lstRect.SelectedIndex != -1)
                {
                    DeleteRect();
                    this.Cursor = Cursors.Default;
                }
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                CompleteEdit();
            }
            else if (e.KeyCode == Keys.Space)
            {
                if (lstRect.Items.Count >= 1)
                {
                    lstRect.SelectedIndex = 0;
                }
            }
            else if (e.KeyCode == Keys.Enter)
            {
                CompleteEdit();
                GoToNext();
            }
            else if ((e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9))
            {
                if (_rectIdx > -1)
                {
                    int newClass = (int)e.KeyCode - 48;
                    if (newClass < cb_className.Items.Count && newClass != cb_className.SelectedIndex)
                    {
                        cb_className.SelectedIndex = newClass;
                        _boxes[_rectIdx].classID = newClass;
                        lstRect.Items[_rectIdx] = _boxes[_rectIdx].ToString();

                        pictureBox1.Refresh();
                    }
                }
            }
            else if ((e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9))
            {
                if (lstRect.SelectedIndex > -1)
                {
                    int newClass = (int)e.KeyCode - 96;
                    if (newClass < cb_className.Items.Count)
                    {
                        cb_className.SelectedIndex = newClass;
                        _boxes[_rectIdx].classID = newClass;
                        lstRect.Items[_rectIdx] = _boxes[_rectIdx].ToString();

                        pictureBox1.Refresh();
                    }
                }
            }
            else if (e.KeyCode == Keys.A)
            {
                if (lstImg.SelectedIndices.Count > 0)
                {
                    int currentIdx = lstImg.SelectedIndices[0];
                    if (currentIdx > 0)
                    {

                        lstImg.Items[currentIdx - 1].Selected = true;
                        lstImg.EnsureVisible(currentIdx - 1);
                    }
                }
            }
            else if (e.KeyCode == Keys.D)
            {
                if (lstImg.SelectedIndices.Count > 0)
                {
                    int currentIdx = lstImg.SelectedIndices[0];
                    if (currentIdx < lstImg.Items.Count - 1)
                    {

                        lstImg.Items[currentIdx + 1].Selected = true;
                        lstImg.EnsureVisible(currentIdx + 1);
                    }
                }
            }
            else if (e.KeyCode == Keys.F3)
            {
                SearchFile();
            }
            else if(e.KeyCode == Keys.Up || e.KeyCode == Keys.Down|| e.KeyCode == Keys.Left|| e.KeyCode == Keys.Right)
            {
                if(_rectIdx == -1)
                {
                    if(e.KeyCode == Keys.Up)
                        GoToPrevious();
                    else if(e.KeyCode == Keys.Down)
                        GoToNext();
                }
                else
                {
                    if(e.KeyCode == Keys.Up)
                    {
                        if(e.Control) ResizeRect(0, -2); else MoveRect(0, -2);
                    }
                    else if(e.KeyCode == Keys.Down)
                    {
                        if(e.Control) ResizeRect(0, 2); else MoveRect(0, 2);
                    }
                    else if(e.KeyCode == Keys.Left)
                    {
                        if(e.Control) ResizeRect(-2, 0); else MoveRect(-2, 0);
                    }
                    else if(e.KeyCode == Keys.Right)
                    {
                        if(e.Control) ResizeRect(2, 0); else MoveRect(2, 0);
                    }
                    else if(e.KeyCode == Keys.I)
                    {
                        ResizeRect(0, -2);
                    }
                    else if(e.KeyCode == Keys.K)
                    {
                        ResizeRect(0, 2);
                    }
                    else if(e.KeyCode == Keys.J)
                    {
                        ResizeRect(-2, 0);
                    }
                    else if(e.KeyCode == Keys.L)
                    {
                        ResizeRect(2, 0);
                    }
                }

            }            
            else
            {
                e.Handled = false;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////
        
        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            SaveToFile();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_crop_Click(object sender, EventArgs e)
        {
            FormCrop formCrop = new FormCrop();
            formCrop.ShowDialog();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_imageDir_TextChanged(object sender, EventArgs e)
        {
            if (txt_imageDir.Text == "")
                return;

            m_imageDir = TGMTutil.CorrectPath(txt_imageDir.Text);
            if (chk_sameDir.Checked)
            {
                txt_labelDir.Text = txt_imageDir.Text;
            }
            LoadImage();

            TGMTregistry.GetInstance().SaveValue("txt_imageDir", txt_imageDir.Text);            
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_labelDir_TextChanged(object sender, EventArgs e)
        {
            if (txt_labelDir.Text == "")
                return;

            m_labelDir = TGMTutil.CorrectPath(txt_labelDir.Text);
            LoadImage();

            TGMTregistry.GetInstance().SaveValue("txt_labelDir", txt_labelDir.Text);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_classFile_TextChanged(object sender, EventArgs e)
        {
            if (txt_classFile.Text == "")
                return;

            if (!File.Exists(txt_classFile.Text))
                return;

            m_classFile = txt_classFile.Text;

            if (lstImg.Items.Count == 0)
                LoadImage();

            LoadClasses();

            TGMTregistry.GetInstance().SaveValue("txt_classFile", txt_classFile.Text);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void chk_sameDir_CheckedChanged(object sender, EventArgs e)
        {
            txt_labelDir.Enabled = !chk_sameDir.Checked;

            if (chk_sameDir.Checked)
            {
                txt_labelDir.Text = txt_imageDir.Text;
            }

            TGMTregistry.GetInstance().SaveValue("chk_sameDir", chk_sameDir.Checked);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void chk_drawLabel_CheckedChanged(object sender, EventArgs e)
        {
            if(!_inited)
                return;

            _drawLabel = chk_drawLabel.Checked;
            pictureBox1.Refresh();
            TGMTregistry.GetInstance().SaveValue("drawLabel", _drawLabel);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_copyImage_Click(object sender, EventArgs e)
        {
            if(_imagePath == "")
                return;

            StringCollection paths = new StringCollection();
            paths.Add(_imagePath);

            Clipboard.SetFileDropList(paths);
            PrintSuccess("Copied! Now open any folder and press Ctrl+V to paste.");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_copyImgPath_Click(object sender, EventArgs e)
        {
            if(_imagePath == "")
                return;

            Clipboard.SetText(_imagePath);
            PrintSuccess("Image path copied to clipboard");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_openImage_Click(object sender, EventArgs e)
        {
            if(_imagePath == "")
                return;

            System.Diagnostics.Process.Start(_imagePath);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_openInFolder_Click(object sender, EventArgs e)
        {
            if(_imagePath == "")
                return;

            string argument = "/select, \"" + _imagePath + "\"";
            System.Diagnostics.Process.Start("explorer.exe", argument);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void LoadOption()
        {
            int fontsize = TGMTregistry.GetInstance().ReadInt("numFontSize", 14);
            myFont = new Font("Arial", fontsize);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void LoadClasses()
        {
            cb_className.Items.Clear();

            string ext = Path.GetExtension(m_classFile);
            if (ext != ".names" && ext != ".txt")
                return;


            if (File.Exists(m_classFile))
            {
                m_classes = File.ReadAllLines(m_classFile);
                if (m_classes.Length == 0)
                {
                    PrintError("File classes is empty");
                    return;
                }
                for (int i = 0; i < m_classes.Length; i++)
                {
                    cb_className.Items.Add($"{i}   {m_classes[i]}");
                }
            }
            if (cb_className.Items.Count > 0)
                cb_className.SelectedIndex = 0;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            

            
            //draw new rect
            if (m_isMouseDown)
            {
                if (m_colisionState == Colision.None)
                {
                    int w = m_currentPoint.X - m_startPoint.X;
                    int h = m_currentPoint.Y - m_startPoint.Y;
                    if (w > 0 && h > 0)
                    {
                        e.Graphics.DrawRectangle(Pens.Blue, m_startPoint.X, m_startPoint.Y, w, h);
                    }
                }
            }
            else
            {
                e.Graphics.DrawLine(Pens.Black, new Point(0, m_currentPoint.Y), new Point(pictureBox1.Width - 1, m_currentPoint.Y));
                e.Graphics.DrawLine(Pens.Black, new Point(m_currentPoint.X, 0), new Point(m_currentPoint.X, pictureBox1.Height - 1));
            }

            Rectangle rectPicturebox = new Rectangle(0, 0, pictureBox1.Width, pictureBox1.Height);
            int offset = ANCHOR_WIDTH / 2;

            for (int i = 0; i < lstRect.Items.Count; i++)
            {                
                string className = "Unknown";
                Box yoloRect = _boxes[i];

                int classID = yoloRect.classID;
                if (classID > -1 && classID < cb_className.Items.Count)
                    className = $"{classID} {m_classes[classID]}";
                Rectangle r = ConvertToDrawRect(yoloRect);
                bool isOverlapOutside = TGMTshape.IsOverlap(r, rectPicturebox, 0);

                SizeF textSize = e.Graphics.MeasureString(className, myFont);

                
                if (i == _rectIdx)
                {
                    Brush brush = isOverlapOutside ? redBrush : pinkBrush;
                    Pen pen = isOverlapOutside ? pen_red_thick : pen_pink_thick;

                    e.Graphics.DrawRectangle(pen, r);
                    //draw 8 anchor point


                    Rectangle topLeft = new Rectangle(r.Location - new Size(offset, offset), ANCHOR_SIZE);
                    Rectangle top = new Rectangle(r.Location + new Size(r.Width / 2 - offset, -offset), ANCHOR_SIZE);
                    Rectangle topRight = new Rectangle(r.Location + new Size(r.Width - offset, -offset), ANCHOR_SIZE);
                    Rectangle midRight = new Rectangle(r.Location + new Size(r.Width - offset, r.Height / 2 - offset), ANCHOR_SIZE);
                    Rectangle botRight = new Rectangle(r.Location + new Size(r.Width - offset, r.Height - offset), ANCHOR_SIZE);
                    Rectangle bot = new Rectangle(r.Location + new Size(r.Width / 2 - offset, r.Height - offset), ANCHOR_SIZE);
                    Rectangle botLeft = new Rectangle(r.Location + new Size(-offset, r.Height - offset), ANCHOR_SIZE);
                    Rectangle left = new Rectangle(r.Location + new Size(-offset, r.Height / 2 - offset), ANCHOR_SIZE);
                    e.Graphics.FillRectangle(brush, topLeft);
                    e.Graphics.FillRectangle(brush, top);
                    e.Graphics.FillRectangle(brush, topRight);
                    e.Graphics.FillRectangle(brush, midRight);
                    e.Graphics.FillRectangle(brush, botRight);
                    e.Graphics.FillRectangle(brush, bot);
                    e.Graphics.FillRectangle(brush, botLeft);
                    e.Graphics.FillRectangle(brush, left);


                    if(_drawLabel)
                    {
                        e.Graphics.FillRectangle(brush, r.X - 1, r.Y - textSize.Height, textSize.Width + 2, textSize.Height);
                        e.Graphics.DrawString(className, myFont, whiteBrush, r.X, r.Y - textSize.Height);
                    }
                        
                }
                else
                {
                    Pen pen = isOverlapOutside ? pen_red_thick : pen_lime_thick;


                    e.Graphics.DrawRectangle(pen, r);

                    if(_drawLabel)
                    {
                        Brush brush = isOverlapOutside ? redBrush : limeBrush;
                        
                        e.Graphics.FillRectangle(brush, r.X - 1, r.Y - textSize.Height, textSize.Width + 2, textSize.Height);
                        e.Graphics.DrawString(className, myFont, whiteBrush, r.X, r.Y - textSize.Height);
                    }
                }
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (pictureBox1.Image == null)
                return;

            timer1.Stop();

            m_currentPoint = Util.Clamp(e.Location, new Point(0, 0), new Point(pictureBox1.Width, pictureBox1.Height));
            m_isMouseDown = false;
            //draw new rect
            if (m_colisionState == Colision.None)
            {
                int x = m_startPoint.X;
                int y = m_startPoint.Y;
                int w = Math.Abs(m_currentPoint.X - m_startPoint.X);
                int h = Math.Abs(m_currentPoint.Y - m_startPoint.Y);
                int cx = x + w / 2;
                int cy = y + h / 2;

                if (w <= 1 || h <= 1)                
                    return;
                

                Rectangle drawRect =new Rectangle(x, y, w, h);
                Box yoloRect = ConvertToYoloRect(drawRect);
                yoloRect.classID = cb_className.SelectedIndex;
                _boxes.Add(yoloRect);

                lstRect.Items.Add(yoloRect.ToString());
                lstRect.SelectedIndex = lstRect.Items.Count - 1;

                CompleteEdit();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (pictureBox1.Image == null)
                return;

            timer1.Start();
            m_startPoint = e.Location;
            m_isMouseDown = true;
            if (_rectIdx > -1)
            {
                Rectangle rect = GetCurrentRect();
                m_distanceCurrentRectToMouse = new Size(e.Location.X - rect.X, e.Location.Y - rect.Y);
                m_currentRectBottomRight = new Point(rect.X + rect.Width, rect.Y + rect.Height);
            }
            else
            {
                m_distanceCurrentRectToMouse = Size.Empty;
                m_currentRectBottomRight = Point.Empty;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (pictureBox1.Image == null)
                return;

            m_currentPoint = Util.Clamp(e.Location, new Point(0, 0), new Point(pictureBox1.Width, pictureBox1.Height));
            int dx = m_currentPoint.X - m_startPoint.X;
            int dy = m_currentPoint.Y - m_startPoint.Y;


            if (m_isMouseDown)
            {
                if (m_colisionState == Colision.None)
                {

                }
                else if (m_colisionState == Colision.All)
                {
                    if(dx > 0 || dy > 0 || dx < 0 || dy < 0)
                    {
                        MoveRect(m_currentPoint);
                    }   
                }
                else
                {
                    ResizeRect(m_currentPoint);
                }
            }
            else //not mouse down
            {
                ChangeCursor(e.Location);
                pictureBox1.Refresh();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (this.Cursor == Cursors.SizeAll)
            {
                if (_candidateRectIdx > -1 && _candidateRectIdx < lstRect.Items.Count)
                {
                    lstRect.SelectedIndex = _candidateRectIdx;
                    lstRect.Focus();
                }
            }
            else if (this.Cursor == Cursors.Default)
            {
                lstRect.SelectedIndex = -1;
                pictureBox1.Refresh();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void GotoLastNotAnnotated()
        {
            if (lstImg.Items.Count == 0)
                return;

            int startIndex = lstImg.Items.Count - 1;
            if (lstImg.SelectedIndices.Count > 0)
                startIndex = lstImg.SelectedIndices[0] - 1;

            for (int i = startIndex; i > 0; i--)
            {
                string filePath = m_imageDir + lstImg.Items[i].Text;
                string txtPath = filePath.Replace(Path.GetExtension(filePath), ".txt");
                if (File.Exists(txtPath))
                {
                    string[] lines = File.ReadAllLines(txtPath);
                    if (lines.Length == 0)
                    {
                        lstImg.Items[i].Selected = true;
                        lstImg.EnsureVisible(i);
                        lstImg.Focus();
                        return;
                    }
                }
                else
                {
                    lstImg.Items[i].Selected = true;
                    lstImg.EnsureVisible(i);
                    lstImg.Focus();
                    return;
                }

            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void GotoNextNotAnnotated()
        {
            int startIndex = 0;
            if (lstImg.SelectedIndices.Count > 0)
                startIndex = lstImg.SelectedIndices[0] + 1;
            for (int i = startIndex; i < lstImg.Items.Count; i++)
            {
                string filePath = TGMTutil.CorrectPath(m_imageDir) + lstImg.Items[i].Text;
                string txtPath = filePath.Replace(Path.GetExtension(filePath), ".txt");
                if (File.Exists(txtPath))
                {
                    string[] lines = File.ReadAllLines(txtPath);
                    if (lines.Length == 0)
                    {
                        lstImg.Items[i].Selected = true;
                        lstImg.EnsureVisible(i);
                        lstImg.Focus();
                        return;
                    }
                }
                else
                {
                    lstImg.Items[i].Selected = true;
                    lstImg.EnsureVisible(i);
                    lstImg.Focus();
                    return;
                }

            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void SearchFile()
        {
            if (txt_search.Text == "")
                return;

            if (txt_search.Text != m_lastSearch)
                m_lastSearchIndex = 0;
            m_lastSearch = txt_search.Text;
            if (m_lastSearchIndex >= lstImg.Items.Count)
                m_lastSearchIndex = 0;

            bool found = false;
            for (int i = m_lastSearchIndex; i < lstImg.Items.Count; i++)
            {
                if (lstImg.Items[i].Text.Contains(txt_search.Text))
                {
                    lstImg.Items[i].Selected = true;
                    lstImg.EnsureVisible(i);
                    found = true;
                    m_lastSearchIndex = i + 1;
                    break;
                }
            }

            if (!found)
            {
                m_lastSearchIndex = 0;
                MessageBox.Show("Not found");
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        public void MoveRect(Point mouseLocation)
        {
            Rectangle rect = GetCurrentRect();

            rect.X = mouseLocation.X - m_distanceCurrentRectToMouse.Width;
            rect.Y = mouseLocation.Y - m_distanceCurrentRectToMouse.Height;

            SetCurrentRect(rect);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        public void MoveRect(int dx, int dy)
        {
            Rectangle rect = GetCurrentRect();

            rect.X += dx;
            rect.Y += dy;

            SetCurrentRect(rect);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void ResizeRect(Point mouseLocation)
        {
            //Debug.WriteLine("ResizeRect");
            Rectangle rect = GetCurrentRect();

            switch (m_colisionState)
            {
                case Colision.Left:
                    rect.Width = m_currentRectBottomRight.X - rect.X;
                    rect.X = mouseLocation.X;
                    break;
                case Colision.TopLeft:
                    rect.Location = mouseLocation;
                    rect.Width = m_currentRectBottomRight.X - rect.X;
                    rect.Height = m_currentRectBottomRight.Y - rect.Y;
                    break;
                case Colision.Top:
                    rect.Y = mouseLocation.Y;
                    rect.Height = m_currentRectBottomRight.Y - rect.Y;
                    break;
                case Colision.TopRight:
                    rect.Width = mouseLocation.X - rect.X;
                    rect.Height = m_currentRectBottomRight.Y - rect.Y;
                    rect.Y = mouseLocation.Y;
                    break;
                case Colision.Right:
                    rect.Width = mouseLocation.X - rect.X;
                    break;
                case Colision.BotRight:
                    rect.Width = mouseLocation.X - rect.X;
                    rect.Height = mouseLocation.Y - rect.Y;
                    break;
                case Colision.Bottom:
                    rect.Height = mouseLocation.Y - rect.Y;
                    break;
                case Colision.BotLeft:
                    rect.X = mouseLocation.X;
                    rect.Width = m_currentRectBottomRight.X - rect.X;
                    rect.Height = mouseLocation.Y - rect.Y;
                    break;

            }

            SetCurrentRect(rect);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void ResizeRect(int dx, int dy)
        {
            Rectangle rect = GetCurrentRect();

            rect.Width += dx;
            rect.Height += dy;

            SetCurrentRect(rect);
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        void PrintError(string message)
        {
            lblMessage.ForeColor = Color.Red;
            lblMessage.Text = message;
            timerClear.Start();
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        void PrintSuccess(string message)
        {
            lblMessage.ForeColor = Color.Green;
            lblMessage.Text = message;
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        void PrintMessage(string message)
        {
            lblMessage.ForeColor = Color.Black;
            lblMessage.Text = message;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void CompleteEdit()
        {
            //write rect to list image
            if (lstImg.SelectedItems.Count == 0)
                return;

            lstImg.Items[lstImg.SelectedIndices[0]].ForeColor = Color.Black;
            SaveToFile();
            this.Cursor = Cursors.Default;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void SaveToFile()
        {
            if (lstImg.Items.Count == 0 || lstImg.SelectedIndices.Count == 0)
                return;

            lblMessage.Text = "Saving...";

            string content = "";
            foreach (string item in lstRect.Items)
            {
                content += item + "\n";
            }
            if (content.Length > 0)
                content = content.Substring(0, content.Length - 1);


            string txtPath = m_labelDir + Path.GetFileNameWithoutExtension(_imageName) + ".txt";
            File.WriteAllText(txtPath, content);            

            PrintSuccess("Saved");
            timerClear.Start();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void bgLoadFile_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!Directory.Exists(m_imageDir))
            {                
                return;
            }


            var allowedExtensions = new[] { ".jpg", ".png", ".bmp", ".JPG", ".PNG", ".BMP" };
            var fileList = Directory.GetFiles(m_imageDir)
                .Where(file => allowedExtensions.Any(file.ToLower().EndsWith)).ToList();


            lstImg.Items.Clear();
            List<int> listNoTxt = new List<int>();
            int index = 0;

            lstImg.BeginUpdate();


            foreach (string filePath in fileList)
            {
                string fileName = Path.GetFileName(filePath);
                lstImg.Items.Add(fileName);

                string txtPath = m_labelDir + Path.GetFileNameWithoutExtension(filePath) + ".txt";

                if (!File.Exists(txtPath))
                {
                    listNoTxt.Add(index);
                    lstImg.Items[index].ForeColor = Color.Red;
                }
                index++;
            }


            lstImg.EndUpdate();      
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void bgLoadFile_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            this.Enabled = true;
            timerLoading.Stop();
            progressBar1.Value = progressBar1.Minimum;
            lblMessage.Text = "";

            if (lstImg.Items.Count > 0)
            {                
                if (_imageIdx >= 0 && _imageIdx < lstImg.Items.Count)
                {
                    lstImg.Items[_imageIdx].Selected = true;
                    lstImg.EnsureVisible(_imageIdx);
                }
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////        

        private void lstRect_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void DeleteRect()
        {
            if (lstRect.Items.Count == 0 || _rectIdx < 0)
                return;

            
            int index = _rectIdx;
            lstRect.Items.RemoveAt(index);
            _boxes.RemoveAt(index);

            if (lstRect.Items.Count == 0)
            {
                _rectIdx = -1;
                lstImg.Items[_imageIdx].Selected = true;
                lstImg.Focus();
            }
            else
            {
                if (index > -1 & index < lstRect.Items.Count)
                {
                    lstRect.SelectedIndex = _rectIdx = index;                     
                }
                else if (index == lstRect.Items.Count)
                {
                    lstRect.SelectedIndex = _rectIdx = lstRect.Items.Count - 1;
                }
            }
            CompleteEdit();
            pictureBox1.Refresh();
            
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void GoToPrevious()
        {
            if(lstImg.SelectedIndices.Count == 0)
                return;
            int previousIndex = lstImg.SelectedIndices[0] -1;
            if(previousIndex > -1)
            {
                lstImg.Items[previousIndex].Selected = true;
                lstImg.Items[previousIndex].Focused = true;
                lstImg.EnsureVisible(previousIndex);
                _imageIdx = previousIndex;
            }
            lstImg.Focus();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void GoToNext()
        {
            if(lstImg.SelectedIndices.Count == 0)
                return;
            int nextIndex = lstImg.SelectedIndices[0] + 1;
            if (nextIndex < lstImg.Items.Count)
            {
                lstImg.Items[nextIndex].Selected = true;
                lstImg.Items[nextIndex].Focused = true;
                lstImg.EnsureVisible(nextIndex);
                _imageIdx = nextIndex;
            }
            lstImg.Focus();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void LoadImage()
        {
            if (m_imageDir == "" || m_labelDir == "" || m_classFile == "")
                return;

            if(!Directory.Exists(m_imageDir))
                return;

            lstImg.Items.Clear();
            lstRect.Items.Clear();
            _rectIdx = -1;

            this.Enabled = false;
            timerLoading.Start();
            lblMessage.Text = "Loading file...";
            

            if (!worker_loadFile.IsBusy)
            {
                worker_loadFile.RunWorkerAsync();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void LoadRects()
        {
            _rectIdx = -1;
            errorProvider1.Clear();
            if (lstImg.Items.Count == 0 || lstImg.SelectedIndices.Count == 0)
                return;

            if (string.IsNullOrEmpty(m_imageDir))
            {
                MessageBox.Show("Không tìm thấy folder");
                return;
            }


            string imgName = lstImg.SelectedItems[0].Text.ToString();
            if (imgName == _imageName)
                return;

            _imageName = imgName;


            _imagePath = m_imageDir + _imageName;
            if (!File.Exists(_imagePath))
            {
                pictureBox1.Image = null;
                return;
            }

            lstRect.Items.Clear();
            _boxes.Clear();


            m_bmp = TGMTimage.LoadBitmapWithoutLock(_imagePath);
            if(m_bmp == null)
            {
                pictureBox1.Image = null;                
                return;
            }
            pictureBox1.Image = m_bmp;
            lbl_count.Text = "Image " + (lstImg.SelectedIndices[0] + 1) + " / " + lstImg.Items.Count;


            m_aspect = (double)m_bmp.Width / (double)m_bmp.Height;



            string txtPath = m_labelDir + _imageName.Replace(Path.GetExtension(_imageName), ".txt");
            if (!File.Exists(txtPath))
                return;
            
            string[] lines = File.ReadAllLines(txtPath);

            foreach (string line in lines)
            {
                string[] lineSplit = line.Split(' ');
                //add rect to lsrect
                if (lineSplit.Length != 5)
                    continue;
                    
                Box yoloRect = new Box();
                yoloRect.classID = int.Parse(lineSplit[0]);

                double cx = double.Parse(lineSplit[1]);
                double cy = double.Parse(lineSplit[2]);

                yoloRect.center = new PointF(cx, cy);
                double w = double.Parse(lineSplit[3]);
                double h = double.Parse(lineSplit[4]);
                double x = cx - w / 2;
                double y = cy - h / 2;

                yoloRect.width = w;
                yoloRect.height = h;

                _boxes.Add(yoloRect);
                lstRect.Items.Add(line);                    
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        Colision CheckColision(Point p, Box yoloRect)
        {
            Rectangle rect = ConvertToDrawRect(yoloRect);

            int distanceLeft = Math.Abs(p.X - rect.X);
            int distanceTop = Math.Abs(p.Y - rect.Y);
            int distanceRight = Math.Abs(p.X - (rect.X + rect.Width));
            int distanceBottom = Math.Abs(p.Y - (rect.Y + rect.Height));

            double offset = ANCHOR_WIDTH / 2;

            Colision colision = Colision.None;

            if (distanceLeft <= offset && distanceTop <= offset)
            {
                colision = Colision.TopLeft;
            }
            else if (distanceTop < 3 && distanceRight < 3)
            {
                colision = Colision.TopRight;
            }
            else if (distanceBottom < 3 && distanceRight < 3)
            {
                colision = Colision.BotRight;
            }
            else if (distanceBottom < 3 && distanceLeft < 3)
            {
                colision = Colision.BotLeft;
            }
            else if (distanceTop <= offset && p.X > rect.X + rect.Width / 2 - offset && p.X < rect.X + rect.Width / 2 + offset)
            {
                colision = Colision.Top;
            }
            else if (distanceRight <= offset && p.Y > rect.Y + rect.Height / 2 - offset && p.Y < rect.Y + rect.Height / 2 + offset)
            {
                colision = Colision.Right;
            }
            else if (distanceBottom <= offset && p.X > rect.X + rect.Width / 2 - offset && p.X < rect.X + rect.Width / 2 + offset)
            {
                colision = Colision.Bottom;
            }
            else if (distanceLeft <= offset && p.Y > rect.Y + rect.Height / 2 - offset && p.Y < rect.Y + rect.Height / 2 + offset)
            {
                colision = Colision.Left;
            }
            else if ((distanceTop <= offset && p.X > rect.X && p.X < (rect.X + rect.Width)) ||
                    (distanceRight <= offset && p.Y > rect.Y && p.Y < (rect.Y + rect.Height)) ||
                    (distanceBottom <= offset && p.X > rect.X && p.X < (rect.X + rect.Width)) ||
                    (distanceLeft <= offset && p.Y > rect.Y && p.Y < (rect.Y + rect.Height)))
            {
                colision = Colision.All;
            }
            

            if(colision == Colision.None)
            {
                if(yoloRect.classID > -1 && yoloRect.classID < m_classes.Length)
                {
                    string className = m_classes[yoloRect.classID];
                    SizeF textSize = TextRenderer.MeasureText(className, myFont);

                    int x = rect.X - 1;
                    int y = rect.Y - (int)textSize.Height - 1;
                    int width = (int)textSize.Width + 2;
                    int height = (int)textSize.Height + 2;

                    Rectangle rectText = new Rectangle(x, y, width, height);

                    if (TGMTshape.IsInsideRect(p, rectText))
                        colision = Colision.All;
                }                
            }

            return colision;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        Rectangle GetCurrentRect()
        {
            if (lstRect.SelectedIndex == -1 && lstRect.Items.Count > 0)
                lstRect.SelectedIndex = 0;
            return GetRect(lstRect.SelectedIndex);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        Rectangle GetRect(int index)
        {
            return ConvertToDrawRect(_boxes[index]);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void SetCurrentRect(Rectangle rect)
        {
            int classID = _boxes[_rectIdx].classID;
            _boxes[_rectIdx] = ConvertToYoloRect(rect);
            _boxes[_rectIdx].classID = classID;
            lstRect.Items[_rectIdx] = _boxes[_rectIdx].ToString();

            pictureBox1.Refresh();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void ChangeCursor(Point p)
        {

            m_colisionState = Colision.None;
            if (p.X > pictureBox1.Width || p.Y > pictureBox1.Height)
            {
                this.Cursor = Cursors.Default;
                return;
            }

            for (int i = 0; i < lstRect.Items.Count; i++)
            {                
                m_colisionState = CheckColision(p, _boxes[i]);
                if (m_colisionState == Colision.All)
                    this.Cursor = Cursors.SizeAll;
                else if (m_colisionState == Colision.TopLeft || m_colisionState == Colision.BotRight)
                    this.Cursor = Cursors.SizeNWSE;
                else if (m_colisionState == Colision.TopRight || m_colisionState == Colision.BotLeft)
                    this.Cursor = Cursors.SizeNESW;
                else if (m_colisionState == Colision.Left || m_colisionState == Colision.Right)
                    this.Cursor = Cursors.SizeWE;
                else if (m_colisionState == Colision.Top || m_colisionState == Colision.Bottom)
                    this.Cursor = Cursors.SizeNS;
                else if (m_colisionState == Colision.NewRect)
                    this.Cursor = Cursors.Hand;
                else
                    this.Cursor = Cursors.Default;


                if (m_colisionState != Colision.None)
                {
                    if (i != lstRect.SelectedIndex)
                    {
                        this.Cursor = Cursors.SizeAll;
                    }
                    _candidateRectIdx = i;
                    return;
                }
            }
            this.Cursor = Cursors.Default;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        private void lstRect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRect.SelectedIndex < 0 || lstRect.SelectedIndex > lstRect.Items.Count)
                return;

            if (pictureBox1.Image == null)
                return;

            if (_rectIdx == lstRect.SelectedIndex)
                return;

            _rectIdx = lstRect.SelectedIndex;
            int classIdx = _boxes[_rectIdx].classID;
            if (classIdx < cb_className.Items.Count )
            {
                if(cb_className.SelectedIndex != classIdx)
                {
                    cb_className.SelectedIndex = classIdx;
                }                
            }
            else
            {
                cb_className.SelectedIndex = -1;
            }

            cb_className.Enabled = true;

            _rectIdx = lstRect.SelectedIndex;
            pictureBox1.Refresh();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        private void cb_className_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_rectIdx < 0)
                return;

            //string elements = lstRect.Items[_rectIdx].ToString();
            //int spaceIdx = elements.IndexOf(" ");

            int currentClass = _boxes[_rectIdx].classID;
            int newClass = cb_className.SelectedIndex;
            if (currentClass == newClass)
                return;

            _boxes[_rectIdx].classID = newClass;
            lstRect.Items[_rectIdx] = _boxes[_rectIdx].ToString();
            CompleteEdit();
            

            lstRect.Focus();
            pictureBox1.Refresh();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchFile();
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        private void lstImg_SelectedIndexChanged(object sender, EventArgs e)
        {
            _imageIdx = lstImg.SelectedIndices.Count > 0 ? lstImg.SelectedIndices[0] : -1;
            m_distanceCurrentRectToMouse = new Size(0, 0);
            m_currentRectBottomRight = new Point(0, 0);

            cb_className.Enabled = false;

            LoadRects();

            AdjustSize();
            TGMTregistry.GetInstance().SaveValue("imageIdx", _imageIdx);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        private void lstImg_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lstImg.SelectedIndices.Count == 0)
                return;

            int selectedIndex = lstImg.SelectedIndices[0];
            string imagePath = m_imageDir + lstImg.Items[selectedIndex].Text;
            Process.Start("explorer.exe", "/select,\"" + imagePath + "\"");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        private void lstImg_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Delete)
            {
                if(_imageIdx == -1)
                    return;
                if(_isDeleting)
                    return;
                _isDeleting = true;

                
                
                int index = _imageIdx;
                string imagePath = m_imageDir + lstImg.Items[_imageIdx].Text;
                string txtPath = m_labelDir + Path.GetFileNameWithoutExtension(imagePath) + ".txt";


                lstImg.Items.RemoveAt(lstImg.SelectedIndices[0]);
                lstRect.Items.Clear();

                File.Delete(imagePath);
                File.Delete(txtPath);

                if(lstImg.Items.Count > 0)
                {
                    if(index < lstImg.Items.Count)
                    {
                        lstImg.Items[index].Selected = true;
                        lstImg.EnsureVisible(index);
                    }
                    else
                    {
                        lstImg.Items[lstImg.Items.Count - 1].Selected = true;
                        lstImg.EnsureVisible(lstImg.Items.Count - 1);
                    }
                }
            }
            this.Cursor = Cursors.Default;
            _isDeleting = false;

            e.Handled = true;
            e.SuppressKeyPress = true;            
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Refresh();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void timerLoading_Tick(object sender, EventArgs e)
        {
            progressBar1.Value++;
            if (progressBar1.Value >= progressBar1.Maximum)
                progressBar1.Value = progressBar1.Minimum;
        }        

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_search_Click(object sender, EventArgs e)
        {
            SearchFile();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_addClass_Click(object sender, EventArgs e)
        {
            string newClass = InputBox.Show("Add new class");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void timerClear_Tick(object sender, EventArgs e)
        {
            timerClear.Stop();
            lblMessage.Text = "";
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_about_Click(object sender, EventArgs e)
        {
            new FormAbout().ShowDialog();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void AdjustSize()
        {
            if (m_bmp == null)
                return;

            m_aspect = (double)m_bmp.Width / (double)m_bmp.Height;
            double panelAspect = (double)panelPicture.Width / (double)panelPicture.Height;
            if (m_aspect > panelAspect)
            {
                pictureBox1.Width = panelPicture.Width;
                pictureBox1.Height = (int)(pictureBox1.Width / m_aspect);
            }
            else if (m_aspect < panelAspect)
            {
                pictureBox1.Height = panelPicture.Height;
                pictureBox1.Width = (int)(pictureBox1.Height * m_aspect);
            }
            m_scaleX = (double)m_bmp.Width / pictureBox1.Width;
            m_scaleY = (double)m_bmp.Height / pictureBox1.Height;

            pictureBox1.Refresh();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        Rectangle ConvertToDrawRect(Box box)
        {
            Rectangle drawRect = new Rectangle();

            int centerX = (int)(box.center.X * pictureBox1.Width);
            int centerY = (int)(box.center.Y * pictureBox1.Height);
            Point center = new Point(centerX, centerY);

            drawRect.Width = (int)(box.width * pictureBox1.Width);
            drawRect.Height = (int)(box.height * pictureBox1.Height);

            drawRect.X = (int)(centerX - drawRect.Width/ 2);
            drawRect.Y = (int)(centerY - drawRect.Height / 2);
            
            return drawRect;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        Box ConvertToYoloRect(Rectangle rect)
        {
            Box box = new Box();

            double x = rect.X * m_scaleX / m_bmp.Width;
            double y = rect.Y * m_scaleY / m_bmp.Height;
            double w = rect.Width * m_scaleX / m_bmp.Width;
            double h = rect.Height * m_scaleY / m_bmp.Height;
            double cx = x + w / 2;
            double cy = y + h / 2;

            box.center = new PointF(cx, cy);
            box.width = w;
            box.height = h;

            return box;
        }
    }
}
