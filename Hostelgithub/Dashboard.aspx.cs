using System;
using System.Data.SqlClient;
using System.Configuration;

namespace Hostel_Management
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminName"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            lblAdminName.Text = Session["AdminName"].ToString();

            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        void LoadDashboard()
        {
            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                lblTotalStudents.Text = GetValue(con, "SELECT COUNT(*) FROM Students");
                lblTotalRooms.Text = GetValue(con, "SELECT COUNT(*) FROM Rooms");
                lblFeesCollected.Text = GetValue(con, "SELECT ISNULL(SUM(Amount),0) FROM Payments WHERE Status='Paid'");
                lblPendingFees.Text = GetValue(con, "SELECT ISNULL(SUM(Amount),0) FROM Payments WHERE Status='Pending'");
            }
        }

        string GetValue(SqlConnection con, string query)
        {
            SqlCommand cmd = new SqlCommand(query, con);
            return cmd.ExecuteScalar().ToString();
        }
    }
}