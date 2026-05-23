using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashierApplication1
{
    class DiscountedItem
    {
        private string item_name;
        private double item_price;
        private int quantity;
        private double discount;
        private double payment;

        public DiscountedItem(string name, double price, int qty, double disc)
        {
            item_name = name;
            item_price = price;
            quantity = qty;
            discount = disc * 0.01;
        }

        public double getTotalPrice()
        {
            double discountedPrice = item_price - (item_price * discount);

            return discountedPrice * quantity;
        }

        public void setPayment(double amount)
        {
            payment = amount;
        }

        public double getChange()
        {
            return payment - getTotalPrice();
        }
    }
}
