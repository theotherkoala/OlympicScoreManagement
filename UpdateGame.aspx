<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateGame.aspx.cs" Inherits="WebApplication.UpdateGame" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="UpdateGame" runat="server">
        <ul>
            <li><a href="Main.aspx">Back to Main Menu</a></li>
            <li><a href="GameMgmt.aspx">Back to Game Management</a></li>
        </ul>
        <h2>Update Game</h2>
        <div>
            <asp:Label ID="LblGameID" runat="server" Text="Game ID"></asp:Label><br />
            <asp:TextBox ID="TBGameID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBGameID" ControlToValidate="TBGameID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblGameCode" runat="server" Text="Game Code"></asp:Label><br />
            <asp:TextBox ID="TBGameCode" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBGameCode" ControlToValidate="TBGameCode" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RevTBGameCode" ControlToValidate="TBGameCode"
                ValidationExpression="^(?=(.*\d){3})(?=(.*[A-Z]){4}).{7}$" Display="Static" runat="server"
                ErrorMessage="This filed must be 4 uppercase characters and 3 numerals"></asp:RegularExpressionValidator>
        </div>
        <div>
            <asp:Label ID="LblGameName" runat="server" Text="Game Name"></asp:Label><br />
            <asp:TextBox ID="TBGameName" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBGameName" ControlToValidate="TBGameName" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblGameDuration" runat="server" Text="Game Duration"></asp:Label><br />
            <asp:TextBox ID="TBGameDuration" runat="server"></asp:TextBox>
            <asp:RegularExpressionValidator ID="revTBGameDuration" ControlToValidate="TBGameDuration"
                ValidationExpression="^(\d*$)?$" Display="Static" runat="server"
                ErrorMessage="This filed must be int only or null"></asp:RegularExpressionValidator>
        </div>
        <div>
            <asp:Label ID="LabelGameDescription" runat="server" Text="Game Description"></asp:Label><br />
            <asp:TextBox ID="TBGameDescription" runat="server"></asp:TextBox>
        </div>
        <div>
            <asp:Button ID="UpdateButton" runat="server" Text="Update" OnClick="UpdateGame_Click" />
        </div>
        <div>
            <asp:Label ID="ErrorMessage" runat="server" Text=""></asp:Label>
        </div>

                <div>
            <asp:GridView ID="UpdateGame1" runat="server" AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField DataField="Game_ID" HeaderText="Game ID" />
                    <asp:BoundField DataField="Game_Code" HeaderText="Game Code" />
                    <asp:BoundField DataField="Game_Name" HeaderText="Game Name" />
                    <asp:BoundField DataField="Game_DurationInHours" nulldisplaytext="Null" HeaderText="Game Duration" />
                    <asp:BoundField DataField="Game_Description" nulldisplaytext="Null" HeaderText="Description" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
