using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project
{
    public partial class GameGTA : Form
    {
        private Form1 form1;
        public GameGTA(Form1 form)
        {
            InitializeComponent();
            this.form1 = form;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // ข้อมูลที่จะส่งไปแสดงใน DataGridView ใน Form1
            string productName = "Grand Thefe Auto V";
            int quantity = 1;
            double cost = 704; // ราคาต่อหน่วย
            double taxRate = 7; // อัตราภาษี 7%

            // คำนวณราคาสินค้าและภาษี
            double subtotal = cost * quantity; // ราคารวมก่อนภาษี
            double taxAmount = subtotal * taxRate / 100; // คำนวณภาษีสุทธิ
            double afterTax = subtotal + taxAmount; // ราคารวมหลังรวมภาษี

            // เรียกเมธอด AddDataToGrid ใน Form1 พร้อมส่งข้อมูลภาษีสุทธิ
            form1.AddDataToGrid(productName, quantity, cost, taxAmount);

            // เรียกเมธอดเพื่อสลับไปยัง TabPage 3 ใน Form1
            form1.SwitchToTabPage();
            this.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // ข้อมูลที่จะส่งไปแสดงใน DataGridView ใน Form1
            string productName = "Grand Thefe Auto V";
            int quantity = 1;
            double cost = 704; // ราคาต่อหน่วย
            double taxRate = 7; // อัตราภาษี 7%

            // คำนวณราคาสินค้าและภาษี
            double subtotal = cost * quantity; // ราคารวมก่อนภาษี
            double taxAmount = subtotal * taxRate / 100; // คำนวณภาษีสุทธิ
            double afterTax = subtotal + taxAmount; // ราคารวมหลังรวมภาษี

            // เรียกเมธอด AddDataToGrid ใน Form1 พร้อมส่งข้อมูลภาษีสุทธิ
            form1.AddDataToGrid(productName, quantity, cost, taxAmount);

        }

        private void GameGTA_Load(object sender, EventArgs e)
        {
            label2.Text = UserIDClass.ProfileNameJF;
        }
    }
}
