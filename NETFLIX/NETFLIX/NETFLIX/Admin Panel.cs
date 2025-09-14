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
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace NETFLIX
{
    public partial class Admin_Panel : Form

    {
        string connectionString = "Data Source=DESKTOP-USGHJRD\\SQLEXPRESS;Initial Catalog=USER_REGISTRATION;Integrated Security=True;";
        SqlConnection con;
        SqlDataAdapter adpt;
        DataTable dt;
        public Admin_Panel()
        {
            InitializeComponent();
            con = new SqlConnection(connectionString);
            display();
        }

        private void insertButton_Click(object sender, EventArgs e)
        {
            
            con.Open();
            string firstName = FirstNameTextbox.Text;
            string lastName = SecondNameTextbox.Text;
            string email = EmailTextbox.Text;
            string password = PasswordTextbox.Text;
            DateTime dateOfBirth = DateOfBirthTextbox.Value;
            if (MaleRadioButton.Checked)
            {
                string gender = "Male";
                string query = "INSERT INTO UserData (FirstName, LastName, Email, Password, DateOfBirth, Gender) VALUES ('" + firstName + "', '" + lastName + "', '" + email + "','" + password + "', '" + dateOfBirth + "', '" + gender + "')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
            }
            else
            {
                string gender = "Female";
                string query = "INSERT INTO UserData (FirstName, LastName, Email, Password, DateOfBirth, Gender) VALUES ('" + firstName + "', '" + lastName + "', '" + email + "','" + password + "', '" + dateOfBirth + "', '" + gender + "')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
            }
            con.Close();

            MessageBox.Show("Insertion Successful");
            clear();
            display();
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            con = new SqlConnection(connectionString);
            con.Open();
            string firstName = FirstNameTextbox.Text;
            string lastName = SecondNameTextbox.Text;
            string email = EmailTextbox.Text;
            string password = PasswordTextbox.Text;
            DateTime dateOfBirth = DateOfBirthTextbox.Value;
            string gender = MaleRadioButton.Checked ? "Male" : "Female";

            string query = "UPDATE UserData SET FirstName = @FirstName, LastName = @LastName, Password = @Password, DateOfBirth = @DateOfBirth, Gender = @Gender WHERE Email = @Email";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@FirstName", firstName);
            cmd.Parameters.AddWithValue("@LastName", lastName);
            cmd.Parameters.AddWithValue("@Password", password);
            cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
            cmd.Parameters.AddWithValue("@Gender", gender);
            cmd.Parameters.AddWithValue("@Email", email);

            int rowsAffected = cmd.ExecuteNonQuery();
            con.Close();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Update Successful");
                clear();
                display();
            }
            else
            {
                MessageBox.Show("No records updated. Email not found.");
            }
        }


        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("You record has been deleted");
                con.Open();
                string emailToDelete = EmailTextbox.Text;
                string query = "DELETE FROM UserData WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", emailToDelete);
                cmd.ExecuteNonQuery();
                con.Close();
                clear();
                display();
            }
            else
            {
                MessageBox.Show("Record is not deleted");
            }

        }

        private void returnButton_Click(object sender, EventArgs e)
        {
            LogIn login = new LogIn();
            login.Show();
            this.Close();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            clear();
        }
        private void clear()
        {
            FirstNameTextbox.Text = "";
            SecondNameTextbox.Text = "";
            EmailTextbox.Text = "";
            PasswordTextbox.Text = "";
            DateOfBirthTextbox.Value = DateTime.Today;
            MaleRadioButton.Checked = false;
            FemaleRadioButton.Checked = false;
        }
        public void display()
        {
            dt = new DataTable();
            con.Open();
            adpt = new SqlDataAdapter("SELECT * FROM UserData", con);
            adpt.Fill(dt);
            dataGridView.DataSource = dt;
            con.Close();
        }

        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int id = int.Parse(dataGridView.Rows[e.RowIndex].Cells[0].Value.ToString());
            FirstNameTextbox.Text = dataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
            SecondNameTextbox.Text = dataGridView.Rows[e.RowIndex].Cells[2].Value.ToString();
            EmailTextbox.Text = dataGridView.Rows[e.RowIndex].Cells[3].Value.ToString();
            PasswordTextbox.Text = dataGridView.Rows[e.RowIndex].Cells[4].Value.ToString();
            if (DateTime.TryParse(dataGridView.Rows[e.RowIndex].Cells[6].Value.ToString(), out DateTime dateOfBirth))
            {
                DateOfBirthTextbox.Value = dateOfBirth;
            }
            else
            {
                
                MessageBox.Show("Invalid date format for Date of Birth.");
            }
            string gender = dataGridView.Rows[e.RowIndex].Cells[5].Value.ToString();
            if (gender == "Male")
            {
                MaleRadioButton.Checked = true;
                FemaleRadioButton.Checked = false;
            }
            else
            {
                MaleRadioButton.Checked = false;
                FemaleRadioButton.Checked = true;
            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MaleRadioButton_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            AdminPanelPremium form = new AdminPanelPremium();
            form.Show();
            
        }
    }
}
