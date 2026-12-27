using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace Hostel_Management
{
    public partial class Fees : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindStudents();
                BindPayments();
            }
        }

        void BindStudents()
        {
            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT StudentId, FullName FROM Students ORDER BY FullName", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlStudent.DataSource = dt;
                ddlStudent.DataTextField = "FullName";
                ddlStudent.DataValueField = "StudentId";
                ddlStudent.DataBind();
                ddlStudent.Items.Insert(0, new ListItem("Select Student", "0"));
            }
        }

        void BindPayments()
        {
            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT p.PaymentId, s.FullName, p.Amount, p.PaymentMonth, p.PaymentDate, p.Status
                                 FROM Payments p
                                 JOIN Students s ON p.StudentId = s.StudentId
                                 ORDER BY p.PaymentId DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvPayments.DataSource = dt;
                gvPayments.DataBind();
            }
        }

        protected void btnAddPayment_Click(object sender, EventArgs e)
        {
            if (ddlStudent.SelectedValue == "0" || txtAmount.Text.Trim() == "" ||
                ddlMonth.SelectedValue == "0" || txtPaymentDate.Text.Trim() == "")
            {
                lblMessage.Text = "Fill all fields";
                return;
            }

            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"INSERT INTO Payments(StudentId, Amount, PaymentMonth, PaymentDate, Status)
                                 VALUES(@StudentId, @Amount, @Month, @Date, @Status)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StudentId", Convert.ToInt32(ddlStudent.SelectedValue));
                cmd.Parameters.AddWithValue("@Amount", Convert.ToDecimal(txtAmount.Text));
                cmd.Parameters.AddWithValue("@Month", ddlMonth.SelectedValue);
                cmd.Parameters.AddWithValue("@Date", Convert.ToDateTime(txtPaymentDate.Text));
                cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);

                con.Open();
                cmd.ExecuteNonQuery();
                lblMessage.Text = "Payment added successfully";
                txtAmount.Text = "";
                txtPaymentDate.Text = "";
                BindPayments();
            }
        }
        protected void gvPayments_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvPayments.EditIndex = e.NewEditIndex;
            BindPayments();
        }

        protected void gvPayments_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvPayments.EditIndex = -1;
            BindPayments();
        }

        protected void gvPayments_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            int paymentId = Convert.ToInt32(gvPayments.DataKeys[e.RowIndex].Value);
            string amount = ((System.Web.UI.WebControls.TextBox)gvPayments.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            string month = ((System.Web.UI.WebControls.TextBox)gvPayments.Rows[e.RowIndex].Cells[3].Controls[0]).Text;
            string date = ((System.Web.UI.WebControls.TextBox)gvPayments.Rows[e.RowIndex].Cells[4].Controls[0]).Text;
            string status = ((System.Web.UI.WebControls.TextBox)gvPayments.Rows[e.RowIndex].Cells[5].Controls[0]).Text;

            if (status != "Paid" && status != "Pending")
            {
                lblMessage.Text = "Status must be Paid or Pending";
                return;
            }

            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Payments SET Amount=@Amount, PaymentMonth=@Month, PaymentDate=@Date, Status=@Status WHERE PaymentId=@PaymentId", con);
                cmd.Parameters.AddWithValue("@Amount", Convert.ToDecimal(amount));
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Date", Convert.ToDateTime(date));
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@PaymentId", paymentId);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            gvPayments.EditIndex = -1;
            BindPayments();
            lblMessage.Text = "Payment updated successfully";
        }

        protected void gvPayments_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int paymentId = Convert.ToInt32(gvPayments.DataKeys[e.RowIndex].Value);

            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Payments WHERE PaymentId=@PaymentId", con);
                cmd.Parameters.AddWithValue("@PaymentId", paymentId);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            BindPayments();
            lblMessage.Text = "Payment deleted successfully";
        }
    }
}