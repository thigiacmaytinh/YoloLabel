using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TGMTcs;

namespace YoloLabel
{
    public partial class FormSegment : Form
    {
        static FormSegment m_instance;

        bool _inited = false;
        string m_imageDir = "";
        string m_labelDir = "";
        string m_classFile = "";
        string _imagePath = "";

        double m_scaleX = 0;
        double m_scaleY = 0;
        double m_aspect = 0;

        bool _drawLabel = true;
        Polygon m_polygon = new Polygon();
        List<Polygon> m_polygons;
        Size MAX_PICTURE_BOX_SIZE = new Size(800, 600);

        float _deltaMove = 0.001f;

        Image m_bmp;

        
        Colision m_colisionPoint = Colision.None;
        Colision m_colisionLine = Colision.None;


        int ANCHOR_WIDTH = 10;
        Size mDistanceCurrentRectToMouse;

        //public string textFilePath;
        Point m_currentPoint;
        Point m_startPoint;
        bool m_isMouseDown = false;

        int m_polygonIdx = -1;
        int m_pointIdx = -1;
        int m_point1Idx = -1;
        int m_point2Idx = -1;
        int m_polygonIdxTemp = -1;
        int m_pointIdxTemp = -1;
        int m_point1IdxTemp = -1;
        int m_point2IdxTemp = -1;


        int mTotalRects = 0;
        bool m_isFirstLoading = true;
        bool _isDeleting = false;


        Font myFont;
        SolidBrush redBrush = new SolidBrush(Color.FromArgb(255, 1, 228));
        SolidBrush blueBrush = new SolidBrush(Color.FromArgb(40, 134, 255));

        string[] m_classes;
        string m_saveDir = "";
        int m_lastSearchIndex = 0;
        string m_lastSearch = "";

        bool m_isTextboxFocused = false;

        Pen pen_blue_thick = new Pen(Color.FromArgb(40, 134, 255), 2);
        Pen pen_blue_dash = new Pen(Color.FromArgb(40, 134, 255), 2);


        Brush blue_brush_soft = new SolidBrush(Color.FromArgb(100, Color.FromArgb(40, 134, 255)));        
        Brush pink_brushPoint = new SolidBrush(Color.FromArgb(100, Color.Red));
        SolidBrush whiteBrush = new SolidBrush(Color.White);

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        public FormSegment()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.KeyPreview = true;

