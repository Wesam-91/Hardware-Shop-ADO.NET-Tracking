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
    public partial class ComponentInsert : Form
    {
        string conString = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;
        public ComponentInsert()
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

                    string insertComponent = @"INSERT INTO Component (Component_ID, Name, Type, Impedance, Material, Minimum_Voltage, Maximum_Voltage, Max_Clock, Price) 
                                        VALUES (@ID, @Name, @Type, @Imp, @Mat, @MinV, @MaxV, @MaxC, @Price)";

                    using (SqlCommand cmdComp = new SqlCommand(insertComponent, con))
                    {
                        cmdComp.Parameters.AddWithValue("@ID", Component_ID.Text);
                        cmdComp.Parameters.AddWithValue("@Name", ComponentName.Text);
                        cmdComp.Parameters.AddWithValue("@Type", Type.Text);
                        cmdComp.Parameters.AddWithValue("@Imp", Impedance.Text);
                        cmdComp.Parameters.AddWithValue("@Mat", Material.Text);
                        cmdComp.Parameters.AddWithValue("@MinV", Min_Voltage.Text);
                        cmdComp.Parameters.AddWithValue("@MaxV", Max_Voltage.Text);
                        cmdComp.Parameters.AddWithValue("@MaxC", Max_Clock.Text);
                        cmdComp.Parameters.AddWithValue("@Price", Price.Text);

                        cmdComp.ExecuteNonQuery();
                    }

                    string insertPackage = @"INSERT INTO Component_Package (Component_ID, Package_ID, Quantity, max_temperature) 
                                             VALUES (@CompID, @PackID, @Qty, @MaxT)";

                    using (SqlCommand cmdPack = new SqlCommand(insertPackage, con))
                    {
                        cmdPack.Parameters.AddWithValue("@CompID", Component_ID.Text);
                        cmdPack.Parameters.AddWithValue("@PackID", Package_Id_combo.SelectedValue);
                        cmdPack.Parameters.AddWithValue("@Qty", Quantity.Text);
                        cmdPack.Parameters.AddWithValue("@MaxT", Max_Temp.Text);

                        cmdPack.ExecuteNonQuery();
                    }

                    MessageBox.Show("Component Successfully Added to Inventory!");
                    this.Close();
                }
                catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                {
                    try
                    {
                        string insertPackage = @"INSERT INTO Component_Package (Component_ID, Package_ID, Quantity, max_temperature) 
                                         VALUES (@CompID, @PackID, @Qty, @MaxT)";

                        using (SqlCommand cmdPack = new SqlCommand(insertPackage, con))
                        {
                            cmdPack.Parameters.AddWithValue("@CompID", Component_ID.Text);
                            cmdPack.Parameters.AddWithValue("@PackID", Package_Id_combo.SelectedValue);
                            cmdPack.Parameters.AddWithValue("@Qty", Quantity.Text);
                            cmdPack.Parameters.AddWithValue("@MaxT", Max_Temp.Text);

                            cmdPack.ExecuteNonQuery();
                        }

                        MessageBox.Show("Inventory updated with new package details!");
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