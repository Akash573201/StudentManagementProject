using System;
using System.Data;
using System.Data.SqlClient;

namespace StudentManagementProject
{
    public partial class AddStudent : System.Web.UI.Page
    {
        string conStr = System.Configuration.ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // ========== VALIDATION METHOD ==========
        bool ValidateInput()
        {
            bool isValid = true;

            // Reset errors
            lblIdError.Text = lblNameError.Text = lblAgeError.Text = lblCourseError.Text =
            lblEmailError.Text = lblPhoneError.Text = lblAddressError.Text = "";

            // ID
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                lblIdError.Text = "ID is required.";
                isValid = false;
            }
            // ID (Numbers Only)
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtId.Text, @"^[0-9]+$"))
            {
                lblIdError.Text = "ID must contain numbers only.";
                isValid = false;
            }

            // NAME
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtName.Text, @"^[A-Za-z ]+$"))
            {
                lblNameError.Text = "Name must contain alphabets only.";
                isValid = false;
            }

            // AGE
            if (!int.TryParse(txtAge.Text, out int age) || age < 6 || age > 100)
            {
                lblAgeError.Text = "Age must be between 6 and 100.";
                isValid = false;
            }

            // COURSE
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtCourse.Text, @"^[A-Za-z ]+$"))
            {
                lblCourseError.Text = "Course must contain alphabets only.";
                isValid = false;
            }

            // EMAIL
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lblEmailError.Text = "Enter a valid email.";
                isValid = false;
            }

            // PHONE
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtPhone.Text, @"^[6-9][0-9]{9}$"))
            {
                lblPhoneError.Text = "Phone must start with 6-9 and be 10 digits.";
                isValid = false;
            }

            // ADDRESS
            if (txtAddress.Text.Length < 5)
            {
                lblAddressError.Text = "Address must be at least 5 characters.";
                isValid = false;
            }

            return isValid;
        }

        // ========== ADD BUTTON CLICK ==========
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblResult.Text = "";
            lblResult.ForeColor = System.Drawing.Color.Red;

            if (!ValidateInput())
                return;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                // ==== CHECK DUPLICATE ID USING STORED PROCEDURE ====
                using (SqlCommand checkCmd = new SqlCommand("SP_CheckDuplicateId", con))
                {
                    checkCmd.CommandType = CommandType.StoredProcedure;
                    checkCmd.Parameters.AddWithValue("@Id", txtId.Text);

                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        lblIdError.Text = "This ID already exists!";
                        return;
                    }
                }
                // ==== CHECK DUPLICATE EMAIL ====
                using (SqlCommand checkEmail = new SqlCommand("SP_CheckDuplicateEmail", con))
                {
                    checkEmail.CommandType = CommandType.StoredProcedure;
                    checkEmail.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                    int emailCount = (int)checkEmail.ExecuteScalar();
                    if (emailCount > 0)
                    {
                        lblEmailError.Text = "This email already exists!";
                        return;
                    }
                }
                // ==== CHECK DUPLICATE PHONE ====
                using (SqlCommand checkPhone = new SqlCommand("SP_CheckDuplicatePhone", con))
                {
                    checkPhone.CommandType = CommandType.StoredProcedure;
                    checkPhone.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());

                    int phoneCount = (int)checkPhone.ExecuteScalar();
                    if (phoneCount > 0)
                    {
                        lblPhoneError.Text = "This phone number already exists!";
                        return;
                    }
                }

                // ==== INSERT STUDENT USING STORED PROCEDURE ====
                using (SqlCommand cmd = new SqlCommand("SP_InsertStudent", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", txtId.Text);
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                    cmd.Parameters.AddWithValue("@Course", txtCourse.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);

                    cmd.ExecuteNonQuery();
                }
            }

            lblResult.ForeColor = System.Drawing.Color.Green;
            lblResult.Text = "Student added successfully!";

            ClearFields();
        }

        void ClearFields()
        {
            txtId.Text = txtName.Text = txtAge.Text =
            txtCourse.Text = txtEmail.Text = txtPhone.Text = txtAddress.Text = "";
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewStudents.aspx");
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx");   // change filename if needed
        }

    }
}
