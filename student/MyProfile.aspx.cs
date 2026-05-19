using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class student_MyProfile : System.Web.UI.Page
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
            LoadProfile();
        }
    }

    private void LoadProfile()
    {
        try
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(@"
            SELECT s.FullName, s.Email, s.Phone, s.ProfileImage,
                   r.RoomNo, CONVERT(VARCHAR(10), s.JoinDate, 120) AS JD
            FROM Students s
            LEFT JOIN Rooms r ON s.RoomID = r.RoomID
            WHERE s.StudentID=@id", con);

            cmd.Parameters.AddWithValue("@id", Session["StudentID"]);

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                // ===== Student Image Preview =====
                if (dr["ProfileImage"] != DBNull.Value && dr["ProfileImage"].ToString() != "")
                {
                    imgPreview.ImageUrl = dr["ProfileImage"].ToString();
                }
                else
                {
                    imgPreview.ImageUrl = "~/Uploads/default-user.png";
                }

                // ===== Title Image (Top Profile DP) =====
                string img = dr["ProfileImage"].ToString();
                if (!string.IsNullOrEmpty(img))
                    imgTitleProfile.ImageUrl = img;
                else
                    imgTitleProfile.ImageUrl = "~/Uploads/default-user.png";

                // ===== Other Fields =====
                txtName.Text = dr["FullName"].ToString();
                txtEmail.Text = dr["Email"].ToString();
                txtPhone.Text = dr["Phone"].ToString();
                txtRoom.Text = dr["RoomNo"].ToString();
                txtJoinDate.Text = dr["JD"].ToString();
            }
            dr.Close();
        }
        finally
        {
            con.Close();
        }
    }


    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            con.Open();
            string imagePath = "";

            if (filePhoto.HasFile)
            {
                string ext = System.IO.Path.GetExtension(filePhoto.FileName).ToLower();
                if (ext != ".jpg" && ext != ".png" && ext != ".jpeg")
                {
                    lblMsg.Text = "<span class='text-danger'>Only JPG, JPEG, PNG allowed!</span>";
                    return;
                }

                string fileName = "STD_" + Session["StudentID"] + ext;
                string savePath = Server.MapPath("~/Uploads/Students/" + fileName);

                // Folder check
                if (!System.IO.Directory.Exists(Server.MapPath("~/Uploads/Students/")))
                    System.IO.Directory.CreateDirectory(Server.MapPath("~/Uploads/Students/"));

                filePhoto.SaveAs(savePath);

                imagePath = "~/Uploads/Students/" + fileName;
            }

            string query = "UPDATE Students SET Phone=@p";

            if (imagePath != "")
                query += ", ProfileImage=@img;";

            query += " WHERE StudentID=@id";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@p", txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@id", Session["StudentID"]);

            if (imagePath != "")
                cmd.Parameters.AddWithValue("@img", imagePath);

            cmd.ExecuteNonQuery();


            lblMsg.Text = "<span class='text-success'>Profile updated successfully!</span>";
        }
        catch (Exception ex)
        {
            lblMsg.Text = "<span class='text-danger'>Error: " + ex.Message + "</span>";
        }
        finally
        {
            con.Close();
        }
    }
}