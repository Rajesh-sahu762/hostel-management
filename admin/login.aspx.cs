using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        string constr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;


        SqlConnection con = new SqlConnection(constr);

        try
        {
            string mail = txtEmail.Text;
            string pass = txtPassword.Text;
            con.Open();
            string qry = "SELECT * FROM Users WHERE Email='" + mail + "' AND Password='" + pass + "'";
            SqlCommand cmd = new SqlCommand(qry, con);
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                Session["UserID"] = sdr["UserID"].ToString();
                lblMsg.Text = "Login Success......!!";
                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                lblMsg.Text = "UserId & Password Is not correct. Try again..!!";
            }
            con.Close();
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
}