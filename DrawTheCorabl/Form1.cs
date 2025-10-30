using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrawTheCorabl
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.Turquoise);

            SolidBrush myCorp = new SolidBrush(Color.DarkMagenta);
            SolidBrush myTrum = new SolidBrush(Color.DarkOrchid);
            SolidBrush myTrub = new SolidBrush(Color.DeepPink);
            SolidBrush mySeа = new SolidBrush(Color.Blue);
            SolidBrush myDim = new SolidBrush(Color.Black);
            SolidBrush mySon = new SolidBrush(Color.Yellow);
            SolidBrush myWind = new SolidBrush(Color.Yellow);

            g.FillRectangle(myTrub, 300, 125, 75, 75);
            g.FillRectangle(myTrub, 480, 125, 75, 75);
            g.FillEllipse(myDim, 495, 70, 40, 40);
            g.FillEllipse(myDim, 315, 70, 40, 40);
            g.FillEllipse(myDim, 500, 40, 20, 20);
            g.FillEllipse(myDim, 320, 40, 20, 20);
            g.FillEllipse(mySon, 700, 10, 100, 100);

            g.DrawLine(new Pen(Color.Yellow, 2), 700, 30, 600, 10);
            g.DrawLine(new Pen(Color.Yellow, 2), 700, 45, 600, 40);
            g.DrawLine(new Pen(Color.Yellow, 2), 700, 60, 600, 70);
            g.DrawLine(new Pen(Color.Yellow, 2), 700, 75, 600, 100);
            g.DrawLine(new Pen(Color.Yellow, 2), 700, 90, 600, 130);
            g.DrawLine(new Pen(Color.Yellow, 2), 700, 105, 600, 160);

            g.DrawLine(new Pen(Color.Yellow, 2), 750, 120, 750, 200);
            g.DrawLine(new Pen(Color.Yellow, 2), 750, 120, 750, 200);
            g.DrawLine(new Pen(Color.Yellow, 2), 750, 120, 750, 200);
            g.DrawLine(new Pen(Color.Yellow, 2), 750, 120, 750, 200);
            g.DrawLine(new Pen(Color.Yellow, 2), 700, 120, 600, 200);
            g.DrawLine(new Pen(Color.Yellow, 2), 720, 120, 710, 200);


            g.FillPolygon(myCorp, new Point[]
              {
                new Point(100,300),new Point(700,300),
                new Point(700,300),new Point(600,400),
                new Point(600,400),new Point(200,400),
                new Point(200,400),new Point(100,300)
              }
            );
            g.FillRectangle(myTrum, 250, 200, 350, 100);

            int x = 50;
            int Radius = 50;
            while (x <= pictureBox1.Width - Radius)
            {
                g.FillPie(mySeа, 0 + x, 375, 50, 50, 0, -180);
                x += 50;
            }

            for (int y = 300; y <= 550; y += 50)
            {
                g.FillEllipse(myWind, y, 240, 20, 20);
            }


        }

    }
}
