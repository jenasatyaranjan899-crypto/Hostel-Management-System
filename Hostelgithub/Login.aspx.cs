using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Hostel_Management
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                lblError.Text = "Enter username and password";
                return;
            }

            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Admin check
                SqlCommand cmdAdmin = new SqlCommand(
                    "SELECT Username FROM Admin WHERE Username=@User AND Password=@Pass", con);
                cmdAdmin.Parameters.AddWithValue("@User", txtUsername.Text.Trim());
                cmdAdmin.Parameters.AddWithValue("@Pass", txtPassword.Text.Trim());

                object admin = cmdAdmin.ExecuteScalar();
                if (admin != null)
                {
                    Session["AdminName"] = admin.ToString();
                    Response.Redirect("Dashboard.aspx");
                    return;
                }

                // Student check, username = email
                SqlCommand cmdStudent = new SqlCommand(
                    "SELECT StudentId, FullName FROM Students WHERE Email=@User AND Password=@Pass", con);
                cmdStudent.Parameters.AddWithValue("@User", txtUsername.Text.Trim());
                cmdStudent.Parameters.AddWithValue("@Pass", txtPassword.Text.Trim());

                SqlDataReader dr = cmdStudent.ExecuteReader();
                if (dr.Read())
                {
                    Session["StudentId"] = dr["StudentId"].ToString();
                    Session["StudentName"] = dr["FullName"].ToString();
                    Response.Redirect("StudentDashboard.aspx");
                }
                else
                {
                    lblError.Text = "Invalid username or password";
                }
            }
        }
    }
}