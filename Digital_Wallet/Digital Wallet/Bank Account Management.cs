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
    public partial class Bank_Account_Management : Form
    {
        DBAccess db = new DBAccess();
        public Bank_Account_Management()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Bank_Account_Management_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Bank_Account (Wallet_ID, Bank_Name, Account_No) VALUES (@wallet, @bank, @account)", con);

                    cmd.Parameters.AddWithValue("@wallet", Convert.ToInt32(tbWalletID.Text));
                    cmd.Parameters.AddWithValue("@bank", tbBankName.Text);
                    cmd.Parameters.AddWithValue("@account", tbAccountNo.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Bank account added successfully!");
                ClearFields();
                LoadBankAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadBankAccounts();
        }
        private void LoadBankAccounts()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT Account_ID, Wallet_ID, Bank_Name, Account_No FROM Bank_Account", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvBankAccounts.DataSource = dt;
                }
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
            tbAccountID.Clear();
            tbWalletID.Clear();
            tbBankName.Clear();
            tbAccountNo.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Bank_Account WHERE Account_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbAccountID.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Bank account deleted!" : "Bank account not found!");
                }

                ClearFields();
                LoadBankAccounts();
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
                        "SELECT Account_ID, Wallet_ID, Bank_Name, Account_No FROM Bank_Account WHERE Account_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbAccountID.Text));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvBankAccounts.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        tbWalletID.Text = dt.Rows[0]["Wallet_ID"].ToString();
                        tbBankName.Text = dt.Rows[0]["Bank_Name"].ToString();
                        tbAccountNo.Text = dt.Rows[0]["Account_No"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Bank account not found!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Bank_Account SET Wallet_ID=@wallet, Bank_Name=@bank, Account_No=@account WHERE Account_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbAccountID.Text));
                    cmd.Parameters.AddWithValue("@wallet", Convert.ToInt32(tbWalletID.Text));
                    cmd.Parameters.AddWithValue("@bank", tbBankName.Text);
                    cmd.Parameters.AddWithValue("@account", tbAccountNo.Text);

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Bank account updated!" : "Bank account not found!");
                }

                LoadBankAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
