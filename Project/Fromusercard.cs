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
    public partial class Fromusercard : Form
    {
        public Fromusercard()
        {
            InitializeComponent();
            var uid = label1.Parent.PointToScreen(label1.Location);
            var uname = label2.Parent.PointToScreen(label2.Location);
            var ugender = label3.Parent.PointToScreen(label3.Location);
            var ustatus = label4.Parent.PointToScreen(label4.Location);

            uid = pictureBox1.PointToClient(uid);
            uname = pictureBox1.PointToClient(uname);
            ugender = pictureBox1.PointToClient(ugender);
            ustatus = pictureBox1.PointToClient(ustatus);

            label1.Parent = pictureBox1;
            label1.Location = uid;
            label1.BackColor = Color.Transparent;
            label2.Parent = pictureBox1;
            label2.Location = uname;
            label2.BackColor = Color.Transparent;
            label3.Parent = pictureBox1;
            label3.Location = ugender;
            label3.BackColor = Color.Transparent;
            label4.Parent = pictureBox1;
            label4.Location = ustatus;
            label4.BackColor = Color.Transparent;
        }
        public void Fromusercard_Load(object sender, EventArgs e)
        {
            label1.Text = UserIDClass.AAA;
            label2.Text = UserIDClass.BAA;
            label3.Text = UserIDClass.Cstatus;
            label4.Text = UserIDClass.Cgender;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
