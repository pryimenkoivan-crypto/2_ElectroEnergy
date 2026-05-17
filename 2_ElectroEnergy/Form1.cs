using System;
using System.Windows.Forms;

namespace _2_ElectroEnergy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            double oldValue, newValue, usedKW, price, sum;

            oldValue = double.Parse(txtOld.Text);
            newValue = double.Parse(textBox2.Text);

            price = 0.90;

            usedKW = newValue - oldValue;
            sum = usedKW * price;

            lblKW.Text = usedKW.ToString() + " к¬т-год";
            lblSum.Text = sum.ToString("0.00") + " грн";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}