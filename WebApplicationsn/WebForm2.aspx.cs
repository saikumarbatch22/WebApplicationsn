using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationsn
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        public int a, b, c;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            a=Convert.ToInt32(TextBox1.Text);
            b=Convert.ToInt32(TextBox2.Text);
            c = a + b;
            TextBox3.Text=Convert.ToString(c);

        }
    }
}