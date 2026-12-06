using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace employee_1.Admin
{
    public partial class Manage_Company : System.Web.UI.Page
    {
        emp_bl emp;
        string fnm;
        DataSet ds;
        protected void Page_Load(object sender, EventArgs e)
        {
            StartCon();
        }
        void StartCon()
        {
            emp = new emp_bl();
            emp.GetCon();

        }
        void ImageUpload()
        {
            string path = Path.GetExtension(fuLogo.FileName);
            if (path == ".png" || path == ".jpg")
            {
                fnm = "Image_Upload/Cmp/" + fuLogo.FileName;
                fuLogo.SaveAs(Server.MapPath(fnm));
            }
            else
            {
                Response.Write("Select PNG/JPG image");
            }
        }

        void Clear()
        {
            txtCmpNm.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtContact.Text = "";
        }

        protected void btnDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Dashboard.aspx");
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            ImageUpload();
            emp = new emp_bl();
            emp.GetCon();
            emp.InsertCmp(txtCmpNm.Text, txtEmail.Text, txtAddress.Text, txtContact.Text, fnm);
            Clear();
        }


    }
}