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
    public partial class Wallet_Management_Form : Form
    {
        DBAccess db = new DBAccess();

        public Wallet_Management_Form()
        {
            InitializeComponent();
        }

        private void Wallet_Management_Form_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("CreateWallet", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Customer_ID", Convert.ToInt32(tbCustomerID.Text));
                    cmd.Parameters.AddWithValue("@Balance", Convert.ToDecimal(tbBalance.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Wallet creation request completed!");
                ClearFields();
                LoadWallets();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadWallets();
        }

        private void LoadWallets()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT Wallet_ID, Customer_ID, Balance FROM Wallet", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvWallets.DataSource = dt;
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
                        "SELECT Wallet_ID, Customer_ID, Balance FROM Wallet WHERE Wallet_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbWalletID.Text));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvWallets.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        tbCustomerID.Text = dt.Rows[0]["Customer_ID"].ToString();
                        tbBalance.Text = dt.Rows[0]["Balance"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Wallet not found!");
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
                        "UPDATE Wallet SET Customer_ID=@customer, Balance=@balance WHERE Wallet_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbWalletID.Text));
                    cmd.Parameters.AddWithValue("@customer", Convert.ToInt32(tbCustomerID.Text));
                    cmd.Parameters.AddWithValue("@balance", Convert.ToDecimal(tbBalance.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Wallet updated successfully!" : "Wallet not found!");
                }

                LoadWallets();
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
                        "DELETE FROM Wallet WHERE Wallet_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbWalletID.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Wallet deleted successfully!" : "Wallet not found!");
                }

                ClearFields();
                LoadWallets();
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
            tbWalletID.Clear();
            tbCustomerID.Clear();
            tbBalance.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
