using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_Default : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
    string connStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            LoadDashboardStats();
            LoadRecentStudents();
        }

        // Universal search handling
        if (Session["SearchQuery"] != null && Session["SearchTarget"] != null)
        {
            string q = Session["SearchQuery"].ToString();
            string target = Session["SearchTarget"].ToString();

            // Only run if target matches this page (optional)
            if (target.Equals("Student", StringComparison.OrdinalIgnoreCase)
                || target.Equals("Dashboard", StringComparison.OrdinalIgnoreCase)) // allow Dashboard to show students
            {
                FilterData(q); // implement this method below
            }

            // reset session so search isn't repeated
            Session["SearchQuery"] = null;
            Session["SearchTarget"] = null;
        }


    }


    private void FilterData(string keyword)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = @"
            SELECT s.FullName, r.RoomNo, ISNULL(p.PaidStatus,'Pending') AS PaidStatus, s.Phone
            FROM Students s
            LEFT JOIN Rooms r ON s.RoomID = r.RoomID
            LEFT JOIN Payments p ON s.StudentID = p.StudentID
            WHERE s.FullName LIKE @kw OR r.RoomNo LIKE @kw OR p.PaidStatus LIKE @kw";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            rptStudents.DataSource = dt;
            rptStudents.DataBind();

            if (dt.Rows.Count == 0)
                Response.Write("<script>alert('No student found for search.');</script>");
        }
    }



    private void LoadDashboardStats()
    {
        try
        {
            con.Open();

            SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Students WHERE IsActive = 1", con);
            lblTotalStudents.Text = cmd1.ExecuteScalar().ToString();

            SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE IsOccupied = 1", con);
            lblRoomsOccupied.Text = cmd2.ExecuteScalar().ToString();

            SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Payments WHERE PaidStatus = 'Pending'", con);
            lblPendingPayments.Text = cmd3.ExecuteScalar().ToString();

            SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Complaints WHERE Status = 'Open'", con);
            lblPendingComplaints.Text = cmd4.ExecuteScalar().ToString();
        }
        finally
        {
            con.Close();
        }
    }

    private void LoadRecentStudents()
    {
        try
        {
            string query = @"
                SELECT TOP 5 s.FullName, r.RoomNo, ISNULL(p.PaidStatus, 'Pending') AS PaidStatus, s.Phone
                FROM Students s
                LEFT JOIN Rooms r ON s.RoomID = r.RoomID
                LEFT JOIN Payments p ON s.StudentID = p.StudentID
                ORDER BY s.JoinDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptStudents.DataSource = dt;
            rptStudents.DataBind();
        }
        catch (Exception ex)
        {
            throw new Exception("Error loading students: " + ex.Message);
        }
    }

}