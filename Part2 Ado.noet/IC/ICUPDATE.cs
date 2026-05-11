using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Part2_Ado.noet
{
    public partial class ICUPDATE : Form
    {
        string originalPackageID = "";

        public ICUPDATE(string id, string name, string type, string tech, string price, string minV, string maxV, string maxC, string data, string manID, string packID, string qty, string maxT)
        {
            InitializeComponent();
            LoadComboBoxes();

            IC_ID.Text = id;
            ICName.Text = name;
            Type.Text = type;
            Tech.Text = tech;
            Price.Text = price;
            Min_Voltage.Text = minV;
            Max_Voltage.Text = maxV;
            Max_Clock.Text = maxC;
            Datasheet.Text = data;
            Quantity.Text = qty;
            Max_Temp.Text = maxT;

            Manfacturer_Id_combo.SelectedValue = manID;
            Package_Id_combo.SelectedValue = packID;

            originalPackageID = packID;
        }

        private void LoadComboBoxes()
        {
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;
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
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                try
                {
                    con.Open();

                    string updateIC = @"UPDATE IC SET Name=@Name, Type=@Type, Technology=@Tech, Price=@Price, 
                                        Minimum_Voltage=@MinV, Maximum_Voltage=@MaxV, Max_Clock=@MaxC, 
                                        Datasheet=@Data, Manufacturer_ID=@ManID WHERE IC_ID=@ID";
                    using (SqlCommand cmdIC = new SqlCommand(updateIC, con))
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

                    string updatePackage = @"UPDATE IC_Package SET Package_ID=@PackID, Quantity=@Qty, max_temperature=@MaxT 
                                             WHERE IC_ID=@ICID AND Package_ID=@OldPackID";
                    using (SqlCommand cmdPack = new SqlCommand(updatePackage, con))
                    {
                        cmdPack.Parameters.AddWithValue("@ICID", IC_ID.Text);
                        cmdPack.Parameters.AddWithValue("@PackID", Package_Id_combo.SelectedValue);
                        cmdPack.Parameters.AddWithValue("@Qty", Quantity.Text);
                        cmdPack.Parameters.AddWithValue("@MaxT", Max_Temp.Text);
                        cmdPack.Parameters.AddWithValue("@OldPackID", originalPackageID);
                        cmdPack.ExecuteNonQuery();
                    }

                    MessageBox.Show("Component Successfully Updated!");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating data: " + ex.Message);
                }
            }
        }
    }
}