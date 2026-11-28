<%@ Page Title="Staff Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Staff.aspx.cs" Inherits="TryItWeb.Staff" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="op-section">
        <h2>Staff page</h2>
        <p>
            Only staff can open this page. Staff can see the registered member accounts and the staff accounts, and can add
            new staff accounts.
        </p>
        <p><asp:Label ID="SignedInLabel" runat="server" /></p>
    </div>

    <div class="op-section">
        <h2>Member accounts</h2>
        <table class="result-table">
            <tr><th>Member count</th><td><asp:Label ID="MemberCountLabel" runat="server" Text="-" /></td></tr>
        </table>
        <asp:BulletedList ID="MemberList" runat="server" />
        <asp:Label ID="NoMembersLabel" runat="server" Text="No members yet." Visible="false" />
    </div>

    <div class="op-section">
        <h2>Staff accounts</h2>
        <asp:BulletedList ID="StaffList" runat="server" />
    </div>

    <div class="op-section">
        <h2>Add staff account</h2>
        <div class="op-field">
            <label for="<%= StaffUsernameInput.ClientID %>">Username (3-20 letters, digits or underscores)</label>
            <asp:TextBox ID="StaffUsernameInput" runat="server" CssClass="text-input" />
        </div>
        <div class="op-field">
            <label for="<%= StaffPasswordInput.ClientID %>">Password (at least 6 characters)</label>
            <asp:TextBox ID="StaffPasswordInput" runat="server" CssClass="text-input" TextMode="Password" />
        </div>
        <asp:Button ID="AddStaffButton" runat="server" Text="Add staff" CssClass="invoke-button" OnClick="AddStaffButton_Click" />
        <table class="result-table">
            <tr><th>Result</th><td><asp:Label ID="AddStaffLabel" runat="server" Text="-" /></td></tr>
        </table>
    </div>

    <p><a href="~/Default.aspx" runat="server">Back to Home</a></p>
</asp:Content>
