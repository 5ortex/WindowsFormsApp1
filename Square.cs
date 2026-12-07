using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1;

namespace WindowsFormsApp1
{
    public class Square : Figure
    {
        private int sideLength;

        public Square(int centerX, int centerY, int sideLength)
            : base(centerX, centerY)
        {
            this.sideLength = sideLength;
        }

        private Point[] GetCurrPoints()
        {
            int halfSide = sideLength / 2;
            return new Point[] {
                new Point(centerX - halfSide, centerY - halfSide),
                new Point(centerX - halfSide, centerY + halfSide),
                new Point(centerX + halfSide, centerY + halfSide),
                new Point(centerX + halfSide, centerY - halfSide),
            };
        }

        public override void DrawBlack()
        {
            if (Form1.ActiveForm == null) return;
            Graphics graphics = Form1.ActiveForm.CreateGraphics();
            graphics.DrawPolygon(Pens.Black, GetCurrPoints());
        }

        public override void HideDrawingBackGround()
        {
            if (Form1.ActiveForm == null) return;
            Graphics graphics = Form1.ActiveForm.CreateGraphics();
            graphics.DrawPolygon(new Pen(Form1.ActiveForm.BackColor), GetCurrPoints());
        }
    }
}