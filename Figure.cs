using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public abstract class Figure
    {
        protected int centerX;
        protected int centerY;

        public Figure(int centerX, int centerY)
        {
            this.centerX = centerX;
            this.centerY = centerY;
        }

        public abstract void DrawBlack();
        public abstract void HideDrawingBackGround();

        public void MoveRight()
        {
            for (int i = 0; i < 50; i++)
            {
                DrawBlack();
                System.Threading.Thread.Sleep(100);
                HideDrawingBackGround();
                centerX++;
            }
        }
    }
}