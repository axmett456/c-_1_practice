using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ahmedMoha
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(
            @"Data Source=localhost;Initial Catalog=Bank;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

        // Save Button 
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "INSERT INTO Accounts (FullName, Deposit, DateOfCreateAccount) VALUES (@FullName, @Deposit, ISNULL(CONVERT(DATE, NULLIF(@Date, '')), GETDATE()))";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FullName", txtAccountName.Text);
                cmd.Parameters.AddWithValue("@Deposit", decimal.Parse(txtDeposit.Text));
                cmd.Parameters.AddWithValue("@Date", txtDateCreated.Text.Trim());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Data Saved Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        // Update Button
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "UPDATE Accounts SET FullName=@FullName, Deposit=@Deposit, DateOfCreateAccount=ISNULL(CONVERT(DATE, NULLIF(@Date, '')), GETDATE()) WHERE AccountID=@Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", int.Parse(txtAccountID.Text));
                cmd.Parameters.AddWithValue("@FullName", txtAccountName.Text);
                cmd.Parameters.AddWithValue("@Deposit", decimal.Parse(txtDeposit.Text));
                cmd.Parameters.AddWithValue("@Date", txtDateCreated.Text.Trim());

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("The Data Was Updated Successfully!");
                }
                else
                {
                    MessageBox.Show("Data Wasn't Found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        // Delete Button
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show(
                    "Do You Want To Delete This Record?",
                    "Confirm",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    con.Open();

                    string query = "DELETE FROM Accounts WHERE AccountID=@Id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Id", int.Parse(txtAccountID.Text));

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("The Data Was Deleted Successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Datatada lama Helin!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        // Clear Button
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAccountID.Clear();
            txtAccountName.Clear();
            txtDeposit.Clear();
            txtDateCreated.Clear();

            txtAccountName.Focus();
        }

        // Total Count Button
        private void btnTotalCount_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM Accounts";

                SqlCommand cmd = new SqlCommand(query, con);

                int total = (int)cmd.ExecuteScalar();

                MessageBox.Show("Total People: " + total);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        // Display so bandhig
        private void lblTotalCount_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM Accounts";

                SqlCommand cmd = new SqlCommand(query, con);

                int total = (int)cmd.ExecuteScalar();

                lbldisplaycount.Text = total.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        // Read Button
        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT * FROM Accounts";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataSet ds = new DataSet();

                da.Fill(ds);

                dgvAccounts.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}