using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Part2_Ado.noet
{
    public partial class ComponentUpdate : Form
    {
        string originalPackageID = "";

        public ComponentUpdate(string id, string name, string type, string imp, string mat, string price, string minV, string maxV, string maxC, string qty, string maxT, string packID)
        {
            InitializeComponent();
            LoadComboBoxes();

            Component_ID.Text = id;
            ComponentName.Text = name;
            Type.Text = type;
            Impedance.Text = imp;
            Material.Text = mat;
            Price.Text = price;
            Min_Voltage.Text = minV;
            Max_Voltage.Text = maxV;
            Max_Clock.Text = maxC;
            Quantity.Text = qty;
            Max_Temp.Text = maxT;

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
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                try
                {
                    con.Open();

                    string updateComponent = @"UPDATE Component SET Name=@Name, Type=@Type, Impedance=@Imp, Material=@Mat, 
                                               Minimum_Voltage=@MinV, Maximum_Voltage=@MaxV, Max_Clock=@MaxC, Price=@Price 
                                               WHERE Component_ID=@ID";
                    using (SqlCommand cmdComp = new SqlCommand(updateComponent, con))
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

                    string updatePackage = @"UPDATE Component_Package SET Package_ID=@PackID, Quantity=@Qty, max_temperature=@MaxT 
                                             WHERE Component_ID=@CompID AND Package_ID=@OldPackID";
                    using (SqlCommand cmdPack = new SqlCommand(updatePackage, con))
                    {
                        cmdPack.Parameters.AddWithValue("@CompID", Component_ID.Text);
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
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}