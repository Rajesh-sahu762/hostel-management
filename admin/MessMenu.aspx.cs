using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_MessMenu : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            BindMenu();
    }

    private void BindMenu()
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM MessMenu ORDER BY MenuID", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvMenu.DataSource = dt;
            gvMenu.DataBind();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        using (SqlConnection con = new SqlConnection(conStr))
        {
            con.Open();

            SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM MessMenu WHERE DayName=@d", con);
            check.Parameters.AddWithValue("@d", ddlDay.SelectedValue);

            int exists = (int)check.ExecuteScalar();

            SqlCommand cmd;

            if (exists > 0)
            {
                cmd = new SqlCommand(@"UPDATE MessMenu SET 
                        Breakfast=@b, Lunch=@l, Dinner=@d2 WHERE DayName=@d", con);
            }
            else
            {
                cmd = new SqlCommand(@"INSERT INTO MessMenu (DayName, Breakfast, Lunch, Dinner)
                        VALUES (@d, @b, @l, @d2)", con);
            }

            cmd.Parameters.AddWithValue("@d", ddlDay.SelectedValue);
            cmd.Parameters.AddWithValue("@b", txtBreakfast.Text.Trim());
            cmd.Parameters.AddWithValue("@l", txtLunch.Text.Trim());
            cmd.Parameters.AddWithValue("@d2", txtDinner.Text.Trim());

            cmd.ExecuteNonQuery();
        }

        BindMenu();
    }

    protected void gvMenu_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
    {
        gvMenu.EditIndex = e.NewEditIndex;
        BindMenu();
    }

    protected void gvMenu_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
    {
        gvMenu.EditIndex = -1;
        BindMenu();
    }

    protected void gvMenu_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
    {
        int id = Convert.ToInt32(gvMenu.DataKeys[e.RowIndex].Value);

        string breakfast = ((TextBox)gvMenu.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
        string lunch = ((TextBox)gvMenu.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
        string dinner = ((TextBox)gvMenu.Rows[e.RowIndex].Cells[3].Controls[0]).Text;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE MessMenu SET Breakfast=@b, Lunch=@l, Dinner=@d WHERE MenuID=@id", con);

            cmd.Parameters.AddWithValue("@b", breakfast);
            cmd.Parameters.AddWithValue("@l", lunch);
            cmd.Parameters.AddWithValue("@d", dinner);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        gvMenu.EditIndex = -1;
        BindMenu();
    }
}