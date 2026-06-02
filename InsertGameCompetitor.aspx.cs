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
    public partial class InsertGameCompetitor : System.Web.UI.Page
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
                    InsertGameComp1.DataSource = dr;
                    InsertGameComp1.DataBind();
                }
            }
        }
        protected void InsertGameCompetitor_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "INSERT GAME_COMPETITOR (Game_ID, Competitor_ID) VALUES (@GameID, @CompetitorID)";
            cmd.Parameters.AddWithValue("@GameID", Request.Form["TBGameID"]);
            cmd.Parameters.AddWithValue("@CompetitorID", Request.Form["TBCompID"]);
            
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
