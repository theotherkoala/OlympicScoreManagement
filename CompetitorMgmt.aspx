<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CompetitorMgmt.aspx.cs" Inherits="WebApplication.CompetitorMgmt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <a href='Main.aspx'>>>Back to main menu</a>
            <h1>Competitor Management</h1>
            <ul>
                <li><a href="InsertCompetitor.aspx">Insert Competitor</a></li>
                <li><a href="UpdateCompetitor.aspx">Update Competitor</a></li>
                <li><a href="DeleteCompetitor.aspx">Delete Competitor</a></li>
                <li><a href="InsertGameCompetitor.aspx">Insert GameCompetitor</a></li>
                <li><a href="UpdateGameCompetitor.aspx">Update GameCompetitor</a></li>
                <li><a href="DeleteGameCompetitor.aspx">Delete GameCompetitor</a></li>
            </ul>
        </div>
</form>
</body>
</html>
