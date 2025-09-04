using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            DisplayStudent();
        }

        SqlConnection conn = new SqlConnection(connectionString: @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\DELL\OneDrive\Documents\SMS.mdf;Integrated Security=True;Connect Timeout=30");


        private void DisplayStudent()
        {
            conn.Open();
            string Query = "select * from STD";
            SqlDataAdapter adapter = new SqlDataAdapter(Query, conn);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            var ds = new DataSet();
            adapter.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
            conn.Close();
        }


        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void logout_btn_Click(object sender, EventArgs e)
        {
            Form1 obj = new Form1();
            obj.Show();
            this.Hide();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
        int SId = 0;

        private void add_btn_Click(object sender, EventArgs e)
        {
            if(textBox1.Text==" " || comboBox1.Text==" " || textBox2.Text==" " || comboBox2.Text==" " || 
                    textBox3.Text==" " || comboBox3.Text==" ")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("insert into STD(SName,Gender,Phone,Department,FName,Session)values (@SN,@G,@P,@D,@FN,@S)", conn);
                    cmd.Parameters.AddWithValue("@SN", textBox1.Text);
                    cmd.Parameters.AddWithValue("@G", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@P", textBox2.Text);
                    cmd.Parameters.AddWithValue("@D", comboBox2.Text);
                    cmd.Parameters.AddWithValue("@FN", textBox3.Text);
                    cmd.Parameters.AddWithValue("@S", comboBox3.Text);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Record Entered successfully");
                    DisplayStudent();

                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void update_btn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == " " || comboBox1.Text == " " || textBox2.Text == " " || comboBox2.Text == " " ||
                    textBox3.Text == " " || comboBox3.Text == " ")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("update STD set SName=@SN,Gender=@G,Phone=@P,Department=@D,FName=@FN,Session=@S WHERE SId=@key", conn);
                    cmd.Parameters.AddWithValue("@SN", textBox1.Text);
                    cmd.Parameters.AddWithValue("@G", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@P", textBox2.Text);
                    cmd.Parameters.AddWithValue("@D", comboBox2.Text);
                    cmd.Parameters.AddWithValue("@FN", textBox3.Text);
                    cmd.Parameters.AddWithValue("@S", comboBox3.Text);
                    cmd.Parameters.AddWithValue("@key", SId);


                    cmd.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Record Updated successfully");
                    DisplayStudent();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void delete_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SId != 0)
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("delete STD WHERE SId =@key", conn);
                    cmd.Parameters.AddWithValue("@key", SId);


                    cmd.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Record Deleted successfully");
                    DisplayStudent();

                }
                else
                {
                    MessageBox.Show("Please select a record to delete");
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conn.Close();
            }
        
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if(dataGridView1.CurrentRow.Index != 1)
            {
                SId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value.ToString());
                textBox1.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                comboBox1.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                textBox2.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                comboBox2.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                textBox3.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
                comboBox3.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            }
        }

        private void reset_btn_Click(object sender, EventArgs e)
        {
            textBox1.Text = " ";
            comboBox1.Text = " ";
            textBox2.Text = " ";
            comboBox2.Text = " ";
            textBox3.Text = " ";
            comboBox3.Text = " ";
        }
    }
}
