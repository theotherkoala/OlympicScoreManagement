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
    public partial class InsertEvent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (System.Web.HttpContext.Current.Session["CurrUser"] != null)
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
                SqlCommand cmd = new SqlCommand("SELECT * FROM EVENT", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    InsertEvent1.DataSource = dr;
                    InsertEvent1.DataBind();
                }
            }
        }

        protected void InsertEvent_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "INSERT EVENT(Game_ID, FeatureEvent, EventVenue, EventDate, EventStartTime, EventEndTime, EventDescription, WorldRecord) " +
                "VALUES (@Game_ID, @FeatureEvent, @EventVenue, @EventDate, @EventStartTime, @EventEndTime, @EventDescription, @WorldRecord)";
            cmd.Parameters.AddWithValue("@Game_ID", Request.Form["TBGameID"]);
            cmd.Parameters.AddWithValue("@FeatureEvent", Request.Form["TBFeatureEvent"]);
            cmd.Parameters.AddWithValue("@EventVenue", Request.Form["TBEventVenue"]);
            cmd.Parameters.AddWithValue("@EventDate", Request.Form["TBEventDate"]);
            cmd.Parameters.AddWithValue("@EventStartTime", Request.Form["TBStartTime"]);
            cmd.Parameters.AddWithValue("@EventEndTime", Request.Form["TBEndTime"]);
            cmd.Parameters.AddWithValue("@EventDescription", Request.Form["TBGameDescription"]);
            cmd.Parameters.AddWithValue("@WorldRecord", Request.Form["DLWorldRecord"]);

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