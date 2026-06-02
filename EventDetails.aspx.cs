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
    public partial class EventDatails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (System.Web.HttpContext.Current.Session["CurrUser"] != null)
            {
                Response.Write("Logged in as " + Session["CurrUser"]);
                Response.Write("</br>");

                if (Request.Params["ID"] != null && int.TryParse(Request.Params["ID"], out int EventID))
                {
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "SELECT * from EVENT WHERE Event_ID= " + EventID;
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;
                    con.Open();

                    if (con.State == ConnectionState.Open)
                    {
                        SqlDataReader r = cmd.ExecuteReader();

                        Response.Write("<a href = 'Main.aspx'>>>Back to Main Menu</a></br>");
                        Response.Write("<a href = 'ReportMgmt.aspx'>>>Back to Report Management</a>");
                        Response.Write("<h3>Event Details:<h3>");

                        Response.Write("<table border='1'><tr><td>EventID</td><td>GameID</td><td>FeatureEvent</td><td>EventVenue</td><td>EventDate</td><td>StartTime</td><td>EndTime</td><td>EventDescription</td><td>WorldRecord</td></tr>");

                        while (r.Read())
                        {
                            Response.Write("<tr><td>" + r.GetInt32(0) + "</td><td>" + r.GetInt32(1) + "</td><td>" +
                                r.GetString(2) + "</td><td>" + r.GetString(3) + "</td><td>" + r.GetDateTime(4).ToString("yyyy-MM-dd") + "</td><td>" +
                                r.GetTimeSpan(5).ToString(@"hh\:mm") + "</td><td>" + r.GetTimeSpan(6).ToString(@"hh\:mm") + "</td><td>" + r.GetString(7) + "</td><td>" + r.GetString(8) + "</td></tr>");
                        }
                        Response.Write("</table>");
                    }
                    else
                    {
                        Response.Write("SQL DB Connect Failed");
                    }
                    con.Close();
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }          
        }
    }
}