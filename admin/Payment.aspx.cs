using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_Payment : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        // Always load fresh payment data (after mark paid)
        LoadPayments();

        // Optional: Universal search system
        if (Session["SearchQuery"] != null && Session["SearchTarget"] != null)
        {
            string keyword = Session["SearchQuery"].ToString();
            string target = Session["SearchTarget"].ToString();

            if (target.Equals("Payment", StringComparison.OrdinalIgnoreCase))
                FilterPayments(keyword);

            Session["SearchQuery"] = null;
            Session["SearchTarget"] = null;
        }
    }

    private void LoadPayments()
    {
        GenerateMonthlyPayments();  // 👈 ye line add karni hai

        using (SqlConnection con = new SqlConnection(connStr))
        {
            try
            {
                con.Open();
                string query = @"
                    SELECT 
                        p.PaymentID, s.FullName, r.RoomNo, 
                        p.RentAmount, p.MonthName, p.PaidStatus
                    FROM Payments p
                    INNER JOIN Students s ON p.StudentID = s.StudentID
                    LEFT JOIN Rooms r ON s.RoomID = r.RoomID
                    ORDER BY p.PaymentID DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();

                StringBuilder html = new StringBuilder();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        string status = dr["PaidStatus"].ToString();
                        string badgeClass = (status == "Paid") ? "bg-success" : "bg-danger";

                        string buttons = (status == "Paid")
                            ? "<button class='btn btn-sm btn-primary'>Invoice</button>"
                            : "<button class='btn btn-sm btn-success' onclick='markPaid(" + dr["PaymentID"] + ")'>Mark Paid</button>";

                        html.Append("<tr>");
                        html.Append("<td>" + dr["FullName"] + "</td>");
                        html.Append("<td>" + dr["RoomNo"] + "</td>");
                        html.Append("<td>₹" + Convert.ToDecimal(dr["RentAmount"]).ToString("0.00") + "</td>");
                        html.Append("<td>" + dr["MonthName"] + "</td>");
                        html.Append("<td><span class='badge " + badgeClass + "'>" + status + "</span></td>");
                        html.Append("<td>" + buttons + "</td>");
                        html.Append("</tr>");
                    }
                }
                else
                {
                    html.Append("<tr><td colspan='6' class='text-center text-muted'>No records found.</td></tr>");
                }

                paymentTable.InnerHtml = html.ToString();
            }
            catch (Exception ex)
            {
                paymentTable.InnerHtml = "<tr><td colspan='6'>Error: " + ex.Message + "</td></tr>";
            }
        }
    }

private void GenerateMonthlyPayments()
{
    using (SqlConnection con = new SqlConnection(connStr))
    {
        try
        {
            con.Open();
            string query = @"
                INSERT INTO Payments (StudentID, RentAmount, PaidStatus, MonthName, PaymentMode, CreatedAt)
                SELECT 
                    s.StudentID, 
                    r.RentPerSeat, 
                    'Pending', 
                    DATENAME(MONTH, GETDATE()), 
                    'N/A', 
                    GETDATE()
                FROM Students s
                JOIN Rooms r ON s.RoomID = r.RoomID
                WHERE s.IsActive = 1
                AND s.StudentID NOT IN (
                    SELECT StudentID FROM Payments 
                    WHERE MonthName = DATENAME(MONTH, GETDATE())
                );";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Auto Payment Error: " + ex.Message);
        }
    }
}


    private void FilterPayments(string keyword)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            string q = @"
                SELECT p.PaymentID, s.FullName, r.RoomNo, p.RentAmount, p.MonthName, p.PaidStatus
                FROM Payments p
                JOIN Students s ON p.StudentID = s.StudentID
                LEFT JOIN Rooms r ON s.RoomID = r.RoomID
                WHERE s.FullName LIKE @kw OR r.RoomNo LIKE @kw OR p.MonthName LIKE @kw
                ORDER BY p.PaymentID DESC";

            SqlDataAdapter da = new SqlDataAdapter(q, con);
            da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);

            StringBuilder html = new StringBuilder();
            if (dt.Rows.Count == 0)
            {
                html.Append("<tr><td colspan='6' class='text-center'>No payments found.</td></tr>");
            }
            else
            {
                foreach (DataRow r in dt.Rows)
                {
                    string status = r["PaidStatus"].ToString();
                    string badge = status == "Paid" ? "bg-success" : "bg-danger";
                    string buttons = (status == "Paid")
                        ? "<button class='btn btn-sm btn-primary'>Invoice</button>"
                        : "<button class='btn btn-sm btn-success' onclick='markPaid(" + r["PaymentID"] + ")'>Mark Paid</button>";

                    html.Append("<tr>");
                    html.Append("<td>" + r["FullName"] + "</td>");
                    html.Append("<td>" + r["RoomNo"] + "</td>");
                    html.Append("<td>₹" + Convert.ToDecimal(r["RentAmount"]).ToString("0.00") + "</td>");
                    html.Append("<td>" + r["MonthName"] + "</td>");
                    html.Append("<td><span class='badge " + badge + "'>" + status + "</span></td>");
                    html.Append("<td>" + buttons + "</td>");
                    html.Append("</tr>");
                }
            }
            paymentTable.InnerHtml = html.ToString();
        }
    }

