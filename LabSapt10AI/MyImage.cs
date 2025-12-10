using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabSapt10AI
{
    public enum TypeOfColor
    {
        Red,
        Green,
        Blue,
        Grayscale
    }
    public class MyImage
    {
        Bitmap bmp;
        TypeOfColor col;

        public MyImage(string path, TypeOfColor col)
        {
            bmp = new Bitmap(Image.FromFile(path));
            this.col = col;
        }

        public double[,] GetValues()
        {
            double[,] tor = new double[bmp.Width, bmp.Height];
            for (int i = 0; i < bmp.Width; i++) { 
                for (int j=0; j< bmp.Height; j++) {
                    Color c = bmp.GetPixel(i, j);
                    switch (col) {
                        case TypeOfColor.Red:
                            tor[i, j] = c.R ; 
                            continue;
                        case TypeOfColor.Green:
                            tor[i, j] = c.G ;
                            continue;
                        case TypeOfColor.Blue:
                            tor[i, j] = c.B ;
                            continue;
                        case TypeOfColor.Grayscale:
                            double gray = (c.R + c.G + c.B) / 3.0;
                            tor[i, j] = gray;
                            continue;
                        default:
                            tor[i, j] = 0;
                            continue;
                    }
                }
            }
            return tor;
        }
    }
}
