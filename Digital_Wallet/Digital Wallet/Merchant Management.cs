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
using System.Xml.Linq;

namespace Digital_Wallet
{
    public partial class Merchant_Management : Form
    {
        DBAccess db = new DBAccess();

        public Merchant_Management()
        {
            InitializeComponent();
        }

        private void Merchant_Management_Load(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Merchant (Name, Category, Phone, Email) VALUES (@name, @category, @phone, @email)", con);

                    cmd.Parameters.AddWithValue("@name", tbName.Text);
                    cmd.Parameters.AddWithValue("@category", tbAdress.Text);
                   
                    cmd.Parameters.AddWithValue("@phone", tbPhone.Text);
                    cmd.Parameters.AddWithValue("@email", tbEmail.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Merchant added successfully!");
                ClearFields();
                LoadMerchants();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadMerchants();
        }

        private void LoadMerchants()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM Merchant", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMerchants.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT * FROM Merchant WHERE Merchant_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbMerchantID.Text));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvMerchants.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        tbName.Text = dt.Rows[0]["Name"].ToString();
                       
                        tbPhone.Text = dt.Rows[0]["Phone"].ToString();
                        tbEmail.Text = dt.Rows[0]["Email"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Merchant not found!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Merchant SET Name=@name, Category=@category, Phone=@phone, Email=@email WHERE Merchant_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbMerchantID.Text));
                    cmd.Parameters.AddWithValue("@name", tbName.Text);
                    cmd.Parameters.AddWithValue("@category", tbAdress.Text);
                  
                    cmd.Parameters.AddWithValue("@phone", tbPhone.Text);
                    cmd.Parameters.AddWithValue("@email", tbEmail.Text);

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Merchant updated successfully!" : "Merchant not found!");
                }

                LoadMerchants();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Merchant WHERE Merchant_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbMerchantID.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Merchant deleted successfully!" : "Merchant not found!");
                }

                ClearFields();
                LoadMerchants();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            tbMerchantID.Clear();
            tbName.Clear();
         
            tbPhone.Clear();
            tbEmail.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
