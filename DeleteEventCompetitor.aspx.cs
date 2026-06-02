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
    public partial class DeleteEventCompetitor : System.Web.UI.Page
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
                SqlCommand cmd = new SqlCommand("SELECT * FROM EVENT_COMPETITOR", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    DeleteEventComp1.DataSource = dr;
                    DeleteEventComp1.DataBind();
                }
            }
        }
        protected void DeleteEventComp_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "DELETE FROM EVENT_COMPETITOR WHERE EventCompetitor_ID=@EventCompID";
            cmd.Parameters.AddWithValue("@EventCompID", Request.Form["TBEventCompID"]);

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
                        ErrorMessage.Text = "Deleted failed. Please check your inputs and try again.";
                    }
                    else
                    {
                        ErrorMessage.Text = "Deleted Successfully.";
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