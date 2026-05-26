using Lab6Graph;
using System.Windows.Forms;

namespace Lab6Graph

{
    public partial class Form1 : Form
    {

        Polyhedron myCube = new Polyhedron();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad3D_Click(object sender, EventArgs e)
        {
            try
            {

                myCube.LoadFromFile(@"C:\Cube\cube.txt");
                Draw3D();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження: " + ex.Message);
            }
        }

        private PointF Project(Point3D p)
        {
            float d = 500f;

            float z_offset = 200f;

            float z = p.Z + z_offset;

            float x_screen = 0;
            float y_screen = 0;

            int projType = cmbProjection.SelectedIndex < 0 ? 1 : cmbProjection.SelectedIndex;

            switch (projType)
            {
                case 0:

                    x_screen = p.X;
                    y_screen = p.Y;
                    break;

                case 1:

                    if (z == 0) z = 0.1f;

                    x_screen = (d / z) * p.X;
                    y_screen = (d / z) * p.Y;
                    break;

                case 2:

                    float factor = d / (d + z);
                    x_screen = p.X * factor;
                    y_screen = p.Y * factor;
                    break;
            }

            float cx = pictureBox3D.Width / 2f;
            float cy = pictureBox3D.Height / 2f;

            return new PointF(cx + x_screen, cy - y_screen);
        }

        private void Draw3D()
        {
            if (myCube.Vertices.Count == 0) return;

            Bitmap bmp = new Bitmap(pictureBox3D.Width, pictureBox3D.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Pen edgePen = new Pen(Color.Blue, 2);

            int n = myCube.Vertices.Count;

            for (int i = 0; i < n; i++)
            {
                for (int j = i; j < n; j++)

                {
                    if (myCube.Matrix[i, j] == 1)

                    {

                        PointF p1 = Project(myCube.Vertices[i]);
                        PointF p2 = Project(myCube.Vertices[j]);
                        g.DrawLine(edgePen, p1, p2);
                    }
                }
            }

            foreach (var v in myCube.Vertices)
            {
                PointF p = Project(v);
                g.FillEllipse(Brushes.Red, p.X - 3, p.Y - 3, 6, 6);
            }

            pictureBox3D.Image = bmp;
        }

        private void btnScalePlus_Click(object sender, EventArgs e)
        {
            myCube.Scale(1.1f);

            Draw3D();
        }

        private void btnScaleMinus_Click(object sender, EventArgs e)
        {
            myCube.Scale(0.9f);

            Draw3D();
        }

        private void btnRotX_Click(object sender, EventArgs e)
        {
            myCube.RotateX(10f);

            Draw3D();
        }

        private void btnRotY_Click(object sender, EventArgs e)
        {
            myCube.RotateY(10f);
            Draw3D();
        }

        private void btnRotZ_Click(object sender, EventArgs e)
        {
            myCube.RotateZ(10f);
            Draw3D();
        }

        private void cmbProjection_SelectedIndexChanged(object sender, EventArgs e)
        {
            Draw3D();
        }
    }
}