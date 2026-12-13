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
    public partial class Money_Transfer : Form
    {
        DBAccess db = new DBAccess();
        public Money_Transfer()
        {
            InitializeComponent();
        }

        private void Money_Transfer_Load(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Money_Transfer (Sender_Wallet_ID, Receiver_Wallet_ID, Amount, Date) VALUES (@sender, @receiver, @amount, @date)", con);

                    cmd.Parameters.AddWithValue("@sender", Convert.ToInt32(tbSenderWalletID.Text));
                    cmd.Parameters.AddWithValue("@receiver", Convert.ToInt32(tbReceiverWalletID.Text));
                    cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(tbAmount.Text));
                    cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(tbDate.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Money transfer added successfully!");
                ClearFields();
                LoadTransfers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadTransfers();
        }

        private void LoadTransfers()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM Money_Transfer", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvTransfers.DataSource = dt;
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
                        "SELECT * FROM Money_Transfer WHERE Transfer_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbTransferID.Text));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTransfers.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        tbSenderWalletID.Text = dt.Rows[0]["Sender_Wallet_ID"].ToString();
                        tbReceiverWalletID.Text = dt.Rows[0]["Receiver_Wallet_ID"].ToString();
                        tbAmount.Text = dt.Rows[0]["Amount"].ToString();
                        tbDate.Text = Convert.ToDateTime(dt.Rows[0]["Date"]).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        MessageBox.Show("Transfer not found!");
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
                        "UPDATE Money_Transfer SET Sender_Wallet_ID=@sender, Receiver_Wallet_ID=@receiver, Amount=@amount, Date=@date WHERE Transfer_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbTransferID.Text));
                    cmd.Parameters.AddWithValue("@sender", Convert.ToInt32(tbSenderWalletID.Text));
                    cmd.Parameters.AddWithValue("@receiver", Convert.ToInt32(tbReceiverWalletID.Text));
                    cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(tbAmount.Text));
                    cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(tbDate.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Transfer updated!" : "Transfer not found!");
                }

                LoadTransfers();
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
                        "DELETE FROM Money_Transfer WHERE Transfer_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbTransferID.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Transfer deleted!" : "Transfer not found!");
                }

                ClearFields();
                LoadTransfers();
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
            tbTransferID.Clear();
            tbSenderWalletID.Clear();
            tbReceiverWalletID.Clear();
            tbAmount.Clear();
            tbDate.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
