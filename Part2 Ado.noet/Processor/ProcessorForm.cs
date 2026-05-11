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
    public partial class ProcessorForm : Form
    {
        string constring = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;
        public ProcessorForm()
        {
            InitializeComponent();
            LoadProcessor();

        }
        void LoadProcessor()
        {
            SqlConnection con = new SqlConnection(constring);

            con.Open();

            SqlCommand cmd = new SqlCommand(@"Select P.*,Pro.Protocol_id ,Pro.Name AS Protocol_Name, Pro.Protocol_Type, Pro.Max_Clock AS Protocol_Clock, pp.*
                                FROM Processor AS P
                                Join Processor_Protocol AS PP on P.Processor_ID = PP.Processor_ID
                                Join Protocol AS Pro on PP.Protocol_ID = Pro.Protocol_ID", con);
            cmd.CommandType = CommandType.Text;

            SqlDataReader rdr = cmd.ExecuteReader();
            DataTable tbl_Processor = new DataTable();

            tbl_Processor.Columns.Add("Processor_ID");
            tbl_Processor.Columns.Add("Name");
            tbl_Processor.Columns.Add("Price");
            tbl_Processor.Columns.Add("Architecture");
            tbl_Processor.Columns.Add("Core_Count");
            tbl_Processor.Columns.Add("Base_Clock");
            tbl_Processor.Columns.Add("Minimum_Voltage");
            tbl_Processor.Columns.Add("Maximum_Voltage");
            tbl_Processor.Columns.Add("Max_Clock");
            tbl_Processor.Columns.Add("max_temperature");
            tbl_Processor.Columns.Add("Quantity");
            tbl_Processor.Columns.Add("Manufacturer_ID");

            tbl_Processor.Columns.Add("Protocol_ID");
            tbl_Processor.Columns.Add("ProtocolName");
            tbl_Processor.Columns.Add("Protocol_Type");
            tbl_Processor.Columns.Add("Protocol_Max_Clock");

            tbl_Processor.Columns.Add("Lane_Count");

            DataRow rowProcessor;
            while (rdr.Read())
            {
                rowProcessor = tbl_Processor.NewRow();
                rowProcessor["Processor_ID"] = rdr["Processor_ID"];
                rowProcessor["Name"] = rdr["Name"];
                rowProcessor["Price"] = rdr["Price"];
                rowProcessor["Architecture"] = rdr["Architecture"];
                rowProcessor["Core_Count"] = rdr["Core_Count"];
                rowProcessor["Base_Clock"] = rdr["Base_Clock"];
                rowProcessor["Minimum_Voltage"] = rdr["Minimum_Voltage"];
                rowProcessor["Maximum_Voltage"] = rdr["Maximum_Voltage"];
                rowProcessor["Max_Clock"] = rdr["Max_Clock"];
                rowProcessor["max_temperature"] = rdr["max_temperature"];
                rowProcessor["Quantity"] = rdr["Quantity"];
                rowProcessor["Manufacturer_ID"] = rdr["Manufacturer_ID"];

                rowProcessor["Protocol_ID"] = rdr["Protocol_id"];
                rowProcessor["ProtocolName"] = rdr["Protocol_Name"];
                rowProcessor["Protocol_Type"] = rdr["Protocol_Type"];
                rowProcessor["Protocol_Max_Clock"] = rdr["Protocol_Clock"];

                rowProcessor["Lane_Count"] = rdr["Lane_Count"];

                tbl_Processor.Rows.Add(rowProcessor);
            }

            rdr.Close();
            con.Close();

            this.dataGridView1.DataSource = tbl_Processor;
            this.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
        }

        

        private DataGridView dataGridView1;
        private Button Delete;
        private Button Insert;
        private Button Update;

        private void button1_Click(object sender, EventArgs e)
        {
            ProcessorInsert processorInsert = new ProcessorInsert();
            processorInsert.ShowDialog();
        }

        private Button Refresh;
        private void Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                int selectedProcessorId = Convert.ToInt32((dataGridView1.SelectedRows[0].Cells["Processor_ID"].Value));
                using (SqlConnection con = new SqlConnection(constring))
                {
                    try
                    {
                        con.Open();
                        string deleteQuery = "DELETE FROM Processor WHERE Processor_ID = @Processor_ID";
                        SqlCommand cmd = new SqlCommand(deleteQuery, con);
                        cmd.Parameters.AddWithValue("@Processor_ID", selectedProcessorId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Processor deleted successfully.");
                        LoadProcessor();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting Processor: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a Processor to delete.");
            }

        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string id = dataGridView1.CurrentRow.Cells["Processor_ID"].Value.ToString();
                string name = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
                string price = dataGridView1.CurrentRow.Cells["Price"].Value.ToString();
                string arch = dataGridView1.CurrentRow.Cells["Architecture"].Value.ToString();
                string cores = dataGridView1.CurrentRow.Cells["Core_Count"].Value.ToString();
                string baseC = dataGridView1.CurrentRow.Cells["Base_Clock"].Value.ToString();
                string minV = dataGridView1.CurrentRow.Cells["Minimum_Voltage"].Value.ToString();
                string maxV = dataGridView1.CurrentRow.Cells["Maximum_Voltage"].Value.ToString();
                string maxC = dataGridView1.CurrentRow.Cells["Max_Clock"].Value.ToString();
                string maxT = dataGridView1.CurrentRow.Cells["max_temperature"].Value.ToString();
                string qty = dataGridView1.CurrentRow.Cells["Quantity"].Value.ToString();
                string manID = dataGridView1.CurrentRow.Cells["Manufacturer_ID"].Value.ToString();
                string protID = dataGridView1.CurrentRow.Cells["Protocol_ID"].Value.ToString();
                string lanes = dataGridView1.CurrentRow.Cells["Lane_Count"].Value.ToString();

                ProcessorUpdate updateForm = new ProcessorUpdate(id, name, price, arch, cores, baseC, minV, maxV, maxC, maxT, qty, manID, protID, lanes);
                updateForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a row to update.");
            }
        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            LoadProcessor();
        }

        private void ProcessorForm_Load(object sender, EventArgs e)
        {

        }
    }
}