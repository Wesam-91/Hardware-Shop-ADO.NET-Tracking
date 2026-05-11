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
    public partial class ManufacturerInsert : Form
    {
        string conString = System.Configuration.ConfigurationManager.ConnectionStrings["Part2_Ado.noet.Properties.Settings.CHIPSConnectionString"].ConnectionString;

        public ManufacturerInsert()
        {
            InitializeComponent();
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                try
                {
                    con.Open();

                    string insertMan = @"INSERT INTO Manufacturer (Manufacturer_ID, Name, Country) 
                                        VALUES (@ID, @Name, @Country)";

                    using (SqlCommand cmdMan = new SqlCommand(insertMan, con))
                    {
                        cmdMan.Parameters.AddWithValue("@ID", Manufacturer_ID.Text);
                        cmdMan.Parameters.AddWithValue("@Name", ManufacturerName.Text);
                        cmdMan.Parameters.AddWithValue("@Country", Country.Text);

                        cmdMan.ExecuteNonQuery();
                    }

                    string insertAddr = @"INSERT INTO Address (Manufacturer_ID, Address) 
                                             VALUES (@ManID, @Addr)";

                    using (SqlCommand cmdAddr = new SqlCommand(insertAddr, con))
                    {
                        cmdAddr.Parameters.AddWithValue("@ManID", Manufacturer_ID.Text);
                        cmdAddr.Parameters.AddWithValue("@Addr", Address_Text.Text);

                        cmdAddr.ExecuteNonQuery();
                    }

                    MessageBox.Show("Manufacturer Successfully Added!");
                    this.Close();
                }
                catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                {
                    try
                    {
                        string insertAddr = @"INSERT INTO Address (Manufacturer_ID, Address) 
                                             VALUES (@ManID, @Addr)";

                        using (SqlCommand cmdAddr = new SqlCommand(insertAddr, con))
                        {
                            cmdAddr.Parameters.AddWithValue("@ManID", Manufacturer_ID.Text);
                            cmdAddr.Parameters.AddWithValue("@Addr", Address_Text.Text);

                            cmdAddr.ExecuteNonQuery();
                        }

                        MessageBox.Show("Added", "Success");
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