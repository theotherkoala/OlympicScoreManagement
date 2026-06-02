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
    public partial class WorldRecordDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (System.Web.HttpContext.Current.Session["CurrUser"] != null)
            {
                Response.Write("Logged in as " + Session["CurrUser"]);
                Response.Write("</br>");

                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SELECT Game.Game_ID, Game_Name FROM GAME INNER JOIN EVENT " +
                    "ON GAME.Game_ID = EVENT.Game_ID " +
                    "WHERE WorldRecord = 'Yes'";
                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;
                con.Open();

                if (con.State == ConnectionState.Open)
                {
                    SqlDataReader r = cmd.ExecuteReader();

                    Response.Write("<a href ='Main.aspx'>>>Back to Main Menu</a></br>");
                    Response.Write("<a href ='ReportMgmt.aspx'>>>Back to Report Management</a>");

                    Response.Write("<h3>world record(s) achieved by Game:<h3>");
                    Response.Write("<table border='1'><tr><td>Game ID</td><td>Game Name</td></tr>");

                    while (r.Read())
                    {
                        Response.Write("<tr><td>" + r.GetInt32(0) + "</td><td>" + r.GetString(1) + "</td></tr>");
                    }
                    Response.Write("</table>");
                }

                else
                {
                    Response.Write("SQL DB Connect Failed");
                }
                con.Close();
                cmd.CommandText = "SELECT Competitor_Country ,Game_Name FROM GAME INNER JOIN EVENT " +
                    "ON GAME.Game_ID = EVENT.Game_ID " +
                    "INNER JOIN EVENT_COMPETITOR " +
                    "ON EVENT.Event_ID = EVENT_COMPETITOR.Event_ID " +
                    "INNER JOIN COMPETITOR " +
                    "ON EVENT_COMPETITOR.Competitor_ID = COMPETITOR.Competitor_ID " +
                    "WHERE WorldRecord ='Yes' and Competitor_Position ='1st'";

                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;
                con.Open();

                if (con.State == ConnectionState.Open)
                {
                    SqlDataReader r = cmd.ExecuteReader();
                    Response.Write("<h3> world record(s) achieved by Country:<h3>");
                    Response.Write("<table border='1'><tr><td>Country</td><td>Game Name</td></tr>");

                    while (r.Read())
                    {
                        Response.Write("<tr><td>" + r.GetString(0) + "</td><td>" + r.GetString(1) + "</td></tr>");
                    }
                    Response.Write("</table>");
                }
                else
                {
                    Response.Write("SQL DB Connect Failed");
                }
                con.Close();

                cmd.CommandText = "SELECT Game.Game_ID, Game_Code, Game_Name, Game_DurationInHours, Game_Description, COMPETITOR.Competitor_ID,Competitor_FName, Competitor_SurName, Competitor_DOB, Competitor_Country, Competitor_Bio FROM GAME INNER JOIN EVENT " +
                    "ON GAME.Game_ID = EVENT.Game_ID " +
                    "INNER JOIN EVENT_COMPETITOR " +
                    "ON EVENT.Event_ID = EVENT_COMPETITOR.Event_ID " +
                    "INNER JOIN COMPETITOR " +
                    "ON EVENT_COMPETITOR.Competitor_ID = COMPETITOR.Competitor_ID " +
                    "WHERE WorldRecord ='Yes' and Competitor_Position ='1st'";

                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;
                con.Open();


                if (con.State == ConnectionState.Open)
                {
                    SqlDataReader r = cmd.ExecuteReader();
                    Response.Write("<h3>world records achieved overall:<h3>");
                    Response.Write("<table border='1'><tr><td>Game ID</td><td>Game Code</td><td>Game Name</td><td>Game Duration</td><td>Game Description" +
                        "</td><td>Competitor ID</td><td>Competitor Fname</td><td>Competitor SurName</td><td>Competitor DOB</td><td>" +
                        "Competitor Country</td><td>Competittor Bio</td></tr>");

                    while (r.Read())
                    {
                        Response.Write("<tr><td>" + r.GetInt32(0) + "</td><td>" + r.GetString(1) + "</td><td>" + r.GetString(2) + "</td>");
                        if (r.IsDBNull(3))
                        {
                            Response.Write("<td>Null</td>");
                        }
                        else
                        {
                            Response.Write("<td>" + r.GetInt32(3) + "</td>");
                        }
                        if (r.IsDBNull(4))
                        {
                            Response.Write("<td>Null</td>");
                        }
                        else
                        {
                            Response.Write("<td>" + r.GetString(4) + "</td>");
                        }

                        Response.Write("<td>" + r.GetInt32(5) + "</td><td>" + r.GetString(6) + "</td><td>" + r.GetString(7) + "</td><td>" + r.GetDateTime(8).ToString("yyyy-MM-dd") + "</td><td>" + r.GetString(9) + "</td>");

                        if (r.IsDBNull(10))
                        {
                            Response.Write("<td>Null</td></tr>");
                        }
                        else
                        {
                            Response.Write("<td>" + r.GetString(10) + "</td></tr>");
                        }

                    }
                    Response.Write("</table>");
                }
                else
                {
                    Response.Write("SQL DB Connect Failed");
                }
                con.Close();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
    }
}

                