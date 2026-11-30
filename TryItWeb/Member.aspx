<%@ Page Title="Member Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="TryItWeb.Member" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="intro-box">
        <h1>Member page</h1>
        <p>This page is for registered members only. You can view your account name and log out. New users can register on the Sign Up page after passing a CAPTCHA.</p>
        <p>Signed in as: <asp:Label ID="UsernameLabel" runat="server" /></p>
        <asp:Button ID="LogoutButton" runat="server" Text="Log out" CssClass="invoke-button" OnClick="LogoutButton_Click" />
        <p><a href="~/Default.aspx" runat="server">Back to Home</a></p>
    </div>
</asp:Content>