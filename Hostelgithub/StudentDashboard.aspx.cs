using System;
using System.Data.SqlClient;
using System.Configuration;

namespace Hostel_Management
{
    public partial class StudentDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["StudentId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadStudent();
            }
        }

        void LoadStudent()
        {
            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT s.FullName, s.JoinDate,
                                        ISNULL(r.RoomNo, 'Not Allotted') AS RoomNo,
                                        ISNULL(r.MonthlyFee, 0) AS MonthlyFee,
                                        ISNULL((SELECT TOP 1 Status FROM Payments
                                                WHERE StudentId = s.StudentId
                                                ORDER BY PaymentId DESC), 'Pending') AS FeeStatus
                                 FROM Students s
                                 LEFT JOIN Rooms r ON s.RoomId = r.RoomId
                                 WHERE s.StudentId = @StudentId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StudentId", Convert.ToInt32(Session["StudentId"]));

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    lblStudentName.Text = dr["FullName"].ToString();
                    lblRoomNo.Text = dr["RoomNo"].ToString();
                    lblMonthlyFee.Text = dr["MonthlyFee"].ToString();
                    lblFeeStatus.Text = dr["FeeStatus"].ToString();
                    lblJoinDate.Text = Convert.ToDateTime(dr["JoinDate"]).ToString("dd-MM-yyyy");
                }
            }
        }

        protected void btnLogout_Click1(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

       
    }
}