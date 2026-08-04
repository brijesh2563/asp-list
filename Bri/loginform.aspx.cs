using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Bri
{
    public partial class loginform : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (TextBox1.Text != "bri")
            {
                Label4.Text = "Wrong username";

            }
            else if (TextBox2.Text != "123")
            {
                Label4.Text = "Wrong password";
            }
            else if (TextBox1.Text == "bri" && TextBox2.Text == "")
            {
                Label4.Text = "Password cannot be empty.";
            }
            else if (TextBox1.Text == "" && TextBox2.Text == "123")
            {
                Label4.Text = "Username cannot be empty.";
            }
            else if (TextBox1.Text == "bri" && TextBox2.Text == "123")
            {
                Response.Redirect("~/demo.aspx");
            }
            else
            {
                Label4.Text = "Invalid username or password.";
            } 
        } 
        
    }
}