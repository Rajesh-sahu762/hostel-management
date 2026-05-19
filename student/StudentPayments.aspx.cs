using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class student_StudentPayments : System.Web.UI.Page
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
            LoadPayments();
        }
    }

    private void LoadPayments()
    {
        SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT PaymentID, MonthName, RentAmount, PaidStatus,
                   ISNULL(CONVERT(varchar, PaymentDate, 106),'--') AS PaymentDate
            FROM Payments
            WHERE StudentID=@id
            ORDER BY PaymentID DESC",
        con);

        da.SelectCommand.Parameters.AddWithValue("@id", Session["StudentID"]);

        DataTable dt = new DataTable();
        da.Fill(dt);

        rptPayments.DataSource = dt;
        rptPayments.DataBind();
    }
}