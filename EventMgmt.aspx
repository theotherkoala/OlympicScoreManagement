<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EventMgmt.aspx.cs" Inherits="WebApplication.EventMgmt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="EventMgmt" runat="server">
        <div>
            <a href='Main.aspx'>>>Back to main menu</a>
            <h1>Event Management</h1>
            <ul>
                <li><a href="InsertEvent.aspx">Insert Event</a></li>
                <li><a href="UpdateEvent.aspx">Update Event</a></li>
                <li><a href="DeleteEvent.aspx">Delete Event</a></li>
                <li><a href="InsertEventCompetitor.aspx">Insert EventCompetitor</a></li>
                <li><a href="UpdateEventCompetitor.aspx">Update EventCompetitor</a></li>
                <li><a href="DeleteEventCompetitor.aspx">Delete EventCompetitor</a></li>
            </ul>
        </div>
    </form>
</body>
</html>
