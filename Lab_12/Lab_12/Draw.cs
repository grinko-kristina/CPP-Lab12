using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Lab_12
{
    public class Draw
    {
        private Graphics g;
        private Pen pen;
        private Font font;
        private Brush brush;

        public void Build(double al, double bl, int ne, int ngr, double[] xe, double[] ye, PictureBox pictureBox1)
        {
            g = pictureBox1.CreateGraphics();
            g.Clear(pictureBox1.BackColor);

            // Відображення сітки і осей
            DrawGrid(g, pictureBox1);
            DrawAxes(g, 0, bl, 0, ye.Max(), pictureBox1);

            // Відображення точок з DataGridView синім кольором
            pen = new Pen(Color.Blue, 2);
            brush = Brushes.Blue;
            for (int i = 0; i < ne; i++)
            {
                float x = ScaleX(xe[i], 0, bl, pictureBox1);
                float y = ScaleY(ye[i], 0, ye.Max(), pictureBox1);
                g.FillRectangle(brush, x - 3, y - 3, 6, 6); // малюємо сині квадратики
            }
        }

        private void DrawGrid(Graphics g, PictureBox pictureBox1)
        {
            Pen gridPen = new Pen(Color.LightGray, 1);
            int gridSize = 20;

            for (int x = 0; x < pictureBox1.Width; x += gridSize)
            {
                g.DrawLine(gridPen, x, 0, x, pictureBox1.Height);
            }

            for (int y = 0; y < pictureBox1.Height; y += gridSize)
            {
                g.DrawLine(gridPen, 0, y, pictureBox1.Width, y);
            }
        }

        private void DrawAxes(Graphics g, double xMin, double xMax, double yMin, double yMax, PictureBox pictureBox1)
        {
            Pen axisPen = new Pen(Color.Black, 1);

            // Малювання осей з початку координат (0, 0)
            g.DrawLine(axisPen, ScaleX(xMin, xMin, xMax, pictureBox1), ScaleY(0, yMin, yMax, pictureBox1), ScaleX(xMax, xMin, xMax, pictureBox1), ScaleY(0, yMin, yMax, pictureBox1)); // X-axis
            g.DrawLine(axisPen, ScaleX(0, xMin, xMax, pictureBox1), ScaleY(yMin, yMin, yMax, pictureBox1), ScaleX(0, xMin, xMax, pictureBox1), ScaleY(yMax, yMin, yMax, pictureBox1)); // Y-axis

            // Додавання числових міток
            font = new Font("Arial", 8);
            brush = Brushes.Black;
            int numTicks = 10;

            // X-axis ticks
            for (int i = 0; i <= numTicks; i++)
            {
                double x = xMin + i * (xMax - xMin) / numTicks;
                float xPos = ScaleX(x, xMin, xMax, pictureBox1);
                g.DrawString(x.ToString("F2"), font, brush, xPos, pictureBox1.Height / 2 + 5);
            }

            // Y-axis ticks
            for (int i = 0; i <= numTicks; i++)
            {
                double y = yMin + i * (yMax - yMin) / numTicks;
                float yPos = ScaleY(y, yMin, yMax, pictureBox1);
                g.DrawString(y.ToString("F2"), font, brush, pictureBox1.Width / 2 + 5, yPos);
            }
        }

        private float ScaleX(double x, double xMin, double xMax, PictureBox pictureBox1)
        {
            return (float)(pictureBox1.Width * (x - xMin) / (xMax - xMin));
        }

        private float ScaleY(double y, double yMin, double yMax, PictureBox pictureBox1)
        {
            return (float)(pictureBox1.Height - pictureBox1.Height * (y - yMin) / (yMax - yMin));
        }

        public bool Aprox(double[] xe, double[] ye, int ne, ref double[] k, int m)
        {
            int mp1;
            mp1 = m + 1;
            double[] xs = new double[ne];
            double[] b = new double[mp1];
            double[,] a = new double[mp1, mp1];
            int i, j, l;

            // Заповнюємо вектор одиницями
            for (i = 0; i < ne; i++)
            {
                xs[i] = 1;
            }

            for (j = 0; j < mp1; j++)
            {
                a[0, j] = Sum(ne, xs);
                Step(ne, xe, ref xs);
            }
            for (i = 1; i < mp1; i++)
            {
                a[i, mp1 - 1] = Sum(ne, xs);
                Step(ne, xe, ref xs);
            }
            for (j = 1; j < m; j++)
            {
                l = 1;
                for (i = j - 1; i > 0; i--)
                {
                    a[l, i] = a[0, j];
                    l++;
                }
            }
            for (i = 0; i < m; i++)
            {
                l = m;
                for (j = i + 1; j < mp1; j++)
                {
                    a[j, l - 1] = a[i, mp1 - 1];
                    l--;
                }
            }
            for (i = 0; i < ne; i++)
                xs[i] = ye[i];
            for (j = 0; j < mp1; j++)
            {
                b[j] = Sum(ne, xs);
                Step(ne, xe, ref xs);
            }
            if (!Gauss(a, b, mp1, ref k))
                return false;
            return true;
        }

        private static double Sum(int N, double[] y)
        {
            double s = 0;
            for (int i = 0; i < N; i++)
                s += y[i];
            return s;
        }

        private static void Step(int N, double[] y, ref double[] x)
        {
            for (int i = 0; i < N; i++)
                x[i] *= y[i];
        }

        private static bool Gauss(double[,] A, double[] B, int N, ref double[] X)
        //знаходимо шуканий масив коефіцієнтів
        {
            for (int k = 0; k < N; k++) // прямий хід
            {
                for (int j = k + 1; j < N; j++)
                {
                    if (A[k, k] == 0) return false;
                    double d = A[j, k] / A[k, k];

                    for (int i = k; i < N; i++)
                    {
                        A[j, i] = A[j, i] - d * A[k, i];
                    }
                    B[j] = B[j] - d * B[k];
                }
            }

            for (int k = N - 1; k >= 0; k--) // зворотній хід
            {
                double d = 0;
                for (int j = k + 1; j < N; j++)
                {
                    double s = A[k, j] * X[j];
                    d += s;
                }
                X[k] = (B[k] - d) / A[k, k];
            }
            return true;
        }

        public void AprTab(double al, double bl, double[] k, int m, int ngr, ref double[] xg, ref double[] yg)
        {
            double h, g, r;
            int i, j;
            double[] x = new double[m + 1];
            h = (bl - al) / (ngr - 1);
            g = al;
            for (i = 0; i < ngr; i++)
            {
                r = k[0];
                x[0] = 1;
                for (j = 1; j <= m; j++)
                {
                    x[j] = x[j - 1] * g;
                    r += k[j] * x[j];
                }
                xg[i] = g;
                yg[i] = r;
                g += h;
            }
        }

        public void Aprox(double[] xg, double[] yg, int ngr, PictureBox pictureBox1)
        {
            pen = new Pen(Color.Red, 2);
            for (int i = 0; i < ngr - 1; i++)
            {
                float x1 = ScaleX(xg[i], xg[0], xg[ngr - 1], pictureBox1);
                float y1 = ScaleY(yg[i], 0, yg.Max(), pictureBox1);
                float x2 = ScaleX(xg[i + 1], xg[0], xg[ngr - 1], pictureBox1);
                float y2 = ScaleY(yg[i + 1], 0, yg.Max(), pictureBox1);
                g.DrawLine(pen, x1, y1, x2, y2);
            }
        }
    }
}