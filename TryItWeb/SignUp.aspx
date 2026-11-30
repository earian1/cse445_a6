<%@ Page Title="Sign Up" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="TryItWeb.SignUp" %>
<%@ Register src="CaptchaControl.ascx" tagname="Captcha" tagprefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="op-section">
        <h2>Sign Up Page</h2>
        <p>First solve CAPTCHA and click Verify. Then make a username and password!</p>
        <uc:Captcha ID="SignUpCaptcha" runat="server" />
        <div class="op-field">
            <label for="<%= UsernameInput.ClientID %>">New Username</label>
            <asp:TextBox ID="UsernameInput" runat="server" CssClass="text-input" />
        </div>
        <div class="op-field">
            <label for="<%= PasswordInput.ClientID %>">New Password</label>
            <asp:TextBox ID="PasswordInput" runat="server" CssClass="text-input" TextMode="Password" />
        </div>
        
        <asp:Button ID="SignUpButton" runat="server" Text="Sign Up" CssClass="invoke-button" OnClick="SignUpButton_Click" />
        <br />
        <asp:Label ID="ErrorLabel" runat="server" CssClass="error" />
        <p> <a href="~/Login.aspx" runat="server">Already have an account? Log in</a></p>
    </div>
</asp:Content>