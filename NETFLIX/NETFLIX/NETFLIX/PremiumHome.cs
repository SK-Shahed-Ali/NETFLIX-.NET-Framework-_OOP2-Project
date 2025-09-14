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
    public partial class AdminPanelPremium : Form
    {
        private string connectionString = "Data Source=DESKTOP-USGHJRD\\SQLEXPRESS;Initial Catalog=USER_REGISTRATION;Integrated Security=True;";
        private SqlConnection con;
        private SqlDataAdapter adpt;
        private DataTable dt;

        public AdminPanelPremium()
        {
            InitializeComponent();
            con = new SqlConnection(connectionString);
            displayPremiumUsers();

        }

        private void label2_Click(object sender, EventArgs e)
        {
            
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            con.Open();
            string firstName = PremiumFirstNameTextbox.Text;
            string lastName = PremiumLastNameTextbox.Text;
            string email = PremiumEmailTextbox.Text;
            string password = PremiumPasswordTextbox.Text;
            DateTime dateOfBirth = PremiumDateOfBirthPicker.Value;
            string gender = PremiumMaleRadioButton.Checked ? "Male" : "Female";
            string creditCardNo = PremiumCreditCardTextbox.Text;
            string pin = PremiumPinTextbox.Text;
            double price;
            int planMonth;
            if (PremiumTwentyDollarPerMonthCheckBox.Checked)
            {
                price = 20.00;
                planMonth = 1;
            }
            else
            {
                price = 200.00;
                planMonth = 12;
            }

            string query = "INSERT INTO PremiumUserData (FirstName, LastName, Email, Password, DateOfBirth, Gender, CreditCardNo, PIN, Price, PlanMonth) " +
                "VALUES (@FirstName, @LastName, @Email, @Password, @DateOfBirth, @Gender, @CreditCardNo, @PIN, @Price, @PlanMonth)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@FirstName", firstName);
            cmd.Parameters.AddWithValue("@LastName", lastName);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);
            cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
            cmd.Parameters.AddWithValue("@Gender", gender);
            cmd.Parameters.AddWithValue("@CreditCardNo", creditCardNo);
            cmd.Parameters.AddWithValue("@PIN", pin);
            cmd.Parameters.AddWithValue("@Price", price);
            cmd.Parameters.AddWithValue("@PlanMonth", planMonth);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Premium user inserted successfully.");
            premiumClearButton_Click(sender, e);
            displayPremiumUsers();
        }

        private void premiumExitButton_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void premiumReturnButton_Click(object sender, EventArgs e)
        {
         
            this.Close();
        }

        private void PremiumHome_Load(object sender, EventArgs e)
        {

        }

        private void premiumUpdateButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }
            con.Open();
            string emailToUpdate = PremiumEmailTextbox.Text;
            string query = "UPDATE PremiumUserData SET FirstName = @FirstName, LastName = @LastName, Password = @Password, " +
                "DateOfBirth = @DateOfBirth, Gender = @Gender, CreditCardNo = @CreditCardNo, PIN = @PIN, Price = @Price, PlanMonth = @PlanMonth " +
                "WHERE Email = @Email";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@FirstName", PremiumFirstNameTextbox.Text);
            cmd.Parameters.AddWithValue("@LastName", PremiumLastNameTextbox.Text);
            cmd.Parameters.AddWithValue("@Password", PremiumPasswordTextbox.Text);
            cmd.Parameters.AddWithValue("@DateOfBirth", PremiumDateOfBirthPicker.Value);
            cmd.Parameters.AddWithValue("@Gender", PremiumMaleRadioButton.Checked ? "Male" : "Female");
            cmd.Parameters.AddWithValue("@CreditCardNo", PremiumCreditCardTextbox.Text);
            cmd.Parameters.AddWithValue("@PIN", PremiumPinTextbox.Text);
            double price = PremiumTwentyDollarPerMonthCheckBox.Checked ? 20.00 : 200.00;
            int planMonth = PremiumTwentyDollarPerMonthCheckBox.Checked ? 1 : 12;
            cmd.Parameters.AddWithValue("@Price", price);
            cmd.Parameters.AddWithValue("@PlanMonth", planMonth);
            cmd.Parameters.AddWithValue("@Email", emailToUpdate);

            int rowsAffected = cmd.ExecuteNonQuery();
            con.Close();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Premium user updated successfully.");
                premiumClearButton_Click(sender, e);
                displayPremiumUsers();
            }
            else
            {
                MessageBox.Show("No records updated. Email not found.");
            }
        }

        private void premiumDeleteButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                con.Open();
                string emailToDelete = PremiumEmailTextbox.Text;
                string query = "DELETE FROM PremiumUserData WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", emailToDelete);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Premium user deleted successfully.");
                premiumClearButton_Click(sender, e);
                displayPremiumUsers();
            }
            else
            {
                MessageBox.Show("Your record isn't Deleted");
            }
        }

        private void displayPremiumUsers()
        {
            dt = new DataTable();
            con.Open();
            adpt = new SqlDataAdapter("SELECT * FROM PremiumUserData", con);
            adpt.Fill(dt);
            dataGridView.DataSource = dt;
            con.Close();
        }
        private void premiumDataGridTable_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int id = int.Parse(dataGridView.Rows[e.RowIndex].Cells[0].Value.ToString());
            PremiumFirstNameTextbox.Text = dataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
            PremiumLastNameTextbox.Text = dataGridView.Rows[e.RowIndex].Cells[2].Value.ToString();
            PremiumEmailTextbox.Text = dataGridView.Rows[e.RowIndex].Cells[3].Value.ToString();
            PremiumPasswordTextbox.Text = dataGridView.Rows[e.RowIndex].Cells[4].Value.ToString();
            if (DateTime.TryParse(dataGridView.Rows[e.RowIndex].Cells[6].Value.ToString(), out DateTime dateOfBirth))
            {
                PremiumDateOfBirthPicker.Value = dateOfBirth;
            }
            else
            {
                MessageBox.Show("Invalid date format for Date of Birth.");
            }
            string gender = dataGridView.Rows[e.RowIndex].Cells[5].Value.ToString();
            if (gender == "Male")
            {
                PremiumMaleRadioButton.Checked = true;
                PremiumFemaleRadioButton.Checked = false;
            }
            else
            {
                PremiumMaleRadioButton.Checked = false;
                PremiumFemaleRadioButton.Checked = true;
            }
            PremiumCreditCardTextbox.Text = dataGridView.Rows[e.RowIndex].Cells[7].Value.ToString();
            PremiumPinTextbox.Text = dataGridView.Rows[e.RowIndex].Cells[8].Value.ToString();
            double price = double.Parse(dataGridView.Rows[e.RowIndex].Cells[9].Value.ToString());
            int planMonth = int.Parse(dataGridView.Rows[e.RowIndex].Cells[10].Value.ToString());
            PremiumTwentyDollarPerMonthCheckBox.Checked = (price == 20.00 && planMonth == 1);
            PremiumTwoHundredDollarPerYearCheckBox.Checked = (price == 200.00 && planMonth == 12);
        }



        private void premiumClearButton_Click(object sender, EventArgs e)
        {
            PremiumFirstNameTextbox.Text = "";
            PremiumLastNameTextbox.Text = "";
            PremiumEmailTextbox.Text = "";
            PremiumPasswordTextbox.Text = "";
            PremiumDateOfBirthPicker.Value = DateTime.Today;
            PremiumMaleRadioButton.Checked = false;
            PremiumFemaleRadioButton.Checked = false;
            PremiumCreditCardTextbox.Text = "";
            PremiumPinTextbox.Text = "";
            PremiumTwentyDollarPerMonthCheckBox.Checked = false;
            PremiumTwoHundredDollarPerYearCheckBox.Checked = false;
        }


    }
}
