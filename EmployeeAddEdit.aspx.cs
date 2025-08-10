using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class EmployeeAddEdit : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["dbconnectionstring"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGender();
                LoadStatus();
                LoadRoles();

                if (Request.QueryString["empId"] != null)
                {
                    int empId = Convert.ToInt32(Request.QueryString["empId"]);
                    LoadEmployee(empId);
                }
            }
        }


        protected void BtnSave_Click(object sender, EventArgs e)
        {

            Page.Validate();
            if (!Page.IsValid)
            {
                return; // Stop save if any validator fails
            }
            List<int> selectedRoleIds = new List<int>();
            foreach (ListItem item in cblRoles.Items)
            {
                if (item.Selected)
                {
                    selectedRoleIds.Add(int.Parse(item.Value));
                }
            }

            DateTime? resignDate = null;
            string[] acceptedFormats = {
    "dd/MM/yyyy",
    "d/M/yyyy",
    "dd-MM-yyyy",
    "d-M-yyyy",
    "yyyy-MM-dd",
    "yyyy/MM/dd"
};

            if (!string.IsNullOrWhiteSpace(txtResignDate.Text))
            {
                string dateText = txtResignDate.Text.Trim();

                if (DateTime.TryParseExact(dateText, acceptedFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                {
                    resignDate = parsedDate;
                    // Optional: Convert to display format if needed
                    txtResignDate.Text = parsedDate.ToString("dd/MM/yyyy");
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Invalid date format. Please use dd/MM/yyyy or yyyy-MM-dd.');", true);
                    return;
                }
            }


            //if (!string.IsNullOrWhiteSpace(txtResignDate.Text))
            //{
            //    if (DateTime.TryParseExact(txtResignDate.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
            //    {
            //        resignDate = parsedDate;
            //    }
            //    else
            //    {
            //        // Invalid format handling (optional)
            //        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter valid resignation date in dd/MM/yyyy format');", true);
            //        return;
            //    }
            //}

            //if (!string.IsNullOrWhiteSpace(txtResignDate.Text))
            //{
            //    resignDate = DateTime.ParseExact(txtResignDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            //}
            int empId = Convert.ToInt32(Request.QueryString["empId"]);
            EmployeeManager manager = new EmployeeManager();
            string result = manager.SaveEmployee(
                txtName.Text.Trim(),
                txtLoginId.Text.Trim(),
                txtContactNo.Text.Trim(),
                ddlGender.SelectedValue,
                txtEmail.Text.Trim(),
                selectedRoleIds,
                ddlStatus.SelectedValue,
                resignDate,
                empId
            );

            ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('{result}');", true);
        }


        protected void BtnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("EmployeeList.aspx");
        }
        private void LoadGender()
        {
            ddlGender.Items.Clear();
            ddlGender.Items.Add(new ListItem("Select", ""));
            ddlGender.Items.Add("Male");
            ddlGender.Items.Add("Female");
        }

        private void LoadStatus()
        {
            ddlStatus.Items.Clear();
            ddlStatus.Items.Add(new ListItem("Select", ""));
            ddlStatus.Items.Add("Active");
            ddlStatus.Items.Add("Inactive");
        }

        private void LoadRoles()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT RoleId, RoleName FROM RoleMaster with(nolock) WHERE IsActive = 1";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                cblRoles.Items.Clear();
                while (reader.Read())
                {
                    ListItem item = new ListItem(reader["RoleName"].ToString(), reader["RoleId"].ToString());
                    cblRoles.Items.Add(item);


                    if (reader["RoleName"].ToString().ToLower() == "admin")
                        item.Selected = true;
                }

                con.Close();
            }
        }

        private void LoadEmployee(int empId)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("GetEmployeeById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", empId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtName.Text = reader["EmpName"].ToString();
                    txtLoginId.Text = reader["LoginId"].ToString();
                    txtContactNo.Text = reader["ContactNo"].ToString();
                    ddlGender.SelectedValue = reader["Gender"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                    ddlStatus.SelectedValue = reader["Status"].ToString();
                    txtResignDate.Text = reader["ResignDate"] == DBNull.Value ? "" : Convert.ToDateTime(reader["ResignDate"]).ToString("yyyy-MM-dd");
                }
                reader.Close();

                SqlCommand roleCmd = new SqlCommand("SELECT RoleId FROM EmployeeRoleMapping WHERE EmpId = @EmployeeId", con);
                roleCmd.Parameters.AddWithValue("@EmployeeId", empId);
                SqlDataReader roleReader = roleCmd.ExecuteReader();
                while (roleReader.Read())
                {
                    ListItem item = cblRoles.Items.FindByValue(roleReader["RoleId"].ToString());
                    if (item != null)
                        item.Selected = true;
                }

                con.Close();
            }
        }

    }
}