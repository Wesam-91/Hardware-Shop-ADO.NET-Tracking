using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Part2_Ado.noet
{
    public partial class ProcessorInsert : Form
    {
        string conString = @"Data Source=WESOPC\SQLEXPRESS;Initial Catalog=CHIPS;Integrated Security=SSPI";

        public ProcessorInsert()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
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
            using (SqlConnection con = new SqlConnection(conString))
            {
                try
                {
                    con.Open();

                    string insertProcessor = @"INSERT INTO Processor (Processor_ID, Name, Price, Architecture, Core_Count, Base_Clock, Minimum_Voltage, Maximum_Voltage, Max_Clock, max_temperature, Quantity, Manufacturer_ID) 
                                        VALUES (@ID, @Name, @Price, @Arch, @Cores, @BaseC, @MinV, @MaxV, @MaxC, @MaxT, @Qty, @ManID)";

                    using (SqlCommand cmdProc = new SqlCommand(insertProcessor, con))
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

                    string insertProtocol = @"INSERT INTO Processor_Protocol (Processor_ID, Protocol_ID, Lane_Count) 
                                             VALUES (@ProcID, @ProtID, @Lanes)";

                    using (SqlCommand cmdProt = new SqlCommand(insertProtocol, con))
                    {
                        cmdProt.Parameters.AddWithValue("@ProcID", Processor_ID.Text);
                        cmdProt.Parameters.AddWithValue("@ProtID", Protocol_Id_combo.SelectedValue);
                        cmdProt.Parameters.AddWithValue("@Lanes", Lane_Count.Text);

                        cmdProt.ExecuteNonQuery();
                    }

                    MessageBox.Show("Component Successfully Added to Inventory!");
                    this.Close();
                }
                catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                {
                    try
                    {
                        string insertProtocol = @"INSERT INTO Processor_Protocol (Processor_ID, Protocol_ID, Lane_Count) 
                                        VALUES (@ProcID, @ProtID, @Lanes)";

                        using (SqlCommand cmdProt = new SqlCommand(insertProtocol, con))
                        {
                            cmdProt.Parameters.AddWithValue("@ProcID", Processor_ID.Text);
                            cmdProt.Parameters.AddWithValue("@ProtID", Protocol_Id_combo.SelectedValue);
                            cmdProt.Parameters.AddWithValue("@Lanes", Lane_Count.Text);
                            cmdProt.ExecuteNonQuery();
                        }

                        MessageBox.Show("Inventory successfully updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}