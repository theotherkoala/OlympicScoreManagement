using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace WebApplication
{
    public partial class UpdateGame : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (System.Web.HttpContext.Current.Session["CurrUser"] == "Administrator")
            {
                Response.Write("Logged in as " + Session["CurrUser"]);
                display_data();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void display_data()
        {
            string str = ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(str))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM GAME", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    UpdateGame1.DataSource = dr;
                    UpdateGame1.DataBind();
                }
            }
        }

        protected void UpdateGame_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
            SqlCommand cmd = new SqlCommand();
            
            cmd.CommandText = "UPDATE GAME SET Game_Code=@GameCode, Game_Name=@GameName, Game_DurationInHours=@GameDuration, Game_Description=@GameDescription WHERE Game_ID=@GameID";
            cmd.Parameters.AddWithValue("@GameCode", Request.Form["TBGameCode"]);
            cmd.Parameters.AddWithValue("@GameName", Request.Form["TBGameName"]);
            if (string.IsNullOrEmpty(Request.Form["TBGameDuration"]))
            {
                cmd.Parameters.AddWithValue("@GameDuration", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@GameDuration", Request.Form["TBGameDuration"]);
            }
            if (string.IsNullOrEmpty(Request.Form["TBGameDescription"]))
            {
                cmd.Parameters.AddWithValue("@GameDescription", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@GameDescription", Request.Form["TBGameDescription"]);
            }
            cmd.Parameters.AddWithValue("@GameID", Request.Form["TBGameID"]);

            cmd.CommandType = CommandType.Text;
            cmd.Connection = con;
            con.Open();
            if (con.State == ConnectionState.Open)
            {
                ErrorMessage.Visible = true;
                try
                {
                    int a = cmd.ExecuteNonQuery();
                    if (a == 0)
                    {
                        ErrorMessage.Text = "Game Update failed. Please check your inputs and try again.";
                    }
                    else
                    {
                        ErrorMessage.Text = "Record successfully updated.";
                        display_data();
                    }
                }
                catch (Exception ex)
                {
                    ErrorMessage.Text = ex.Message;
                }
            }
            else
            {
                Response.Write("Database connect failed");
            }
            con.Close();
        }
    }
}