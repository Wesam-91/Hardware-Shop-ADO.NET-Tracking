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
    public partial class COMPONENTForm : Form
    {
        string conString = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;
        public COMPONENTForm()
        {
            InitializeComponent();
            LoadComponent();
        }

        void LoadComponent()
        {
            SqlConnection con = new SqlConnection(conString);

            con.Open();

            SqlCommand cmd = new SqlCommand(@"Select * from Component AS C
                                                Join Component_Package AS CP on C.Component_ID = CP.Component_ID
                                                Join Package AS P on CP.Package_ID = P.Package_ID", con);
            cmd.CommandType = CommandType.Text;

            SqlDataReader rdr = cmd.ExecuteReader();
            DataTable tbl_Component = new DataTable();

            tbl_Component.Columns.Add("Component_ID");
            tbl_Component.Columns.Add("Name");
            tbl_Component.Columns.Add("Type");
            tbl_Component.Columns.Add("Impedance");
            tbl_Component.Columns.Add("Material");
            tbl_Component.Columns.Add("Minimum_Voltage");
            tbl_Component.Columns.Add("Maximum_Voltage");
            tbl_Component.Columns.Add("Max_Clock");
            tbl_Component.Columns.Add("Price");

            tbl_Component.Columns.Add("Package_ID");
            tbl_Component.Columns.Add("Number_of_Pins");
            tbl_Component.Columns.Add("Package_Type");
            tbl_Component.Columns.Add("Mounting_Style");

            tbl_Component.Columns.Add("Quantity");
            tbl_Component.Columns.Add("max_temperature");

            DataRow rowComponent;

            while (rdr.Read())
            {
                rowComponent = tbl_Component.NewRow();
                rowComponent["Component_ID"] = rdr["Component_ID"];
                rowComponent["Name"] = rdr["Name"];
                rowComponent["Type"] = rdr["Type"];
                rowComponent["Impedance"] = rdr["Impedance"];
                rowComponent["Material"] = rdr["Material"];
                rowComponent["Minimum_Voltage"] = rdr["Minimum_Voltage"];
                rowComponent["Maximum_Voltage"] = rdr["Maximum_Voltage"];
                rowComponent["Max_Clock"] = rdr["Max_Clock"];
                rowComponent["Price"] = rdr["Price"];

                rowComponent["Package_ID"] = rdr["Package_ID"];
                rowComponent["Number_of_Pins"] = rdr["Number_of_Pins"];
                rowComponent["Package_Type"] = rdr["Package_Type"];
                rowComponent["Mounting_Style"] = rdr["Mounting_Style"];

                rowComponent["Quantity"] = rdr["Quantity"];
                rowComponent["max_temperature"] = rdr["max_temperature"];

                tbl_Component.Rows.Add(rowComponent);
            }

            rdr.Close();
            con.Close();

            this.dataGridView1.DataSource = tbl_Component;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Insert_Click(object sender, EventArgs e)
        {

        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                int selectedComponentId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Component_ID"].Value);
                using (SqlConnection con = new SqlConnection(conString))
                {
                    try
                    {
                        con.Open();
                        string deleteQuery = "DELETE FROM Component WHERE Component_ID = @Component_ID";
                        SqlCommand cmd = new SqlCommand(deleteQuery, con);
                        cmd.Parameters.AddWithValue("@Component_ID", selectedComponentId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Component deleted successfully.");
                        LoadComponent();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting Component: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a Component to delete.");
            }
        }

        private void Insert_Click_1(object sender, EventArgs e)
        {
            ComponentInsert componentInsert = new ComponentInsert();
            componentInsert.ShowDialog();
        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            LoadComponent();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string id = dataGridView1.CurrentRow.Cells["Component_ID"].Value.ToString();
                string name = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
                string type = dataGridView1.CurrentRow.Cells["Type"].Value.ToString();
                string imp = dataGridView1.CurrentRow.Cells["Impedance"].Value.ToString();
                string mat = dataGridView1.CurrentRow.Cells["Material"].Value.ToString();
                string minV = dataGridView1.CurrentRow.Cells["Minimum_Voltage"].Value.ToString();
                string maxV = dataGridView1.CurrentRow.Cells["Maximum_Voltage"].Value.ToString();
                string maxC = dataGridView1.CurrentRow.Cells["Max_Clock"].Value.ToString();
                string price = dataGridView1.CurrentRow.Cells["Price"].Value.ToString();
                string packID = dataGridView1.CurrentRow.Cells["Package_ID"].Value.ToString();
                string qty = dataGridView1.CurrentRow.Cells["Quantity"].Value.ToString();
                string maxT = dataGridView1.CurrentRow.Cells["max_temperature"].Value.ToString();

                ComponentUpdate updateForm = new ComponentUpdate(id, name, type, imp, mat, price, minV, maxV, maxC, qty, maxT, packID);
                updateForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a row to update.");
            }
        }
    }
}
