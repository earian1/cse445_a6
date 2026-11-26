<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TryItCaptcha.aspx.cs" Inherits="TryItWeb.TryItCaptcha" %>
<%@ Register Src="~/CaptchaControl.ascx" TagPrefix="uc" TagName="Captcha" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="op-section">
        <h2>Local Component: CaptchaControl (user control)</h2>
        <p>
            A reusable user control (CaptchaControl.ascx). It gets a random string and its image from the ASU
            ImageVerifier service, keeps the correct answer in Session on the server, and checks what the user types.
        </p>
        <div class="op-meta">
            <div><span class="label">Property:</span> bool CaptchaControl.IsVerified</div>
            <div><span class="label">Property:</span> int CaptchaControl.CodeLength</div>
        </div>
        <uc:Captcha ID="Captcha1" runat="server" />
        <br />
        <asp:Button ID="StatusButton" runat="server" Text="Check IsVerified" CssClass="invoke-button" OnClick="StatusButton_Click" />
        <table class="result-table">
            <tr><th>IsVerified</th><td><asp:Label ID="StatusLabel" runat="server" Text="-" /></td></tr>
        </table>
    </div>
</asp:Content>