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
    public partial class Wallet_Card_Management : Form
    {
        DBAccess db = new DBAccess();
        public Wallet_Card_Management()
        {
            InitializeComponent();
        }

        private void Wallet_Card_Management_Load(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Wallet_Card (Wallet_ID, Card_Number, Card_Type, Expiry_Date) VALUES (@wallet, @number, @type, @expiry)", con);

                    cmd.Parameters.AddWithValue("@wallet", Convert.ToInt32(tbWalletID.Text));
                    cmd.Parameters.AddWithValue("@number", tbCardNumber.Text);
                    cmd.Parameters.AddWithValue("@type", tbCardType.Text);
                    cmd.Parameters.AddWithValue("@expiry", Convert.ToDateTime(tbExpiryDate.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Wallet card added successfully!");
                ClearFields();
                LoadCards();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadCards();
        }

        private void LoadCards()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM Wallet_Card", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvWalletCards.DataSource = dt;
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
                        "SELECT * FROM Wallet_Card WHERE Card_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbCardID.Text));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvWalletCards.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        tbWalletID.Text = dt.Rows[0]["Wallet_ID"].ToString();
                        tbCardNumber.Text = dt.Rows[0]["Card_Number"].ToString();
                        tbCardType.Text = dt.Rows[0]["Card_Type"].ToString();
                        tbExpiryDate.Text = Convert.ToDateTime(dt.Rows[0]["Expiry_Date"]).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        MessageBox.Show("Card not found!");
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
                        "UPDATE Wallet_Card SET Wallet_ID=@wallet, Card_Number=@number, Card_Type=@type, Expiry_Date=@expiry WHERE Card_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbCardID.Text));
                    cmd.Parameters.AddWithValue("@wallet", Convert.ToInt32(tbWalletID.Text));
                    cmd.Parameters.AddWithValue("@number", tbCardNumber.Text);
                    cmd.Parameters.AddWithValue("@type", tbCardType.Text);
                    cmd.Parameters.AddWithValue("@expiry", Convert.ToDateTime(tbExpiryDate.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Card updated!" : "Card not found!");
                }

                LoadCards();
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
                        "DELETE FROM Wallet_Card WHERE Card_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbCardID.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Card deleted!" : "Card not found!");
                }

                ClearFields();
                LoadCards();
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
            tbCardID.Clear();
            tbWalletID.Clear();
            tbCardNumber.Clear();
            tbCardType.Clear();
            tbExpiryDate.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
