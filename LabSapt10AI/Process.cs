using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabSapt10AI
{
    public class Process
    {
        public Kernel kernel;
        public MyImage image;

        public Process(TypeOfColor col, TypeOfKernel k, string file)
        {
            image = new MyImage(file, col);
            kernel = new Kernel(k);
        }

        public double[,] ApplyKernel()
        {
            double[,] imgValues = image.GetValues();
            int width = imgValues.GetLength(0);
            int height = imgValues.GetLength(1);
            double[,] result = new double[width, height];
            int kCenterX = kernel.m / 2;
            int kCenterY = kernel.n / 2;
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    double sum = 0.0;
                    for (int m = 0; m < kernel.m; m++)
                    {
                        for (int n = 0; n < kernel.n; n++)
                        {
                            int ii = i + (m - kCenterX);
                            int jj = j + (n - kCenterY);
                            if (ii >= 0 && ii < width && jj >= 0 && jj < height)
                            {
                                sum += imgValues[ii, jj] * kernel.values[m, n];
                            }
                        }
                    }
                    result[i, j] = sum;
                }
            }
            return result;
        }
    }
}
