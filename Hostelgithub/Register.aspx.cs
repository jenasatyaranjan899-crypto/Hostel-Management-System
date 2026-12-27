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
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtPhone.Text.Trim() == "" ||
    txtEmail.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                lblError.Text = "Fill all fields";
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                lblError.Text = "Password does not match";
                return;
            }

            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "INSERT INTO Students(FullName, Phone, Email, Password, JoinDate) VALUES(@Name, @Phone, @Email, @Password, GETDATE())";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    Response.Redirect("Login.aspx");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                        lblError.Text = "Email already registered";
                    else
                        lblError.Text = "Error: " + ex.Message;
                }
            }
        }
    }
}