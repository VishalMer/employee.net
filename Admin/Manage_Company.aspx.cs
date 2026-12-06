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
            FillGrid();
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
                fnm = "~/Image_Upload/Cmp/" + fuLogo.FileName;
                fuLogo.SaveAs(Server.MapPath(fnm));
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
            txtCmpNm.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtContact.Text = "";
        }

        void FillGrid()
        {
            StartCon();
            GridView1.DataSource = emp.SelectCmpData();
            GridView1.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "Add Company")
            {
                ImageUpload();
                emp = new emp_bl();
                emp.GetCon();
                emp.InsertCmp(txtCmpNm.Text, txtEmail.Text, txtAddress.Text, txtContact.Text, fnm);
                Clear();
                FillGrid();
            }
            else
            {
                StartCon();
                emp.UpdateCmp(Convert.ToInt16(ViewState["ID"]), txtCmpNm.Text, txtEmail.Text, txtAddress.Text, txtContact.Text, fnm);
                btnAdd.Text = "Add Company";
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
                emp.DeleteCmp(Convert.ToInt16(ViewState["ID"]));
                FillGrid();
            }
        }

        void FillText()
        {
            StartCon();
            ds = emp.SelectCmpById(Convert.ToInt16(ViewState["ID"]));
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                txtCmpNm.Text = ds.Tables[0].Rows[0]["cmp_Name"].ToString();
                txtEmail.Text = ds.Tables[0].Rows[0]["cmp_Email"].ToString();
                txtAddress.Text = ds.Tables[0].Rows[0]["cmp_Address"].ToString();
                txtContact.Text = ds.Tables[0].Rows[0]["cmp_Mobile"].ToString();
            }
            else
            {
                Response.Write("No data found!");
            }
        }
    }
}