            this.AutoScaleMode = AutoScaleMode.None;
            this.TopLevel = false;
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static FormSegment GetInstance()
        {
            if(m_instance == null)
                m_instance = new FormSegment();
            return m_instance;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormSegment_Load(object sender, EventArgs e)
        {
            m_polygons = new List<Polygon>();

            Control.CheckForIllegalCrossThreadCalls = false;
            //ANCHOR_SIZE = new Size(ANCHOR_WIDTH, ANCHOR_WIDTH);

            LoadOption();

            txt_classFile.Text = TGMTregistry.GetInstance().ReadString("txt_classFile");
            txt_imageDir.Text = TGMTutil.CorrectPath(TGMTregistry.GetInstance().ReadString("txt_imageDir"));
            txt_labelDir.Text = TGMTutil.CorrectPath(TGMTregistry.GetInstance().ReadString("txt_labelDir"));            
            chk_sameDir.Checked = TGMTregistry.GetInstance().ReadBool("chk_sameDir");

            _drawLabel = TGMTregistry.GetInstance().ReadBool("drawLabel", _drawLabel);
            chk_drawLabel.Checked = _drawLabel;
            _deltaMove = TGMTregistry.GetInstance().ReadFloat("deltaMove", _deltaMove);

            this.Text += " " + TGMTutil.GetVersion();

#if DEBUG
            this.Text += " (Debug)";
#endif
            _inited = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormSegment_SizeChanged(object sender, EventArgs e)
        {
            if(!_inited)
                return;
            AdjustSize();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormSegment_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
            {
                MovePoint(e.KeyCode);
            }
        }        

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormSegment_KeyDown(object sender, KeyEventArgs e)
        {
            if (m_isTextboxFocused)
                return;

            if (e.KeyCode == Keys.Tab)
            {
                if (lstPolygon.Items.Count > 0)
                {
                    lstPolygon.SelectedIndex = 0;
                }
                if (lstImg.Items.Count > 0)
                {
                    lstImg.EnsureVisible(0);
                }
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                CompleteEdit();
            }
            else if (e.KeyCode == Keys.Space)
            {
                if (lstPolygon.Items.Count >= 1)
                {
                    lstPolygon.SelectedIndex = 0;
                }
            }
            else if (e.KeyCode == Keys.Enter)
            {
                CompleteEdit();
                GoToNext();
            }
            else if ((e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9))
            {
                if (lstPolygon.SelectedIndex > -1)
                {
                    int newClass = (int)e.KeyCode - 48;
                    if (newClass < cb_classes.Items.Count && newClass != cb_classes.SelectedIndex)
                    {
                        cb_classes.SelectedIndex = newClass;
                    }
                }
            }
            else if ((e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9))
            {
                if (lstPolygon.SelectedIndex > -1)
                {
                    int newClass = (int)e.KeyCode - 96;
                    if (newClass < cb_classes.Items.Count)
                    {
                        cb_classes.SelectedIndex = newClass;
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
            else if (e.KeyCode == Keys.Q)
            {
                GotoLastNotAnnotated();
            }
            else if (e.KeyCode == Keys.E)
            {
                GotoNextNotAnnotated();
            }
            else if (e.KeyCode == Keys.F)
            {
                if (e.Control)
                {
                    SearchFile();
                }
            }
            
            else
            {
                e.Handled = false;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void menu_crop_Click(object sender, EventArgs e)
        {
            new FormCrop().ShowDialog();            
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_imageDir_TextChanged(object sender, EventArgs e)
        {
            if (txt_imageDir.Text == "")
                return;

            m_imageDir = TGMTutil.CorrectPath(txt_imageDir.Text);
            if(chk_sameDir.Checked)
            {
                txt_labelDir.Text = txt_imageDir.Text;
            }
            LoadImages();

            TGMTregistry.GetInstance().SaveValue("txt_imageDir", txt_imageDir.Text);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_labelDir_TextChanged(object sender, EventArgs e)
        {
            if (txt_labelDir.Text == "")
                return;

            m_labelDir = TGMTutil.CorrectPath(txt_labelDir.Text);
            LoadImages();

            TGMTregistry.GetInstance().SaveValue("txt_labelDir", txt_labelDir.Text);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void lstImg_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string filePath = m_imageDir + lstImg.SelectedItems[0].Text;
            if (!File.Exists(filePath))
                return;

            Process.Start("explorer.exe", "/select,\"" + filePath + "\"");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_classFile_TextChanged(object sender, EventArgs e)
        {
            if (txt_classFile.Text == "")
                return;

            m_classFile = txt_classFile.Text;
            LoadClasses();

            if(lstImg.Items.Count == 0)
            {
                LoadImages();
            }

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

        private void chk_drawLabel_Click(object sender, EventArgs e)
        {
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
            if(_imagePath != "")
            {
                Clipboard.SetText(_imagePath);
                PrintSuccess("Image path copied to clipboard");
            }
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
            cb_classes.Items.Clear();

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
                    cb_classes.Items.Add($"{i}   {m_classes[i]}");
                }
            }
            else
            {
                m_classes = new string[]{ "person", "bicycle", "car", "motorcycle", "airplane", "bus", "train",
                    "truck", "boat", "traffic light", "fire hydrant", "stop sign", "parking meter", "bench", "bird",
                    "cat", "dog", "horse", "sheep", "cow", "elephant", "bear", "zebra", "giraffe", "backpack", "umbrella",
                    "handbag", "tie", "suitcase", "frisbee", "skis", "snowboard", "sports ball", "kite", "baseball bat",
                    "baseball glove", "skateboard", "surfboard", "tennis racket", "bottle", "wine glass", "cup", "fork",
                    "knife", "spoon", "bowl", "banana", "apple", "sandwich", "orange", "broccoli", "carrot", "hot dog",
                    "pizza", "donut", "cake", "chair", "couch", "potted plant", "bed", "dining table", "toilet", "tv",
                    "laptop", "mouse", "remote", "keyboard", "cell phone", "microwave", "oven", "toaster", "sink",
                    "refrigerator", "book", "clock", "vase", "scissors", "teddy bear", "hair drier", "toothbrush" };
                cb_classes.Items.AddRange(m_classes);

                File.WriteAllLines(m_classFile, m_classes);
            }
            if(cb_classes.Items.Count > 0)
                cb_classes.SelectedIndex = 0;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_deletePoint_Click(object sender, EventArgs e)
        {
            if (lstPoint.SelectedIndex == -1)
                return;

            int index = lstPoint.SelectedIndex;
            m_polygon.pointFs.RemoveAt(index);
            m_polygons[m_polygonIdx] = m_polygon;
            lstPolygon.Items[m_polygonIdx] = m_polygon.ToString();

            if(index >= lstPoint.Items.Count - 1)
                index = lstPoint.Items.Count - 2;

            if (lstPoint.Items.Count > 0)
                lstPoint.SelectedIndex = index;

            ShowPoints();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_x_ValueChanged(object sender, EventArgs e)
        {
            //if (m_pointIdx == -1)
            //    return;
            
            //Point drawPoint = new Point((int)txt_x.Value, (int)txt_y.Value);
            //PointF realPoint = ConvertToRealPoint(drawPoint);
            //m_polygon.pointFs[m_pointIdx] = realPoint;
            //m_polygons[m_polygonIdx] = m_polygon;
            //pictureBox1.Refresh();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_y_ValueChanged(object sender, EventArgs e)
        {
            //if (m_pointIdx == -1)
            //    return;

            //Point drawPoint = new Point((int)txt_x.Value, (int)txt_y.Value);
            //PointF realPoint = ConvertToRealPoint(drawPoint);
            //m_polygon.pointFs[m_pointIdx] = realPoint;
            //m_polygons[m_polygonIdx] = m_polygon;
            //pictureBox1.Refresh();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void lstPoint_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_pointIdx = lstPoint.SelectedIndex;
            PointF realPoint = m_polygon.pointFs[m_pointIdx];
            Point drawPoint = ConvertToDrawPoint(realPoint);
            txt_x.Value = drawPoint.X;
            txt_y.Value = drawPoint.Y;

            pictureBox1.Refresh();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            //draw new rect
            if (m_isMouseDown)
            {
                if (m_colisionPoint == Colision.None)
                {
                    int w = m_currentPoint.X - m_startPoint.X;
                    int h = m_currentPoint.Y - m_startPoint.Y;
                    if (w > 0 && h > 0)
                    {
                        e.Graphics.DrawRectangle(Pens.Blue, m_startPoint.X, m_startPoint.Y, w, h);
                    }
                }
            }
            //else
            //{
            //    e.Graphics.DrawLine(Pens.Black, new Point(0, m_currentPoint.Y), new Point(pictureBox1.Width - 1, m_currentPoint.Y));
            //    e.Graphics.DrawLine(Pens.Black, new Point(m_currentPoint.X, 0), new Point(m_currentPoint.X, pictureBox1.Height - 1));
            //}


            int offset = ANCHOR_WIDTH / 2;
            for (int i = 0; i < m_polygons.Count; i++)
            {
                Polygon po = m_polygons[i];
                int classID = po.classID;

                string className = "Unknown";
                if (classID > -1 && classID < cb_classes.Items.Count)
                    className = m_classes[classID];

                

                if (po.pointFs == null)
                    continue;


                if (i == m_polygonIdx)
                {
                    List<Point> drawPoints = ConvertToDrawPoint(po.pointFs);

                    

                    if (m_polygon != null)
                    {
                        if (m_polygon.status == Status.Editing)
                        {
                            for (int j = 0; j < drawPoints.Count - 1; j++)
                            {
                                Point p1 = drawPoints[j];
                                Point p2 = drawPoints[j + 1];
                                e.Graphics.DrawLine(pen_blue_dash, p1, p2);
                            }
                            Point drawPoint = ConvertToDrawPoint(m_polygon.pointFs[m_polygon.pointFs.Count - 1]);
                            e.Graphics.DrawLine(pen_blue_dash, drawPoint, m_currentPoint);
                        }
                        else
                        {
                            if(drawPoints.Count > 1)
                            {
                                e.Graphics.DrawPolygon(pen_blue_thick, drawPoints.ToArray());
                            }                                
                        }
                    }

                    if (drawPoints.Count > 2)
                    {
                        e.Graphics.FillPolygon(pink_brushPoint, drawPoints.ToArray());
                    }

                    for (int j = 0; j < drawPoints.Count; j++)
                    {
                        Point point = drawPoints[j];

                        e.Graphics.FillEllipse(j == m_pointIdx ? pink_brushPoint : blueBrush,
                            point.X - ANCHOR_WIDTH / 2, point.Y - ANCHOR_WIDTH / 2, ANCHOR_WIDTH, ANCHOR_WIDTH);

                    }

                    if (_drawLabel && drawPoints.Count > 0)
                    {
                        SizeF textSize = e.Graphics.MeasureString(className, myFont);
                        e.Graphics.FillRectangle(redBrush, drawPoints[0].X - 1, drawPoints[0].Y - textSize.Height, textSize.Width + 2, textSize.Height);
                        e.Graphics.DrawString(className, myFont, whiteBrush, drawPoints[0].X, drawPoints[0].Y - textSize.Height);
                    }                    
                }
                else
                {
                    List<Point> drawPoints = ConvertToDrawPoint(po.pointFs);
                    if (drawPoints.Count == 0)
                        continue;

                    if (drawPoints.Count > 2)
                    {
                        e.Graphics.DrawPolygon(pen_blue_thick, drawPoints.ToArray());
                        e.Graphics.FillPolygon(blue_brush_soft, drawPoints.ToArray());
                    }                    

                    for (int j = 0; j < drawPoints.Count; j++)
                    {
                        Point point = drawPoints[j];

                        e.Graphics.FillEllipse(blueBrush, point.X - ANCHOR_WIDTH / 2, point.Y - ANCHOR_WIDTH /2, ANCHOR_WIDTH, ANCHOR_WIDTH);
                    }

                    if (_drawLabel && drawPoints.Count > 0)
                    {
                        SizeF textSize = e.Graphics.MeasureString(className, myFont);
                        e.Graphics.FillRectangle(redBrush, drawPoints[0].X - 1, drawPoints[0].Y - textSize.Height, textSize.Width + 2, textSize.Height);
                        e.Graphics.DrawString(className, myFont, whiteBrush, drawPoints[0].X, drawPoints[0].Y - textSize.Height);
                    }
                }
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (pictureBox1.Image == null || m_classes == null || m_classes.Length == 0)
                return;

            timer1.Start();
            m_startPoint = e.Location;
            m_isMouseDown = true;
            //if (lstPolygon.SelectedIndex > -1)
            //{
            //    Point point = GetCurrentPoint();
            //    mDistanceCurrentRectToMouse = new Size(e.Location.X - point.X, e.Location.Y - point.Y);
            //    //mCurrentRectBottomRight = new Point(rect.X + rect.Width, rect.Y + rect.Height);
            //}

            if (m_colisionPoint == Colision.All || m_colisionLine == Colision.All)
            {
                m_pointIdx = m_pointIdxTemp;
                m_polygonIdx = m_polygonIdxTemp;
                if(m_polygonIdx >= 0 && m_polygonIdx < m_polygons.Count)
                {
                    m_polygon = m_polygons[m_polygonIdx];
                }
                

                lstPolygon.SelectedIndex = m_polygonIdx;
                

                ShowPoints();
                lstPoint.SelectedIndex = m_pointIdx;

                if (m_colisionLine == Colision.All)
                {
                    m_point1Idx = m_point1IdxTemp;
                    m_point2Idx = m_point2IdxTemp;
                }
            }
            else
            {
                if(this.Cursor == Cursors.Hand)
                {
                    Point firstPoint = ConvertToDrawPoint(m_polygon.pointFs[0]);
                    if (Util.Distance(m_currentPoint, firstPoint) < ANCHOR_WIDTH) //complete polygon
                    {
                        this.Cursor = Cursors.SizeAll;
                        m_polygon.status = Status.Complete;
                        m_polygons[m_polygonIdx] = m_polygon;
                        lstPolygon.Items[m_polygonIdx] = m_polygon.ToString();
                        CompleteEdit();
                    }
                }
                else
                {
                    m_polygonIdx = -1;
                    m_pointIdx = -1;
                }
                
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (pictureBox1.Image == null || m_classes == null || m_classes.Length == 0)
                return;

            timer1.Stop();

            m_currentPoint = Clamp(e.Location, new Point(0, 0), new Point(pictureBox1.Width, pictureBox1.Height));
            m_isMouseDown = false;
            //draw new rect
            if (m_colisionPoint == Colision.None)
            {
                int x = m_startPoint.X;
                int y = m_startPoint.Y;
                int w = Math.Abs(m_currentPoint.X - m_startPoint.X);
                int h = Math.Abs(m_currentPoint.Y - m_startPoint.Y);
                int cx = x + w / 2;
                int cy = y + h / 2;

                if (w <= 1 || h <= 1)
                {
                    return;
                }


                //if ((chkMinSize.Checked && Convert.ToInt32(w * g_scaleX) > numMinWidth.Value && Convert.ToInt32(h * g_scaleY) > numMinHeight.Value)
                //    || !chkMinSize.Checked)
                //{
                //mRects.Add(new Rectangle(x, y, w, h));

                Polygon po = new Polygon();
                po.classID = cb_classes.SelectedIndex;
                Point topLeft = new Point(x, y);
                Point topRight = new Point(x + w, y);
                Point bottomRight = new Point(x + w, y + h);
                Point bottomLeft = new Point(x, y + h);

                po.pointFs.Add(ConvertToRealPoint(topLeft));
                po.pointFs.Add(ConvertToRealPoint(topRight));
                po.pointFs.Add(ConvertToRealPoint(bottomRight));
                po.pointFs.Add(ConvertToRealPoint(bottomLeft));


                m_polygons.Add(po);

                lstPolygon.Items.Add(po.ToString());
                lstPolygon.SelectedIndex = lstPolygon.Items.Count - 1;
                //}
                CompleteEdit();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (pictureBox1.Image == null)
                return;

            m_currentPoint = Clamp(e.Location, new Point(0, 0), new Point(pictureBox1.Width, pictureBox1.Height));
            int dx = m_currentPoint.X - m_startPoint.X;
            int dy = m_currentPoint.Y - m_startPoint.Y;


            if (m_isMouseDown)
            {
                if (m_colisionPoint == Colision.All && m_pointIdx != -1)
                {
                    MovePoint(m_currentPoint);
                }
            }
            else //not mouse down
            {
                if(this.Cursor == Cursors.Hand)
                {
                    
                }
                else
                {
                    ChangeCursor(e.Location);
                }

                pictureBox1.Refresh();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (this.Cursor == Cursors.SizeAll)
            {
                m_polygonIdx = m_polygonIdxTemp;
                m_pointIdx = m_pointIdxTemp;

                m_polygon = m_polygons[m_polygonIdx];
            }
            else if(this.Cursor == Cursors.Hand)
            {
                Point newPoint = e.Location;
                m_polygon.pointFs.Add(ConvertToRealPoint(newPoint));
                m_polygons[m_polygonIdx] = m_polygon;

                m_pointIdx += 1;                
                ShowPoints();
            }
            else
            {
                //m_polygonIdx = -1;
                //m_pointIdx = -1;
                //m_polygon = null;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void pictureBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (this.Cursor == Cursors.Default)
            {
                Point newPoint = e.Location;
                m_polygon = new Polygon();
                m_polygon.status = Status.Editing;
                m_polygon.pointFs.Add(ConvertToRealPoint(newPoint));
                m_polygon.classID = cb_classes.SelectedIndex;
                m_polygons.Add(m_polygon);
                lstPolygon.Items.Add(m_polygon.ToString());
                m_polygonIdx = m_polygons.Count - 1;
                lstPolygon.SelectedIndex = m_polygonIdx;

                m_pointIdx = 0;              
                ShowPoints();
                
                lstPoint.SelectedIndex = m_pointIdx;
                this.Cursor = Cursors.Hand;
            }
            else if (this.Cursor == Cursors.Cross)
            {
                Point newPoint = e.Location;
                m_polygon.pointFs.Insert(m_point1Idx + 1, ConvertToRealPoint(newPoint));
                m_polygons[m_polygonIdx] = m_polygon;
                lstPolygon.Items[m_polygonIdx] = m_polygon.ToString();
                m_pointIdx = m_point1Idx + 1;

                if (lstPoint.Items.Count == 0)
                {
                    ShowPoints();
                }
                lstPoint.SelectedIndex = m_pointIdx;
            }
            else
            {
                m_polygonIdx = -1;
                m_pointIdx = -1;
                m_polygon = null;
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

        public void MovePoint(Point mouseLocation)
        {
            Point point = GetCurrentPoint();

            point.X = mouseLocation.X - mDistanceCurrentRectToMouse.Width;
            point.Y = mouseLocation.Y - mDistanceCurrentRectToMouse.Height;

            SetCurrentPoint(point);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        public void MovePoint(int dx, int dy)
        {
            Point point = GetCurrentPoint();

            point.X += dx;
            point.Y += dy;

            SetCurrentPoint(point);
        }      

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        Point Clamp(Point p, Point min, Point max)
        {
            if (p.X > max.X)
            {
                p.X = max.X;
            }
            else if (p.X < min.X)
            {
                p.X = min.X;
            }

            if (p.Y > max.Y)
            {
                p.Y = max.Y;
            }
            else if (p.Y < min.Y)
            {
                p.Y = min.Y;
            }
            return p;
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

        //write list image to file
        void SaveToFile()
        {
            TGMTregistry.GetInstance().SaveValue("imageIdx", lstImg.SelectedIndices[0]);

            lblMessage.Text = "Saving...";

            string content = "";
            foreach (string item in lstPolygon.Items)
            {
                content += item + "\n";
            }
            if (content.Length > 0)
                content = content.Substring(0, content.Length - 1);


            string txtPath = m_labelDir + Path.GetFileNameWithoutExtension(_imagePath) + ".txt";
            File.WriteAllText(txtPath, content);
            

            PrintSuccess("Saved");
            timerClear.Start();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void bgLoadFile_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!Directory.Exists(m_imageDir))
            {
                //MessageBox.Show("Không tìm thấy folder:" + m_imageDir);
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

            if (m_isFirstLoading && lstImg.Items.Count > 0)
            {
                int imageIdx = TGMTregistry.GetInstance().ReadInt("imageIdx");
                if (imageIdx >= 0 && imageIdx <= lstImg.Items.Count)
                {
                    lstImg.Items[imageIdx].Selected = true;
                    lstImg.EnsureVisible(imageIdx);
                }
                m_isFirstLoading = false;
            }
        }        

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void lstRect_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                e.Handled = true;
            }
            else if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
            {
                e.Handled = true;
                //e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Delete)
            {
                if (lstPolygon.Items.Count > 0 && lstPolygon.SelectedIndex > -1)
                {
                    int index = lstPolygon.SelectedIndex;
                    lstPolygon.Items.RemoveAt(index);
                    m_polygons.RemoveAt(index);

                    if (index > -1 & index < lstPolygon.Items.Count)
                    {
                        lstPolygon.SelectedIndex = index;
                    }
                    else if (index == lstPolygon.Items.Count)
                    {
                        lstPolygon.SelectedIndex = lstPolygon.Items.Count - 1;
                    }
                    m_polygonIdx = lstPolygon.SelectedIndex;
                    CompleteEdit();
                    pictureBox1.Refresh();
                }

                this.Cursor = Cursors.Default;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                CompleteEdit();
                lstPolygon.SelectedIndex = -1;
                if (lstImg.SelectedIndices.Count > 0)
                {
                    int nextIndex = lstImg.SelectedIndices[0] + 1;
                    if (nextIndex < lstImg.Items.Count)
                    {
                        lstImg.Items[nextIndex].Selected = true;
                        lstImg.EnsureVisible(nextIndex);
                    }
                    lstImg.Focus();
                    e.Handled = true;
                }
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_openFolder_Click(object sender, EventArgs e)
        {
            OpenFileDialog folderBrowser = new OpenFileDialog();
            folderBrowser.ValidateNames = false;
            folderBrowser.CheckFileExists = false;
            folderBrowser.CheckPathExists = true;
            // Always default to Folder Selection.
            folderBrowser.FileName = "Select folder contain image";
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                string folderPath = Path.GetDirectoryName(folderBrowser.FileName);
                m_imageDir = TGMTutil.CorrectPath(folderPath);

                if (m_imageDir.Contains(" "))
                {
                    MessageBox.Show("Folder không được có khoảng trắng hay ký tự đặc biệt");
                    return;
                }


                if (!Directory.Exists(m_imageDir))
                {
                    MessageBox.Show("Folder không tồn tại");
                    return;
                }
                LoadImages();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void LoadImages()
        {
            if (m_imageDir == "")
                return;

            lstImg.Items.Clear();
            lstPolygon.Items.Clear();
            m_polygonIdx = -1;
            this.Enabled = false;
            timerLoading.Start();
            lblMessage.Text = "Loading file...";



            string recentDir = TGMTregistry.GetInstance().ReadString("recentDir");
            if (recentDir == "")
            {
                recentDir += m_imageDir;
            }                
            else
            {
                if (!recentDir.Contains(m_imageDir))
                    recentDir += ";" + m_imageDir;
            }


            TGMTregistry.GetInstance().SaveValue("recentDir", recentDir);


            if (!bgLoadFile.IsBusy)
            {
                bgLoadFile.RunWorkerAsync();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void LoadImage()
        {
            errorProvider1.Clear();
            if (lstImg.Items.Count == 0 || lstImg.SelectedIndices.Count == 0)
                return;

            if (string.IsNullOrEmpty(m_imageDir))
            {
                MessageBox.Show("Không tìm thấy folder");
                return;
            }


            string imgName = lstImg.SelectedItems[0].Text.ToString();
            if (imgName == _imagePath)
                return;



            _imagePath = m_imageDir + imgName;
            if (!File.Exists(_imagePath))
            {
                //ErrorProvider1.SetError(lblLstImg, "Image selected not exist");
                pictureBox1.Image = null;
                return;
            }




            //clear
            lstPolygon.Items.Clear();
            m_polygons.Clear();
            m_polygon = null;
            m_polygonIdx = -1;

            m_bmp = TGMTimage.LoadBitmapWithoutLock(_imagePath);
            pictureBox1.Image = m_bmp;
            PrintMessage("Image " + (lstImg.SelectedIndices[0] + 1) + " / " + lstImg.Items.Count);


            m_aspect = (double)m_bmp.Width / (double)m_bmp.Height;

            //resize
            //if (m_aspect > 4.0 / 3.0)
            //{
            //    pictureBox1.Width = MAX_PICTURE_BOX_SIZE.Width;
            //    pictureBox1.Height = (int)(MAX_PICTURE_BOX_SIZE.Width / m_aspect);
            //}
            //else if (m_aspect < 4.0 / 3.0)
            //{
            //    pictureBox1.Height = MAX_PICTURE_BOX_SIZE.Height;
            //    pictureBox1.Width = (int)(MAX_PICTURE_BOX_SIZE.Height * m_aspect);
            //}
            //m_scaleX = (double)m_bmp.Width / pictureBox1.Width;
            //m_scaleY = (double)m_bmp.Height / pictureBox1.Height;

            string txtPath = _imagePath.Replace(Path.GetExtension(_imagePath), ".txt");

            if (File.Exists(txtPath))
            {
                string[] lines = File.ReadAllLines(txtPath);

                m_polygons.Clear();
                //m_scaledPolygons.Clear();

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (line == "")
                        continue;

                    string[] lineSplit = line.Split(' ');

                    //add polygon with real data
                    Polygon po =  LoadPolygon(lineSplit, true);
                    m_polygons.Add(po);
                    
                    //add polygon multiple with scale ratio
                    //Polygon scaledPo = LoadPolygon(lineSplit, true);
                    //m_scaledPolygons.Add(scaledPo);


                    lstPolygon.Items.Add(line);   
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////

        Polygon LoadPolygon(string[] lineSplit, bool multipleScale)
        {
            Polygon po = new Polygon();

            if (lineSplit.Length <= 5)
                return po;

            double scaleX = 1;
            double scaleY = 1;
            double width = 1;
            double height = 1;

            if (multipleScale)
            {
                scaleX = m_scaleX;
                scaleY = m_scaleY;
                width = m_bmp.Width;
                height = m_bmp.Height;
            }

            int classID = int.Parse(lineSplit[0]);



            po.classID = classID;
            po.status = Status.Complete;

            for (int i = 1; i < lineSplit.Length; i += 2)
            {
                PointF pf = new PointF();
                pf.X = double.Parse(lineSplit[i]);
                pf.Y = double.Parse(lineSplit[i + 1]);
                po.pointFs.Add(pf);
            }

            return po;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        Colision CheckColision(Point cursor, Point drawPoint)
        {
            double deltaX = cursor.X - drawPoint.X;
            double deltaY = cursor.Y - drawPoint.Y;

            double distance = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
            double offset = ANCHOR_WIDTH / 2;

            if (distance <= offset)            
                return Colision.All;           
            
            
            return Colision.None;            
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        Point GetCurrentPoint()
        {
            if (m_pointIdx == -1 && lstPoint.Items.Count > 0)
                lstPoint.SelectedIndex = 0;

            PointF pointF = m_polygon.pointFs[m_pointIdx];
            return ConvertToDrawPoint(pointF);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void SetCurrentPoint(Point point)
        {
            //m_polygon.points[lstPoint.SelectedIndex] = point;
            m_polygon.pointFs[m_pointIdx] = ConvertToRealPoint(point);

            lstPolygon.Items[m_polygonIdx] = m_polygon.ToString();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void ChangeCursor(Point p)
        {
            if (lstPolygon.Items.Count == 0)
            {
                m_colisionPoint = Colision.None;
                m_colisionLine = Colision.None;
                return;   
            }
            //if(lstPolygon.SelectedIndex < 0)
            //{
            //    m_colision = Colision.None;
            //    return;
            //}
                

            if (p.X > pictureBox1.Width || p.Y > pictureBox1.Height)
            {
                this.Cursor = Cursors.Default;
                return;
            }



            m_colisionPoint = Colision.None; 
            m_colisionLine = Colision.None;
            //m_pointIdx = -1;
            //m_point1Idx = -1;
            //m_point2Idx = -1;
            //m_polygon = null;

            for (int i = 0; i < m_polygons.Count; i++)
            {
                Polygon po = m_polygons[i];

                List<Point> drawPoints = ConvertToDrawPoint(po.pointFs);


                for (int j = 0; j < drawPoints.Count; j++)
                {
                    m_colisionPoint = CheckColision(p, drawPoints[j]);
                    if (m_colisionPoint == Colision.All)
                    {
                        m_polygonIdxTemp = i;
                        m_pointIdxTemp = j;
                        this.Cursor = Cursors.SizeAll;
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                    }
                        


                    if (m_colisionPoint != Colision.None)
                    {
                        m_colisionLine = Colision.None;
                        return;
                    }
                }
            }


            //check colision with line
            
            for (int i = 0; i < m_polygons.Count; i++)
            {
                Polygon po = m_polygons[i];

                List<Point> drawPoints = ConvertToDrawPoint(po.pointFs);


                for (int j = 0; j < drawPoints.Count; j++)
                {
                    Point p1 = drawPoints[j];
                    Point p2 = drawPoints[j == drawPoints.Count - 1 ? 0 : j + 1]; 
                    Line line = new Line(p1, p2);

                    m_colisionLine = Util.CheckColision(p, line);
                    if (m_colisionLine == Colision.All)
                    {
                        m_polygonIdxTemp = i;
                        m_pointIdxTemp = j;

                        this.Cursor = Cursors.Cross;
                        m_point1IdxTemp = j;
                        m_point2IdxTemp = j + 1;
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                    }

                    if (m_colisionLine != Colision.None)
                    {
                        return;
                    }
                }
            }


            this.Cursor = Cursors.Default;
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void lstPolygon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPolygon.SelectedIndex < 0 || lstPolygon.SelectedIndex > lstPolygon.Items.Count)
                return;

            if (pictureBox1.Image == null)
                return;

            m_polygonIdx = lstPolygon.SelectedIndex;
            m_polygon = m_polygons[lstPolygon.SelectedIndex];
            if (m_polygon.classID < cb_classes.Items.Count)
            {
                cb_classes.SelectedIndex = m_polygon.classID;
            }

            ShowPoints();

            pictureBox1.Refresh();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void cb_classes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPolygon.SelectedIndex < 0)
                return;
           

            int currentClass = m_polygon.classID;
            int newClass = cb_classes.SelectedIndex;
            if (currentClass != newClass)
            {
                m_polygon.classID = newClass;
                m_polygons[lstPolygon.SelectedIndex] = m_polygon;

                lstPolygon.Items[lstPolygon.SelectedIndex] = m_polygon.ToString();
                CompleteEdit();
            }

            pictureBox1.Refresh();
            lstPolygon.Focus();            
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void lstImg_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (lstImg.SelectedIndices.Count == 0)
                return;
            int selectedIndex = lstImg.SelectedIndices[0];

            LoadImage();
            AdjustSize();

            TGMTregistry.GetInstance().SaveValue("imageIdx", selectedIndex);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void lstImg_KeyDown(object sender, KeyEventArgs e)
        {
            int selectedIndex = lstImg.SelectedIndices[0];
            if (e.KeyCode == Keys.Delete)
            {
                if(_isDeleting)
                    return;
                _isDeleting = true;

                if (lstImg.SelectedIndices.Count > 0 && lstPolygon.SelectedIndex == -1)
                {
                    int index = lstImg.SelectedIndices[0];
                    string imagePath = m_imageDir + lstImg.Items[index].Text;
                    string txtPath = m_labelDir + Path.GetFileNameWithoutExtension(imagePath) + ".txt";


                    lstImg.Items.RemoveAt(lstImg.SelectedIndices[0]);
                    lstPolygon.Items.Clear();

                    TGMTfile.MoveFileToRecycleBin(imagePath);
                    TGMTfile.MoveFileToRecycleBin(txtPath);

                    if (index < lstImg.Items.Count)
                    {
                        lstImg.Items[index].Selected = true;
                    }
                    else
                    {
                        lstImg.Items[lstImg.Items.Count - 1].Selected = true;
                    }
                }
                this.Cursor = Cursors.Default;

                _isDeleting = false;
            }
            else if (e.KeyCode == Keys.Back)
            {
                // delete all selected images
                if (lstImg.SelectedIndices.Count > 0)
                {
                    List<int> selectedIndices = new List<int>();
                    foreach (int idx in lstImg.SelectedIndices)
                    {
                        selectedIndices.Add(idx);
                    }
                    selectedIndices.Sort();
                    selectedIndices.Reverse(); // to delete from last to first
                    foreach (int index in selectedIndices)
                    {
                        string imagePath = m_imageDir + lstImg.Items[index].Text;
                        string txtPath = m_labelDir + Path.GetFileNameWithoutExtension(imagePath) + ".txt";
                        lstImg.Items.RemoveAt(index);
                        lstPolygon.Items.Clear();
                        TGMTfile.MoveFileToRecycleBin(imagePath);
                        TGMTfile.MoveFileToRecycleBin(txtPath);
                    }
                    if (selectedIndices[0] < lstImg.Items.Count)
                    {
                        lstImg.Items[selectedIndices[0]].Selected = true;
                    }
                    else if (lstImg.Items.Count > 0)
                    {
                        lstImg.Items[lstImg.Items.Count - 1].Selected = true;
                    }
                }
            }
            else if (e.KeyCode == Keys.Up)
            {
                if (lstPolygon.SelectedIndex > -1)
                {
                    e.Handled = true;
                    return;
                }
                return;
            }
            else if (e.KeyCode == Keys.Down)
            {
                if (lstPolygon.SelectedIndex > -1)
                {
                    e.Handled = true;
                    return;
                }
                return;
            }
            else
            {
                e.Handled = true;
                //e.SuppressKeyPress = true;
            }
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

        private void txt_search_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                SearchFile();
            }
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

        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void ShowPoints()
        {
            lstPoint.Items.Clear();

            for(int i=0; i<m_polygon.pointFs.Count; i++)
            {
                PointF pointF = m_polygon.pointFs[i];
                Point point = ConvertToDrawPoint(pointF);

                lstPoint.Items.Add($"{point.X} {point.Y}");
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        List<Point> ConvertToDrawPoint(List<PointF> pointFs)
        {
            List <Point> points = new List<Point>();
            for(int i=0; i<pointFs.Count; i++)
            {
                PointF pointF = pointFs[i];
                Point point = new Point();
                point.X = (int)(pointF.X * m_bmp.Width / m_scaleX);
                point.Y = (int)(pointF.Y * m_bmp.Height / m_scaleY);

                points.Add(point);
            }

            return points;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        Point ConvertToDrawPoint(PointF pointF)
        {
            Point p = new Point();
            p.X = (int)(pointF.X * m_bmp.Width / m_scaleX);
            p.Y = (int)(pointF.Y * m_bmp.Height / m_scaleY);

            return p;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        List<PointF> ConvertToRealPoint(List<Point> points)
        {

            List<PointF> pointfs = new List<PointF>();
            for (int i = 0; i < points.Count; i++)
            {
                Point p = points[i];
                PointF pf = new PointF();

                pf.X = (float)((double)p.X / m_bmp.Width * m_scaleX);
                pf.Y = (float)((double)p.Y / m_bmp.Height * m_scaleY);


                pointfs.Add(pf);
            }

            return pointfs;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        PointF ConvertToRealPoint(Point point)
        {
            PointF pf = new PointF();

            pf.X = (double)point.X / m_bmp.Width * m_scaleX;
            pf.Y = (double)point.Y / m_bmp.Height * m_scaleY;

            return pf;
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
                lstImg.EnsureVisible(nextIndex);
            }
            lstImg.Focus();
        }

        private void btn_up_Click(object sender, EventArgs e)
        {
            MovePoint(Keys.Up);
        }

        private void btn_down_Click(object sender, EventArgs e)
        {
            MovePoint(Keys.Down);
        }

        private void btn_left_Click(object sender, EventArgs e)
        {
            MovePoint(Keys.Left);
        }

        private void btn_right_Click(object sender, EventArgs e)
        {
            MovePoint(Keys.Right);
        }

        void MovePoint(Keys key)
        {
            if (m_polygonIdx == -1 || m_pointIdx == -1 || m_polygons.Count == 0 || m_polygon == null || m_polygon.pointFs.Count == 0)
                return;

            if (key == Keys.Up || key == Keys.Down || key == Keys.Left || key == Keys.Right)
            {

                m_polygon = m_polygons[m_polygonIdx];
                if (key == Keys.Up)
                {
                    m_polygon.pointFs[m_pointIdx].Y -= _deltaMove;
                }
                else if (key == Keys.Down)
                {
                    m_polygon.pointFs[m_pointIdx].Y += _deltaMove;
                }
                else if (key == Keys.Left)
                {
                    m_polygon.pointFs[m_pointIdx].X -= _deltaMove;
                }
                else if (key == Keys.Right)
                {
                    m_polygon.pointFs[m_pointIdx].X += _deltaMove;
                }

                m_polygons[m_polygonIdx] = m_polygon;
                lstPolygon.Items[m_polygonIdx] = m_polygon.ToString();
                pictureBox1.Refresh();
            }
        }
    }
}

