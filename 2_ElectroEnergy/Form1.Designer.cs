namespace _2_ElectroEnergy
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtOld = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            lblKW = new Label();
            label6 = new Label();
            lblSum = new Label();
            btnCalc = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(385, 20);
            label1.TabIndex = 0;
            label1.Text = "\"Введіть попередні та поточні показання лічильника\"";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 74);
            label2.Name = "label2";
            label2.Size = new Size(177, 20);
            label2.TabIndex = 1;
            label2.Text = "\"Попередні показання:\"";
            // 
            // txtOld
            // 
            txtOld.Location = new Point(21, 97);
            txtOld.Name = "txtOld";
            txtOld.Size = new Size(120, 26);
            txtOld.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 132);
            label3.Name = "label3";
            label3.Size = new Size(158, 20);
            label3.TabIndex = 3;
            label3.Text = "\"Поточні показання:\"";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(21, 155);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(120, 26);
            textBox2.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 191);
            label4.Name = "label4";
            label4.Size = new Size(170, 20);
            label4.TabIndex = 5;
            label4.Text = "\"Використано кВт-год:\"";
            // 
            // lblKW
            // 
            lblKW.AutoSize = true;
            lblKW.Location = new Point(33, 234);
            lblKW.Name = "lblKW";
            lblKW.Size = new Size(27, 20);
            lblKW.TabIndex = 6;
            lblKW.Text = "\"_\"";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 282);
            label6.Name = "label6";
            label6.Size = new Size(94, 20);
            label6.TabIndex = 7;
            label6.Text = "\"До сплати:\"";
            // 
            // lblSum
            // 
            lblSum.AutoSize = true;
            lblSum.Location = new Point(21, 333);
            lblSum.Name = "lblSum";
            lblSum.Size = new Size(27, 20);
            lblSum.TabIndex = 8;
            lblSum.Text = "\"_\"";
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(12, 385);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(90, 28);
            btnCalc.TabIndex = 9;
            btnCalc.Text = "\"Розрахунок\"";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(307, 385);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(90, 28);
            btnExit.TabIndex = 10;
            btnExit.Text = "Вихід";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnCalc);
            Controls.Add(lblSum);
            Controls.Add(label6);
            Controls.Add(lblKW);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(txtOld);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtOld;
        private Label label3;
        private TextBox textBox2;
        private Label label4;
        private Label lblKW;
        private Label label6;
        private Label lblSum;
        private Button btnCalc;
        private Button btnExit;
    }
}
