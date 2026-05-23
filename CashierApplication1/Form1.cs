using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace CashierApplication1
{
    public partial class Form1 : Form
    {
        private DiscountedItem itemToPurchase;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtItem.Text;
                double price = Convert.ToDouble(txtPrice.Text);
                double discount = Convert.ToDouble(txtDiscount.Text);
                int quantity = Convert.ToInt32(txtQuantity.Text);

                itemToPurchase = new DiscountedItem(name, price, quantity, discount);

                lblTotalAmount.Text = itemToPurchase.getTotalPrice().ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (itemToPurchase != null)
                {
                    double payment = Convert.ToDouble(txtPayment.Text);

                    itemToPurchase.setPayment(payment);

                    labelChange.Text = itemToPurchase.getChange().ToString("F2");
                }
                else
                {
                    MessageBox.Show("Please compute first.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid payment.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}