using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace WebApplication1
{
    public class EmployeeManager
    {
        string conStr = ConfigurationManager.ConnectionStrings["dbconnectionstring"].ConnectionString;

        public string SaveEmployee(
      string name,
      string loginId,
      string contactNo,
      string gender,
      string email,
      List<int> roleIds,
      string status,
       DateTime? resignDate,
       int EmpId)
        {
            if (status == "Inactive" && resignDate == null)
            {
                return "Please enter Resignation Date when status is Inactive.";
            }

            string roleIdStr = string.Join(",", roleIds); 


            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_InsertEmployeeWithRoles", con);
                cmd.CommandType = CommandType.StoredProcedure;
                
                cmd.Parameters.AddWithValue("@EmpName", name);
                cmd.Parameters.AddWithValue("@LoginId", loginId);
                cmd.Parameters.AddWithValue("@ContactNo", contactNo);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@ResignDate", (object)resignDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EmpId", EmpId);
                //cmd.Parameters.AddWithValue("@ResignDate", string.IsNullOrEmpty(resignDate) ? (object)DBNull.Value : resignDate);
                cmd.Parameters.AddWithValue("@RoleIds", roleIdStr);

                try
                {
                    cmd.ExecuteNonQuery();
                    return "Saved Successfully";
                }
                catch (SqlException ex)
                {
                    return ex.Message; 
                }
            }
        }

    }
}