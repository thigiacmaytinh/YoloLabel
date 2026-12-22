using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoloLabel
{
    public class Line
    {
        public Point p1, p2;

        public Line(Point _p1, Point _p2)
        {
            this.p1 = _p1;
            this.p2 = _p2;
        }
    }

    public class RectF
    {
        public double X, Y, Width, Height;

        public RectF(double x, double y, double width, double height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }
    }

    public class Polygon
    {
        public int classID;
        public List<PointF> pointFs;
        public string status;

        public Polygon()
        {
            pointFs = new List<PointF>();
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(classID);

            for (int i = 0; i < pointFs.Count; i++)
            {
                PointF p = pointFs[i];
                sb.Append(" " + p.X + " " + p.Y);
            }

            return sb.ToString();
        }

        public RectF GetBounding()
        {
            if (pointFs.Count == 0)
                return new RectF(0, 0, 0, 0);

            double minX = pointFs.Min(p => p.X);
            double minY = pointFs.Min(p => p.Y);
            double maxX = pointFs.Max(p => p.X);
            double maxY = pointFs.Max(p => p.Y);

            return new RectF(minX, minY, maxX - minX, maxY - minY);
        }
    }
}
