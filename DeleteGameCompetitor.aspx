<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DeleteGameCompetitor.aspx.cs" Inherits="WebApplication.DeleteGameCompetitor" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Delete GameCompetitor</title>
</head>
<body>
    <ul>
        <li><a href="Main.aspx">Back to Main Menu</a></li>
        <li><a href="CompetitorMgmt.aspx">Back to Competitor Management</a></li>
        <li><a href="GameMgmt.aspx">Back to Game Management</a></li>
    </ul>
    <h2>Delete Game_Competitor</h2>
    <form id="DeleteGameCompetitor" runat="server">
        <div>
            <asp:Label ID="LblGameCompID" runat="server" Text="GameCompetitor ID"></asp:Label><br />
            <asp:TextBox ID="TBGameCompID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBGameCompID" ControlToValidate="TBGameCompID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>

        <div>
            <asp:Button ID="DeleteGameComp" runat="server" Text="Delete" OnClick="DeleteGameComp_Click" />
        </div>
        <div>
            <asp:Label ID="ErrorMessage" runat="server" Text=""></asp:Label>
        </div>
        <div>
            <asp:GridView ID="DeleteGameComp1" runat="server" AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField DataField="GameCompetitor_ID" HeaderText="GameCompetitor ID" />
                    <asp:BoundField DataField="Game_ID" HeaderText="Game ID" />
                    <asp:BoundField DataField="Competitor_ID" HeaderText="Competitor ID" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
