<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebApplication.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <h2>Login</h2>
    <form id="Login" runat="server">
        <div>
            <asp:Label ID="LabelEmail" runat="server" Text="Email"></asp:Label><br />
            <asp:TextBox ID="TextBoxEmail" runat="server" Width ="300px"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RfvTextBoxEmail" controlToValidate="TextBoxEmail" Display="Static" 
              runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LabelPassword" runat="server" Text="Password"></asp:Label><br />
            <asp:TextBox ID="TextBoxPassword" runat="server" Width ="300px"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTextBoxPassword" controlToValidate="TextBoxPassword" Display="Static" 
              runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Button ID="LoginButton" runat="server" Text="Login" OnClick="Login_Click" />
        </div>
    </form>
</body>
</html>
