using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Part2_Ado.noet
{
    public partial class MANUFACTURERUpdate : Form
    {
        string originalAddress = "";

        public MANUFACTURERUpdate(string id, string name, string country, string address)
        {
            InitializeComponent();

            Manufacturer_ID.Text = id;
            ManufacturerName.Text = name;
            Country.Text = country;
            Address_Text.Text = address;

            originalAddress = address;
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conString))
            {
                try
                {
                    con.Open();

                    string updateManufacturer = "UPDATE Manufacturer SET Name = @Name, Country = @Country WHERE Manufacturer_ID = @ID";
                    using (SqlCommand cmd = new SqlCommand(updateManufacturer, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", Manufacturer_ID.Text);
                        cmd.Parameters.AddWithValue("@Name", ManufacturerName.Text);
                        cmd.Parameters.AddWithValue("@Country", Country.Text);
                        cmd.ExecuteNonQuery();
                    }

                    string updateAddress = "UPDATE Address SET Address = @NewAddress WHERE Manufacturer_ID = @ID AND Address = @OldAddress";
                    using (SqlCommand cmd2 = new SqlCommand(updateAddress, con))
                    {
                        cmd2.Parameters.AddWithValue("@ID", Manufacturer_ID.Text);
                        cmd2.Parameters.AddWithValue("@NewAddress", Address_Text.Text);
                        cmd2.Parameters.AddWithValue("@OldAddress", originalAddress);
                        cmd2.ExecuteNonQuery();
                    }

                    MessageBox.Show("Record updated successfully!");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating record: " + ex.Message);
                }
            }
        }
    }
}