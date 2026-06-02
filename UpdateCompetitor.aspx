<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateCompetitor.aspx.cs" Inherits="WebApplication.UpdateCompetitor" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Update Competitor</title>
</head>
<body>
    <ul>
        <li><a href="Main.aspx">Back to Main Menu</a></li>
        <li><a href="CompetitorMgmt.aspx">Back to Competitor Management</a></li>
    </ul>
    <h2>Update Competitor</h2>
    <form id="UpdateCompetitor" runat="server">
        <div>
            <asp:Label ID="LblCompID" runat="server" Text="Competitor ID"></asp:Label><br />
            <asp:TextBox ID="TBCompID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RfvTBCompID" ControlToValidate="TBCompID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblCompFName" runat="server" Text="First Name"></asp:Label><br />
            <asp:TextBox ID="TBCompFName" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBCompFName" ControlToValidate="TBCompFName" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>

        </div>
        <div>
            <asp:Label ID="LblCompSurName" runat="server" Text="Sur Name"></asp:Label><br />
            <asp:TextBox ID="TBCompSurName" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBCompSurName" ControlToValidate="TBCompSurName" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblCompDOB" runat="server" Text="Date Of Birth"></asp:Label><br />
            <asp:TextBox ID="TBCompDOB" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBCompDOB" ControlToValidate="TBCompDOB" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RevTBCompDOB" ControlToValidate="TBCompDOB"
                ValidationExpression="\d{4}-\d{2}-\d{2}" Display="Static" runat="server"
                ErrorMessage="This filed must be in format YYYY-MM-DD"></asp:RegularExpressionValidator>

        </div>
        <div>
            <asp:Label ID="LblCompCountry" runat="server" Text="Country"></asp:Label><br />
            <asp:TextBox ID="TBCompCountry" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBCompCountry" ControlToValidate="TBCompCountry" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblCompBio" runat="server" Text="Competition Biology"></asp:Label><br />
            <asp:TextBox ID="TBCompBio" runat="server"></asp:TextBox>
        </div>
        <div>
            <asp:Button ID="InsertButton" runat="server" Text="Update" OnClick="UpdateCompetitor_Click" /><br />
        </div>
        <div>
            <asp:Label ID="ErrorMessage" runat="server" Text=""></asp:Label>
        </div>
        <div>
            <asp:GridView ID="UpdateCompetitor1" runat="server" AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField DataField="Competitor_ID" HeaderText="Competitor ID" />
                    <asp:BoundField DataField="Competitor_FName" HeaderText="Competitor FName" />
                    <asp:BoundField DataField="Competitor_Surname" HeaderText="Competitor Surname" />
                    <asp:BoundField DataField="Competitor_DOB" HeaderText="Competitor DOB" />
                    <asp:BoundField DataField="Competitor_Country" HeaderText="Competitor Country" />
                    <asp:BoundField DataField="Competitor_Bio" NullDisplayText="Null" HeaderText="Competitor Bio" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