[System.Web.Services.WebMethod]
public static string MarkAsPaid(int paymentId)
{
    try
    {
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString))
        {
            con.Open();

            // 1️⃣ Update payment record
            SqlCommand cmd = new SqlCommand(
                "UPDATE Payments SET PaidStatus='Paid', PaymentDate=GETDATE() WHERE PaymentID=@id", con);
            cmd.Parameters.AddWithValue("@id", paymentId);
            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                // 2️⃣ Fetch student details for email
                SqlCommand get = new SqlCommand(@"
                    SELECT s.FullName, s.Email, r.RoomNo, p.RentAmount, p.MonthName, p.PaymentDate
                    FROM Payments p
                    JOIN Students s ON p.StudentID = s.StudentID
                    LEFT JOIN Rooms r ON s.RoomID = r.RoomID
                    WHERE p.PaymentID=@id", con);
                get.Parameters.AddWithValue("@id", paymentId);

                SqlDataReader dr = get.ExecuteReader();
                if (dr.Read())
                {
                    string name = dr["FullName"].ToString();
                    string email = dr["Email"].ToString();
                    string room = dr["RoomNo"].ToString();
                    string month = dr["MonthName"].ToString();
                    decimal amount = Convert.ToDecimal(dr["RentAmount"]);
                    string date = Convert.ToDateTime(dr["PaymentDate"]).ToString("dd MMM yyyy");

                    dr.Close();

                    // 3️⃣ Send email receipt
                    SendPaymentEmail(name, email, room, month, amount, date);
                }

                return "success";
            }
            else
                return "not_found";
        }
    }
    catch (Exception ex)
    {
        return "error: " + ex.Message;
    }
}

private static void SendPaymentEmail(string name, string email, string room, string month, decimal amount, string date)
{
    try
    {
        System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
        msg.To.Add(email);
        msg.Subject = "Payment Receipt - " + month;
        msg.Body =
            "<h3>Rent Payment Receipt</h3>" +
            "<p>Dear <b>" + name + "</b>,</p>" +
            "<p>We have received your rent payment for <b>" + month + "</b>.</p>" +
            "<table border='1' cellpadding='5' cellspacing='0'>" +
                "<tr><td><b>Room No</b></td><td>" + room + "</td></tr>" +
                "<tr><td><b>Amount</b></td><td>₹" + amount.ToString("0.00") + "</td></tr>" +
                "<tr><td><b>Payment Date</b></td><td>" + date + "</td></tr>" +
            "</table>" +
            "<p style='margin-top:10px;'>Thank you for staying with us.<br> - PG Management Team</p>";
        msg.IsBodyHtml = true;

        System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient();
        smtp.Send(msg);
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine("Email Error: " + ex.Message);
    }
}


}