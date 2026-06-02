<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DeleteGame.aspx.cs" Inherits="WebApplication.DeleteGame" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Delete Game</title>
</head>
<body>
    <ul>
        <li><a href="Main.aspx">Back to Main Menu</a></li>
        <li><a href="GameMgmt.aspx">Back to Game Management</a></li>
    </ul>
    <h2>Delete Game</h2>
    <form id="DeleteNewGame" runat="server">
        <div>
            <asp:Label ID="LabelGameID" runat="server" Text="Game ID"></asp:Label><br />
            <asp:TextBox ID="TextBoxGameID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTextBoxGameID" ControlToValidate="TextBoxGameID" Display="Static"
                runat="server" ErrorMessage="A game ID is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Button ID="DeleteButton" runat="server" Text="Delete" OnClick="DeleteGame_Click" />
        </div>
        <div>
            <asp:Label ID="ErrorMessage" runat="server" Text=""></asp:Label>
        </div>
        <div>
            <asp:GridView ID="DeleteGame1" runat="server" AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField DataField="Game_ID" HeaderText="Game ID" />
                    <asp:BoundField DataField="Game_Code" HeaderText="Game Code" />
                    <asp:BoundField DataField="Game_Name" HeaderText="Game Name" />
                    <asp:BoundField DataField="Game_DurationInHours" NullDisplayText="Null" HeaderText="Game Duration" />
                    <asp:BoundField DataField="Game_Description" NullDisplayText="Null" HeaderText="Description" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
