<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CaptchaControl.ascx.cs" Inherits="TryItWeb.CaptchaControl" %>
<div class="captcha-box">
    <asp:Image ID="CaptchaImage" runat="server" AlternateText="Captcha image" /><br />
    <asp:TextBox ID="AnswerBox" runat="server" CssClass="text-input" placeholder="Type the characters you see" />
    <asp:Button ID="VerifyButton" runat="server" Text="Verify" CssClass="invoke-button" OnClick="VerifyButton_Click" />
    <asp:Button ID="NewImageButton" runat="server" Text="New image" CssClass="invoke-button" OnClick="NewImageButton_Click" />
    <br />
    <asp:Label ID="CaptchaResultLabel" runat="server" Text="" />
</div>