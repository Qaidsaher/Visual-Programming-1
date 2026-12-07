using System;
using System.Windows.Forms;
namespace Lab01
{
    public partial class Form1 : Form
    {
        public Form1() { InitializeComponent(); }

        // النموذج الأولي: التحويل غير محمي عمداً لتمهيد Lab 02.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            double x = Convert.ToDouble(txtFirst.Text);
            double y = Convert.ToDouble(txtSecond.Text);
            lblResult.Text = (x + y).ToString();
        }
        private void btnSubtract_Click(object sender, EventArgs e)
        {
            double x = Convert.ToDouble(txtFirst.Text);
            double y = Convert.ToDouble(txtSecond.Text);
            lblResult.Text = (x - y).ToString();
        }
        private void btnMultiply_Click(object sender, EventArgs e)
        {
            double x = Convert.ToDouble(txtFirst.Text);
            double y = Convert.ToDouble(txtSecond.Text);
            lblResult.Text = (x * y).ToString();
        }
        private void btnDivide_Click(object sender, EventArgs e)
        {
            double x = Convert.ToDouble(txtFirst.Text);
            double y = Convert.ToDouble(txtSecond.Text);
            if (y == 0) { MessageBox.Show("لا يمكن القسمة على صفر."); return; }
            lblResult.Text = (x / y).ToString();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirst.Clear();
            txtSecond.Clear();
            lblResult.Text = "—";
            txtFirst.Focus();
        }
    }
}