using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace CRUDApp
{
    public partial class Form1 : Form
    {
        //Replace this with your own connection string before running
        private readonly string sqlConnectionCode = "YOUR_CONNECTION_STRING_HERE";
        public Form1()
        {
            InitializeComponent();

            if (string.IsNullOrWhiteSpace(sqlConnectionCode) ||
            sqlConnectionCode == "YOUR_CONNECTION_STRING_HERE")
            {
                MessageBox.Show(
                    "Replace YOUR_CONNECTION_STRING_HERE with your SQL connection string.",
                    "No connection string",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                DisableDbUi();  
                return;
            }

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint, true);
            ResizeRedraw = true;

            dataGridView1.Visible = false;


        }
        private void DisableDbUi()
        {
            dataGridView1.Visible = false;
            button2.Enabled = false; // Create
            button3.Enabled = false; // Read/Show
            button4.Enabled = false; // Update
            button5.Enabled = false; // Delete
        }


       
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Rectangle rect = this.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using var brush = new LinearGradientBrush(rect, Color.Empty, Color.Empty, LinearGradientMode.Horizontal);
            brush.InterpolationColors = new ColorBlend
            {
                Colors = new[]
                {
            Color.FromArgb(164,116,81),
            Color.FromArgb(156,152,129),
            Color.FromArgb(115,160,157),
            Color.FromArgb(59,137,154),
            Color.FromArgb(9,91,121),
            Color.FromArgb(0,40,71),
            Color.FromArgb(0,1,22)
        },
                Positions = new[] { 0f, 0.15f, 0.30f, 0.50f, 0.70f, 0.85f, 1f }
            };

            e.Graphics.FillRectangle(brush, rect);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bool isAnyEmpty = false;
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    if (control.Text.Length == 0)
                    {
                        isAnyEmpty = true;
                        break;

                    }
                }
            }
            if (isAnyEmpty)
            {
                MessageBox.Show("Please fill the required form", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                SqlConnection connectSql = new SqlConnection(sqlConnectionCode);
                connectSql.Open();
                string insertQuery = @"INSERT INTO crudapp (email, name, username, password) VALUES (@email, @name, @username, @password)";
                SqlCommand cmd = new SqlCommand(insertQuery, connectSql);
                cmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = txtEmail.Text.Trim();
                cmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = txtName.Text.Trim();
                cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = txtUsername.Text.Trim();
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 50).Value = txtPassword.Text.Trim();

                int count = cmd.ExecuteNonQuery();
                connectSql.Close();

                if (count > 0)
                {
                    MessageBox.Show("Create successfully", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error in creation", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    control.Visible = false;

                }
                else if (control is NumericUpDown)
                {
                    control.Visible = false;
                }
                else if (control is Label)
                {
                    control.Visible = false;
                }
                else
                {
                    control.Visible = true;
                }

            }
            //========================================================
            //this part of the code gonna display the table of data that user insert
            SqlConnection connectSql = new SqlConnection(sqlConnectionCode);
            string readQuery = "SELECT * FROM crudapp";

            //Hey database, here's a SELECT query and a connection
            //Go run that query, pull the data, and store it in a memory
            //so i can work with it like a table in my code.
            SqlDataAdapter sda = new SqlDataAdapter(readQuery, connectSql);

            //hey c#, automatically figure out how to write SQL commands for me, 
            //so that I don't have to manually type INSERT, UPDATE, and DELETE statements.
            SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(sda);

            DataTable dataTable = new DataTable();
            sda.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
            //==========================================================

        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is DataGridView)
                {
                    control.Visible = false;
                }
                else
                {
                    control.Visible = true;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection connectSql = new SqlConnection(sqlConnectionCode);
            connectSql.Open();
            string updateQuery = "UPDATE crudapp SET email=@email, name=@name, username=@username, password=@password WHERE id=@id";
            SqlCommand cmd = new SqlCommand(updateQuery, connectSql);
            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = txtEmail.Text.Trim();
            cmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = txtName.Text.Trim();
            cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = txtUsername.Text.Trim();
            cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 50).Value = txtPassword.Text.Trim();
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = int.Parse(numericUpDown1.Text.Trim());
            int count = cmd.ExecuteNonQuery();
            connectSql.Close();
            if (count > 0)
            {
                MessageBox.Show("Updated Succesdsfully!", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection connectSql = new SqlConnection(sqlConnectionCode);
            connectSql.Open();
            string deleteQuery = "DELETE FROM crudapp WHERE id=@id";
            SqlCommand cmd = new SqlCommand(deleteQuery,connectSql);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = int.Parse(numericUpDown1.Text.Trim());
            int count = cmd.ExecuteNonQuery();
            if(count > 0)
            {
                MessageBox.Show("Deleted Succesdsfully!", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }
    }
}


    
