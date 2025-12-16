using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Функція апроксимування набору точок

        public static void AprTab(double al, double bl, double[] k, int m, int ngr, ref double[] xg, ref
       double[] yg)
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
            return;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            In_x_y.AllowUserToAddRows = false;
            In_x_y.Font = new System.Drawing.Font("Times", 14);
        }

        int Ne, Ngr, m;
        Draw draw;
        private void Aprox_Click(object sender, EventArgs e)
        {

            pictureBox1.CreateGraphics().Clear(pictureBox1.BackColor);
            pictureBox1.Visible = true;
            double[] Xe = new double[Ne];
            double[] Ye = new double[Ne];
            if (Ne == 0)
            {
                MessageBox.Show("Спочатку введіть дані!");
                return;
            }
            for (int i = 0; i < Ne; i++)
            {
                try
                {
                    Xe[i] = Convert.ToDouble(In_x_y[0, i].Value);
                    Ye[i] = Convert.ToDouble(In_x_y[1, i].Value);
                }
                catch
                {
                    MessageBox.Show("Введіть коректні дані!");
                    return;
                }
            }
            double al = Xe[0], bl = Xe[Ne - 1];
            for (int i = 0; i < Ne; i++)
            {
                if (al > Xe[i]) al = Xe[i];
                if (bl < Xe[i]) bl = Xe[i];
            }

            draw = new Draw();
            draw.Build(al, bl, Ne, Ngr, Xe, Ye, pictureBox1);
            double[] k = new double[Ne];
            if (!draw.Aprox(Xe, Ye, Ne, ref k, m))
            {
                MessageBox.Show("Помилка апроксимації!");
                return;
            }
            double[] Xg = new double[Ngr];
            double[] Yg = new double[Ngr];
            draw.AprTab(al, bl, k, m, Ngr, ref Xg, ref Yg);
            draw.Aprox(Xg, Yg, Ngr, pictureBox1);
        }



        private void Build_Click(object sender, EventArgs e)
        {
            if (!Int32.TryParse(In_Ne.Text, out Ne) || !Int32.TryParse(In_Ngr.Text, out Ngr) ||
                !Int32.TryParse(In_m.Text, out m))
            {
                MessageBox.Show("Введіть коректні дані!");
                return;
            }
            if (Ne <= 0 || Ngr <= 0 || m < 0)
            {
                MessageBox.Show("Введіть коректні дані!");
                return;
            }
            In_x_y.RowCount = Ne + 1;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
