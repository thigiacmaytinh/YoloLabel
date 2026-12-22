using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoloLabel
{
    public class PointF
    {
        public double X, Y;
        public PointF(double x, double y) 
        { 
            X = x; 
            Y = y; 
        }
    }

    class Box
    {
        public PointF center;        
        public int classID;
        public double width;
        public double height;

        public string ToString()
        {
            return $"{classID} {center.X} {center.Y} {width} {height}";
        }
    }
}
