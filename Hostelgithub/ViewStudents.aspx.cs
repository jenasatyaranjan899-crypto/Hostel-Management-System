using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Hostel_Management
{
    public partial class ViewStudents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindStudents();
            }
        }

        void BindStudents(string search = "")
        {
            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT s.StudentId, s.FullName, s.Phone, s.Email,
                                        ISNULL(r.RoomNo, 'Not Allotted') AS RoomNo, s.JoinDate
                                 FROM Students s
                                 LEFT JOIN Rooms r ON s.RoomId = r.RoomId
                                 WHERE s.FullName LIKE @Search
                                 ORDER BY s.StudentId DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Search", "%" + search + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvStudents.DataSource = dt;
                gvStudents.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindStudents(txtSearch.Text.Trim());
        }
            protected void gvStudents_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvStudents.EditIndex = e.NewEditIndex;
            BindStudents(txtSearch.Text.Trim());
        }

        protected void gvStudents_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvStudents.EditIndex = -1;
            BindStudents(txtSearch.Text.Trim());
        }

        protected void gvStudents_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            int studentId = Convert.ToInt32(gvStudents.DataKeys[e.RowIndex].Value);
            string name = ((System.Web.UI.WebControls.TextBox)gvStudents.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string phone = ((System.Web.UI.WebControls.TextBox)gvStudents.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            string email = ((System.Web.UI.WebControls.TextBox)gvStudents.Rows[e.RowIndex].Cells[3].Controls[0]).Text;

            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Students SET FullName=@Name, Phone=@Phone, Email=@Email WHERE StudentId=@StudentId", con);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    lblMessage.Text = "Student updated successfully";
                }
                catch (SqlException)
                {
                    lblMessage.Text = "Email already exists";
                }
            }

            gvStudents.EditIndex = -1;
            BindStudents(txtSearch.Text.Trim());
        }

        protected void gvStudents_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int studentId = Convert.ToInt32(gvStudents.DataKeys[e.RowIndex].Value);

            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmdPayment = new SqlCommand("DELETE FROM Payments WHERE StudentId=@StudentId", con);
                cmdPayment.Parameters.AddWithValue("@StudentId", studentId);
                cmdPayment.ExecuteNonQuery();

                SqlCommand cmd = new SqlCommand("DELETE FROM Students WHERE StudentId=@StudentId", con);
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.ExecuteNonQuery();
            }

            lblMessage.Text = "Student deleted successfully";
            BindStudents(txtSearch.Text.Trim());
        }
    }
    }
