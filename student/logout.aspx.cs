using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class student_logout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Clear all session values
        Session.Clear();
        Session.Abandon();
        Session.RemoveAll();

        // Optional: Clear authentication cookie
        Response.Cookies.Clear();

        // Redirect to login page (ADMIN or STUDENT)
        Response.Redirect("~/student/login.aspx");  
    }
}