using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Bri
{
    public partial class demo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int a = int.Parse(TextBox1.Text);
            int b = int.Parse(TextBox2.Text);

            int c = a + b;
            Label11.Text = c.ToString();

            int d = a - b;
            Label12.Text =d.ToString();

            int f = a * b;
            Label13.Text =f.ToString();

            int g = a / b;
            Label14.Text =g.ToString();
        }
    }
}