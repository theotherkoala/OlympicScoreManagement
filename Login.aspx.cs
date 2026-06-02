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
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Login_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["OlympicGameDB"].ConnectionString);
            SqlCommand cmd = new SqlCommand();
            SqlDataReader r;

            // TODO(use @ value)
            cmd.CommandText = "SELECT * from LOGIN WHERE UserEmail='" + TextBoxEmail.Text + "'and UserPassword='" + TextBoxPassword.Text + "'";
            cmd.CommandType = CommandType.Text;
            cmd.Connection = con;
            con.Open();
            
            if (con.State == ConnectionState.Open)
            {
                r = cmd.ExecuteReader();
                if (r.HasRows == false)
                {
                    Response.Write("Only Administrator and Event Manager can be able to Login");
                }
                else
                {
                    // Grant Identity
                    r.Read();
                    int userType = r.GetByte(3);
                    if (userType == 0)
                    {
                        Session["CurrUser"] = "Administrator";
                    } else
                    {
                        Session["CurrUser"] = "EventManager";
                    }
                    Response.Redirect("Main.aspx");
                }
                con.Close ();
            }

        }
    }
}