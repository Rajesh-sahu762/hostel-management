using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_Report : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadSummary();
            LoadRentReport();
            LoadComplaintsReport();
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
            // Rent report filter
            SqlDataAdapter da1 = new SqlDataAdapter(@"
            SELECT s.FullName, r.RoomNo, p.RentAmount, p.PaidStatus, p.PaymentDate 
            FROM Payments p 
            JOIN Students s ON p.StudentID = s.StudentID
            JOIN Rooms r ON s.RoomID = r.RoomID
            WHERE s.FullName LIKE @kw OR r.RoomNo LIKE @kw OR p.PaidStatus LIKE @kw", con);

            da1.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
            DataTable dt1 = new DataTable();
            da1.Fill(dt1);
            gvRentReport.DataSource = dt1;
            gvRentReport.DataBind();

            // Complaints summary filter
            SqlDataAdapter da2 = new SqlDataAdapter(@"
            SELECT s.FullName AS Student, c.Title AS ComplaintType, c.CreatedDate, c.Status 
            FROM Complaints c
            JOIN Students s ON c.StudentID = s.StudentID
            WHERE s.FullName LIKE @kw OR c.Status LIKE @kw OR c.Title LIKE @kw", con);

            da2.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            gvComplaints.DataSource = dt2;
            gvComplaints.DataBind();
        }
    }



    private void LoadSummary()
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();

            SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Students WHERE IsActive = 1", con);
            lblTotalStudents.Text = cmd1.ExecuteScalar().ToString();

            SqlCommand cmd2 = new SqlCommand("SELECT COUNT(DISTINCT RoomID) FROM Students WHERE RoomID IS NOT NULL", con);
            lblOccupiedRooms.Text = cmd2.ExecuteScalar().ToString();

            SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Payments WHERE PaidStatus = 'Pending'", con);
            lblPendingRent.Text = cmd3.ExecuteScalar().ToString();

            SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Complaints WHERE Status = 'Open'", con);
            lblOpenComplaints.Text = cmd4.ExecuteScalar().ToString();
        }
    }

    private void LoadRentReport()
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = @"
                SELECT 
                    s.FullName,
                    ISNULL(r.RoomNo, '-') AS RoomNo,
                    ISNULL(p.RentAmount, 0) AS RentAmount,
                    ISNULL(p.PaidStatus, 'Pending') AS PaidStatus,
                    ISNULL(p.PaymentDate, GETDATE()) AS PaymentDate
                FROM Students s
                LEFT JOIN Rooms r ON s.RoomID = r.RoomID
                LEFT JOIN Payments p ON s.StudentID = p.StudentID
                ORDER BY p.PaymentDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gvRentReport.DataSource = dt;
            gvRentReport.DataBind();
        }
    }

    private void LoadComplaintsReport()
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = @"
                SELECT 
                    s.FullName,
                    c.Title,
                    c.CreatedDate,
                    c.Status
                FROM Complaints c
                INNER JOIN Students s ON c.StudentID = s.StudentID
                ORDER BY c.CreatedDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gvComplaints.DataSource = dt;
            gvComplaints.DataBind();
        }
    }
}