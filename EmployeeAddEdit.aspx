<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EmployeeAddEdit.aspx.cs" Inherits="WebApplication1.EmployeeAddEdit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Employee Edit</title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
        <h2>Employee Details</h2>
        <table>
            <tr>
                <td><asp:Label ID="lblName" runat="server" Text="EmpName:" /></td>
                <td>
                    <asp:TextBox ID="txtName" runat="server" />
                    <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" ErrorMessage="Name is required." ForeColor="Red" />
                </td>
            </tr>
            <tr>
                <td><asp:Label ID="lblLoginId" runat="server" Text="Login ID:" /></td>
                <td>
                    <asp:TextBox ID="txtLoginId" runat="server" />
                    <asp:RequiredFieldValidator ID="rfvLoginId" runat="server" ControlToValidate="txtLoginId" ErrorMessage="Login ID is required." ForeColor="Red" />
                </td>
            </tr>
            <tr>
                <td><asp:Label ID="lblContactNo" runat="server" Text="Contact No:" /></td>
                <td>
                    <asp:TextBox ID="txtContactNo" runat="server" />
                    <asp:RequiredFieldValidator ID="rfvContactNo" runat="server" ControlToValidate="txtContactNo" ErrorMessage="Contact No is required." ForeColor="Red" />
                    <asp:RegularExpressionValidator ID="revContactNo" runat="server" ControlToValidate="txtContactNo"
                        ErrorMessage="Enter valid contact number" ForeColor="Red" ValidationExpression="^[0-9]{10}$" />
                </td>
            </tr>
            <tr>
                <td><asp:Label ID="lblGender" runat="server" Text="Gender:" /></td>
                <td>
                    <asp:DropDownList ID="ddlGender" runat="server" />
                    <asp:RequiredFieldValidator ID="rfvGender" runat="server" ControlToValidate="ddlGender" InitialValue="" ErrorMessage="Please select gender." ForeColor="Red" />
                </td>
            </tr>
            <tr>
                <td><asp:Label ID="lblEmail" runat="server" Text="Email:" /></td>
                <td>
                    <asp:TextBox ID="txtEmail" runat="server" />
                   <asp:RegularExpressionValidator ID="revEmail" runat="server"
            ControlToValidate="txtEmail"
            ErrorMessage="Enter valid email address"
            ForeColor="Red"
            ValidationExpression="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$" />
                </td>
            </tr>
           <tr>
            <td>
                <asp:Label ID="lblRoles" runat="server" Text="Roles:" /></td>
            <td>
                <asp:CheckBoxList ID="cblRoles" runat="server" RepeatDirection="Horizontal" />
            </td>
        </tr>
            <tr>
                <td><asp:Label ID="lblStatus" runat="server" Text="Status:" /></td>
                <td>
                    <asp:DropDownList ID="ddlStatus" runat="server" />
                    <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="ddlStatus" InitialValue="" ErrorMessage="Please select status." ForeColor="Red" />
                </td>
            </tr>
            <tr>
                <td><asp:Label ID="lblResignDate" runat="server" Text="Resignation Date:" /></td>
                <td>
                    <asp:TextBox ID="txtResignDate" runat="server" />
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtResignDate" Format="dd/MM/yyyy" />

<%--                    <asp:CalendarExtender ID="calResignDate" runat="server" TargetControlID="txtResignDate" Format="yyyy-MM-dd" />--%>
                </td>
            </tr>
          
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnSave" runat="server" OnClick="BtnSave_Click" Text="Save" />
                    <asp:Button ID="btnCancel" runat="server" OnClick="BtnCancel_Click" Text="Cancel" />
                </td>
            </tr>
        </table>
    </form>
</body>
</html>

