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
    public partial class Mobile_Recharge : Form
    {
        DBAccess db = new DBAccess();
        public Mobile_Recharge()
        {
            InitializeComponent();
        }

        private void Mobile_Recharge_Load(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Mobile_Recharge (Wallet_ID, Mobile_Number, Network, Amount, Date) VALUES (@wallet, @mobile, @network, @amount, @date)", con);

                    cmd.Parameters.AddWithValue("@wallet", Convert.ToInt32(tbWalletID.Text));
                    cmd.Parameters.AddWithValue("@mobile", tbMobileNumber.Text);
                    cmd.Parameters.AddWithValue("@network", tbNetwork.Text);
                    cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(tbAmount.Text));
                    cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(tbDate.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Mobile recharge added successfully!");
                ClearFields();
                LoadRecharges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadRecharges();
        }

        private void LoadRecharges()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM Mobile_Recharge", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRecharges.DataSource = dt;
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
                        "SELECT * FROM Mobile_Recharge WHERE Recharge_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbRechargeID.Text));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRecharges.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        tbWalletID.Text = dt.Rows[0]["Wallet_ID"].ToString();
                        tbMobileNumber.Text = dt.Rows[0]["Mobile_Number"].ToString();
                        tbNetwork.Text = dt.Rows[0]["Network"].ToString();
                        tbAmount.Text = dt.Rows[0]["Amount"].ToString();
                        tbDate.Text = Convert.ToDateTime(dt.Rows[0]["Date"]).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        MessageBox.Show("Recharge not found!");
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
                        "UPDATE Mobile_Recharge SET Wallet_ID=@wallet, Mobile_Number=@mobile, Network=@network, Amount=@amount, Date=@date WHERE Recharge_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbRechargeID.Text));
                    cmd.Parameters.AddWithValue("@wallet", Convert.ToInt32(tbWalletID.Text));
                    cmd.Parameters.AddWithValue("@mobile", tbMobileNumber.Text);
                    cmd.Parameters.AddWithValue("@network", tbNetwork.Text);
                    cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(tbAmount.Text));
                    cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(tbDate.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Recharge updated!" : "Recharge not found!");
                }

                LoadRecharges();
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
                        "DELETE FROM Mobile_Recharge WHERE Recharge_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbRechargeID.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Recharge deleted!" : "Recharge not found!");
                }

                ClearFields();
                LoadRecharges();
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
            tbRechargeID.Clear();
            tbWalletID.Clear();
            tbMobileNumber.Clear();
            tbNetwork.Clear();
            tbAmount.Clear();
            tbDate.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
