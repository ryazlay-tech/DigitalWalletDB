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

namespace Digital_Wallet
{
   
    public partial class KYC_Management : Form
    {
        DBAccess db = new DBAccess();
        public KYC_Management()
        {
            InitializeComponent();
        }

        private void KYC_Management_Load(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO KYC (Customer_ID, Document_Type, Document_Number, Status) VALUES (@customer, @type, @number, @status)", con);

                    cmd.Parameters.AddWithValue("@customer", Convert.ToInt32(tbCustomerID.Text));
                    cmd.Parameters.AddWithValue("@type", tbDocumentType.Text);
                    cmd.Parameters.AddWithValue("@number", tbDocumentNumber.Text);
                    cmd.Parameters.AddWithValue("@status", tbStatus.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("KYC added successfully!");
                ClearFields();
                LoadKYC();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadKYC();
        }

        private void LoadKYC()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM KYC", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKYC.DataSource = dt;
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
                        "SELECT * FROM KYC WHERE KYC_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbKYCID.Text));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKYC.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        tbCustomerID.Text = dt.Rows[0]["Customer_ID"].ToString();
                        tbDocumentType.Text = dt.Rows[0]["Document_Type"].ToString();
                        tbDocumentNumber.Text = dt.Rows[0]["Document_Number"].ToString();
                        tbStatus.Text = dt.Rows[0]["Status"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("KYC record not found!");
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
                        "UPDATE KYC SET Customer_ID=@customer, Document_Type=@type, Document_Number=@number, Status=@status WHERE KYC_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbKYCID.Text));
                    cmd.Parameters.AddWithValue("@customer", Convert.ToInt32(tbCustomerID.Text));
                    cmd.Parameters.AddWithValue("@type", tbDocumentType.Text);
                    cmd.Parameters.AddWithValue("@number", tbDocumentNumber.Text);
                    cmd.Parameters.AddWithValue("@status", tbStatus.Text);

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "KYC updated successfully!" : "KYC record not found!");
                }

                LoadKYC();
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
                        "DELETE FROM KYC WHERE KYC_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbKYCID.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "KYC deleted successfully!" : "KYC record not found!");
                }

                ClearFields();
                LoadKYC();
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
            tbKYCID.Clear();
            tbCustomerID.Clear();
            tbDocumentType.Clear();
            tbDocumentNumber.Clear();
            tbStatus.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
