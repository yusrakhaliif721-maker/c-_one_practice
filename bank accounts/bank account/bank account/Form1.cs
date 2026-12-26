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

namespace bank_account
{
    public partial class Form1 : Form
    {
        // create variable to store connection
        string connstring = @"data source=DESKTOP-MDJN8MR\SQLEXPRESS;
          initial catalog= Bankss;
          integrated security=true;";

        public Form1()
        {
            InitializeComponent();



        }





        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnsave_Click(object sender, EventArgs e)
        {


      
        
            SqlConnection conn = new SqlConnection(connstring);

            try
            {
                if (txtAccountNam.Text.Trim() == "" ||
                    txtDeposit.Text.Trim() == "")
                {
                    MessageBox.Show("Please fill all required fields");
                    return;
                }

                decimal deposit;

                if (!decimal.TryParse(txtDeposit.Text, out deposit) || deposit <= 0)
                {
                    MessageBox.Show("Enter a valid deposit");
                    return;
                }

                DateTime dateCreated;

                if (string.IsNullOrWhiteSpace(txtdatacreated.Text))
                {
                    dateCreated = DateTime.Today;
                }
                else if (!DateTime.TryParseExact(
                    txtdatacreated.Text,
                    new[] { "d/M/yyyy", "dd/MM/yyyy", "M/d/yyyy", "MM/dd/yyyy" },
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out dateCreated))
                {
                    MessageBox.Show("Please enter a valid date");
                    return;
                }

                string query = @"INSERT INTO Account
        (FullName, Deposit, DateCreated)
        VALUES (@FullName, @Deposit, @DateCreated)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@FullName", txtAccountNam.Text);
                cmd.Parameters.AddWithValue("@Deposit", deposit);
                cmd.Parameters.AddWithValue("@DateCreated", dateCreated);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Account Saved Successfully");

                DataTable dt = new DataTable();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Account", conn);

                da.Fill(dt);
                dataGridView1.DataSource = dt;

                txtid.Clear();
                txtAccountNam.Clear();
                txtDeposit.Clear();
                txtdatacreated.Clear();

                txtAccountNam.Focus();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }
        
        
        

        
        











        private void Form1_Load(object sender, EventArgs e)
        {


        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {



        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connstring);

            try
            {
                if (txtid.Text == "" || txtAccountNam.Text == "" || txtDeposit.Text == "")
                {
                    MessageBox.Show("Please select account and fill all fields");
                    return;
                }

                decimal deposit = decimal.Parse(txtDeposit.Text);

                if (deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than 0");
                    return;
                }

                DateTime date;

                if (txtdatacreated.Text == "")
                {
                    date = DateTime.Today;
                }
                else
                {
                    date = DateTime.Parse(txtdatacreated.Text);
                }

                string query = @"UPDATE Account
    SET FullName = @FullName,
        Deposit = @Deposit,
        DateOfCreateAccount = @DateOfCreateAccount
    WHERE AccountID = @AccountID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@AccountID", txtid.Text);
                cmd.Parameters.AddWithValue("@FullName", txtAccountNam.Text);
                cmd.Parameters.AddWithValue("@Deposit", deposit);
                cmd.Parameters.AddWithValue("@DateOfCreateAccount", date);

                conn.Open();

                int result = cmd.ExecuteNonQuery();

                conn.Close();

                if (result > 0)
                {
                    MessageBox.Show("Account Updated Successfully");
                }
                else
                {
                    MessageBox.Show("Account Not Found");
                }

                // Refresh DataGridView
                string selectquery = "SELECT * FROM Account";

                SqlDataAdapter da = new SqlDataAdapter(selectquery, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }

        }


           
        

        

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connstring);

            try
            {
                if (txtid.Text == "")
                {
                    MessageBox.Show("Please select Account ID");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this account?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string query = "DELETE FROM Account WHERE AccountID = @AccountID";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@AccountID", txtid.Text);

                    conn.Open();

                    int rows = cmd.ExecuteNonQuery();

                    conn.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Account Deleted Successfully");
                    }
                    else
                    {
                        MessageBox.Show("Account Not Found");
                    }

                    string selectquery = "SELECT * FROM Account";

                    SqlDataAdapter da = new SqlDataAdapter(selectquery, conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }

        private void btncleear_Click(object sender, EventArgs e)
        {
            try
            {
                txtid.Clear();
                txtAccountNam.Clear();
                txtDeposit.Clear();
                txtdatacreated.Clear();

                txtAccountNam.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btntotal_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connstring);

            try
            {
                string query = "SELECT COUNT(*) FROM Account";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                int count = (int)cmd.ExecuteScalar();

                conn.Close();

                lblcounttotal.Text = count.ToString();

                MessageBox.Show("Total Account: " + count);
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }
    }
    }

