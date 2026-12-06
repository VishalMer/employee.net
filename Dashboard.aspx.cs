using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace employee_1
{
    public partial class Dashboard : System.Web.UI.Page
    {
        DataSet ds;
        SqlDataAdapter da;
        emp_bl emp = new emp_bl();
        SqlConnection con;
        protected void Page_Load(object sender, EventArgs e)
        {
            emp.GetCon();
            if (Session["User"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            else
            {
                con = new SqlConnection();
                con = emp.GetCon();
                da = new SqlDataAdapter("select Name from Emp_tbl where Email='" + Session["User"].ToString() + "'", con);

                ds = new DataSet();
                da.Fill(ds);
                lblUser.Text = ds.Tables[0].Rows[0]["Name"].ToString();
            }
        }

        protected void btnManageProducts_Click(object sender, EventArgs e)
        {
            Response.Redirect("Admin/Manage_Products.aspx");
        }

        protected void btnManageEmployees_Click(object sender, EventArgs e)
        {
            Response.Redirect("employee.aspx");
        }

        protected void btnManageCompany_Click(object sender, EventArgs e)
        {
            Response.Redirect("Admin/Manage_Company.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}