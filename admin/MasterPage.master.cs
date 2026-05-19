using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_MasterPage : System.Web.UI.MasterPage
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        txtSearch.Attributes["placeholder"] = "Search by name, room, or payment...";

        if (Session["UserID"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx");
        }

        if (!IsPostBack)
        {
            ShowNotifications();
        }
    }

    protected void logoutBtn_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        Response.Redirect("~/Admin/Login.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {



        string keyword = txtSearch.Text.Trim();

        if (!string.IsNullOrEmpty(keyword))
        {
            string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath).ToLower();

            if (currentPage.Contains("dashboard"))
                Session["SearchTarget"] = "Dashboard";
            else if (currentPage.Contains("payment"))
                Session["SearchTarget"] = "Payment";
            else if (currentPage.Contains("rooms"))
                Session["SearchTarget"] = "Rooms";
            else
                Session["SearchTarget"] = "Dashboard";

            Session["SearchQuery"] = keyword;
            Response.Redirect(Request.RawUrl);
        }
        else
        {
            lblMessage.Text = "Please enter a search term!";
        }
    }

    private void ShowNotifications()
    {
        try
        {
            con.Open();

            SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Complaints WHERE Status='Open'", con);
            int openComplaints = Convert.ToInt32(cmd1.ExecuteScalar());

            SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Payments WHERE PaidStatus='Pending'", con);
            int pendingPayments = Convert.ToInt32(cmd2.ExecuteScalar());

            int total = openComplaints + pendingPayments;

            if (total > 0)
            {
                notificationIcon.Attributes["title"] =
                    total + " notifications: " + openComplaints + " complaints, " + pendingPayments + " pending payments";
                notificationIcon.Attributes["class"] = "bi bi-bell-fill text-danger me-3";
            }
            else
            {
                notificationIcon.Attributes["title"] = "No new notifications";
                notificationIcon.Attributes["class"] = "bi bi-bell me-3";
            }
        }
        catch
        {
            notificationIcon.Attributes["title"] = "Error loading notifications";
        }
        finally
        {
            con.Close();
        }
    }
}
