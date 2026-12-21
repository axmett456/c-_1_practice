using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace  raadin1
{
    public partial class Form1 : Form
    {
         string connectionString =
            @"Data Source=localhost;Initial Catalog=StudentDB;Integrated Security=True";

        SqlDataAdapter adapter;
        SqlCommandBuilder builder;
        DataTable table;

        public Form1()
        {
            InitializeComponent();

            Text = "SqlCommandBuilder Demo";
            StartPosition = FormStartPosition.CenterScreen;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // "-=" kadib "+=" : event-ku hal mar oo kaliya ayuu shaqeynayaa
            btnLoad.Click -= btnLoad_Click;
            btnLoad.Click += btnLoad_Click;
            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;
            btnShow.Click -= btnShow_Click;
            btnShow.Click += btnShow_Click;
            dataGridView1.CellClick -= grid_CellClick;
            dataGridView1.CellClick += grid_CellClick;
        }

        // Xogta ka soo akhri database-ka
        void LoadData()
        {
            SqlConnection connection = new SqlConnection(connectionString);

             adapter = new SqlDataAdapter(
                "SELECT StudentID, Name, Department, Age, Phone FROM Students", connection);

             builder = new SqlCommandBuilder(adapter);

            table = new DataTable();
            adapter.Fill(table);
            dataGridView1.DataSource = table;
        }

        void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

         void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtDepartment.Text = row.Cells["Department"].Value.ToString();
            txtAge.Text = row.Cells["Age"].Value.ToString();
        }

        void btnAdd_Click(object sender, EventArgs e)
        {
            if (table == null || !InputIsValid()) return;

            table.Rows.Add(DBNull.Value, txtName.Text, txtDepartment.Text, int.Parse(txtAge.Text), txtPhone.Text);
            SaveChanges();
        }

        void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || !InputIsValid()) return;

            DataRow row = ((DataRowView)dataGridView1.CurrentRow.DataBoundItem).Row;
            row["Name"] = txtName.Text;
            row["Department"] = txtDepartment.Text;
            row["Age"] = int.Parse(txtAge.Text);
            row["Phone"] = txtPhone.Text;
            SaveChanges();
        }

        void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            DialogResult answer = MessageBox.Show(
                "Ma tirtirtaa safkan?", "Delete", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes) return;

            ((DataRowView)dataGridView1.CurrentRow.DataBoundItem).Row.Delete();
            SaveChanges();
        }

        bool InputIsValid()
        {
            int age;
            if (txtName.Text.Trim() == "" || txtDepartment.Text.Trim() == ""
                || !int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Buuxi Name, Department iyo Age (lambar).");
                return false;
            }
            return true;
        }

        // Update() wuxuu isticmaalaa amarrada builder-ka
        void SaveChanges()
        {
            try
            {
                int rows = adapter.Update(table);
                MessageBox.Show(rows + " saf ayaa la keydiyay.");
                LoadData();
            }
            catch (Exception ex)
            {
                table.RejectChanges();
                MessageBox.Show(ex.Message);
            }
        }

        // Tus SQL-ka uu builder-ku sameeyay
        void btnShow_Click(object sender, EventArgs e)
        {
            if (builder == null)
            {
                MessageBox.Show("Marka hore riix Load.");
                return;
            }

            try
            {
                MessageBox.Show(
                    "INSERT:\n" + builder.GetInsertCommand().CommandText + "\n\n" +
                    "UPDATE:\n" + builder.GetUpdateCommand().CommandText + "\n\n" +
                    "DELETE:\n" + builder.GetDeleteCommand().CommandText);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnShow_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLoad_Click_1(object sender, EventArgs e)
        {

        }
    }
}