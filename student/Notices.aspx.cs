using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class student_Notices : System.Web.UI.Page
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
            LoadNotices();
        }
    }

    private void LoadNotices()
    {
        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT Title, Message, PostedAt FROM Notices ORDER BY PostedAt DESC", con);

        DataTable dt = new DataTable();
        da.Fill(dt);

        if (dt.Rows.Count == 0)
        {
            lblEmpty.Text = "No notices available.";
            lblEmpty.Visible = true;
        }
        else
        {
            rptNotices.DataSource = dt;
            rptNotices.DataBind();
            lblEmpty.Visible = false;
        }
    }
}