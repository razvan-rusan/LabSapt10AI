namespace LabSapt10AI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            double mxval = double.MinValue;
            Process p = new Process(TypeOfColor.Grayscale, TypeOfKernel.GaussianBlur, @"..//..//Spongebob.png");
            double[,] result = p.ApplyKernel();
            Bitmap t = new Bitmap(result.GetLength(0), result.GetLength(1));
            for (int i=0; i < result.GetLength(0); i++)
            {
                string buf = "";
                for (int j = 0; j < result.GetLength(1); j++)
                {
                    //Console.Write(result[i, j] + " ");
                    buf += result[i, j].ToString("0.0") + " "; 
                    mxval = Math.Max(mxval, Math.Abs(result[i, j]));
                }
                listBox1.Items.Add(buf);
                buf = "";
            }
            listBox2.Items.Add("Max value: " + mxval.ToString("0.000"));

            for (int i = 0; i < t.Width; i++)
            {
                for (int j = 0; j < t.Height; j++)
                {
                    int val = (int)((Math.Abs(result[i, j]) * 255) / mxval);
                    t.SetPixel(i, j, Color.FromArgb(val,val,val));
                    
                }
            }
            pictureBox1.Image = t;
        }
    }
}
