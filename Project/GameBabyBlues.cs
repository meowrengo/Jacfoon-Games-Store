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
    public partial class GameBabyBlues : Form
    {
        private Form1 form1;
        public GameBabyBlues(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // ข้อมูลที่จะส่งไปแสดงใน DataGridView ใน Form1
            string productName = "Baby Blues Nightmares-Toddler Horror Game";
            int quantity = 1;
            double cost = 890.50; // ราคาต่อหน่วย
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
            string productName = "Baby Blues Nightmares-Toddler Horror Game";
            int quantity = 1;
            double cost = 890.50; // ราคาต่อหน่วย
            double taxRate = 7; // อัตราภาษี 7%

            // คำนวณราคาสินค้าและภาษี
            double subtotal = cost * quantity; // ราคารวมก่อนภาษี
            double taxAmount = subtotal * taxRate / 100; // คำนวณภาษีสุทธิ
            double afterTax = subtotal + taxAmount; // ราคารวมหลังรวมภาษี

            // เรียกเมธอด AddDataToGrid ใน Form1 พร้อมส่งข้อมูลภาษีสุทธิ
            form1.AddDataToGrid(productName, quantity, cost, taxAmount);

        }
    }
}
