using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace employee_1
{
    public class emp_bl
    {
        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds;
        SqlCommand cmd;
        string s = ConfigurationManager.ConnectionStrings["MyDB"].ConnectionString;

        public SqlConnection GetCon()
        {
            con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void InsertEmp(string nm, string eml, string gen, string ct, string mbl, string img, string pwd)
        {
            cmd = new SqlCommand("insert into Emp_tbl (Name,Email,Gender,City,Mobile,Image,Password) values ('" + nm + "','" + eml + "','" + gen + "','" + ct + "','" + mbl + "','" + img + "','" + pwd + "')", con);
            cmd.ExecuteNonQuery();
        }

        public DataSet SelectEmpData()
        {
            da = new SqlDataAdapter("select * from Emp_tbl", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet SelectEmpById(int id)
        {
            da = new SqlDataAdapter("select * from Emp_tbl where Id='" + id + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void UpdateEmp(int id, string nm, string eml, string gen, string ct, string mbl, string img, string pwd)
        {
            cmd = new SqlCommand("update Emp_tbl set Name='" + nm + "', Email='" + eml + "', Gender='" + gen + "', City='" + ct + "', Mobile='" + mbl + "', Image='" + img + "', Password='" + pwd + "' where Id='" + id + "' ", con);
            cmd.ExecuteNonQuery();
        }

        public void DeleteEmp(int id)
        {
            cmd = new SqlCommand("delete from Emp_tbl where Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
        }

        public void InsertCmp(string nm, string eml, string adr, string mbl, string img)
        {
            cmd = new SqlCommand("insert into Cmp_tbl (Cmp_Name,Cmp_Email,Cmp_Address,Cmp_Mobile,Cmp_Img) values ('" + nm + "','" + eml + "','" + adr + "','" + mbl + "','" + img + "')", con);
            cmd.ExecuteNonQuery();
        }

        public DataSet SelectCmpData()
        {
            da = new SqlDataAdapter("select * from Cmp_tbl", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet SelectCmpById(int id)
        {
            da = new SqlDataAdapter("select * from Cmp_tbl where cmp_Id='" + id + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void UpdateCmp(int id, string nm, string eml, string adr, string mbl, string img)
        {
            cmd = new SqlCommand("update Cmp_tbl set cmp_Name='" + nm + "', cmp_Email='" + eml + "', cmp_Address='" + adr + "', cmp_Mobile='" + mbl + "', Cmp_Img='" + img + "' where cmp_Id='" + id + "' ", con);
            cmd.ExecuteNonQuery();
        }

        public void DeleteCmp(int id)
        {
            cmd = new SqlCommand("delete from Cmp_tbl where cmp_Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
        }

        public void InsertProduct(string nm, string cmp, string desc, int price, int stock, string img)
        {
            cmd = new SqlCommand("insert into Products_tbl (Prod_Name,Cmp_Name,Description,Price,Stock,Image) values ('" + nm + "','" + cmp + "','" + desc + "','" + price + "','" + stock + "','" + img + "')", con);
            cmd.ExecuteNonQuery();
        }

        public DataSet SelectProductData()
        {
            da = new SqlDataAdapter("select * from Products_tbl", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet SelectProductById(int id)
        {
            da = new SqlDataAdapter("select * from Products_tbl where Prod_Id='" + id + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void UpdateProduct(int id, string nm, string cmp, string desc, int price, int stock, string img)
        {
            cmd = new SqlCommand("update Products_tbl set Prod_Name='" + nm + "', Cmp_Name='" + cmp + "', Description='" + desc + "', Price='" + price + "', Stock='" + stock + "', Image='" + img + "' where Prod_Id='" + id + "' ", con);
            cmd.ExecuteNonQuery();
        }

        public void DeleteProduct(int id)
        {
            cmd = new SqlCommand("delete from Products_tbl where Prod_Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
        }
    }
}