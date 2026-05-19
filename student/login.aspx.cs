using System;
using System.Configuration;
using System.Data.SqlClient;

public partial class student_login : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            Session.Clear();
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string pass = txtPassword.Text.Trim();

        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
                SELECT u.UserID, s.StudentID, s.FullName
                FROM Users u
                JOIN Students s ON u.UserID = s.UserID
                WHERE u.Email=@e 
                  AND u.Password=@p
                  AND u.IsActive = 1
                  AND s.IsActive = 1", con);

            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@p", pass);

            SqlDataReader dr = cmd.ExecuteReader();

            // 🔥 If NO record → login fail
            if (!dr.Read())
            {
                lblMsg.Text = "Invalid Email or Password, or your account is deactivated!";
                return;
            }

            // 🔥 Valid + Active student → Login
            Session["UserID"] = dr["UserID"].ToString();
            Session["StudentID"] = dr["StudentID"].ToString();
            Session["StudentName"] = dr["FullName"].ToString();

            Response.Redirect("Dashboard.aspx");
        }
    }
}
