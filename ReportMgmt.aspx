<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportMgmt.aspx.cs" Inherits="WebApplication.ReportMgmt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Report Management</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <a href='Main.aspx'>>>Back to Main Menu</a>
            <h2>Report Management</h2>
            <ul>
                <li><a href="ListEvents.aspx">Event Details</a></li>
                <li><a href="ListMedals.aspx">Medal Details</a></li>
                <li><a href="WorldRecordDetails.aspx">World Record Details</a></li>
            </ul>
        </div>
    </form>
</body>
</html>
