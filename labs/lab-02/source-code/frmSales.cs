using System;
using System.Windows.Forms;

namespace Lab02
{
    public partial class frmSales : Form
    {
        public frmSales()
        {
            InitializeComponent();
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            rdoNoDiscount.Checked = true;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            lblSubtotal.Text = lblDiscount.Text =
                lblServices.Text = lblTotal.Text = "—";
        
            if (!decimal.TryParse(txtPrice.Text, out decimal price)
                || price <= 0 || price > 1000000000m)
            {
                MessageBox.Show("السعر غير صالح");
                txtPrice.Focus();
                txtPrice.SelectAll();
                return;
            }
        
            if (!int.TryParse(txtQuantity.Text, out int quantity)
                || quantity <= 0 || quantity > 10000)
            {
                MessageBox.Show("الكمية غير صالحة");
                txtQuantity.Focus();
                txtQuantity.SelectAll();
                return;
            }
        
            decimal subtotal = price * quantity;
            decimal rate = 0m;
            if (rdoDiscount5.Checked) rate = 0.05m;
            else if (rdoDiscount10.Checked) rate = 0.10m;
            else if (rdoDiscount15.Checked) rate = 0.15m;
        
            decimal discount = subtotal * rate;
            decimal services = 0m;
            if (chkDelivery.Checked) services += 500m;
            if (chkPackaging.Checked) services += 200m;
        
            decimal total = subtotal - discount + services;
            lblSubtotal.Text = subtotal.ToString("N2");
            lblDiscount.Text = discount.ToString("N2");
            lblServices.Text = services.ToString("N2");
            lblTotal.Text = total.ToString("N2") + " ريال يمني";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPrice.Clear();
            txtQuantity.Clear();
            rdoNoDiscount.Checked = true;
            chkDelivery.Checked = chkPackaging.Checked = false;
            lblSubtotal.Text = lblDiscount.Text =
                lblServices.Text = lblTotal.Text = "—";
            txtPrice.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد الخروج؟", "تأكيد الخروج",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                == DialogResult.Yes) Close();
        }
    }
}
