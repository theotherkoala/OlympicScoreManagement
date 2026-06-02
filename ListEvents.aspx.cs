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
    public partial class ListEvents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (System.Web.HttpContext.Current.Session["CurrUser"] != null)
            {
                Response.Write("Logged in as " + Session["CurrUser"]);
                Response.Write("</br>");

                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
                SqlCommand cmd = new SqlCommand();
                SqlDataReader r;
                cmd.CommandText = "SELECT * from EVENT";
                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;
                con.Open();

                if (con.State == ConnectionState.Open)
                {
                    r = cmd.ExecuteReader();

                    Response.Write("<a href = 'Main.aspx'>>>Back to Main Menu</a></br>");
                    Response.Write("<a href = 'ReportMgmt.aspx'>>>Back to Report Management</a>");
                    Response.Write("<h2>All Events:</h2>");
                    Response.Write("<table><tr><td>Event ID</td><td>Actions</td></tr>");

                    while (r.Read())
                    {
                        Response.Write("<tr><td>" + r.GetInt32(0) + "</td>");
                        Response.Write("<td><a href='EventDetails.aspx?ID=" + r.GetInt32(0) + "'>Details</a></td></tr>");
                    }
                    Response.Write("</table>");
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