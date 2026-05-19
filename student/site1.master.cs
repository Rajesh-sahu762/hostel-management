using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class student_site1 : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["StudentID"] != null)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ProfileImage FROM Students WHERE StudentID=@id", con);
                cmd.Parameters.AddWithValue("@id", Session["StudentID"]);

                object img = cmd.ExecuteScalar();

                if (img != null && img.ToString() != "")
                    imgNavProfile.ImageUrl = img.ToString();
                else
                    imgNavProfile.ImageUrl = "~/Uploads/default-user.png"; // default icon
            }
        }

        else
        {
            lblStudentName.Text = Session["StudentName"].ToString();
        }
    }
}
