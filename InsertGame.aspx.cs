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
    public partial class InsertGame : System.Web.UI.Page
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
                    InsertGame1.DataSource = dr;
                    InsertGame1.DataBind();
                }
            }
        }
        protected void InsertGame_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
            SqlCommand cmd = new SqlCommand();

            if (String.IsNullOrEmpty(TBGameDuration.Text) && String.IsNullOrEmpty(TBGameDescription.Text))
            {
                cmd.CommandText = "INSERT GAME (Game_Code, Game_Name) VALUES (@GameCode, @GameName)";
                cmd.Parameters.AddWithValue("@GameCode", Request.Form["TBGameCode"]);
                cmd.Parameters.AddWithValue("@GameName", Request.Form["TBGameName"]);
            }
            else if (String.IsNullOrEmpty(TBGameDuration.Text))
            {
                cmd.CommandText = "INSERT GAME (Game_Code, Game_Name, Game_Description) VALUES (@GameCode, @GameName, @GameDescription)";
                cmd.Parameters.AddWithValue("@GameCode", Request.Form["TBGameCode"]);
                cmd.Parameters.AddWithValue("@GameName", Request.Form["TBGameName"]);
                cmd.Parameters.AddWithValue("@GameDescription", Request.Form["TBGameDescription"]);

            }
            else if (String.IsNullOrEmpty(TBGameDescription.Text))
            {
                cmd.CommandText = "INSERT GAME (Game_Code, Game_Name, Game_durationInHours) VALUES (@GameCode, @GameName, @GameDuration)";
                cmd.Parameters.AddWithValue("@GameCode", Request.Form["TBGameCode"]);
                cmd.Parameters.AddWithValue("@GameName", Request.Form["TBGameName"]);
                cmd.Parameters.AddWithValue("@GameDuration", Request.Form["TBGameDuration"]);
            }
            else
            {
                cmd.CommandText = "INSERT GAME(Game_Code,Game_Name,Game_DurationInHours,Game_Description) VALUES (@GameCode, @GameName, @GameDuration, @GameDescription)";
                cmd.Parameters.AddWithValue("@GameCode", Request.Form["TBGameCode"]);
                cmd.Parameters.AddWithValue("@GameName", Request.Form["TBGameName"]);
                cmd.Parameters.AddWithValue("@GameDuration", Request.Form["TBGameDuration"]);
                cmd.Parameters.AddWithValue("@GameDescription", Request.Form["TBGameDescription"]);
            }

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
                        ErrorMessage.Text = "Inserted failed. Please check your inputs and try again.";
                    }
                    else
                    {
                        ErrorMessage.Text = "Inserted successfully.";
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