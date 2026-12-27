using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace Hostel_Management
{
    public partial class AddStudent : System.Web.UI.Page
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
                string query = @"SELECT RoomId, RoomNo FROM Rooms
                                 WHERE (SELECT COUNT(*) FROM Students WHERE Students.RoomId = Rooms.RoomId) < Capacity";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlRoom.DataSource = dt;
                ddlRoom.DataTextField = "RoomNo";
                ddlRoom.DataValueField = "RoomId";
                ddlRoom.DataBind();
                ddlRoom.Items.Insert(0, new ListItem("Select Room", "0"));
            }
        }

        protected void btnAddStudent_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtPhone.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "" || ddlRoom.SelectedValue == "0" ||
                txtJoinDate.Text.Trim() == "")
            {
                lblMessage.Text = "Fill all fields and select room";
                return;
            }

            string cs = ConfigurationManager.ConnectionStrings["HostelCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"INSERT INTO Students(FullName, Phone, Email, Password, Address, RoomId, JoinDate)
                                 VALUES(@Name, @Phone, @Email, @Password, @Address, @RoomId, @JoinDate)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                cmd.Parameters.AddWithValue("@RoomId", Convert.ToInt32(ddlRoom.SelectedValue));
                cmd.Parameters.AddWithValue("@JoinDate", Convert.ToDateTime(txtJoinDate.Text));

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    lblMessage.Text = "Student added. Default password is phone number";
                    txtName.Text = "";
                    txtPhone.Text = "";
                    txtEmail.Text = "";
                    txtAddress.Text = "";
                    txtJoinDate.Text = "";
                    BindRooms();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                        lblMessage.Text = "Email already exists";
                    else
                        lblMessage.Text = "Error: " + ex.Message;
                }
            }
        }
    }
}