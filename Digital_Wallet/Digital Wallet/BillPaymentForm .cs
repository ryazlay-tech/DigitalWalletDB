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
    public partial class Bill_Payment : Form
    {
        DBAccess db = new DBAccess();
        public Bill_Payment()
        {
            InitializeComponent();
        }

        private void Bill_Payment_Load(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Bill_Payment (Wallet_ID, Bill_Type, Bill_Number, Amount, Date) VALUES (@wallet, @type, @number, @amount, @date)", con);

                    cmd.Parameters.AddWithValue("@wallet", Convert.ToInt32(tbWalletID.Text));
                    cmd.Parameters.AddWithValue("@type", tbBillType.Text);
                    cmd.Parameters.AddWithValue("@number", tbConsumerNumber.Text);
                 
                    cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(tbAmount.Text));
                    cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(tbDate.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Bill payment added successfully!");
                ClearFields();
                LoadBillPayments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadBillPayments();
        }

        private void LoadBillPayments()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM Bill_Payment", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvBillPayments.DataSource = dt;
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
                        "SELECT * FROM Bill_Payment WHERE Bill_Payment_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbBillPaymentID.Text));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvBillPayments.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        tbWalletID.Text = dt.Rows[0]["Wallet_ID"].ToString();
                        tbBillType.Text = dt.Rows[0]["Bill_Type"].ToString();
                       
                        tbAmount.Text = dt.Rows[0]["Amount"].ToString();
                        tbDate.Text = Convert.ToDateTime(dt.Rows[0]["Date"]).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        MessageBox.Show("Bill payment not found!");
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
                        "UPDATE Bill_Payment SET Wallet_ID=@wallet, Bill_Type=@type, Bill_Number=@number, Amount=@amount, Date=@date WHERE Bill_Payment_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbBillPaymentID.Text));
                    cmd.Parameters.AddWithValue("@wallet", Convert.ToInt32(tbWalletID.Text));
                    cmd.Parameters.AddWithValue("@type", tbBillType.Text);
                    cmd.Parameters.AddWithValue("@number", tbConsumerNumber.Text);
                  
                    cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(tbAmount.Text));
                    cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(tbDate.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Bill payment updated!" : "Bill payment not found!");
                }

                LoadBillPayments();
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
                        "DELETE FROM Bill_Payment WHERE Bill_Payment_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbBillPaymentID.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Bill payment deleted!" : "Bill payment not found!");
                }

                ClearFields();
                LoadBillPayments();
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
            tbBillPaymentID.Clear();
            tbWalletID.Clear();
            tbBillType.Clear();
          
            tbAmount.Clear();
            tbDate.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
