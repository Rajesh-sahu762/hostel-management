using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_Student : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadRooms();
            LoadStudents();
        }
    }

    // ********************* RANDOM PASSWORD GENERATOR *********************
    private string GenerateRandomPassword()
    {
        Random rnd = new Random();
        string specialChars = "@#$%&!";
        string special = specialChars[rnd.Next(specialChars.Length)].ToString();
        string digits = rnd.Next(1000, 9999).ToString();
        return "PG" + special + digits;   // e.g., PG@4751
    }

    // ********************* LOAD ROOMS *********************
    private void LoadRooms()
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT RoomID, RoomNo FROM Rooms WHERE Status='Available'", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            ddlRoom.DataSource = dt;
            ddlRoom.DataTextField = "RoomNo";
            ddlRoom.DataValueField = "RoomID";
            ddlRoom.DataBind();

            ddlRoom.Items.Insert(0, new ListItem("-- Select Room --", "0"));
        }
    }

    // ********************* LOAD STUDENTS *********************
    private void LoadStudents()
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = @"
                SELECT s.StudentID, s.FullName, s.Email, s.Phone, r.RoomNo, 
                       s.JoinDate, 
                       CASE WHEN s.IsActive=1 THEN 'Yes' ELSE 'No' END AS IsActive
                FROM Students s
                LEFT JOIN Rooms r ON s.RoomID = r.RoomID
                ORDER BY s.JoinDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvStudents.DataSource = dt;
            gvStudents.DataBind();
        }
    }

    // ********************* SAVE STUDENT *********************
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (ddlRoom.SelectedValue == "0")
        {
            Response.Write("<script>alert('Please select a valid room!');</script>");
            return;
        }

        string selectedRoom = ddlRoom.SelectedValue;

        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();

            // 1️⃣ Check duplicate email
            SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM Students WHERE Email=@e", con);
            check.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
            if (Convert.ToInt32(check.ExecuteScalar()) > 0)
            {
                Response.Write("<script>alert('This email is already registered!');</script>");
                return;
            }

            // 2️⃣ GENERATE RANDOM PASSWORD
            string autoPassword = GenerateRandomPassword();

            // 3️⃣ Create User entry
            SqlCommand userCmd = new SqlCommand(@"
                INSERT INTO Users (Username, Email, Password, Role)
                VALUES (@u, @e, @p, 'Student');
                SELECT SCOPE_IDENTITY();", con);

            userCmd.Parameters.AddWithValue("@u", txtEmail.Text.Trim());
            userCmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
            userCmd.Parameters.AddWithValue("@p", autoPassword);

            int userId = Convert.ToInt32(userCmd.ExecuteScalar());

            // 🛑 BEFORE INSERTING STUDENT → CHECK ROOM CAPACITY
            SqlCommand capCmd = new SqlCommand(@"
    SELECT 
        (SELECT COUNT(*) FROM Students WHERE RoomID=@rid AND IsActive=1) AS Used,
        (SELECT Capacity FROM Rooms WHERE RoomID=@rid) AS MaxCap", con);

            capCmd.Parameters.AddWithValue("@rid", selectedRoom);

            SqlDataReader capDr = capCmd.ExecuteReader();

            int used = 0;
            int max = 0;

            if (capDr.Read())
            {
                used = Convert.ToInt32(capDr["Used"]);
                max = Convert.ToInt32(capDr["MaxCap"]);
            }
            capDr.Close();

            if (used >= max)
            {
                Response.Write("<script>alert('This Room is FULL! Please choose another room.');</script>");
                return;
            }


            // 4️⃣ Insert Student
            SqlCommand cmd = new SqlCommand(@"
            INSERT INTO Students (UserID, FullName, Email, Phone, RoomID, JoinDate, IsActive)
            VALUES (@uid, @n, @e, @p, @r, @j, 1);
            SELECT SCOPE_IDENTITY();", con);

            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@p", txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@r", selectedRoom);
            cmd.Parameters.AddWithValue("@j", txtJoinDate.Text);

            int studentId = Convert.ToInt32(cmd.ExecuteScalar());

            // IF ROOM NOW BECAME FULL → MARK FULL
            if (used + 1 >= max)
            {
                SqlCommand fullCmd = new SqlCommand(
                    "UPDATE Rooms SET Status='Full', IsOccupied=1 WHERE RoomID=@rid", con);
                fullCmd.Parameters.AddWithValue("@rid", selectedRoom);
                fullCmd.ExecuteNonQuery();
            }


            // 5️⃣ Insert auto-payment
            SqlCommand cmdPay = new SqlCommand(@"
                INSERT INTO Payments (StudentID, RentAmount, PaidStatus, MonthName, PaymentMode, CreatedAt)
                SELECT @sid, RentPerSeat, 'Pending', DATENAME(MONTH, GETDATE()), 'N/A', GETDATE()
                FROM Rooms WHERE RoomID=@rid", con);

            cmdPay.Parameters.AddWithValue("@sid", studentId);
            cmdPay.Parameters.AddWithValue("@rid", selectedRoom);
            cmdPay.ExecuteNonQuery();

            // 6️⃣ Update room status
            SqlCommand cmdRoom = new SqlCommand(
                "UPDATE Rooms SET Status='Occupied', IsOccupied=1 WHERE RoomID=@rid", con);
            cmdRoom.Parameters.AddWithValue("@rid", selectedRoom);
            cmdRoom.ExecuteNonQuery();
        }

        ClearForm();
        Response.Redirect(Request.RawUrl);
    }

    protected void gvStudents_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int studentId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "Deactivate")
            DeactivateStudent(studentId);

        if (e.CommandName == "Reactivate")
            ReactivateStudent(studentId);
    }
    private void DeactivateStudent(int studentId)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();

            SqlCommand getRoom = new SqlCommand("SELECT RoomID FROM Students WHERE StudentID=@id", con);
            getRoom.Parameters.AddWithValue("@id", studentId);
            object roomObj = getRoom.ExecuteScalar();

            SqlCommand cmd = new SqlCommand("UPDATE Students SET IsActive = 0 WHERE StudentID=@id", con);
            cmd.Parameters.AddWithValue("@id", studentId);
            cmd.ExecuteNonQuery();

            if (roomObj != null)
            {
                SqlCommand freeRoom = new SqlCommand("UPDATE Rooms SET Status='Available', IsOccupied=0 WHERE RoomID=@rid", con);
                freeRoom.Parameters.AddWithValue("@rid", Convert.ToInt32(roomObj));
                freeRoom.ExecuteNonQuery();
            }
        }

        LoadStudents();
        LoadRooms();
    }


    private void SendWelcomeBackEmail(string email, string studentName)
    {
        try
        {
            string subject = "Welcome Back to PG! Your Account is Reactivated";

            string body = "<div style='font-family:Arial; padding:20px;'>" +
                "<h2 style='color:#2E7D32;'>Welcome Back, " + studentName + "! 👋</h2>" +

                "<p>Your PG account has been <strong style='color:green;'>successfully reactivated</strong>.</p>" +

                "<p>You can now log in again using your previous email & password.</p>" +

                "<br />" +

                "<h4 style='margin-top:20px;'>📌 Important Notes</h4>" +
                "<ul>" +
                    "<li>Your previous room may have changed.</li>" +
                    "<li>If your old room was occupied, admin will assign a new room.</li>" +
                    "<li>If you face login issues, please contact the PG admin.</li>" +
                "</ul>" +

                "<br />" +
                "<p>Thanks,<br><strong>PG Management System</strong></p>" +
            "</div>";

            System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
            msg.To.Add(email);
            msg.Subject = subject;
            msg.Body = body;
            msg.IsBodyHtml = true;
            msg.From = new System.Net.Mail.MailAddress("rajeshsahu3406@gmail.com");

            System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient();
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
            // You can log error if needed
        }
    }


    private void ReactivateStudent(int studentId)
    {
        string email = "";
        string studentName = "";
        object oldRoom = null;

        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();

            SqlCommand getUser = new SqlCommand(
                "SELECT Email, FullName, RoomID FROM Students WHERE StudentID=@id", con);
            getUser.Parameters.AddWithValue("@id", studentId);

            SqlDataReader dr = getUser.ExecuteReader();
            if (dr.Read())
            {
                email = dr["Email"].ToString();
                studentName = dr["FullName"].ToString();
                oldRoom = dr["RoomID"];
            }
            dr.Close();

            // Reactivate
            SqlCommand cmd = new SqlCommand(
                "UPDATE Students SET IsActive = 1 WHERE StudentID=@id", con);
            cmd.Parameters.AddWithValue("@id", studentId);
            cmd.ExecuteNonQuery();

            // Check if old room is free
            if (oldRoom != null)
            {
                SqlCommand roomCheck = new SqlCommand(
                    "SELECT Status FROM Rooms WHERE RoomID=@rid", con);
                roomCheck.Parameters.AddWithValue("@rid", oldRoom);

                object st = roomCheck.ExecuteScalar();

                if (st != null && st.ToString() == "Available")
                {
                    SqlCommand assign = new SqlCommand(
                        "UPDATE Rooms SET Status='Occupied', IsOccupied=1 WHERE RoomID=@rid", con);
                    assign.Parameters.AddWithValue("@rid", oldRoom);
                    assign.ExecuteNonQuery();
                }
                else
                {
                    // Old room occupied → redirect to room change
                    Response.Redirect("ChangeRoom.aspx?id=" + studentId);
                    return;
                }
            }
        }

        // Send welcome back email
        SendWelcomeBackEmail(email, studentName);

        LoadStudents();
    }




    // ********************* DELETE *********************
    protected void gvStudents_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = Convert.ToInt32(gvStudents.DataKeys[e.RowIndex].Value);

        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();

            // get roomid
            SqlCommand getRoom = new SqlCommand("SELECT RoomID FROM Students WHERE StudentID=@id", con);
            getRoom.Parameters.AddWithValue("@id", id);
            object roomIdObj = getRoom.ExecuteScalar();

            // delete payments
            SqlCommand delPay = new SqlCommand("DELETE FROM Payments WHERE StudentID=@id", con);
            delPay.Parameters.AddWithValue("@id", id);
            delPay.ExecuteNonQuery();

            // delete student
            SqlCommand delStu = new SqlCommand("DELETE FROM Students WHERE StudentID=@id", con);
            delStu.Parameters.AddWithValue("@id", id);
            delStu.ExecuteNonQuery();

            // update room
            if (roomIdObj != null)
            {
                SqlCommand updRoom = new SqlCommand(
                    "UPDATE Rooms SET Status='Available', IsOccupied=0 WHERE RoomID=@rid", con);
                updRoom.Parameters.AddWithValue("@rid", Convert.ToInt32(roomIdObj));
                updRoom.ExecuteNonQuery();
            }
        }

        LoadStudents();
        LoadRooms();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtName.Text = "";
        txtEmail.Text = "";
        txtPhone.Text = "";
        txtJoinDate.Text = "";
        if (ddlRoom.Items.Count > 0)
            ddlRoom.SelectedIndex = 0;
    }

    // ********************* CLEAR FORM *********************
    private void ClearForm()
    {
        txtName.Text = txtEmail.Text = txtPhone.Text = "";
        txtJoinDate.Text = "";
    }
}