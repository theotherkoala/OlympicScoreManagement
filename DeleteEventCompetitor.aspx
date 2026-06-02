<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DeleteEventCompetitor.aspx.cs" Inherits="WebApplication.DeleteEventCompetitor" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Delete EventCompetitor</title>
</head>
<body>
    <ul>
        <li><a href="Main.aspx">Back to Main Menu</a></li>
        <li><a href="CompetitorMgmt.aspx">Back to Competitor Management</a></li>
        <li><a href="EventMgmt.aspx">Back to Event Management</a></li>
    </ul>
    <h2>Delete EventCompetitor</h2>
    <form id="DeleteEventCompetitor" runat="server">
        <div>
            <asp:Label ID="LblEventCompID" runat="server" Text="EventCompetitor ID"></asp:Label><br />
            <asp:TextBox ID="TBEventCompID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBEventCompID" ControlToValidate="TBEventCompID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Button ID="DeleteEventComp" runat="server" Text="Delete" OnClick="DeleteEventComp_Click" />
        </div>
        <div>
            <asp:Label ID="ErrorMessage" runat="server" Text=""></asp:Label>
        </div>
        <div>
            <asp:GridView ID="DeleteEventComp1" runat="server" AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField DataField="EventCompetitor_ID" HeaderText="EventCompetitor ID" />
                    <asp:BoundField DataField="Event_ID" HeaderText="Event ID" />
                    <asp:BoundField DataField="Competitor_ID" HeaderText="Competitor ID" />
                    <asp:BoundField DataField="Competitor_Position" HeaderText="Competitor Position" />
                    <asp:BoundField DataField="Competitor_Medal" HeaderText="Competitor Medal" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>


