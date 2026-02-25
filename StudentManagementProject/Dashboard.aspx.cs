using System;
using System.Data;
using System.Data.SqlClient;

namespace StudentManagementProject
{
    public partial class Dashboard : System.Web.UI.Page
    {
        string conStr = System.Configuration.ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardData();
            }
        }

        void LoadDashboardData()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                // === TOTAL STUDENTS ===
                SqlCommand cmd1 = new SqlCommand("SP_GetTotalStudents", con);
                cmd1.CommandType = CommandType.StoredProcedure;
                lblTotalStudents.Text = cmd1.ExecuteScalar().ToString();

                // === ACTIVE COURSES ===
                SqlCommand cmd2 = new SqlCommand("SP_GetActiveCourses", con);
                cmd2.CommandType = CommandType.StoredProcedure;
                lblActiveCourses.Text = cmd2.ExecuteScalar().ToString();
            }
        }
    }
}
