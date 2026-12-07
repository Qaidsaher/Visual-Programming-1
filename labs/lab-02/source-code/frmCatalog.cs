using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Lab02
{
    // Designer: cmbProduct, txtPrice, txtQuantity,
    // grpDiscount: rdoNoDiscount, rdoDiscount5,
    // rdoDiscount10, rdoDiscount15; chkDelivery;
    // lblTotal, btnCalculate, btnClear.
    // These handlers are wired below, not in Designer.
    public partial class frmCatalog : Form
    {
        public frmCatalog()
        {
            InitializeComponent();
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            RightToLeftLayout = true;
            txtPrice.ReadOnly = true;
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.DisplayMember = nameof(Product.Name);
            cmbProduct.ValueMember = nameof(Product.Id);
            cmbProduct.DataSource = new List<Product>
            {
                new Product { Id = 101, Name = "لوحة مفاتيح", Price = 5000m },
                new Product { Id = 205, Name = "فأرة", Price = 2500m },
                new Product { Id = 310, Name = "شاشة", Price = 45000m }
            };
            rdoNoDiscount.Checked = true;
            cmbProduct.SelectedIndexChanged += ProductChanged;
            txtQuantity.TextChanged += InputsChanged;
            rdoNoDiscount.CheckedChanged += InputsChanged;
            rdoDiscount5.CheckedChanged += InputsChanged;
            rdoDiscount10.CheckedChanged += InputsChanged;
            rdoDiscount15.CheckedChanged += InputsChanged;
            chkDelivery.CheckedChanged += InputsChanged;
            btnCalculate.Click += Calculate;
            btnClear.Click += ClearForm;
            ProductChanged(this, EventArgs.Empty);
        }

        private void InputsChanged(object sender, EventArgs e)
        {
            lblTotal.Text = "—";
        }

        private void ProductChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem is Product product)
                txtPrice.Text = product.Price.ToString("N2");
            else
                txtPrice.Clear();

            lblTotal.Text = "—";
        }

        private void Calculate(object sender, EventArgs e)
        {
            lblTotal.Text = "—";
            if (!(cmbProduct.SelectedItem is Product product))
            {
                MessageBox.Show("اختر منتجاً");
                cmbProduct.Focus();
                return;
            }
            if (!int.TryParse(txtQuantity.Text, out int quantity)
                || quantity < 1 || quantity > 10000)
            {
                MessageBox.Show("أدخل كمية صحيحة من 1 إلى 10000");
                txtQuantity.Focus();
                txtQuantity.SelectAll();
                return;
            }
            decimal rate = rdoDiscount5.Checked ? 0.05m :
                rdoDiscount10.Checked ? 0.10m :
                rdoDiscount15.Checked ? 0.15m : 0m;
            decimal subtotal = product.Price * quantity;
            decimal total = subtotal - subtotal * rate +
                (chkDelivery.Checked ? 500m : 0m);
            lblTotal.Text = total.ToString("N2") + " ريال يمني";
        }

        private void ClearForm(object sender, EventArgs e)
        {
            // Bound lists may keep a current item. Reset to first item.
            if (cmbProduct.Items.Count > 0) cmbProduct.SelectedIndex = 0;
            txtQuantity.Clear();
            rdoNoDiscount.Checked = true;
            chkDelivery.Checked = false;
            ProductChanged(this, EventArgs.Empty);
            txtQuantity.Focus();
        }
    }
}