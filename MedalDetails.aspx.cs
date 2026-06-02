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
    public partial class MedalDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (System.Web.HttpContext.Current.Session["CurrUser"] != null)
            {
                Response.Write("Logged in as " + Session["CurrUser"]);
                Response.Write("</br>");

                if (Request.Params["ID"] != null)
                {
                    string countryName = Request.Params["ID"];
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "SELECT Competitor_Country, Competitor_Medal FROM EVENT_COMPETITOR " +
                        "INNER JOIN COMPETITOR " +
                        "ON COMPETITOR.Competitor_ID = EVENT_COMPETITOR.Competitor_ID";
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;
                    con.Open();

                    //This dictionary contains the total number of medals of each country.
                    Dictionary<string, int> allMedals = new Dictionary<string, int>();
                    //This dictionary contains the number of gold, silver, bronze of each country.
                    Dictionary<string, int> medals = new Dictionary<string, int>();

                    if (con.State == ConnectionState.Open)
                    {
                        SqlDataReader r = cmd.ExecuteReader();

                        while (r.Read())
                        {
                            if (!allMedals.ContainsKey(r.GetString(0)))
                            {
                                allMedals.Add(r.GetString(0), 0);
                                medals.Add(r.GetString(0) + "Gold", 0);
                                medals.Add(r.GetString(0) + "Silver", 0);
                                medals.Add(r.GetString(0) + "Bronze", 0);
                            }

                            if (r.GetString(1) == "Gold")
                            {
                                medals[r.GetString(0) + "Gold"] += 1; //Gold medal increased by 1.
                                allMedals[r.GetString(0)] += 1;
                            }
                            else if (r.GetString(1) == "Silver")
                            {
                                medals[r.GetString(0) + "Silver"] += 1;//Silver medal increased by 1.
                                allMedals[r.GetString(0)] += 1;
                            }
                            else if (r.GetString(1) == "Bronze")
                            {
                                medals[r.GetString(0) + "Bronze"] += 1;//bronze medal increased by 1.
                                allMedals[r.GetString(0)] += 1;
                            }
                        }

                        Response.Write("<a href = 'Main.aspx'>>>Back to Main Menu</a></br>");
                        Response.Write("<a href = 'ReportMgmt.aspx'>>>Back to Report Management</a>");
                        Response.Write("<h3>Selected Country Medal Details:<h3>");
                        Response.Write("<table border ='1'><tr><td>CountryName</td><td>Gold</td><td>Silver</td><td>Bronze</td><td>Total</td></tr>");
                        Response.Write("<tr><td>" + countryName + "</td><td>" + medals[countryName + "Gold"] + "</td><td>" + medals[countryName + "Silver"] + "</td><td>" + medals[countryName + "Bronze"] + "</td><td>" + allMedals[countryName] + "</td></tr>");
                        Response.Write("</table>");


                        List<KeyValuePair<string, int>> sortMedal = allMedals.OrderByDescending(item => item.Value).ToList();
                        int rank = 0;
                        Response.Write("<h3> All Countries Medal Details:<h3>");
                        Response.Write("<table border ='1'><tr><td>Rank</td><td>Country Name</td><td>Gold</td><td>Silver</td><td>Bronze</td><td>Total</td></tr>");
                        for (int i = 0; i < sortMedal.Count; i++)
                        {
                            rank = i + 1;
                            string currentCountry = sortMedal[i].Key;
                            int currentAllMedals = sortMedal[i].Value;

                            Response.Write("<tr><td>" + rank + "</td>");
                            Response.Write("<td>" + currentCountry + "</td>");
                            Response.Write("<td>" + medals[currentCountry + "Gold"] + "</td>");
                            Response.Write("<td>" + medals[currentCountry + "Silver"] + "</td>");
                            Response.Write("<td>" + medals[currentCountry + "Bronze"] + "</td>");
                            Response.Write("<td>" + currentAllMedals + "</td></tr>");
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