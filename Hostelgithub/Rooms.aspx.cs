using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Hostel_Management
{
    public partial class Rooms : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindRooms();
            }
        }

        void BindRooms()
        {
            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Rooms", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvRooms.DataSource = dt;
                gvRooms.DataBind();
            }
        }

        protected void btnAddRoom_Click(object sender, EventArgs e)
        {
            if (txtRoomNo.Text.Trim() == "" || txtCapacity.Text.Trim() == "" || txtMonthlyFee.Text.Trim() == "")
            {
                lblMessage.Text = "Fill all fields";
                return;
            }

            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Rooms(RoomNo, Capacity, MonthlyFee) VALUES(@RoomNo, @Capacity, @Fee)", con);
                cmd.Parameters.AddWithValue("@RoomNo", txtRoomNo.Text.Trim());
                cmd.Parameters.AddWithValue("@Capacity", Convert.ToInt32(txtCapacity.Text));
                cmd.Parameters.AddWithValue("@Fee", Convert.ToDecimal(txtMonthlyFee.Text));

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    lblMessage.Text = "Room added successfully";
                    txtRoomNo.Text = "";
                    txtCapacity.Text = "";
                    txtMonthlyFee.Text = "";
                    BindRooms();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                        lblMessage.Text = "Room number already exists";
                    else
                        lblMessage.Text = "Error: " + ex.Message;
                }
            }
        }
        protected void gvRooms_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvRooms.EditIndex = e.NewEditIndex;
            BindRooms();
        }

        protected void gvRooms_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvRooms.EditIndex = -1;
            BindRooms();
        }

        protected void gvRooms_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            int roomId = Convert.ToInt32(gvRooms.DataKeys[e.RowIndex].Value);
            string roomNo = ((System.Web.UI.WebControls.TextBox)gvRooms.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string capacity = ((System.Web.UI.WebControls.TextBox)gvRooms.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            string fee = ((System.Web.UI.WebControls.TextBox)gvRooms.Rows[e.RowIndex].Cells[3].Controls[0]).Text;

            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Rooms SET RoomNo=@RoomNo, Capacity=@Capacity, MonthlyFee=@Fee WHERE RoomId=@RoomId", con);
                cmd.Parameters.AddWithValue("@RoomNo", roomNo);
                cmd.Parameters.AddWithValue("@Capacity", Convert.ToInt32(capacity));
                cmd.Parameters.AddWithValue("@Fee", Convert.ToDecimal(fee));
                cmd.Parameters.AddWithValue("@RoomId", roomId);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            gvRooms.EditIndex = -1;
            BindRooms();
            lblMessage.Text = "Room updated successfully";
        }

        protected void gvRooms_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int roomId = Convert.ToInt32(gvRooms.DataKeys[e.RowIndex].Value);

            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Rooms WHERE RoomId=@RoomId", con);
                cmd.Parameters.AddWithValue("@RoomId", roomId);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    lblMessage.Text = "Room deleted successfully";
                }
                catch (SqlException)
                {
                    lblMessage.Text = "Cannot delete. Students are in this room";
                }
            }
            BindRooms();
        }
    }
}