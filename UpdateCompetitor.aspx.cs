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
    public partial class UpdateCompetitor : System.Web.UI.Page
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
                SqlCommand cmd = new SqlCommand("SELECT * FROM COMPETITOR", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    UpdateCompetitor1.DataSource = dr;
                    UpdateCompetitor1.DataBind();
                }
            }
        }
        protected void UpdateCompetitor_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
            SqlCommand cmd = new SqlCommand();
            
            cmd.CommandText = "Update COMPETITOR set Competitor_FName=@CompFName, Competitor_Surname=@CompSurName, Competitor_DOB=@CompDOB, Competitor_Country=@CompCountry, Competitor_Bio=@CompBio WHERE Competitor_ID=@CompID";
            cmd.Parameters.AddWithValue("@CompFName", Request.Form["TBCompFName"]);
            cmd.Parameters.AddWithValue("@CompSurName", Request.Form["TBCompSurName"]);
            cmd.Parameters.AddWithValue("@CompDOB", Request.Form["TBCompDOB"]);
            cmd.Parameters.AddWithValue("@CompCountry", Request.Form["TBCompCountry"]);
            if (string.IsNullOrEmpty(Request.Form["TBCompBio"]))
            {
                cmd.Parameters.AddWithValue("@CompBio", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CompBio", Request.Form["TBCompBio"]);
            }
            cmd.Parameters.AddWithValue("@CompID", Request.Form["TBCompID"]);
            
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