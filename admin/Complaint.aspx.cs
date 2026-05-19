using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_Complaint : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
    string connStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadComplaints();
            LoadNotices();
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
            SELECT c.ComplaintID, s.FullName AS Student, c.Title, c.Status, c.CreatedDate 
            FROM Complaints c
            JOIN Students s ON c.StudentID = s.StudentID
            WHERE s.FullName LIKE @kw OR c.Title LIKE @kw OR c.Status LIKE @kw
            ORDER BY c.CreatedDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            StringBuilder html = new StringBuilder();

if (dt.Rows.Count > 0)
{

    foreach (DataRow row in dt.Rows)
    {
        string status = row["Status"].ToString();
        string badge = status == "Open" ? "bg-warning text-dark" : "bg-success";
        string btn = "";
        if (status == "Open")
        {
            btn = "<button class='btn btn-sm btn-success' onclick='markResolved(" + row["ComplaintID"].ToString() + ")'>Resolve</button>";
        }
        else
        {
            btn = "<button class='btn btn-sm btn-secondary' disabled>Done</button>";
        }


        html.Append("<tr>");
        html.Append("<td>" + row["Student"] + "</td>");
        html.Append("<td>" + row["Title"] + "</td>");
        html.Append("<td><span class='badge " + badge + "'>" + status + "</span></td>");
        html.Append("<td>" + btn + "</td>");
        html.Append("</tr>");
    }
}
else
{
    html.Append("<tr><td colspan='4' class='text-center text-danger'>No complaints found.</td></tr>");
}

complaintTable.InnerHtml = html.ToString();


            if (dt.Rows.Count == 0)
                Response.Write("<script>alert('No complaints found.');</script>");
        }
    }


    private void LoadComplaints()
    {
        StringBuilder html = new StringBuilder();
        try
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
                    SELECT c.ComplaintID, s.FullName AS Student, c.Title, c.Status
                    FROM Complaints c
                    INNER JOIN Students s ON c.StudentID = s.StudentID
                    ORDER BY c.CreatedDate DESC", con);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        string status = dr["Status"].ToString();
                        string badge = (status == "Open")
                            ? "<span class='badge bg-warning text-dark'>Pending</span>"
                            : "<span class='badge bg-success'>Resolved</span>";

                        string button = "";
                        if (status == "Open")
                            button = "<button class='btn btn-sm btn-success' onclick='markResolved(" + dr["ComplaintID"].ToString() + ")'>Resolve</button>";
                        else
                            button = "<button class='btn btn-sm btn-secondary' disabled>Done</button>";

                        html.Append("<tr>");
                        html.Append("<td>" + dr["Student"].ToString() + "</td>");
                        html.Append("<td>" + dr["Title"].ToString() + "</td>");
                        html.Append("<td>" + badge + "</td>");
                        html.Append("<td>" + button + "</td>");
                        html.Append("</tr>");
                    }
                }
                else
                {
                    html.Append("<tr><td colspan='4' class='text-center text-muted'>No complaints found.</td></tr>");
                }
                dr.Close();
            }
        }
        catch (Exception ex)
        {
            html.Clear();
            html.Append("<tr><td colspan='4'>Error: " + ex.Message + "</td></tr>");
        }

        complaintTable.InnerHtml = html.ToString();
    }

    private void LoadNotices()
    {
        StringBuilder html = new StringBuilder();
        try
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT TOP 5 * FROM Notices ORDER BY PostedAt DESC", con);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        string title = dr["Title"].ToString();
                        string msg = dr["Message"].ToString();
                        DateTime date = Convert.ToDateTime(dr["PostedAt"]);

                        html.Append("<li class='list-group-item'>");
                        html.Append("<strong>" + title + "</strong><br>");
                        html.Append(msg + "<br>");
                        html.Append("<small class='text-muted'>📅 " + date.ToString("dd MMM yyyy, hh:mm tt") + "</small>");
                        html.Append("</li>");
                    }
                }
                else
                {
                    html.Append("<li class='list-group-item text-muted'>No notices available.</li>");
                }
                dr.Close();
            }
        }
        catch (Exception ex)
        {
            html.Clear();
            html.Append("<li class='list-group-item text-danger'>Error: " + ex.Message + "</li>");
        }

        noticeList.InnerHtml = html.ToString();
    }

    protected void btnAddNotice_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNoticeTitle.Text) || string.IsNullOrWhiteSpace(txtNoticeMsg.Text))
            return;

        try
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Notices (Title, Message, PostedBy) VALUES (@t, @m, NULL)", con);
                cmd.Parameters.AddWithValue("@t", txtNoticeTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@m", txtNoticeMsg.Text.Trim());
                cmd.ExecuteNonQuery();
            }

            txtNoticeTitle.Text = "";
            txtNoticeMsg.Text = "";
            LoadNotices(); // reload safely
        }
        catch (Exception ex)
        {
            noticeList.InnerHtml = "<li class='list-group-item text-danger'>Error: " + ex.Message + "</li>";
        }
    }

    [System.Web.Services.WebMethod]
    public static string ResolveComplaint(int complaintId)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Complaints SET Status='Resolved' WHERE ComplaintID=@id", con);
                cmd.Parameters.AddWithValue("@id", complaintId);
                cmd.ExecuteNonQuery();
            }
            return "Success";
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }
}