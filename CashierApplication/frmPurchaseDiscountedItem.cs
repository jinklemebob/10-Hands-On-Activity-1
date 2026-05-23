using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashierApplication
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        public frmPurchaseDiscountedItem()
        {
            InitializeComponent();
        }

        public abstract class Item
        {
            protected String item_name { get; set; }
            protected double item_price { get; set; }
            private double total_price{ get; set; }
            protected int item_quantity { get; set; }
            public Item()
            {

            }
            public Item(String name, double price, int quantity)
            {
                this.item_name = name;
                this.item_price = price;

                this.item_quantity = quantity;

            }
            public abstract double getTotalPrice();
      
            public abstract void SetPayment(double amount);


        }
        
        public class DiscountedItem : Item
        {
            private double item_discount;
            private double discounted_price;
            private double payment_amount;
            private double change;
            
            public DiscountedItem()
            {

            }
            public DiscountedItem(String name, double price, int quantity, double discount)
            {
                this.item_name = name;
                this.item_price = price;
                this.item_quantity = quantity;
                this.item_discount = discount;
            }
            public override double getTotalPrice()
            {
       
                double discountRate = item_discount / 100.0; 
                double total = item_price * item_quantity;

                double discountAmount = total * discountRate;

                this.discounted_price = total - discountAmount;

                return discounted_price;
            }
            public override void SetPayment(double amount)
            {
                this.payment_amount = amount;
            }
            public double getChange()
            {
                double total = getTotalPrice();
                this.change = payment_amount - total;
                return change;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DiscountedItem it = new DiscountedItem(textBox1.Text, Convert.ToDouble(textBox2.Text), Convert.ToInt32(textBox4.Text), Convert.ToDouble(textBox3.Text));
            double price = it.getTotalPrice();
            label5.Visible = true;
            label5.Text = "Total Price: " + price.ToString();
            

        }

        private void textBox3_TextChanged_1(object sender, EventArgs e)
        {


        }

        private void button2_Click(object sender, EventArgs e)
        {
            DiscountedItem it = new DiscountedItem(textBox1.Text, Convert.ToDouble(textBox2.Text), Convert.ToInt32(textBox4.Text), Convert.ToDouble(textBox3.Text));
            it.SetPayment(Convert.ToDouble(textBox5.Text));
            double change = it.getChange();
            label7.Visible = true;
            label7.Text = "Change: " + change.ToString();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLoginAccount loginAccount = new frmLoginAccount();
            loginAccount.ShowDialog();
        }

        private void exitApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
