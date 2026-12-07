using System;
using System.Windows.Forms;
using WindowsFormsApp1;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCircleMove_Click(object sender, EventArgs e)
        {
            Circle circle = new Circle(90, 120, 40);
            circle.MoveRight();
        }

        private void buttonSquareMove_Click(object sender, EventArgs e)
        {
            Square sq = new Square(90, 120, 80);
            sq.MoveRight();
        }

        private void buttonRhombMove_Click(object sender, EventArgs e)
        {
            Rhomb rhomb = new Rhomb(90, 120, 100, 60);
            rhomb.MoveRight();
        }
    }
}