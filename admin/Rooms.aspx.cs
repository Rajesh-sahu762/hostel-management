using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_Rooms : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
    string connStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
{
    if (!IsPostBack)
    {
        BindGrid();

        // Universal search ONLY run on first load
        if (Session["SearchQuery"] != null && Session["SearchTarget"] != null)
        {
            string q = Session["SearchQuery"].ToString();
            string target = Session["SearchTarget"].ToString();

            if (target.Equals("Rooms", StringComparison.OrdinalIgnoreCase))
            {
                FilterData(q);
            }

            Session["SearchQuery"] = null;
            Session["SearchTarget"] = null;
        }
    }
}

    private void FilterData(string keyword)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = @"
            SELECT * FROM Rooms 
            WHERE RoomNo LIKE @kw OR Status LIKE @kw OR CAST(RentPerSeat AS NVARCHAR) LIKE @kw
            ORDER BY RoomNo ASC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();

            if (dt.Rows.Count == 0)
                Response.Write("<script>alert('No rooms found for: " + keyword + "');</script>");
        }
    }


    private void BindGrid()
    {
        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Rooms ORDER BY RoomNo ASC", con);
        DataTable dt = new DataTable();
        da.Fill(dt);
        GridView1.DataSource = dt;
        GridView1.DataBind();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(@"INSERT INTO Rooms (RoomNo, Capacity, RentPerSeat, Status, IsOccupied)
                                              VALUES (@no, @cap, @rent, @status, 0)", con);
            cmd.Parameters.AddWithValue("@no", txtRoomNo.Text.Trim());
            cmd.Parameters.AddWithValue("@cap", Convert.ToInt32(txtCapacity.Text.Trim()));
            cmd.Parameters.AddWithValue("@rent", Convert.ToDecimal(txtRent.Text.Trim()));
            cmd.Parameters.AddWithValue("@status", ddlStatus.SelectedValue);
            cmd.ExecuteNonQuery();
            con.Close();

            txtRoomNo.Text = txtCapacity.Text = txtRent.Text = "";
            ddlStatus.SelectedIndex = 0;

            BindGrid();
        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('Error: " + ex.Message.Replace("'", "\\'") + "');</script>");
        }
        finally
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
    }

    protected void GridView1_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
    {
        GridView1.EditIndex = e.NewEditIndex;
        BindGrid();
    }

    protected void GridView1_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
    {
        GridView1.EditIndex = -1;
        BindGrid();
    }

    protected void GridView1_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
    {
        int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
        string capacity = ((System.Web.UI.WebControls.TextBox)GridView1.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
        string rent = ((System.Web.UI.WebControls.TextBox)GridView1.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
        string status = ((System.Web.UI.WebControls.TextBox)GridView1.Rows[e.RowIndex].Cells[3].Controls[0]).Text;

        try
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Rooms SET Capacity=@cap, RentPerSeat=@rent, Status=@status WHERE RoomID=@id", con);
            cmd.Parameters.AddWithValue("@cap", capacity);
            cmd.Parameters.AddWithValue("@rent", rent);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();

            GridView1.EditIndex = -1;
            BindGrid();
        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
        }
        finally
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
    }

    protected void GridView1_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
    {

        int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

        try
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Rooms WHERE RoomID=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();

            BindGrid();
        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
        }
        finally
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
    }
}