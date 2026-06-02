<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Main.aspx.cs" Inherits="WebApplication.Main" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Main Admin Panel</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <a href="Login.aspx">>>Logout</a>
    </div>
    </form>
    <h1>Main Menu</h1>
    <ul>
        <li><a href="GameMgmt.aspx">Game Management</a></li>
        <li><a href="CompetitorMgmt.aspx">Competitor Management</a></li>
        <li><a href="EventMgmt.aspx">Event Management</a></li>
        <li><a href="ReportMgmt.aspx">Report Management</a></li>
    </ul>
</body>
</html>
