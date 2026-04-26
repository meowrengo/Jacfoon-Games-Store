using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Project
{
    public partial class Form1 : Form
    {
        private string storedPassword;

        public Form1()
        {
            InitializeComponent();
            // คำนวณตำแหน่งของปุ่มแต่ละปุ่มในพิกัดหน้าจอ
            var paycheck = button20.Parent.PointToScreen(button20.Location);
            var cancle = button21.Parent.PointToScreen(button21.Location);
            var remove = button43.Parent.PointToScreen(button43.Location);
            var creditcard = button50.Parent.PointToScreen(button50.Location);

            // แปลงตำแหน่งของปุ่มจากพิกัดหน้าจอเป็นพิกัดที่สัมพันธ์กับ pictureBox1
            paycheck = pictureBox1.PointToClient(paycheck);
            cancle = pictureBox1.PointToClient(cancle);
            remove = pictureBox1.PointToClient(remove);
            creditcard = pictureBox1.PointToClient(creditcard);

            // ย้าย parent ของปุ่มแต่ละปุ่มไปอยู่ภายใน pictureBox1 และกำหนดตำแหน่งใหม่
            button20.Parent = pictureBox1; // ตั้งให้ button20 เป็น child ของ pictureBox1
            button20.Location = paycheck; // กำหนดตำแหน่งของ button20 ภายใน pictureBox1
            button20.BackColor = Color.Transparent; // ตั้งค่าให้ background ของ button20 เป็นโปร่งใส

            button21.Parent = pictureBox1;
            button21.Location = cancle;
            button21.BackColor = Color.Transparent;

            button43.Parent = pictureBox1;
            button43.Location = remove;
            button43.BackColor = Color.Transparent;

            button50.Parent = pictureBox1;
            button50.BackColor = Color.Transparent;
            button50.Parent = pictureBox1;
        }

        public void SwitchToTabPage() // สร้างMethodเปลี่ยนหน้าTabpage
        {
            tabControl1.SelectedTab = tabPage4;  // ย้ายไปยังหน้าTabpage4 ซึ่งเป็นหน้าCheckout(จ่ายเงิน)
        }

        public double Cost_of_Items() // สร้างMethodราคาสินค้า
        {
            double sum = 0; // กำหนดตัวแปร sum เพื่อเก็บผลรวมของราคา

            // วนลูปแถวใน DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // ตรวจสอบว่าเซลล์ไม่ใช่ null และแปลงเป็นตัวเลขได้
                if (row.Cells[2].Value != null && double.TryParse(row.Cells[2].Value.ToString(), out double value))
                {
                    sum += value; // บวกค่าราคาในแต่ละแถว
                }
            }

            return sum; // ส่งค่ารวมกลับ
        }

        private void AddCost() // สร้างMethodคำนวณราคา จำนวน ภาษี และราคาหลังภาษี
        {
            double taxRate = 7; // อัตราภาษี 7%
            double subtotal = Cost_of_Items(); // คำนวณค่า Subtotal
            double taxAmount = (subtotal * taxRate) / 100; // คำนวณค่าภาษี
            double total = subtotal + taxAmount; // คำนวณยอดรวมทั้งหมด

            // แสดงผลใน Label
            /*lblTax.Text = string.Format("{0:c2}", taxAmount); // ค่าภาษี*/
            lblSubtotal.Text = string.Format("{0:}", subtotal); // ค่า Subtotal
            lblTotal.Text = string.Format("{0:}", total); // ยอดรวมทั้งหมด
        }

        public void UpdateQuantityLabel() // สร้างMethodอัพเดทจำนวนนLabel
        {
            int totalQuantity = 0; // กำหนดตัวแปร totalQuantity เพื่อเก็บผลรวมของจำนวน

            // คำนวณจำนวนสินค้าทั้งหมดจาก DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[1].Value != null)
                {
                    totalQuantity += Convert.ToInt32(row.Cells[1].Value); // เพิ่มจำนวนสินค้าตามคอลัมน์ Quantity
                }
            }

            // แสดงผลใน label
            lblQuantity.Text = totalQuantity.ToString();
        }

        public void UpdateQuantityLabel2() // สร้างMethodอัพเดทจำนวนนLabel
        {
            int totalQuantity = 0; // กำหนดตัวแปร totalQuantity เพื่อเก็บผลรวมของจำนวน

            // คำนวณจำนวนสินค้าทั้งหมดจาก DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[1].Value != null)
                {
                    totalQuantity += Convert.ToInt32(row.Cells[1].Value); // เพิ่มจำนวนสินค้าตามคอลัมน์ Quantity
                }
            }

            // แสดงผลใน label
            lblQuantity2.Text = totalQuantity.ToString();
        }

        public void UpdateQuantityLabel3() // สร้างMethodอัพเดทจำนวนนLabel
        {
            int totalQuantity = 0; // กำหนดตัวแปร totalQuantity เพื่อเก็บผลรวมของจำนวน

            // คำนวณจำนวนสินค้าทั้งหมดจาก DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[1].Value != null)
                {
                    totalQuantity += Convert.ToInt32(row.Cells[1].Value); // เพิ่มจำนวนสินค้าตามคอลัมน์ Quantity
                }
            }

            // แสดงผลใน label
            lblQuantity3.Text = totalQuantity.ToString();
        }

        public void UpdateCostLabels() // สร้างMethodอัพเดทราคาในLabel
        {
            double subtotal = Cost_of_Items(); // คำนวณค่า Subtotal
            double taxRate = 7; // อัตราภาษี 7%
            double taxAmount = (subtotal * taxRate) / 100; // คำนวณค่าภาษี
            double total = subtotal + taxAmount; // คำนวณยอดรวมทั้งหมด

            // แสดงผลใน Label
            /*lblTax.Text = string.Format("{0:c2}", taxAmount); // ค่าภาษี*/
            lblSubtotal.Text = string.Format("{0:}", subtotal); // ค่า Subtotal
            lblTotal.Text = string.Format("{0:}", total); // ยอดรวมทั้งหมด
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2; // ย้ายไปยังหน้าTabpage2 ซึ่งเป็นหน้าRegister
        }

        public void AddDataToGrid(string productName, int quantity, double cost, double taxAmount)
        {
            double subtotal = cost * quantity; // คำนวณราคารวมก่อนภาษี (ราคาต่อหน่วย x จำนวนสินค้า)
            double afterTax = subtotal + taxAmount; // คำนวณราคารวมหลังบวกภาษี

            bool itemFound = false; // ตัวแปรเพื่อตรวจสอบว่าสินค้าที่เพิ่มเข้ามามีอยู่ใน DataGridView แล้วหรือไม่

            // ตรวจสอบว่ามีสินค้าใน DataGridView ตรงกับสินค้าที่เพิ่มหรือไม่
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == productName) // เปรียบเทียบชื่อสินค้า
                {
                    int currentQuantity = Convert.ToInt32(row.Cells[1].Value); // ดึงจำนวนสินค้าปัจจุบันจากแถวใน DataGridView
                    row.Cells[1].Value = currentQuantity + quantity; // เพิ่มจำนวนสินค้าเข้าไปในแถวเดิม
                    row.Cells[2].Value = Math.Round((currentQuantity + quantity) * cost, 2); // อัปเดต Subtotal ใหม่ (จำนวนรวม x ราคาต่อหน่วย)
                    row.Cells[3].Value = Math.Round((currentQuantity + quantity) * cost * 7 / 100, 2); // อัปเดตภาษีใหม่ (Subtotal x 7%)
                    row.Cells[4].Value = Math.Round((currentQuantity + quantity) * cost * 1.07, 2); // อัปเดตราคารวมหลังภาษี (Subtotal + ภาษี)
                    itemFound = true; // พบสินค้าใน DataGridView แล้ว
                    break; // ออกจากลูปเนื่องจากอัปเดตแถวเรียบร้อยแล้ว
                }
            }

            // ถ้าไม่พบสินค้าใน DataGridView ให้เพิ่มรายการใหม่
            if (!itemFound)
            {
                // เพิ่มแถวใหม่ใน DataGridView ด้วยชื่อสินค้า, จำนวน, Subtotal, ภาษี, และราคารวมหลังภาษี
                dataGridView1.Rows.Add(productName, quantity, Math.Round(subtotal, 2), Math.Round(taxAmount, 2), Math.Round(afterTax, 2));
            }

            // เรียกใช้ฟังก์ชันอัปเดตข้อมูลเพิ่มเติมที่เกี่ยวข้อง
            UpdateCostLabels(); // อัปเดตราคาแสดงใน Label
            UpdateQuantityLabel(); // อัปเดตจำนวนสินค้าทั้งหมดใน Label
            UpdateQuantityLabel2(); // อัปเดตข้อมูลเพิ่มเติมใน Label
            UpdateQuantityLabel3(); // อัปเดตข้อมูลเพิ่มเติมใน Label
        }

        public void button6_Click(object sender, EventArgs e)
{
    // เก็บค่าที่เลือกจาก RadioButton เพื่อระบุเพศ
    string checkgender = " ";
    if (radioButton1.Checked == true) // ตรวจสอบว่าเลือก RadioButton ที่ระบุ "Male"
    {
        checkgender = "Male" + radioButton1.Text; // เก็บค่าเพศพร้อมข้อความของ RadioButton
    }
    else if (radioButton2.Checked == true) // ตรวจสอบว่าเลือก RadioButton ที่ระบุ "Female"
    {
        checkgender += "Female" + radioButton2.Text;
    }
    else if (radioButton3.Checked == true) // ตรวจสอบว่าเลือก RadioButton ที่ระบุ "Other"
    {
        checkgender += "Other" + radioButton3.Text;
    }
    else if (radioButton4.Checked == true) // ตรวจสอบว่าเลือก RadioButton ที่ระบุ "Prefer not to say"
    {
        checkgender += "Prefer not to say" + radioButton4.Text;
    }
    UserIDClass.Cgender = checkgender; // บันทึกค่าเพศลงในตัวแปร `Cgender` ของคลาส `UserIDClass`

    // เก็บค่าที่เลือกจาก CheckBox เพื่อระบุสถานะ
    string result = " ";
    if (checkBox1.Checked) // ตรวจสอบว่า CheckBox "Single" ถูกเลือก
    {
        result = "Single" + checkBox1.Text; // บันทึกค่า "Single" พร้อมข้อความของ CheckBox
    }
    if (checkBox2.Checked) // ตรวจสอบว่า CheckBox "Married" ถูกเลือก
    {
        result += "Married\r\n " + checkBox2.Text; // เพิ่มค่า "Married" พร้อมข้อความของ CheckBox
    }
    if (checkBox3.Checked) // ตรวจสอบว่า CheckBox "Other" ถูกเลือก
    {
        result += "Other\r\n " + checkBox3.Text; // เพิ่มค่า "Other" พร้อมข้อความของ CheckBox
    }
    UserIDClass.Cstatus = result; // บันทึกค่าสถานะลงในตัวแปร `Cstatus` ของคลาส `UserIDClass`

    // สร้าง User ID แบบสุ่ม
    Random random = new Random(); // สร้างออบเจ็กต์สำหรับการสุ่มตัวเลข
    int userID = random.Next(100000, 999999); // สุ่มหมายเลขในช่วง 100000 - 999999
    UserIDClass.AAA = userID.ToString(); // บันทึกหมายเลข User ID ที่สุ่มได้ในตัวแปร `AAA` ของคลาส `UserIDClass`

    // บันทึกชื่อผู้ใช้ลงใน `BAA` ของ `UserIDClass`
    UserIDClass.BAA = Rusername.Text; // เก็บชื่อผู้ใช้จาก TextBox `Rusername`

    // เปิดฟอร์มใหม่เพื่อแสดงข้อมูล
    Fromusercard fromusercard = new Fromusercard(); // สร้างอินสแตนซ์ของฟอร์ม `Fromusercard`
    fromusercard.Show(); // แสดงฟอร์ม `Fromusercard`
}

        public void button5_Click(object sender, EventArgs e)
        {
            // ดึงข้อมูลจาก TextBox
            string username = Rusername.Text; // ชื่อผู้ใช้จาก TextBox Rusername
            string password = Rpassword.Text; // รหัสผ่านจาก TextBox Rpassword
            string confirmpassword = Rconfirmpassword.Text; // รหัสผ่านที่ยืนยันจาก TextBox Rconfirmpassword

            // ตรวจสอบว่ารหัสผ่านตรงกันและไม่เป็นค่าว่าง
            if (password == confirmpassword && !string.IsNullOrEmpty(password))
            {
                storedPassword = password; // บันทึกรหัสผ่านในตัวแปร storedPassword (ต้องประกาศตัวแปรนี้ในคลาส)
                MessageBox.Show("We'll take you back to login", "Register Completed"); // แสดงข้อความแจ้งเตือนว่าการลงทะเบียนสำเร็จ
                tabControl1.SelectedTab = tabPage1; // ย้ายไปที่แท็บการเข้าสู่ระบบ (tabPage1)
            }
            else
            {
                MessageBox.Show("Password do not match or empty"); // แสดงข้อความแจ้งเตือนว่ารหัสผ่านไม่ตรงกันหรือเป็นค่าว่าง
            }
        }


        public void button2_Click(object sender, EventArgs e)
        {
            // อัปเดตชื่อใน Label จาก TextBox
            lblProfileName.Text = textBox1.Text;

            // ดึงค่าชื่อผู้ใช้และรหัสผ่านจาก TextBox
            string loginusername = textBox1.Text.Trim(); // ใช้ Trim() ลบช่องว่างด้านหน้าและด้านหลัง
            string loginpassword = textBox2.Text.Trim();

            // บันทึกชื่อโปรไฟล์ใน UserIDClass
            UserIDClass.ProfileNameJF = loginusername;

            // ตรวจสอบเงื่อนไขการเข้าสู่ระบบ
            if (!string.IsNullOrEmpty(loginusername) && !string.IsNullOrEmpty(loginpassword))
            {
                if (loginusername == Rusername.Text && loginpassword == Rpassword.Text)
                {
                    // ชื่อผู้ใช้และรหัสผ่านตรงกัน
                    MessageBox.Show("Welcome to JacFoon little store ♥", "Login Successful");
                    tabControl1.SelectedTab = tabPage3; // ย้ายไปยังแท็บหน้าหลัก
                }
                else
                {
                    // ชื่อผู้ใช้หรือรหัสผ่านไม่ตรง
                    MessageBox.Show("Username or Password didn't match\nPlease try again", "Login Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // ชื่อผู้ใช้หรือรหัสผ่านเป็นค่าว่าง
                MessageBox.Show("Username or Password Empty\nPlease try again", "Login Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            // ดึงค่าชื่อผู้ใช้และรหัสผ่านจาก TextBox
            string loginusername = textBox1.Text.Trim(); // ใช้ Trim() เพื่อลบช่องว่างก่อนและหลังข้อความ
            string loginpassword = textBox2.Text.Trim();

            // ตรวจสอบเงื่อนไขการเข้าสู่ระบบ
            if (!string.IsNullOrEmpty(loginusername) && !string.IsNullOrEmpty(loginpassword))
            {
                if (loginusername == Rusername.Text && loginpassword == Rpassword.Text)
                {
                    // กรณีชื่อผู้ใช้และรหัสผ่านถูกต้อง
                    MessageBox.Show("Welcome to JacFoon little store ♥", "Login Successful");
                    tabControl1.SelectedTab = tabPage3; // เปลี่ยนไปยังแท็บหน้าหลัก
                }
                else
                {
                    // กรณีชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง
                    MessageBox.Show("Username or Password didn't match", "Login Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // กรณีช่องชื่อผู้ใช้หรือรหัสผ่านว่างเปล่า
                MessageBox.Show("Username or Password cannot be empty", "Login Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        public void button12_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameJedi gameJedi = new GameJedi(this);
            gameJedi.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameGTA gameGTA = new GameGTA(this);
            gameGTA.Show();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameGround gameGround = new GameGround(this);
            gameGround.Show();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameHellDrive gameHellDrive = new GameHellDrive(this);
            gameHellDrive.Show();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            Game2K game2K = new Game2K();
            game2K.Show();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage1; // ย้ายไปยังหน้าTabpage1 ซึ่งเป็นหน้าLogin
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button21_Click(object sender, EventArgs e)
        {
            //Clear ค่าข้อมูลต่างๆที่เพิ่มเข้าไป ทั้งในLabel และdataGridView
            lblSubtotal.Text = "";
            lblTotal.Text = "";
            lblQuantity.Text = "";
            dataGridView1.Rows.Clear();
            dataGridView1.Refresh();
            tabControl1.SelectedTab = tabPage3;
        }

        private void button22_Click(object sender, EventArgs e)
        {
            // ย้ายไปยังหน้าTabpage4 ซึ่งเป็นหน้าCheckout(จ่ายเงิน)
            tabControl1.SelectedTab = tabPage4;
        }

        private void button32_Click(object sender, EventArgs e)
        {
            // ขึ้นกล่องข้อความว่า Download สำเร็จ และขอบคุณสำหรับการ Download
            MessageBox.Show("Thankyou for Download", "Downloaded Successful");
        }

        private void button33_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage6; // ย้ายไปยังหน้าTabpage6 ซึ่งเป็นหน้เาLobby
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameDragon gameDragon = new GameDragon(this);
            gameDragon.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameAlanWake gameAlanWake = new GameAlanWake(this);
            gameAlanWake.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameFrankStone gameFrankStone = new GameFrankStone(this);
            gameFrankStone.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameConrad gameConrad = new GameConrad(this);
            gameConrad.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameUntill gameUntill = new GameUntill(this);
            gameUntill.Show();
        }

        private void button23_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameOutlaw gameOutlaw = new GameOutlaw(this);
            gameOutlaw.Show();
        }

        private void button24_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameSims4 gameSims4 = new GameSims4(this);
            gameSims4.Show();
        }

        private void button25_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameBabyBlues gameBabyBlues = new GameBabyBlues(this);
            gameBabyBlues.Show();
        }

        private void button26_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameCoreBorn gameCoreBorn = new GameCoreBorn(this);
            gameCoreBorn.Show();
        }

        private void button27_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameSamuel gameSamuel = new GameSamuel(this);
            gameSamuel.Show();
        }

        private void button30_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameRd2 gameRd2 = new GameRd2(this);
            gameRd2.Show();
        }

        private void button31_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameFFX gameFFX = new GameFFX(this);
            gameFFX.Show();
        }

        private void button34_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage6; // ย้ายไปยังหน้าTabpage6 ซึ่งเป็นหน้เาLobby
        }

        private void button57_Click(object sender, EventArgs e)
        {

        }

        private void button58_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameNoMore gameNoMore = new GameNoMore(this);
            gameNoMore.Show();
        }

        private void button59_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameFrostpunk gameFrostpunk = new GameFrostpunk(this);
            gameFrostpunk.Show();
        }

        private void button60_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameAsylum gameAsylum = new GameAsylum(this);
            gameAsylum.Show();
        }

        private void button61_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameTheBlackPool gameTheBlackPool = new GameTheBlackPool(this);
            gameTheBlackPool.Show();
        }

        private void button62_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameMechWarrior gameMechWarrior = new GameMechWarrior(this);
            gameMechWarrior.Show();
        }

        private void button63_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameCoralIsland gameCoralIsland = new GameCoralIsland(this);
            gameCoralIsland.Show();
        }

        private void button64_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameRepublic gameRepublic = new GameRepublic(this);
            gameRepublic.Show();
        }

        private void button65_Click(object sender, EventArgs e)
        {
            GameSekiro gameSekiro = new GameSekiro(this);
            gameSekiro.Show();
        }

        private void button70_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameDawnOf gameDawnOf = new GameDawnOf(this);
            gameDawnOf.Show();
        }

        private void button69_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameBloodWest gameBloodWest = new GameBloodWest(this);
            gameBloodWest.Show();
        }

        private void button66_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameDiablo gameDiablo = new GameDiablo(this);
            gameDiablo.Show();
        }

        private void button67_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameCrimeScene gameCrimeScene = new GameCrimeScene(this);
            gameCrimeScene.Show();
        }

        private void button68_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GamePartyAnimal gamePartyAnimal = new GamePartyAnimal(this);
            gamePartyAnimal.Show();
        }

        private void button71_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameTheBridgeCurse gameTheBridgeCurse = new GameTheBridgeCurse();
            gameTheBridgeCurse.Show();
        }

        private void button72_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameWitchIt gameWitchIt = new GameWitchIt(this);
            gameWitchIt.Show();
        }

        private void button73_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameHogwart gameHogwart = new GameHogwart(this);
            gameHogwart.Show();
        }

        private void button74_Click(object sender, EventArgs e)
        {
            // ขึ้นกล่องข้อความว่า รับเกมฟรีแล้ว เกมอยู่ในช่องเกมของของคุณ
            MessageBox.Show("Beholder Is In Your Inventory", "Claimed");
        }

        private void button75_Click(object sender, EventArgs e)
        {
            // ขึ้นกล่องข้อความว่า ยังไม่ถึงเวลา โปรดรอจนถึงวันที่กำหนด
            MessageBox.Show("Please Wait Untill Nov28", "It's not time yet!!");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            double CostofItem = 1899; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Jedi Fallen Order", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button18_Click(object sender, EventArgs e)
        {
            double CostofItem = 704; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Grand Thefe Auto V", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button35_Click(object sender, EventArgs e)
        {
            double CostofItem = 1249; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Grounded", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button36_Click(object sender, EventArgs e)
        {
            double CostofItem = 1032; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("HELLDIVERS™ 2", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button37_Click(object sender, EventArgs e)
        {
            double CostofItem = 1790; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("NBA 2K25", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button39_Click(object sender, EventArgs e)
        {
            double CostofItem = 329; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Death's Gambit", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button40_Click(object sender, EventArgs e)
        {
            double CostofItem = 1250; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Alan Wake", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button38_Click(object sender, EventArgs e)
        {
            double CostofItem = 729; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("The Casting Of Frank Stone", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button41_Click(object sender, EventArgs e)
        {
            double CostofItem = 315; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Paranormal P.I.", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button42_Click(object sender, EventArgs e)
        {
            double CostofItem = 1990; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Untill Dawn", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button43_Click(object sender, EventArgs e)
        {

        }

        private void button28_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameDBDResident gameDBDResident = new GameDBDResident(this);
            gameDBDResident.Show();
        }

        private void button29_Click(object sender, EventArgs e)
        {
            // ขึ้นหน้าFormใหม่ที่เป็นFormของรายละเอียดเกม
            GameDBDTombRaider gameDBDTombRaider = new GameDBDTombRaider(this);
            gameDBDTombRaider.Show();
        }

        private void button45_Click(object sender, EventArgs e)
        {
            double CostofItem = 2399.25; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Star Wars Outlaws Gold Edition", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button46_Click(object sender, EventArgs e)
        {
            double CostofItem = 0; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("The Sims™ 4", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button47_Click(object sender, EventArgs e)
        {
            double CostofItem = 890.50; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Baby Blues Nightmares-Toddler Horror Game", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button48_Click(object sender, EventArgs e)
        {
            double CostofItem = 295; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("CoreBorn", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button49_Click(object sender, EventArgs e)
        {
            double CostofItem = 129; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Samuel Sage: The Mystery at Penby Inn", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button80_Click(object sender, EventArgs e)
        {
            double CostofItem = 590; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("No More Room in Hell 2", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button81_Click(object sender, EventArgs e)
        {
            double CostofItem = 809; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Frostpunk 2", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button82_Click(object sender, EventArgs e)
        {
            double CostofItem = 178; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Asylum Nightmares", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button83_Click(object sender, EventArgs e)
        {
            double CostofItem = 400; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("The Black Pool", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button85_Click(object sender, EventArgs e)
        {
            double CostofItem = 899; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("MechWarrior 5: Clans", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button84_Click(object sender, EventArgs e)
        {
            double CostofItem = 580; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Coral Island", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button86_Click(object sender, EventArgs e)
        {
            double CostofItem = 495; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Republic of Piraters", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button87_Click(object sender, EventArgs e)
        {
            double CostofItem = 2099; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Sekiro™: Shadows Die Twice", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button92_Click(object sender, EventArgs e)
        {
            double CostofItem = 1049; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Diablo® IV", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button93_Click(object sender, EventArgs e)
        {
            double CostofItem = 320; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Crime Scene Cleaner", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button94_Click(object sender, EventArgs e)
        {
            double CostofItem = 439; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Party Animals", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button95_Click(object sender, EventArgs e)
        {
            double CostofItem = 495; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Blood West", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button88_Click(object sender, EventArgs e)
        {
            double CostofItem = 400; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Dawn of Defiance", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button89_Click(object sender, EventArgs e)
        {
            double CostofItem = 495; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("The Bridge Curse 2", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button90_Click(object sender, EventArgs e)
        {
            double CostofItem = 400; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Witch It", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button91_Click(object sender, EventArgs e)
        {
            double CostofItem = 1890; // ราคาของเกม
            double TaxRate = 7; // ภาษี 7%

            AddDataToGrid("Hogwarts Legacy", 1, CostofItem, TaxRate);

            AddCost(); // คำนวณยอดรวมทั้งหมด
        }

        private void button79_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage4; // ย้ายไปยังหน้าTabpage4 ซึ่งเป็นหน้าCheckout(จ่ายเงิน)
        }

        private void tabPage7_Click(object sender, EventArgs e)
        {

        }

        private void button73_Click_1(object sender, EventArgs e)
        {
            GameHogwart gameHogwart = new GameHogwart(this);
            gameHogwart.Show();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            // ตรวจสอบว่า lblTotal.Text มีข้อความหรือไม่ (ไม่ใช่ค่าว่างหรือ null)
            if (!string.IsNullOrEmpty(lblTotal.Text))
            {
                // ถ้า lblTotal.Text มีค่า ให้แสดงข้อความใน MessageBox โดยรวมยอดรวม (lblTotal.Text) และแจ้งขอบคุณ
                MessageBox.Show("Total is  " + lblTotal.Text, "Thankyou for your Purchase");
            }
            else
            {
                // ถ้า lblTotal.Text ไม่มีค่า (ค่าว่างหรือ null) ให้แสดงข้อความแจ้งว่าไม่มีสินค้าในตะกร้า
                MessageBox.Show("Your Cart is Empty Please go back to Shopping", "Cart Empty");
            }
        }


        private void button43_Click_1(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in this.dataGridView1.SelectedRows) // วนลูปผ่านแต่ละแถวที่ถูกเลือกใน DataGridView (SelectedRows)
            {
                dataGridView1.Rows.Remove(row); // ลบแถวที่เลือกออกจาก DataGridView
            }
            AddCost(); // อัปเดตยอดรวมค่าใช้จ่ายในตะกร้าสินค้า (ฟังก์ชัน AddCost)
            UpdateQuantityLabel(); // อัปเดต Label ที่แสดงจำนวนสินค้าในตะกร้า (ฟังก์ชัน UpdateQuantityLabel)
            UpdateQuantityLabel2(); // อัปเดต Label อื่น ๆ ที่เกี่ยวข้องกับจำนวนสินค้า (ฟังก์ชัน UpdateQuantityLabel2)
        }

        private void button54_Click(object sender, EventArgs e)
        {
            // ขึ้นกล่องข้อความชื่อFanpage
            MessageBox.Show("JacFoon", "Our Fanpage is");
        }

        private void button55_Click(object sender, EventArgs e)
        {
            // ขึ้นกล่องข้อความชิ้อTwitter
            MessageBox.Show("JacFoon_Official", "Our Twitter is");
        }

        private void button56_Click(object sender, EventArgs e)
        {
            // ขึ้นกล่องข้อความชื่อช่องYoutube
            MessageBox.Show("JacFoon", "Our Youtube is");
        }

        private void button78_Click(object sender, EventArgs e)
        {
            // ขึ้นกล่องข้อความDownloadสำเร็จและขอบคุณสำหรับการDownload
            MessageBox.Show("Thankyou for Download", "Downloaded Successful");
        }

        private void button44_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage6; // ย้ายไปยังหน้าTabpage6
        }

        private void button50_Click(object sender, EventArgs e)
        {
            // ตรวจสอบว่า lblTotal.Text มีค่า (ไม่ใช่ค่าว่างหรือ null)
            if (!string.IsNullOrEmpty(lblTotal.Text))
            {
                // ถ้า lblTotal.Text มีค่า (เช่น มีการคำนวณยอดรวม) จะแสดงข้อความที่แสดงยอดรวมสินค้าใน MessageBox
                MessageBox.Show("Total is  " + lblTotal.Text, "Thankyou for your Purchase");
            }
            else
            {
                // ถ้า lblTotal.Text ไม่มีค่า (ค่าว่างหรือ null) จะแสดงข้อความเตือนว่า "ตะกร้าว่าง"
                MessageBox.Show("Your Cart is Empty Please go back to Shopping", "Cart Empty");
            }
        }

        private void button76_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage6; // ย้ายไปยังหน้าTabpage6 ซึ่งเป็นหน้เาLobby
        }

        private void button77_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage3; // ย้ายไปยังหน้าTabpage6 ซึ่งเป็นหน้เาLobby
        }
    }
}
