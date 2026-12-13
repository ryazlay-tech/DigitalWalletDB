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
    public partial class Customer_Management : Form
    {
        DBAccess db = new DBAccess();
        public Customer_Management()
        {
            InitializeComponent();
        }

        private void Customer_Management_Load(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("AddCustomer", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Full_Name", tbName.Text);
                    cmd.Parameters.AddWithValue("@Phone", tbPhone.Text);
                    cmd.Parameters.AddWithValue("@Email", tbEmail.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer added successfully!");
                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT Customer_ID, Full_Name, Phone, Email FROM Customer", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCustomers.DataSource = dt;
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
                        "SELECT Customer_ID, Full_Name, Phone, Email FROM Customer WHERE Customer_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", tbCustomerID.Text);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvCustomers.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        tbName.Text = dt.Rows[0]["Full_Name"].ToString();
                        tbPhone.Text = dt.Rows[0]["Phone"].ToString();
                        tbEmail.Text = dt.Rows[0]["Email"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Customer not found!");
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
                        "UPDATE Customer SET Full_Name=@name, Phone=@phone, Email=@email WHERE Customer_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", tbCustomerID.Text);
                    cmd.Parameters.AddWithValue("@name", tbName.Text);
                    cmd.Parameters.AddWithValue("@phone", tbPhone.Text);
                    cmd.Parameters.AddWithValue("@email", tbEmail.Text);

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Customer updated successfully!" : "Customer not found!");
                }

                LoadCustomers();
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
                        "DELETE FROM Customer WHERE Customer_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", tbCustomerID.Text);

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Customer deleted successfully!" : "Customer not found!");
                }

                ClearFields();
                LoadCustomers();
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
            tbCustomerID.Clear();
            tbName.Clear();
            tbPhone.Clear();
            tbEmail.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
