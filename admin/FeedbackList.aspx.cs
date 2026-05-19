using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_FeedbackList : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            LoadFeedbacks();
    }

    private void LoadFeedbacks()
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            string q = @"
SELECT 
    f.FeedbackID,
    s.FullName,
    s.Email,
    s.Phone,
    ISNULL(s.ProfileImage, '~/Uploads/default-user.png') AS ProfileImage,
    f.Category,
    f.Rating,
    f.Message,
    f.SubmittedAt,
    f.Status
FROM Feedbacks f
JOIN Students s ON f.StudentID = s.StudentID
ORDER BY f.FeedbackID DESC";


            SqlDataAdapter da = new SqlDataAdapter(q, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvFeedback.DataSource = dt;
            gvFeedback.DataBind();
        }
    }

    protected void gvFeedback_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "review")
        {
            int id = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Feedbacks SET Status='Reviewed' WHERE FeedbackID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            LoadFeedbacks();
        }
    }
}