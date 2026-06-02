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
    public partial class InsertCompetitor : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Only an Administrator can be able to use this page.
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
                SqlCommand cmd = new SqlCommand("SELECT * FROM COMPETITOR", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    InsertCompetitor1.DataSource = dr;
                    InsertCompetitor1.DataBind();
                }
            }
        }
        protected void InsertCompetitor_Click(object sender, EventArgs e)
        {           
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
            SqlCommand cmd = new SqlCommand();

            if (String.IsNullOrEmpty(TBCompBio.Text))
            {
                cmd.CommandText = "INSERT COMPETITOR(Competitor_FName,Competitor_Surname,Competitor_DOB,Competitor_Country) " +
                    "VALUES (@Competitor_FName, @Competitor_Surname, @Competitor_DOB, @Competitor_Country)";
                cmd.Parameters.AddWithValue("@Competitor_FName", Request.Form["TBCompFName"]);
                cmd.Parameters.AddWithValue("@Competitor_Surname", Request.Form["TBCompSurName"]);
                cmd.Parameters.AddWithValue("@Competitor_DOB", Request.Form["TBCompDOB"]);
                cmd.Parameters.AddWithValue("@Competitor_Country", Request.Form["TBCompCountry"]);
            }
            else
            {
                cmd.CommandText = "INSERT COMPETITOR(Competitor_FName,Competitor_Surname,Competitor_DOB,Competitor_Country, Competitor_Bio) VALUES (@Competitor_FName, @Competitor_Surname, @Competitor_DOB, @Competitor_Country, @Competitor_Bio)";
                cmd.Parameters.AddWithValue("@Competitor_FName", Request.Form["TBCompFName"]);
                cmd.Parameters.AddWithValue("@Competitor_Surname", Request.Form["TBCompSurName"]);
                cmd.Parameters.AddWithValue("@Competitor_DOB", Request.Form["TBCompDOB"]);
                cmd.Parameters.AddWithValue("@Competitor_Country", Request.Form["TBCompCountry"]);
                cmd.Parameters.AddWithValue("@Competitor_Bio", Request.Form["TBCompBio"]);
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