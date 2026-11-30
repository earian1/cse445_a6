<%@ Page Title="Log in" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="TryItWeb.Login" %>
<%@ Register src="CaptchaControl.ascx" tagname="Captcha" tagprefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="op-section">
        <h2>Log in</h2>
        <p>Log in as a member or as staff. Passwords are checked against the salted hashes in Member.xml or Staff.xml.</p>
        <div class="op-field">
            <label for="<%= UsernameInput.ClientID %>">Username</label>
            <asp:TextBox ID="UsernameInput" runat="server" CssClass="text-input" />
        </div>
        <div class="op-field">
            <label for="<%= PasswordInput.ClientID %>">Password</label>
            <asp:TextBox ID="PasswordInput" runat="server" CssClass="text-input" TextMode="Password" />
        </div>
        <div class="op-field">
            <asp:RadioButtonList ID="RoleList" runat="server" RepeatDirection="Horizontal">
                <asp:ListItem Text="Member" Value="Member" Selected="True" />
                <asp:ListItem Text="Staff" Value="Staff" />
            </asp:RadioButtonList>
        </div>
        <asp:Button ID="LoginButton" runat="server" Text="Log in" CssClass="invoke-button" OnClick="LoginButton_Click" />
        <br />
        <asp:Label ID="ErrorLabel" runat="server" CssClass="error" />
        <p><a href="~/SignUp.aspx" runat="server">New member? Sign up</a></p>
    </div>
</asp:Content>
