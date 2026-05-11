using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Part2_Ado.noet
{
    public partial class ProcessorUpdate : Form
    {
        string originalProtocolID = "";

        public ProcessorUpdate(string id, string name, string price, string arch, string cores, string baseC, string minV, string maxV, string maxC, string maxT, string qty, string manID, string protID, string lanes)
        {
            InitializeComponent();
            LoadComboBoxes();

            Processor_ID.Text = id;
            ProcessorName.Text = name;
            Price.Text = price;
            Architecture.Text = arch;
            Core_Count.Text = cores;
            Base_Clock.Text = baseC;
            Min_Voltage.Text = minV;
            Max_Voltage.Text = maxV;
            Max_Clock.Text = maxC;
            Max_Temp.Text = maxT;
            Quantity.Text = qty;
            Lane_Count.Text = lanes;

            Manufacturer_Id_combo.SelectedValue = manID;
            Protocol_Id_combo.SelectedValue = protID;

            originalProtocolID = protID;
        }

        private void LoadComboBoxes()
        {
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                try
                {
                    con.Open();

                    SqlCommand cmdMan = new SqlCommand("SELECT Manufacturer_ID, Name FROM Manufacturer", con);
                    SqlDataAdapter daMan = new SqlDataAdapter(cmdMan);
                    DataTable dtMan = new DataTable();
                    daMan.Fill(dtMan);
                    Manufacturer_Id_combo.DataSource = dtMan;
                    Manufacturer_Id_combo.DisplayMember = "Name";
                    Manufacturer_Id_combo.ValueMember = "Manufacturer_ID";

                    SqlCommand cmdProt = new SqlCommand("SELECT Protocol_ID, Name FROM Protocol", con);
                    SqlDataAdapter daProt = new SqlDataAdapter(cmdProt);
                    DataTable dtProt = new DataTable();
                    daProt.Fill(dtProt);
                    Protocol_Id_combo.DataSource = dtProt;
                    Protocol_Id_combo.DisplayMember = "Name";
                    Protocol_Id_combo.ValueMember = "Protocol_ID";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                try
                {
                    con.Open();

                    string updateProcessor = @"UPDATE Processor SET Name=@Name, Price=@Price, Architecture=@Arch, 
                                               Core_Count=@Cores, Base_Clock=@BaseC, Minimum_Voltage=@MinV, 
                                               Maximum_Voltage=@MaxV, Max_Clock=@MaxC, max_temperature=@MaxT, 
                                               Quantity=@Qty, Manufacturer_ID=@ManID WHERE Processor_ID=@ID";
                    using (SqlCommand cmdProc = new SqlCommand(updateProcessor, con))
                    {
                        cmdProc.Parameters.AddWithValue("@ID", Processor_ID.Text);
                        cmdProc.Parameters.AddWithValue("@Name", ProcessorName.Text);
                        cmdProc.Parameters.AddWithValue("@Price", Price.Text);
                        cmdProc.Parameters.AddWithValue("@Arch", Architecture.Text);
                        cmdProc.Parameters.AddWithValue("@Cores", Core_Count.Text);
                        cmdProc.Parameters.AddWithValue("@BaseC", Base_Clock.Text);
                        cmdProc.Parameters.AddWithValue("@MinV", Min_Voltage.Text);
                        cmdProc.Parameters.AddWithValue("@MaxV", Max_Voltage.Text);
                        cmdProc.Parameters.AddWithValue("@MaxC", Max_Clock.Text);
                        cmdProc.Parameters.AddWithValue("@MaxT", Max_Temp.Text);
                        cmdProc.Parameters.AddWithValue("@Qty", Quantity.Text);
                        cmdProc.Parameters.AddWithValue("@ManID", Manufacturer_Id_combo.SelectedValue);
                        cmdProc.ExecuteNonQuery();
                    }

                    string updateProtocol = @"UPDATE Processor_Protocol SET Protocol_ID=@ProtID, Lane_Count=@Lanes 
                                              WHERE Processor_ID=@ProcID AND Protocol_ID=@OldProtID";
                    using (SqlCommand cmdProt = new SqlCommand(updateProtocol, con))
                    {
                        cmdProt.Parameters.AddWithValue("@ProcID", Processor_ID.Text);
                        cmdProt.Parameters.AddWithValue("@ProtID", Protocol_Id_combo.SelectedValue);
                        cmdProt.Parameters.AddWithValue("@Lanes", Lane_Count.Text);
                        cmdProt.Parameters.AddWithValue("@OldProtID", originalProtocolID);
                        cmdProt.ExecuteNonQuery();
                    }

                    MessageBox.Show("Component Successfully Updated!");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}