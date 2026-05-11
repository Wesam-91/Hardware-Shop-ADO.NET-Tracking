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
    public partial class ICForm : Form
    {
        string constring = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;
        public ICForm()
        {
            InitializeComponent();
            LoadIC();

        }
        void LoadIC() {
            SqlConnection con = new SqlConnection(constring);

            con.Open();

            SqlCommand cmd = new SqlCommand(@"Select * from IC AS I
                                            Join IC_Package AS IP on I.IC_ID = IP.IC_ID
                                            Join Package AS P on IP.Package_ID = P.Package_ID", con);
            cmd.CommandType = CommandType.Text;

            SqlDataReader rdr = cmd.ExecuteReader();
            DataTable tbl_IC = new DataTable();

            tbl_IC.Columns.Add("IC_ID");
            tbl_IC.Columns.Add("Name");
            tbl_IC.Columns.Add("Type");
            tbl_IC.Columns.Add("Technology");
            tbl_IC.Columns.Add("Price");
            tbl_IC.Columns.Add("Minimum_Voltage");
            tbl_IC.Columns.Add("Maximum_Voltage");
            tbl_IC.Columns.Add("Max_Clock");
            tbl_IC.Columns.Add("Datasheet");
            tbl_IC.Columns.Add("Manufacturer_ID");

            tbl_IC.Columns.Add("Package_ID");
            tbl_IC.Columns.Add("Number_of_Pins");
            tbl_IC.Columns.Add("Package_Type");
            tbl_IC.Columns.Add("Mounting_Style");

            tbl_IC.Columns.Add("Quantity");
            tbl_IC.Columns.Add("max_temperature");

            DataRow rowIC;

            while (rdr.Read()) {
                rowIC = tbl_IC.NewRow();
                rowIC["IC_ID"] = rdr["IC_ID"];
                rowIC["Name"] = rdr["Name"];
                rowIC["Type"] = rdr["Type"];
                rowIC["Technology"] = rdr["Technology"];
                rowIC["Price"] = rdr["Price"];
                rowIC["Minimum_Voltage"] = rdr["Minimum_Voltage"];
                rowIC["Maximum_Voltage"] = rdr["Maximum_Voltage"];
                rowIC["Max_Clock"] = rdr["Max_Clock"];
                rowIC["Datasheet"] = rdr["Datasheet"];
                rowIC["Manufacturer_ID"] = rdr["Manufacturer_ID"];

                rowIC["Package_ID"] = rdr["Package_ID"];
                rowIC["Number_of_Pins"] = rdr["Number_of_Pins"];
                rowIC["Package_Type"] = rdr["Package_Type"];
                rowIC["Mounting_Style"] = rdr["Mounting_Style"];

                rowIC["Quantity"] = rdr["Quantity"];
                rowIC["max_temperature"] = rdr["max_temperature"];

                tbl_IC.Rows.Add(rowIC);
            } 
        

            rdr.Close();
            con.Close();

            this.dataGridView1.DataSource = tbl_IC;
            this.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
        }
        private void Insert_Click(object sender, EventArgs e)
        {
            ICINSERT form = new ICINSERT();
            form.Show();

        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                int selectedICId = Convert.ToInt32((dataGridView1.SelectedRows[0].Cells["IC_ID"].Value));
                using (SqlConnection con = new SqlConnection(constring))
                {
                    try
                    {
                        con.Open();
                        string deleteQuery = "DELETE FROM IC WHERE IC_ID = @IC_ID";
                        SqlCommand cmd = new SqlCommand(deleteQuery, con);
                        cmd.Parameters.AddWithValue("@IC_ID", selectedICId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("IC deleted successfully.");
                        LoadIC();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting IC: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an IC to delete.");
            }

        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            LoadIC();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string id = dataGridView1.CurrentRow.Cells["IC_ID"].Value.ToString();
                string name = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
                string type = dataGridView1.CurrentRow.Cells["Type"].Value.ToString();
                string tech = dataGridView1.CurrentRow.Cells["Technology"].Value.ToString();
                string price = dataGridView1.CurrentRow.Cells["Price"].Value.ToString();
                string minV = dataGridView1.CurrentRow.Cells["Minimum_Voltage"].Value.ToString();
                string maxV = dataGridView1.CurrentRow.Cells["Maximum_Voltage"].Value.ToString();
                string maxC = dataGridView1.CurrentRow.Cells["Max_Clock"].Value.ToString();
                string data = dataGridView1.CurrentRow.Cells["Datasheet"].Value.ToString();
                string manID = dataGridView1.CurrentRow.Cells["Manufacturer_ID"].Value.ToString();
                string packID = dataGridView1.CurrentRow.Cells["Package_ID"].Value.ToString();
                string qty = dataGridView1.CurrentRow.Cells["Quantity"].Value.ToString();
                string maxT = dataGridView1.CurrentRow.Cells["max_temperature"].Value.ToString();

                ICUPDATE updateForm = new ICUPDATE(id, name, type, tech, price, minV, maxV, maxC, data, manID, packID, qty, maxT);
                updateForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a row to update.");
            }
        }
    }
}