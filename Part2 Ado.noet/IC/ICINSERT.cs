using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Part2_Ado.noet
{
    public partial class ICINSERT : Form
    {
        string conString = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;

        public ICINSERT()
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

                    SqlCommand cmd = new SqlCommand("SELECT Manufacturer_ID, Name FROM Manufacturer", con);
                    SqlDataAdapter daMan = new SqlDataAdapter(cmd);
                    DataTable dtMan = new DataTable();
                    daMan.Fill(dtMan);

                    Manfacturer_Id_combo.DataSource = dtMan;
                    Manfacturer_Id_combo.DisplayMember = "Name";
                    Manfacturer_Id_combo.ValueMember = "Manufacturer_ID";

                    SqlCommand cmdPack = new SqlCommand("SELECT Package_ID, Package_Type FROM Package", con);
                    SqlDataAdapter daPack = new SqlDataAdapter(cmdPack);
                    DataTable dtPack = new DataTable();
                    daPack.Fill(dtPack);

                    Package_Id_combo.DataSource = dtPack;
                    Package_Id_combo.DisplayMember = "Package_Type";
                    Package_Id_combo.ValueMember = "Package_ID";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading dropdowns: " + ex.Message);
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

                    string insertIC = @"INSERT INTO IC (IC_ID, Name, Type, Technology, Price, Minimum_Voltage, Maximum_Voltage, Max_Clock, Datasheet, Manufacturer_ID) 
                                        VALUES (@ID, @Name, @Type, @Tech, @Price, @MinV, @MaxV, @MaxC, @Data, @ManID)";

                    using (SqlCommand cmdIC = new SqlCommand(insertIC, con))
                    {
                        cmdIC.Parameters.AddWithValue("@ID", IC_ID.Text);
                        cmdIC.Parameters.AddWithValue("@Name", ICName.Text);
                        cmdIC.Parameters.AddWithValue("@Type", Type.Text);
                        cmdIC.Parameters.AddWithValue("@Tech", Tech.Text);
                        cmdIC.Parameters.AddWithValue("@Price", Price.Text);
                        cmdIC.Parameters.AddWithValue("@MinV", Min_Voltage.Text);
                        cmdIC.Parameters.AddWithValue("@MaxV", Max_Voltage.Text);
                        cmdIC.Parameters.AddWithValue("@MaxC", Max_Clock.Text);
                        cmdIC.Parameters.AddWithValue("@Data", Datasheet.Text);
                        cmdIC.Parameters.AddWithValue("@ManID", Manfacturer_Id_combo.SelectedValue);

                        cmdIC.ExecuteNonQuery();
                    }

                    string insertPackage = @"INSERT INTO IC_Package (IC_ID, Package_ID, Quantity, max_temperature) 
                                             VALUES (@ICID, @PackID, @Qty, @MaxT)";

                    using (SqlCommand cmdPack = new SqlCommand(insertPackage, con))
                    {
                        cmdPack.Parameters.AddWithValue("@ICID", IC_ID.Text);
                        cmdPack.Parameters.AddWithValue("@PackID", Package_Id_combo.SelectedValue);
                        cmdPack.Parameters.AddWithValue("@Qty", Quantity.Text);
                        cmdPack.Parameters.AddWithValue("@MaxT", Max_Temp.Text);

                        cmdPack.ExecuteNonQuery();
                    }

                    MessageBox.Show("IC Successfully Added to Inventory!");
                    this.Close();
                }
                catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                {
                    try
                    {
                        string insertPackage = @"INSERT INTO IC_Package (IC_ID, Package_ID, Quantity, max_temperature) 
                                         VALUES (@ICID, @PackID, @Qty, @MaxT)";

                        using (SqlCommand cmdPack = new SqlCommand(insertPackage, con))
                        {
                            cmdPack.Parameters.AddWithValue("@ICID", IC_ID.Text);
                            cmdPack.Parameters.AddWithValue("@PackID", Package_Id_combo.SelectedValue);
                            cmdPack.Parameters.AddWithValue("@Qty", Quantity.Text);
                            cmdPack.Parameters.AddWithValue("@MaxT", Max_Temp.Text);

                            cmdPack.ExecuteNonQuery();
                        }

                        MessageBox.Show("Inventory successfully updated!", "Success");
                        this.Close();
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("Error updating package details: " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inserting data: " + ex.Message);
                }
            }
        }
    }
}
