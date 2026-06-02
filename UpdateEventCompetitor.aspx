<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateEventCompetitor.aspx.cs" Inherits="WebApplication.UpdateEventCompetitor" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Update EventCompetitor</title>
</head>
<body>
    <ul>
        <li><a href="Main.aspx">Back to Main Menu</a></li>
        <li><a href="CompetitorMgmt.aspx">Back to Competitor Management</a></li>
        <li><a href="EventMgmt.aspx">Back to Event Management</a></li>
    </ul>
    <h2>Update EventCompetitor</h2>

    <form id="UpdateEventCompetitor" runat="server">
        <div>
            <asp:Label ID="LabelEventCompID" runat="server" Text="EventCompetitor ID"></asp:Label><br />
            <asp:TextBox ID="TBEventCompID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBEventCompID" ControlToValidate="TBEventCompID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblEventID" runat="server" Text="Event ID"></asp:Label><br />
            <asp:TextBox ID="TBEventID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTBEventID" ControlToValidate="TBEventID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblCompID" runat="server" Text="Competitor ID"></asp:Label><br />
            <asp:TextBox ID="TBCompID" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvCompID" ControlToValidate="TBCompID" Display="Static"
                runat="server" ErrorMessage="This filed is required"></asp:RequiredFieldValidator>
        </div>
        <div>
            <asp:Label ID="LblCompPosition" runat="server" Text="Competitor Position"></asp:Label><br />
            <asp:DropDownList ID="DLCompPosition" runat="server" Height="24px" Width="178px">
                <asp:ListItem Selected="True">1st</asp:ListItem>
                <asp:ListItem>2nd</asp:ListItem>
                <asp:ListItem>3rd</asp:ListItem>
                <asp:ListItem>4th</asp:ListItem>
                <asp:ListItem>5th</asp:ListItem>
                <asp:ListItem>6th</asp:ListItem>
                <asp:ListItem>7th</asp:ListItem>
                <asp:ListItem>8th</asp:ListItem>
                <asp:ListItem>9th</asp:ListItem>
                <asp:ListItem>10th</asp:ListItem>
                <asp:ListItem>11th</asp:ListItem>
                <asp:ListItem>12th</asp:ListItem>
                <asp:ListItem>13th</asp:ListItem>
                <asp:ListItem>14th</asp:ListItem>
                <asp:ListItem>15th</asp:ListItem>
                <asp:ListItem>16th</asp:ListItem>
                <asp:ListItem>17th</asp:ListItem>
                <asp:ListItem>18th</asp:ListItem>
                <asp:ListItem>19th</asp:ListItem>
                <asp:ListItem>20th</asp:ListItem>
                <asp:ListItem>21th</asp:ListItem>
                <asp:ListItem>22th</asp:ListItem>
                <asp:ListItem>23th</asp:ListItem>
                <asp:ListItem>24th</asp:ListItem>
                <asp:ListItem>25th</asp:ListItem>
                <asp:ListItem>26th</asp:ListItem>
                <asp:ListItem>27th</asp:ListItem>
                <asp:ListItem>28th</asp:ListItem>
                <asp:ListItem>29th</asp:ListItem>
                <asp:ListItem>30th</asp:ListItem>
                <asp:ListItem>No</asp:ListItem>
            </asp:DropDownList>


        </div>
        <div>
            <asp:Label ID="LblCompMedal" runat="server" Text="Competitor Medal"></asp:Label><br />
            <asp:DropDownList ID="DLCompMedal" runat="server" Height="24px" Width="178px">
                <asp:ListItem Selected="True">Gold</asp:ListItem>
                <asp:ListItem>Silver</asp:ListItem>
                <asp:ListItem>Bronze</asp:ListItem>
                <asp:ListItem>No</asp:ListItem>
            </asp:DropDownList>

        </div>
        <div>
            <asp:Button ID="UpdateEventComp" runat="server" Text="Update" OnClick="UpdateEventComp_Click" />
        </div>
        <div>
            <asp:Label ID="ErrorMessage" runat="server" Text=""></asp:Label>
        </div>
        <div>
            <asp:GridView ID="UpdateEventComp1" runat="server" AutoGenerateColumns="false">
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


