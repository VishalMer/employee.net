using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace employee_1
{
    public partial class Login : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        emp_bl emp = new emp_bl();
        int i;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername != null && txtPassword != null)
            {
                con = new SqlConnection();
                con = emp.GetCon();
                cmd = new SqlCommand("select count(*) from Emp_tbl where Email='" + txtUsername.Text + "' AND  Password='" + txtPassword.Text + "'", con);
                i = Convert.ToInt16(cmd.ExecuteScalar());

                if (i > 0)
                {
                    Session["User"] = txtUsername.Text;
                    Response.Redirect("Dashboard.aspx");
                }
                else
                {
                    Response.Write("<script>alert('Invalid Username or Password')</script>");
                }
            }
        }
    }
}