<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GameMgmt.aspx.cs" Inherits="WebApplication.GameMgmt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="GameMgmt" runat="server">
        <div>
            <a href='Main.aspx'>>>Back to main menu</a>
            <h1>Game Management</h1>
            <ul>
                <li><a href="InsertGame.aspx">Insert Game</a></li>
                <li><a href="UpdateGame.aspx">Update Game</a></li>
                <li><a href="DeleteGame.aspx">Delete Game</a></li>
            </ul>
        </div>
    </form>
</body>
</html>
