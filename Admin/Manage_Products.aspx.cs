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
            FillGrid();
        }

        void StartCon()
        {
            emp = new emp_bl();
            emp.GetCon();
        }

        void ImageUpload()
        {
            string path = Path.GetExtension(fuProductImage.FileName).ToLower();
            if (path == ".png" || path == ".jpg" || path == ".jpeg")
            {
                fnm = "~/Image_Upload/Product/" + fuProductImage.FileName;
                fuProductImage.SaveAs(Server.MapPath(fnm));
            }
            else
            {
                Response.Write("Select PNG/JPG image");
            }
        }

        protected void btnDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Dashboard.aspx");
        }

        void Clear()
        {
            txtProductName.Text = "";
            ddlCompany.SelectedIndex = 0;
            txtPrice.Text = "";
            txtQuantity.Text = "";
            txtDescription.Text = "";
        }

        void FillGrid()
        {
            StartCon();
            GridView1.DataSource = emp.SelectProductData();
            GridView1.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "Add Product")
            {
                ImageUpload();
                emp = new emp_bl();
                emp.GetCon();
                emp.InsertProduct(txtProductName.Text, ddlCompany.SelectedValue, txtDescription.Text, Convert.ToInt32(txtPrice.Text), Convert.ToInt32(txtQuantity.Text), fnm);
                Clear();
                FillGrid();
            }
            else
            {
                ImageUpload();
                StartCon();
                emp.UpdateProduct(Convert.ToInt16(ViewState["ID"]), txtProductName.Text, ddlCompany.SelectedValue, txtDescription.Text, Convert.ToInt32(txtPrice.Text), Convert.ToInt32(txtQuantity.Text), fnm);
                btnAdd.Text = "Add Product";
                Clear();
                FillGrid();
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmd_Edt")
            {
                int id = Convert.ToInt16(e.CommandArgument);
                ViewState["ID"] = id;
                btnAdd.Text = "Update";
                FillText();
            }
            else if (e.CommandName == "cmd_Del")
            {
                int id = Convert.ToInt16(e.CommandArgument);
                ViewState["ID"] = id;
                StartCon();
                emp.DeleteProduct(Convert.ToInt16(ViewState["ID"]));
                FillGrid();
            }
        }

        void FillText()
        {
            StartCon();
            ds = emp.SelectProductById(Convert.ToInt16(ViewState["ID"]));
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                txtProductName.Text = ds.Tables[0].Rows[0]["Prod_Name"].ToString();
                ddlCompany.SelectedValue = ds.Tables[0].Rows[0]["Cmp_Name"].ToString();
                txtPrice.Text = ds.Tables[0].Rows[0]["Price"].ToString();
                txtQuantity.Text = ds.Tables[0].Rows[0]["Stock"].ToString();
                txtDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
            }
            else
            {
                Response.Write("No data found!");
            }
        }
    }
}