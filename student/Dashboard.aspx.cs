using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class student_Dashboard : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["StudentID"] == null)
        {
            Response.Redirect("Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadDashboard();
            LoadRecentPayments();
        }
    }

    private void LoadDashboard()
    {
        try
        {
            con.Open();

            // -------- ROOM NO ----------
            SqlCommand cmd1 = new SqlCommand(@"
                    SELECT ISNULL(r.RoomNo, '-') 
                    FROM Students s
                    LEFT JOIN Rooms r ON s.RoomID = r.RoomID
                    WHERE s.StudentID=@id", con);

            cmd1.Parameters.AddWithValue("@id", Session["StudentID"]);

            object roomObj = cmd1.ExecuteScalar();
            lblRoomNo.Text = roomObj == null ? "-" : roomObj.ToString();


            // -------- PENDING RENT ----------
            SqlCommand cmd2 = new SqlCommand(@"
                    SELECT SUM(RentAmount) FROM Payments 
                    WHERE StudentID=@id AND PaidStatus='Pending'", con);

            cmd2.Parameters.AddWithValue("@id", Session["StudentID"]);

            object pendingObj = cmd2.ExecuteScalar();
            if (pendingObj != DBNull.Value && pendingObj != null)
                lblPendingRent.Text = "₹" + pendingObj.ToString();
            else
                lblPendingRent.Text = "₹0";


            // -------- LAST PAYMENT ----------
            SqlCommand cmd3 = new SqlCommand(@"
                    SELECT TOP 1 PaymentDate FROM Payments 
                    WHERE StudentID=@id AND PaidStatus='Paid'
                    ORDER BY PaymentID DESC", con);

            cmd3.Parameters.AddWithValue("@id", Session["StudentID"]);

            object lastPayObj = cmd3.ExecuteScalar();
            if (lastPayObj != null && lastPayObj != DBNull.Value)
            {
                lblLastPayment.Text = Convert.ToDateTime(lastPayObj).ToString("dd MMM yyyy");
            }
            else
            {
                lblLastPayment.Text = "N/A";
            }


            // -------- TOTAL COMPLAINTS ----------
            SqlCommand cmd4 = new SqlCommand(@"
                    SELECT COUNT(*) FROM Complaints
                    WHERE StudentID=@id", con);

            cmd4.Parameters.AddWithValue("@id", Session["StudentID"]);
            lblComplaints.Text = cmd4.ExecuteScalar().ToString();
        }
        finally
        {
            con.Close();
        }
    }

    private void LoadRecentPayments()
    {
        SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT TOP 5 MonthName, RentAmount, PaidStatus,
                       ISNULL(CONVERT(varchar, PaymentDate, 106),'--') AS PaymentDate
                FROM Payments
                WHERE StudentID=@id
                ORDER BY PaymentID DESC",
            con);

        da.SelectCommand.Parameters.AddWithValue("@id", Session["StudentID"]);

        DataTable dt = new DataTable();
        da.Fill(dt);

        rptPayments.DataSource = dt;
        rptPayments.DataBind();
    }
}