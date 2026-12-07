namespace WindowsFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonSquareMove = new System.Windows.Forms.Button();
            this.buttonCircleMove = new System.Windows.Forms.Button();
            this.buttonRhombMove = new System.Windows.Forms.Button();
            this.SuspendLayout();
            
            // buttonCircleMove
            
            this.buttonCircleMove.Location = new System.Drawing.Point(0, 0);
            this.buttonCircleMove.Name = "buttonCircleMove";
            this.buttonCircleMove.Size = new System.Drawing.Size(292, 23);
            this.buttonCircleMove.TabIndex = 0;
            this.buttonCircleMove.Text = "buttonCircleMove";
            this.buttonCircleMove.UseVisualStyleBackColor = true;
            this.buttonCircleMove.Click += new System.EventHandler(this.buttonCircleMove_Click);
            // 
            // buttonSquareMove
            // 
            this.buttonSquareMove.Location = new System.Drawing.Point(0, 23);
            this.buttonSquareMove.Name = "buttonSquareMove";
            this.buttonSquareMove.Size = new System.Drawing.Size(292, 23);
            this.buttonSquareMove.TabIndex = 1;
            this.buttonSquareMove.Text = "buttonSquareMove";
            this.buttonSquareMove.UseVisualStyleBackColor = true;
            this.buttonSquareMove.Click += new System.EventHandler(this.buttonSquareMove_Click);
            // 
            // buttonRhombMove
            // 
            this.buttonRhombMove.Location = new System.Drawing.Point(0, 46);
            this.buttonRhombMove.Name = "buttonRhombMove";
            this.buttonRhombMove.Size = new System.Drawing.Size(292, 23);
            this.buttonRhombMove.TabIndex = 2;
            this.buttonRhombMove.Text = "buttonRhombMove";
            this.buttonRhombMove.UseVisualStyleBackColor = true;
            this.buttonRhombMove.Click += new System.EventHandler(this.buttonRhombMove_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 266);
            this.Controls.Add(this.buttonRhombMove);
            this.Controls.Add(this.buttonSquareMove);
            this.Controls.Add(this.buttonCircleMove);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
        }


        private System.Windows.Forms.Button buttonSquareMove;
        private System.Windows.Forms.Button buttonCircleMove;
        private System.Windows.Forms.Button buttonRhombMove;
    }
}