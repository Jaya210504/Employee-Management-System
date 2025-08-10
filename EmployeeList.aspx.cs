using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class EmployeeList : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["dbconnectionstring"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindEmployeeGrid();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindEmployeeGrid();
        }


        private void BindEmployeeGrid()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("Getalldata", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpName", txtEmpName.Text.Trim());
                cmd.Parameters.AddWithValue("@Role", txtRole.Text.Trim());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvEmployee.DataSource = dt;
                gvEmployee.DataBind();
            }
        }

        protected void gvEmployee_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditEmp")
            {
                string empId = e.CommandArgument.ToString();
             
                Response.Redirect("EmployeeAddEdit.aspx?empId=" + empId);
            }
            else if (e.CommandName == "DeleteEmp")
            {
                string empId = e.CommandArgument.ToString();
                DeleteEmployee(empId);
                BindEmployeeGrid(); 
            }
        }

        private void DeleteEmployee(string empId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", empId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }



    }

}
    
