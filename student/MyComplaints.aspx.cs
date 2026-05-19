using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class student_MyComplaints : System.Web.UI.Page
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
            LoadComplaints();
        }
    }

    private void LoadComplaints()
    {
        SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT Title, CreatedDate, Status, AdminRemarks
            FROM Complaints
            WHERE StudentID=@id
            ORDER BY ComplaintID DESC",
        con);

        da.SelectCommand.Parameters.AddWithValue("@id", Session["StudentID"]);

        DataTable dt = new DataTable();
        da.Fill(dt);

        rptComplaints.DataSource = dt;
        rptComplaints.DataBind();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (txtTitle.Text.Trim() == "" || txtMessage.Text.Trim() == "")
        {
            Response.Write("<script>alert('Please fill all details');</script>");
            return;
        }

        using (SqlCommand cmd = new SqlCommand(
            "INSERT INTO Complaints (StudentID, Title, Description, Status, CreatedDate) " +
            "VALUES (@sid, @t, @msg, 'Open', GETDATE())", con))
        {
            cmd.Parameters.AddWithValue("@sid", Session["StudentID"]);
            cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
            cmd.Parameters.AddWithValue("@msg", txtMessage.Text.Trim());

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        txtTitle.Text = "";
        txtMessage.Text = "";

        LoadComplaints();

        Response.Write("<script>alert('Complaint submitted successfully!');</script>");
    }
}