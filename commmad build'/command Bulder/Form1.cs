namespace command_Bulder
{
    using Microsoft.Data.SqlClient;
    using System;
    using System.Data;
    using System.Windows.Forms;

    public partial class Form1 : Form
    {
        string connstring = @"Data Source=DESKTOP-VRB8AFN\SQLEXPRESS;Initial Catalog=CommandBuilderNewDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnADD_Click(object sender, EventArgs e)
        {
            //create sql connection
            SqlConnection conn = new SqlConnection(connstring);
            conn.Open();
            //prepare query=

            string query = "INSERT INTO Students (StudentID, FullName, Age, Department) VALUES (@StudentID, @fullName, @Age, @department)";
            //create object sqlcommand

            SqlCommand cmd = new SqlCommand(query, conn);
            //reading data from
            cmd.Parameters.AddWithValue("@StudentID", txtid.Text);
            cmd.Parameters.AddWithValue("@fullName", txtfullname.Text);
            cmd.Parameters.AddWithValue("@Age", txtagge.Text);
            cmd.Parameters.AddWithValue("@department", txtdepartment.Text);

            //run cmd parameters using excutenonquery method
            cmd.ExecuteNonQuery();


            //display results message
            MessageBox.Show("wala xareeyay xogtan");
            //Close
            conn.Close();

        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            //prepare the sql connection 
            SqlConnection conn = new SqlConnection(connstring);

            //prepare query=read all students
            string query = "select *from students";

            //Load data source to sql data adapter
            SqlDataAdapter da = new SqlDataAdapter(query, conn);

            //create object dataset or data table
            DataTable dt = new DataTable();

            //fill data to the datatable using fill  method
            da.Fill(dt);

            //display data into gridview
            dataGridView1.DataSource = dt;

        }
    }
}


