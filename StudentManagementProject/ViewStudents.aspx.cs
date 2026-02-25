using Newtonsoft.Json.Linq;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace StudentManagementProject
{
    public partial class ViewStudents : System.Web.UI.Page
    {
        string conStr = System.Configuration.ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        private string SortDirection
        {
            get => ViewState["SortDirection"] as string ?? "ASC";
            set => ViewState["SortDirection"] = value;
        }

        private string SortExpression
        {
            get => ViewState["SortExpression"] as string ?? "Id";
            set => ViewState["SortExpression"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["SearchType"] = null;
                ViewState["SearchValue"] = null;

                GridStudents.Visible = false;
                GridStudents.DataSource = null;
                GridStudents.DataBind();
            }
        }

        // MAIN LOAD FUNCTION
        void LoadStudents()
        {
            try
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;

                    string searchType = ViewState["SearchType"] as string;
                    string searchValue = ViewState["SearchValue"] as string;

                    if (!string.IsNullOrEmpty(searchType) && !string.IsNullOrEmpty(searchValue))
                    {
                        cmd.CommandText = "SP_SearchStudent";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SearchType", searchType);
                        cmd.Parameters.AddWithValue("@SearchValue", searchValue);
                    }
                    else
                    {
                        cmd.CommandText = "SP_GetStudents";
                        cmd.CommandType = CommandType.StoredProcedure;
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }

                dt.DefaultView.Sort = SortExpression + " " + SortDirection;
                GridStudents.Visible = true;
                GridStudents.DataSource = dt;
                GridStudents.DataBind();
            }
            catch
            {
                lblMessage.Text = "Unable to load student details.";
                lblMessage.CssClass = "error";
            }
        }

        // SEARCH BUTTON
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (ddlSearchType.SelectedValue == "")
            {
                lblMessage.Text = "Please select a search type.";
                lblMessage.CssClass = "error";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSearchValue.Text))
            {
                lblMessage.Text = "Please enter a value.";
                lblMessage.CssClass = "error";
                return;
            }
            // 3. If Search by ID → allow ONLY numbers
            if (ddlSearchType.SelectedValue == "Id")
            {
                if (!Regex.IsMatch(txtSearchValue.Text.Trim(), @"^[0-9]+$"))
                {
                    lblMessage.Text = "Please enter numbers only for ID.";
                    lblMessage.CssClass = "error";
                    GridStudents.Visible = false;
                    return;
                }
            }
            // Search by Name → alphabets only
            if (ddlSearchType.SelectedValue == "Name")
            {
                if (!Regex.IsMatch(txtSearchValue.Text.Trim(), @"^[A-Za-z ]+$"))
                {
                    lblMessage.Text = "Please enter alphabets only for Name.";
                    lblMessage.CssClass = "error";
                    GridStudents.Visible = false;
                    return;
                }
            }

            // Search by Course → alphabets only
            if (ddlSearchType.SelectedValue == "Course")
            {
                if (!Regex.IsMatch(txtSearchValue.Text.Trim(), @"^[A-Za-z ]+$"))
                {
                    lblMessage.Text = "Please enter alphabets only for Course.";
                    lblMessage.CssClass = "error";
                    GridStudents.Visible = false;
                    return;
                }
            }

            // Search by Phone → must be 10 digits & start with 6-9
            if (ddlSearchType.SelectedValue == "Phone")
            {
                if (!Regex.IsMatch(txtSearchValue.Text.Trim(), @"^[6-9][0-9]{9}$"))
                {
                    lblMessage.Text = "Please enter a valid 10-digit phone number starting with 6-9.";
                    lblMessage.CssClass = "error";
                    GridStudents.Visible = false;
                    return;
                }
            }

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("SP_SearchStudent", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchType", ddlSearchType.SelectedValue);
                cmd.Parameters.AddWithValue("@SearchValue", txtSearchValue.Text.Trim());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            // NO RESULTS FOUND MESSAGE
            if (dt.Rows.Count == 0)
            {
                GridStudents.Visible = false;

                if (ddlSearchType.SelectedValue == "Id") lblMessage.Text = "No records found for this ID.";
                else if (ddlSearchType.SelectedValue == "Name") lblMessage.Text = "No records found for this Name.";
                else if (ddlSearchType.SelectedValue == "Course") lblMessage.Text = "No records found for this Course.";
                else if (ddlSearchType.SelectedValue == "Phone") lblMessage.Text = "No records found for this Phone number.";
                else if (ddlSearchType.SelectedValue == "Address") lblMessage.Text = "No records found for this Address.";
                else lblMessage.Text = "No records found.";

                lblMessage.CssClass = "error";
                return;
            }
            //show records
            GridStudents.Visible = true;
            GridStudents.DataSource = dt;
            GridStudents.DataBind();
        }

        // VIEW ALL
        protected void btnViewAll_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";     // ← CLEAR SEARCH ERROR MESSAGE
            lblMessage.CssClass = ""; // ← REMOVE ERROR RED COLOR 

            ViewState["SearchType"] = null;
            ViewState["SearchValue"] = null;

            ddlSearchType.SelectedIndex = 0;
            txtSearchValue.Text = "";

            LoadStudents();
        }

        // PAGINATION
        protected void GridStudents_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            GridStudents.PageIndex = e.NewPageIndex;
            LoadStudents();
        }

        // SORTING
        protected void GridStudents_Sorting(object sender, System.Web.UI.WebControls.GridViewSortEventArgs e)
        {
            SortExpression = e.SortExpression;
            SortDirection = (SortDirection == "ASC") ? "DESC" : "ASC";
            LoadStudents();
        }

        // EDIT & DELETE
        protected void GridStudents_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditStudent")
            {
                LoadStudentForEdit(id);
                ScriptManager.RegisterStartupScript(this, GetType(), "scroll", "scrollToEdit();", true);
            }
            else if (e.CommandName == "DeleteStudent")
            {
                DeleteStudent(id);
                LoadStudents();
            }
        }

        // LOAD FOR EDIT
        void LoadStudentForEdit(int id)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("SP_GetStudentById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtId.Text = dr["Id"].ToString();
                    txtName.Text = dr["Name"].ToString();
                    txtAge.Text = dr["Age"].ToString();
                    txtCourse.Text = dr["Course"].ToString();
                    txtEmail.Text = dr["Email"].ToString();
                    txtPhone.Text = dr["Phone"].ToString();
                    txtAddress.Text = dr["Address"].ToString();
                }
            }

            editPanel.Style["display"] = "block";
        }

        // VALIDATION
        bool ValidateInput()
        {
            lblNameError.Text = lblAgeError.Text = lblCourseError.Text =
            lblEmailError.Text = lblPhoneError.Text = lblAddressError.Text = "";

            bool valid = true;

            if (!Regex.IsMatch(txtName.Text, @"^[A-Za-z ]+$"))
            { lblNameError.Text = "Only alphabets allowed."; valid = false; }

            if (!int.TryParse(txtAge.Text, out int age) || age < 6 || age > 100)
            { lblAgeError.Text = "Age must be 6–100."; valid = false; }

            if (!Regex.IsMatch(txtCourse.Text, @"^[A-Za-z ]+$"))
            { lblCourseError.Text = "Only alphabets allowed."; valid = false; }

            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            { lblEmailError.Text = "Invalid email."; valid = false; }

            if (!Regex.IsMatch(txtPhone.Text, @"^[6-9][0-9]{9}$"))
            { lblPhoneError.Text = "Invalid phone."; valid = false; }

            if (txtAddress.Text.Length < 5)
            { lblAddressError.Text = "Address too short."; valid = false; }

            return valid;
        }

        // UPDATE STUDENT
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            lblEditMessage.Text = "";
            lblEditMessage.CssClass = "";

            if (!ValidateInput())
            {
                editPanel.Style["display"] = "block";

                ScriptManager.RegisterStartupScript(this, GetType(), "stayHere", "scrollToEdit();", true);
                return; 
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("SP_UpdateStudent", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", txtId.Text);
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                    cmd.Parameters.AddWithValue("@Course", txtCourse.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblEditMessage.Text = "Student updated successfully!";
                lblEditMessage.CssClass = "success-message";
                editPanel.Style["display"] = "block";

                ViewState["SearchType"] = "Id";
                ViewState["SearchValue"] = txtId.Text;
                LoadStudents();

                ScriptManager.RegisterStartupScript(this, GetType(), "stay", "scrollToEdit();", true);
            }
            catch
            {
                lblEditMessage.Text = "Update failed.";
                lblEditMessage.CssClass = "error-message";
                editPanel.Style["display"] = "block";
                ScriptManager.RegisterStartupScript(this, GetType(), "stay", "scrollToEdit();", true);
            }
        }

        // DELETE STUDENT
        void DeleteStudent(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("SP_DeleteStudent", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMessage.Text = "Student deleted!";
                lblMessage.CssClass = "success";
            }
            catch
            {
                lblMessage.Text = "Delete failed.";
                lblMessage.CssClass = "error";
            }
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx");  // Change name if needed
        }
    }


}
    
