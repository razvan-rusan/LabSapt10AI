using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabSapt10AI
{
    public enum TypeOfKernel { 
        SobelX,
        SobelY,
        GaussianBlur,
        PerlinNoise,
        Random3x3,
        Random5x5
    }
    public class Kernel // m x n
    {
        public double[,] values;
        public static Random random = new Random();
        public int n { get { return values.GetLength(0); } }
        public int m { get { return values.GetLength(1); } }
        public Kernel(TypeOfKernel t) {
            switch (t) {
                case TypeOfKernel.SobelX:
                    values = new double[3, 3] {
                        { -1, 0, 1 },
                        { -2, 0, 2 },
                        { -1, 0, 1 }
                    };
                    break;
                case TypeOfKernel.SobelY:
                    values = new double[3, 3] {
                        {-1, -2, -1 },
                        { 0, 0, 0 },
                        { 1, 2, 1}
                                        };
                    break;
                case TypeOfKernel.GaussianBlur:
                    values = new double[5, 5]
                    {
                        { 1, 4, 7, 4, 1},
                        { 4, 16, 26, 16, 4},
                        { 7, 26, 41, 26, 7},
                        { 4, 16, 26, 16, 4},
                        { 1, 4, 7, 4, 1}
                    }; // suma = 273
                    break;
                case TypeOfKernel.PerlinNoise:
                    values = new double[5, 5]
                    {
                        { -0.35f, -0.22f, -0.05f,  0.12f,  0.08f },
                        { -0.20f,  0.05f,  0.35f,  0.48f,  0.25f },
                        { -0.05f,  0.42f,  0.78f,  0.65f,  0.32f },
                        {  0.10f,  0.55f,  0.85f,  0.72f,  0.40f },
                        {  0.15f,  0.45f,  0.60f,  0.45f,  0.18f }
                    };
                    break;
                case TypeOfKernel.Random3x3:
                    values = new double[3, 3];
                    for (int i = 0; i < 3; i++)
                        for (int j = 0; j < 3; j++)
                            values[i, j] = random.NextDouble() * 2 - 1; // Valori intre -1 si 1
                    break;
                case TypeOfKernel.Random5x5:
                    values = new double[5, 5];
                    for (int i = 0; i < 5; i++)
                        for (int j = 0; j < 5; j++)
                            values[i, j] = random.NextDouble() * 2 - 1; // Valori intre -1 si 1
                    break;
            }
        }
    
    }
}
