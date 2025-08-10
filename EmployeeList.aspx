<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EmployeeList.aspx.cs" Inherits="WebApplication1.EmployeeList" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        
            <div style="padding:20px;">
            <table>
                <tr>
                    <td><b>Employee Name:</b></td>
                    <td><asp:TextBox ID="txtEmpName" runat="server" /></td>
                    <td><b>Role:</b></td>
                    <td><asp:TextBox ID="txtRole" runat="server" /></td>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:Button ID="btnAddNew" runat="server" Text="Add New" PostBackUrl="~/EmployeeAddEdit.aspx" />
                    </td>
                </tr>
            </table>

            <asp:GridView ID="gvEmployee" runat="server" AutoGenerateColumns="False" BorderWidth="1" CellPadding="5"
    OnRowCommand="gvEmployee_RowCommand">
    <Columns>
        <asp:BoundField DataField="EmpId" HeaderText="Employee ID" />
        <asp:BoundField DataField="EmpName" HeaderText="Employee Name" />
     <%--   <asp:BoundField DataField="LoginId" HeaderText="Login ID" />
        <asp:BoundField DataField="ContactNo" HeaderText="Contact Number" />
        <asp:BoundField DataField="Gender" HeaderText="Gender" />
        <asp:BoundField DataField="Email" HeaderText="Email" />--%>
        <asp:BoundField DataField="RoleNames" HeaderText="Roles" />
        <asp:BoundField DataField="Status" HeaderText="Status" />
      <%--  <asp:BoundField DataField="ResignationDate" HeaderText="Resignation Date" />--%>
        
        <asp:TemplateField HeaderText="Actions">
            <ItemTemplate>
                <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EditEmp"
                    CommandArgument='<%# Eval("EmpId") %>' />
                &nbsp;|&nbsp;
                <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandName="DeleteEmp"
                    CommandArgument='<%# Eval("EmpId") %>' OnClientClick="return confirm('Are you sure?');" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

        </div>
    </form>
</body>
</html>
