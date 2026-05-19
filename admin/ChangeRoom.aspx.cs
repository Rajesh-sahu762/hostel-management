using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_ChangeRoom : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;
    int studentId = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!int.TryParse(Request.QueryString["id"], out studentId))
        {
            Response.Write("Invalid Student ID");
            return;
        }

        if (!IsPostBack)
        {
            LoadStudent();
            LoadAvailableRooms();
        }
    }

    private void LoadStudent()
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(@"
                SELECT s.FullName, r.RoomNo, r.RoomID
                FROM Students s
                LEFT JOIN Rooms r ON s.RoomID = r.RoomID
                WHERE s.StudentID=@id", con);

            cmd.Parameters.AddWithValue("@id", studentId);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                lblName.Text = "Student: " + dr["FullName"].ToString();
                lblCurrentRoom.Text = "Current Room: " + dr["RoomNo"].ToString();

                ViewState["OldRoomID"] = dr["RoomID"] != DBNull.Value ? dr["RoomID"] : null;
            }
        }
    }

    private void LoadAvailableRooms()
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT RoomID, RoomNo FROM Rooms WHERE Status='Available'", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            ddlRooms.DataSource = dt;
            ddlRooms.DataTextField = "RoomNo";
            ddlRooms.DataValueField = "RoomID";
            ddlRooms.DataBind();
        }
    }

    protected void btnAssign_Click(object sender, EventArgs e)
    {
        int newRoomID = int.Parse(ddlRooms.SelectedValue);
        object oldRoomID = ViewState["OldRoomID"];
        string reason = txtReason.Text.Trim();

        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();

            SqlTransaction tr = con.BeginTransaction();

            try
            {
                // Free old room
                if (oldRoomID != null)
                {
                    SqlCommand free = new SqlCommand(
                        "UPDATE Rooms SET Status='Available', IsOccupied=0 WHERE RoomID=@id",
                        con, tr);
                    free.Parameters.AddWithValue("@id", oldRoomID);
                    free.ExecuteNonQuery();
                }

                // Assign new room
                SqlCommand assign = new SqlCommand(
                    "UPDATE Students SET RoomID=@r WHERE StudentID=@sid",
                    con, tr);
                assign.Parameters.AddWithValue("@sid", studentId);
                assign.Parameters.AddWithValue("@r", newRoomID);
                assign.ExecuteNonQuery();

                // Occupy new room
                SqlCommand fill = new SqlCommand(
                    "UPDATE Rooms SET Status='Occupied', IsOccupied=1 WHERE RoomID=@id",
                    con, tr);
                fill.Parameters.AddWithValue("@id", newRoomID);
                fill.ExecuteNonQuery();

                // Insert Room History
                SqlCommand hist = new SqlCommand(@"
                    INSERT INTO RoomHistory (StudentID, OldRoomID, NewRoomID, Reason)
                    VALUES (@sid, @old, @new, @reason)", con, tr);

                hist.Parameters.AddWithValue("@sid", studentId);
                hist.Parameters.AddWithValue("@old", (object)oldRoomID ?? DBNull.Value);
                hist.Parameters.AddWithValue("@new", newRoomID);
                hist.Parameters.AddWithValue("@reason", reason);
                hist.ExecuteNonQuery();

                tr.Commit();
                lblMsg.Text = "Room Changed Successfully!";
            }
            catch
            {
                tr.Rollback();
                lblMsg.Text = "Error while assigning room!";
            }
        }
    }
}