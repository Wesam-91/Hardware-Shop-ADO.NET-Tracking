using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace Part2_Ado.noet
{
     public partial class MANUFACTURERForm : Form
    {
        string constring = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;
        public MANUFACTURERForm()
        {
            InitializeComponent();
            LoadManufacturer();
        }
        void LoadManufacturer() {
                SqlConnection con = new SqlConnection(constring);

                con.Open();

                SqlCommand cmd = new SqlCommand(@"Select * from Manufacturer AS M
                                                Join Address As A on M.Manufacturer_ID = A.Manufacturer_ID", con);
                cmd.CommandType = CommandType.Text;

                SqlDataReader rdr = cmd.ExecuteReader();
                DataTable tbl_Manufacturer = new DataTable();

                tbl_Manufacturer.Columns.Add("Manufacturer_ID");
                tbl_Manufacturer.Columns.Add("Name");
                tbl_Manufacturer.Columns.Add("Country");

                tbl_Manufacturer.Columns.Add("Address");


                DataRow rowManufacturer;
                while (rdr.Read())
                {
                    rowManufacturer = tbl_Manufacturer.NewRow();
                    rowManufacturer["Manufacturer_ID"] = rdr["Manufacturer_ID"];
                    rowManufacturer["Name"] = rdr["Name"];
                    rowManufacturer["Country"] = rdr["Country"];

                    rowManufacturer["Address"] = rdr["Address"];

                    tbl_Manufacturer.Rows.Add(rowManufacturer);
                }

                rdr.Close();
                con.Close();

                this.dataGridView1.DataSource = tbl_Manufacturer;
                this.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                this.dataGridView1.ReadOnly = true;
                this.dataGridView1.AllowUserToAddRows = false;
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button_4 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Top;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1176, 463);
            this.dataGridView1.TabIndex = 0;

            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.IndianRed;
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(259, 574);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 50);
            this.button1.TabIndex = 6;
            this.button1.Text = "Delete";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.Delete_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.Info;
            this.button2.Location = new System.Drawing.Point(137, 574);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(116, 50);
            this.button2.TabIndex = 8;
            this.button2.Text = "Update";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.Update_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(15, 574);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(116, 50);
            this.button3.TabIndex = 7;
            this.button3.Text = "Insert";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button1_Click);
            // 
            // button_4
            // 
            this.button_4.BackColor = System.Drawing.Color.Lime;
            this.button_4.Location = new System.Drawing.Point(3, 469);
            this.button_4.Name = "button_4";
            this.button_4.Size = new System.Drawing.Size(102, 41);
            this.button_4.TabIndex = 9;
            this.button_4.Text = "Refresh";
            this.button_4.UseVisualStyleBackColor = false;
            this.button_4.Click += new System.EventHandler(this.Refresh_Click);
            // 
            // MANUFACTURERForm
            // 
            this.ClientSize = new System.Drawing.Size(1176, 636);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button_4);
            this.Controls.Add(this.dataGridView1);
            this.Name = "MANUFACTURERForm";
            this.Load += new System.EventHandler(this.MANUFACTURERForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }
        private void Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                int selectedManufacturerId = Convert.ToInt32((dataGridView1.SelectedRows[0].Cells["Manufacturer_ID"].Value));
                using (SqlConnection con = new SqlConnection(constring))
                {
                    try
                    {
                        con.Open();
                        string deleteQuery = "DELETE FROM Manufacturer WHERE Manufacturer_ID = @Manufacturer_ID";
                        SqlCommand cmd = new SqlCommand(deleteQuery, con);
                        cmd.Parameters.AddWithValue("@Manufacturer_ID", selectedManufacturerId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Manufacturer deleted successfully.");
                        LoadManufacturer();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting Manufacturer: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an Manufacturer to delete.");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ManufacturerInsert manufacturerInsert = new ManufacturerInsert();
            manufacturerInsert.ShowDialog();
        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            LoadManufacturer();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string id = dataGridView1.CurrentRow.Cells["Manufacturer_ID"].Value.ToString();
                string name = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
                string country = dataGridView1.CurrentRow.Cells["Country"].Value.ToString();
                string address = dataGridView1.CurrentRow.Cells["Address"].Value.ToString();

                MANUFACTURERUpdate updateForm = new MANUFACTURERUpdate(id, name, country, address);
                updateForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a row to update.");
            }
        }

        private void MANUFACTURERForm_Load(object sender, EventArgs e)
        {

        }
    }
}