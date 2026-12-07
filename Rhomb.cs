using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1;

namespace WindowsFormsApp1
{
    public class Rhomb : Figure
    {
        private int horDiagLen;
        private int vertDiagLen;

        public Rhomb(int centerX, int centerY, int horDiagLen, int vertDiagLen)
            : base(centerX, centerY)
        {
            this.horDiagLen = horDiagLen;
            this.vertDiagLen = vertDiagLen;
        }

        private Point[] GetCurrPoints()
        {
            int halfHor = horDiagLen / 2;
            int halfVert = vertDiagLen / 2;

            return new Point[] {
                new Point(centerX, centerY - halfVert), // Верхня вершина
                new Point(centerX + halfHor, centerY),  // Права вершина
                new Point(centerX, centerY + halfVert), // Нижня вершина
                new Point(centerX - halfHor, centerY),  // Ліва вершина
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