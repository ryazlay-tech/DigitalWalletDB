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
    public partial class Agent_Management : Form
    {
        DBAccess db = new DBAccess();
        public Agent_Management()
        {
            InitializeComponent();
        }

        private void Agent_Management_Load(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Agent (Name, Phone, Email) VALUES (@name, @phone, @email)", con);

                    cmd.Parameters.AddWithValue("@name", tbAgentName.Text);
                    cmd.Parameters.AddWithValue("@phone", tbPhone.Text);
                    cmd.Parameters.AddWithValue("@email", tbEmail.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Agent added successfully!");
                ClearFields();
                LoadAgents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadAgents();
        }

        private void LoadAgents()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM Agent", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAgents.DataSource = dt;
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
                        "SELECT * FROM Agent WHERE Agent_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbAgentID.Text));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAgents.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        tbAgentName.Text = dt.Rows[0]["Name"].ToString();
                        tbPhone.Text = dt.Rows[0]["Phone"].ToString();
                        tbEmail.Text = dt.Rows[0]["Email"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Agent not found!");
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
                        "UPDATE Agent SET Name=@name, Phone=@phone, Email=@email WHERE Agent_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbAgentID.Text));
                    cmd.Parameters.AddWithValue("@name", tbAgentName.Text);
                    cmd.Parameters.AddWithValue("@phone", tbPhone.Text);
                    cmd.Parameters.AddWithValue("@email", tbEmail.Text);

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Agent updated successfully!" : "Agent not found!");
                }

                LoadAgents();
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
                        "DELETE FROM Agent WHERE Agent_ID=@id", con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(tbAgentID.Text));

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ? "Agent deleted successfully!" : "Agent not found!");
                }

                ClearFields();
                LoadAgents();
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
            tbAgentID.Clear();
            tbAgentName.Clear();
            tbPhone.Clear();
            tbEmail.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
