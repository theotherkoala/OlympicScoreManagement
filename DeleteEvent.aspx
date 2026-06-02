<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DeleteEvent.aspx.cs" Inherits="WebApplication.DeleteEvent" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Delte Event</title>
</head>
<body>
    <ul>
        <li><a href="Main.aspx">Back to Main Menu</a></li>
        <li><a href="EventMgmt.aspx">Back to Event Management</a></li>
    </ul>
    <h2>Delete Event</h2>
    <form id="DeleteEvent" runat="server">
        <div>
            <asp:Label ID="LblEventID" runat="server" Text="Event ID"></asp:Label><br />
            <asp:TextBox ID="TBEventID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBEventID" ControlToValidate="TBEventID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Button ID="DeleteButton" runat="server" Text="Delete" OnClick="DeleteEvent_Click" /><br />
        </div>
        <div>
            <asp:Label ID="ErrorMessage" runat="server" Text=""></asp:Label>
        </div>
        <div>
            <asp:GridView ID="DeleteEvent1" runat="server" AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField DataField="Event_ID" HeaderText="Event ID" />
                    <asp:BoundField DataField="Game_ID" HeaderText="Game ID" />
                    <asp:BoundField DataField="FeatureEvent" HeaderText="Feature Event" />
                    <asp:BoundField DataField="EventVenue" HeaderText="Event Venue" />
                    <asp:BoundField DataField="EventDate" HeaderText="Event Date" />
                    <asp:BoundField DataField="EventStartTime" HeaderText="Event Start Time" />
                    <asp:BoundField DataField="EventEndTime" HeaderText="Event End Time" />
                    <asp:BoundField DataField="EventDescription" HeaderText="Event Description" />
                    <asp:BoundField DataField="WorldRecord" HeaderText="World Record" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
