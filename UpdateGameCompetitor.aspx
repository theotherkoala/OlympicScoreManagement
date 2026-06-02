<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateGameCompetitor.aspx.cs" Inherits="WebApplication.UpdateGameCompetitor" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Update GameCompetitor</title>
</head>
<body>
    <ul>
        <li><a href="Main.aspx">Back to Main Menu</a></li>
        <li><a href="CompetitorMgmt.aspx">Back to Competitor Management</a></li>
        <li><a href="GameMgmt.aspx">Back to Game Management</a></li>
    </ul>
    <h2>Update Game_Competitor</h2>
    <form id="UpdateGameCompetitor" runat="server">
        <div>
            <asp:Label ID="LblGameCompID" runat="server" Text="GameCompetitor ID"></asp:Label><br />
            <asp:TextBox ID="TBGameCompID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RfvTBGameCompID" ControlToValidate="TBGameCompID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblGameID" runat="server" Text="Game ID"></asp:Label><br />
            <asp:TextBox ID="TBGameID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBGameID" ControlToValidate="TBGameID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblCompID" runat="server" Text="Competitor ID"></asp:Label><br />
            <asp:TextBox ID="TBCompID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBCompID" ControlToValidate="TBCompID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Button ID="UpdateGameComp" runat="server" Text="Update" OnClick="UpdateGameCompetitor_Click" />
        </div>
        <div>
            <asp:Label ID="ErrorMessage" runat="server" Text=""></asp:Label>
        </div>
        <div>
            <asp:GridView ID="UpdateGameComp1" runat="server" AutoGenerateColumns="false">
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
