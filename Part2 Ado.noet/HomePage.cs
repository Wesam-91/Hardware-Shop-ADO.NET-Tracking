using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Part2_Ado.noet
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
            panel2.Visible = false;
            string iconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Img", "asu.ico");

                this.Icon = new System.Drawing.Icon(iconPath);
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Man_Click(object sender, EventArgs e)
        {
            MANUFACTURERForm f = new MANUFACTURERForm();
            panel2.Visible = true;
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            this.panel1.Controls.Clear();
            this.panel1.Controls.Add(f); 
            this.Text = "Manufacturer Form";
            f.Show();

        }
        private void Component_Click(object sender, EventArgs e)
        {
            COMPONENTForm f = new COMPONENTForm();
            panel2.Visible = true;
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            this.panel1.Controls.Clear();
            this.panel1.Controls.Add(f);
            this.Text = "Component Form";
            f.Show();

        }

        private void IC_Click(object sender, EventArgs e)
        {
            ICForm f = new ICForm();
            panel2.Visible = true;
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            this.panel1.Controls.Clear();
            this.panel1.Controls.Add(f);
            this.Text = "ICs Form";
            f.Show();
        }

        private void Proc_Click(object sender, EventArgs e)
        {
            ProcessorForm f = new ProcessorForm();
            panel2.Visible = true;
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            this.panel1.Controls.Clear();
            this.panel1.Controls.Add(f);
            this.Text = "Processors Form";
            f.Show();

        }

        private void HomePageBtn_Click(object sender, EventArgs e)
        {
            HomePage f = new HomePage();
            panel2.Visible = false;
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            this.panel1.Controls.Clear();
            this.panel1.Controls.Add(f);
            this.Text = "Home Page";
            f.Show();
        }
    }
}
