<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DeleteCompetitor.aspx.cs" Inherits="WebApplication.DeleteCompetitor" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <ul>
        <li><a href="Main.aspx">Back to Main Menu</a></li>
        <li><a href="CompetitorMgmt.aspx">Back to Competitor Management</a></li>
    </ul>
    <h2>Delete Competitor</h2>
    <form id="DeleteCompetitor" runat="server">
        <div>
            <asp:Label ID="LblCompID" runat="server" Text="Competitor ID"></asp:Label><br />
            <asp:TextBox ID="TBCompID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBCompID" ControlToValidate="TBCompID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Button ID="DeleteButton" runat="server" Text="Delete" OnClick="DeleteCompetitor_Click" /><br />
        </div>
        <div>
            <asp:Label ID="ErrorMessage" runat="server" Text=""></asp:Label>
        </div>
        <div>
            <asp:GridView ID="DeleteCompetitor1" runat="server" AutoGenerateColumns="false">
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
