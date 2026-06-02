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
    public partial class UpdateGameCompetitor : System.Web.UI.Page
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
                SqlCommand cmd = new SqlCommand("SELECT * FROM GAME_COMPETITOR", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    UpdateGameComp1.DataSource = dr;
                    UpdateGameComp1.DataBind();
                }
            }
        }
        protected void UpdateGameCompetitor_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "UPDATE GAME_COMPETITOR SET Competitor_ID=@CompID, Game_ID=@GameID WHERE GameCompetitor_ID=@GameCompID";
            cmd.Parameters.AddWithValue("@CompID", Request.Form["TBCompID"]);
            cmd.Parameters.AddWithValue("@GameID", Request.Form["TBGameID"]);
            cmd.Parameters.AddWithValue("@GameCompID", Request.Form["TBGameCompID"]);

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
                        ErrorMessage.Text = "Update failed. Please check your inputs and try again.";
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