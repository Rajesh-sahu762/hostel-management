using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class student_Feedback : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckFeedbackStatus();
        }
        if (Session["StudentID"] == null)
            Response.Redirect("login.aspx");
    }


    private void CheckFeedbackStatus()
    {
        if (Session["StudentID"] == null)
        {
            // Safety: Redirect to login
            Response.Redirect("login.aspx");
            return;
        }
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);


        con.Open();
        SqlCommand cmd = new SqlCommand(
            "SELECT COUNT(*) FROM Feedbacks WHERE StudentID=@sid", con);
        cmd.Parameters.AddWithValue("@sid", Session["StudentID"].ToString());

        int count = Convert.ToInt32(cmd.ExecuteScalar());
        con.Close();

        if (count > 0)
        {
            btnSubmit.Enabled = false;
            btnSubmit.CssClass = "btn btn-secondary";
            lblMsg.Text = "<span class='text-info'>You have already submitted feedback.</span>";
        }
    }




    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            con.Open();
            SqlCommand check = new SqlCommand(
    "SELECT COUNT(*) FROM Feedbacks WHERE StudentID=@sid",
    con
);
            check.Parameters.AddWithValue("@sid", Session["StudentID"]);

            int exists = Convert.ToInt32(check.ExecuteScalar());

            if (exists > 0)
            {
                lblMsg.Text = "<span class='text-danger'>You have already submitted feedback!</span>";
                return;
            }

            SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Feedbacks (StudentID, Category, Rating, Message)
                VALUES (@sid, @cat, @rate, @msg)", con);

            cmd.Parameters.AddWithValue("@sid", Session["StudentID"]);
            cmd.Parameters.AddWithValue("@cat", ddlCategory.SelectedValue);
            cmd.Parameters.AddWithValue("@rate", ddlRating.SelectedValue);
            cmd.Parameters.AddWithValue("@msg", txtMessage.Text.Trim());

            cmd.ExecuteNonQuery();
        }

        lblMsg.Text = "Thank you! Your feedback has been submitted.";
        txtMessage.Text = "";
    }
}