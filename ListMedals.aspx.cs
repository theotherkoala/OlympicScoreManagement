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
    public partial class ListMedals : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (System.Web.HttpContext.Current.Session["CurrUser"] != null)
            {
                Response.Write("Logged in as " + Session["CurrUser"]);
                Response.Write("</br>");

                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SELECT DISTINCT Competitor_Country FROM COMPETITOR";
                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;
                con.Open();

                if (con.State == ConnectionState.Open)
                {
                    SqlDataReader r = cmd.ExecuteReader();
                    Response.Write("<a href = 'Main.aspx'>>>Back to Main Menu</a></br>");
                    Response.Write("<a href = 'ReportMgmt.aspx'>>>Back to Report Management</a>");
                    Response.Write("<h3>Countries:<h3>");
                    Response.Write("<table>");

                    while (r.Read())
                    {
                        Response.Write("<tr><td>" + r.GetString(0) + "</td>");
                        Response.Write("<td><a href='MedalDetails.aspx?ID=" + r.GetString(0) + "'>Details</a></td></tr>");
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