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
    public partial class Manage_Products : System.Web.UI.Page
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
            string path = Path.GetExtension(fuProductImage.FileName);
            if (path == ".png" || path == ".jpg")
            {
                fnm = "Image_Upload/Product/" + fuProductImage.FileName;
                fuProductImage.SaveAs(Server.MapPath(fnm));
            }
            else
            {
                Response.Write("Select PNG/JPG image");
            }
        }

        void Clear()
        {
            txtProductName.Text = "";
            txtDescription.Text = "";
            txtPrice.Text = "";
            txtQuantity.Text = "";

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
            emp.InsertProduct(txtProductName.Text, ddlCompany.SelectedItem.Text, txtDescription.Text, Convert.ToInt16(txtPrice.Text), Convert.ToInt16(txtQuantity.Text), fnm);
            Clear();
        }

    }
}