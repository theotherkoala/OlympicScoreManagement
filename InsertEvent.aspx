<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InsertEvent.aspx.cs" Inherits="WebApplication.InsertEvent" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <ul>
        <li><a href="Main.aspx">Back to Main Menu</a></li>
        <li><a href="EventMgmt.aspx">Back to Event Management</a></li>
    </ul>
    <h2>Insert Event</h2>
    <form id="InsertEvent" runat="server">
        <div>
            <asp:Label ID="LblGameID" runat="server" Text="Game ID"></asp:Label><br />
            <asp:TextBox ID="TBGameID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBGameID" ControlToValidate="TBGameID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblFeatureEvent" runat="server" Text="Feature Event"></asp:Label><br />
            <asp:TextBox ID="TBFeatureEvent" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvFeatureEvent" ControlToValidate="TBFeatureEvent" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblEventVenue" runat="server" Text="Event Venue"></asp:Label><br />
            <asp:TextBox ID="TBEventVenue" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RefTBEventVenue" ControlToValidate="TBEventVenue" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblEventDate" runat="server" Text="Event Date"></asp:Label><br />
            <asp:TextBox ID="TBEventDate" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBEventDate" ControlToValidate="TBEventDate" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RevTBEventDate" ControlToValidate="TBEventDate"
                ValidationExpression="\d{4}-\d{2}-\d{2}" Display="Static" runat="server"
                ErrorMessage="This filed must be in format YYYY-MM-DD"></asp:RegularExpressionValidator>
        </div>
        <div>
            <asp:Label ID="LblStartTime" runat="server" Text="Start Time"></asp:Label><br />
            <asp:TextBox ID="TBStartTime" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RfvSTBtartTime" ControlToValidate="TBStartTime" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RevTBStartTime" ControlToValidate="TBStartTime"
                ValidationExpression="([01]?[0-9]|2[0-3]):[0-5][0-9]" Display="Static" runat="server"
                ErrorMessage="The filed must be in 24-hour format HH:MM"></asp:RegularExpressionValidator>
        </div>
        <div>
            <asp:Label ID="LblEndTime" runat="server" Text="End Time"></asp:Label><br />
            <asp:TextBox ID="TBEndTime" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBEndTime" ControlToValidate="TBEndTime" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="revTBEndTime" ControlToValidate="TBEndTime"
                ValidationExpression="([01]?[0-9]|2[0-3]):[0-5][0-9]" Display="Static" runat="server"
                ErrorMessage="The filed must be in 24-hour format HH:MM"></asp:RegularExpressionValidator>
        </div>
        <div>
            <asp:Label ID="LblGameDescription" runat="server" Text="Event Description"></asp:Label><br />
            <asp:TextBox ID="TBGameDescription" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBGameDescription" ControlToValidate="TBGameDescription" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RevTBGameDescription" ControlToValidate="TBGameDescription"
                ValidationExpression="^.{1,100}$" Display="Static" runat="server"
                ErrorMessage="The max of this filed is 100 words"></asp:RegularExpressionValidator>
        </div>
        <div>
            <asp:Label ID="LblWorldRecord" runat="server" Text="World Record"></asp:Label><br />
            <asp:DropDownList ID="DLWorldRecord" runat="server" Height="24px" Width="178px">
                <asp:ListItem Selected="True">Yes</asp:ListItem>
                <asp:ListItem>No</asp:ListItem>
            </asp:DropDownList>
        </div>
        <div>
            <asp:Button ID="InsertEventButton" runat="server" Text="Insert" OnClick="InsertEvent_Click" />
        </div>
        <div>
            <asp:Label ID="ErrorMessage" runat="server" Text=""></asp:Label>
        </div>
        <div>
            <asp:GridView ID="InsertEvent1" runat="server" AutoGenerateColumns="false">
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
