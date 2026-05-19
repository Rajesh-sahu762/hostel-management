using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class student_ForgotPassword : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

    protected void btnReset_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string newPass = GenerateRandomPassword();

        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();

            // Check if email exists
            SqlCommand check = new SqlCommand(
                "SELECT UserID FROM Users WHERE Email=@e AND Role='Student'", con);
            check.Parameters.AddWithValue("@e", email);

            object userIdObj = check.ExecuteScalar();

            if (userIdObj == null)
            {
                lblMsg.Text = "Email not found!";
                return;
            }

            // Update new password
            SqlCommand upd = new SqlCommand(
                "UPDATE Users SET Password=@p WHERE Email=@e", con);
            upd.Parameters.AddWithValue("@p", newPass);
            upd.Parameters.AddWithValue("@e", email);
            upd.ExecuteNonQuery();
        }

        // Send password to email
        SendPasswordEmail(email, newPass);

        lblMsg.CssClass = "text-success";
        lblMsg.Text = "New password sent to your email!";
    }

    // RANDOM PASSWORD
    private string GenerateRandomPassword()
    {
        Random rnd = new Random();
        string specials = "!@#$%&";
        string sp = specials[rnd.Next(specials.Length)].ToString();
        string num = rnd.Next(1000, 9999).ToString();
        return "PG" + sp + num;
    }

    // EMAIL SENDER
    private void SendPasswordEmail(string email, string pass)
    {
        try
        {
            MailMessage msg = new MailMessage();
            msg.To.Add(email);
            msg.From = new MailAddress("rajeshsahu3406@gmail.com");
            msg.Subject = "Your New Password - PG Management";

            msg.Body =
                "<h3>Your Password Has Been Reset</h3>" +
                "<p>Your new login password is:</p>" +
                "<h2 style='color:green;'>" + pass + "</h2>" +
                "<p>You can now log in using your registered email.</p>";

            msg.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";
            smtp.Port = 587;
            smtp.EnableSsl = true;
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new System.Net.NetworkCredential(
                "rajeshsahu3406@gmail.com",
                "simf aiso uvye gsxq"
            );

            smtp.Send(msg);
        }
        catch (Exception ex)
        {
            // You can log this
        }
    }
}