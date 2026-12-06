using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace employee_1
{
    public partial class employee : System.Web.UI.Page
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
            string path = Path.GetExtension(flpImg.FileName);
            if (path == ".png" || path == ".jpg")
            {
                fnm = "Image_Upload/" + flpImg.FileName;
                flpImg.SaveAs(Server.MapPath(fnm));
            }
            else
            {
                Response.Write("Selelct PNG/JPG image");
            }
        }

        protected void btnDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx");
        }

        void Clear()
        {
            txtNm.Text = "";
            txtEml.Text = "";
            txtMbl.Text = "";

        }

        void FillGrid()
        {
            StartCon();
            GridView1.DataSource = emp.SelectEmpData();
            GridView1.DataBind();
        }
        protected void btn_Save_Click(object sender, EventArgs e)
        {
            if (btn_Save.Text == "Save Employee")
            {
                ImageUpload();
                emp = new emp_bl();
                emp.GetCon();
                emp.InsertEmp(txtNm.Text, txtEml.Text, rblGen.Text, ddlCt.SelectedValue, txtMbl.Text, fnm, txtPwd.Text);
                Clear();
                FillGrid();
            }
            else
            {
                StartCon();
                emp.UpdateEmp(Convert.ToInt16(ViewState["ID"]), txtNm.Text, txtEml.Text, rblGen.Text, ddlCt.SelectedValue, txtMbl.Text, fnm, txtPwd.Text);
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
                btn_Save.Text = "Update";
                FillText();
            }
            else if (e.CommandName == "cmd_Del")
            {
                int id = Convert.ToInt16(e.CommandArgument);
                ViewState["ID"] = id;
                StartCon();
                emp.DeleteEmp(Convert.ToInt16(ViewState["ID"]));
                FillGrid();

            }

        }

        void FillText()
        {
            StartCon();
            ds = emp.SelectEmpById(Convert.ToInt16(ViewState["ID"]));
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                txtNm.Text = ds.Tables[0].Rows[0]["Name"].ToString();

                txtEml.Text = ds.Tables[0].Rows[0]["Email"].ToString();

                txtMbl.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();

                ddlCt.SelectedValue = ds.Tables[0].Rows[0]["City"].ToString();

                rblGen.SelectedValue = ds.Tables[0].Rows[0]["Gender"].ToString();
            }
            else
            {
                Response.Write("No data found!");
            }

        }
    }
}