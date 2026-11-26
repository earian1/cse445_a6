<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TryItWsdlVerify.aspx.cs" Inherits="TryItWeb.TryItWsdlVerify" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <div class="op-section">
        <h2>Remote Service: WsdlVerification (SOAP)</h2>
        <p>
            Checks if the URL provided is a valid WSDL URL.
        </p>
        <div class="op-meta">
            <div><span class="label">Address:</span> <asp:Literal ID="AddressLiteral" runat="server" /></div>
            <div><span class="label">Signature:</span> bool WsdlVerification.verify_wsdl_url(string url)</div>
        </div>
        <div class="op-field">
            <label for="<%= WsdlUrlInput.ClientID %>">WSDL URL</label>
            <asp:TextBox ID="WsdlUrlInput" runat="server" CssClass="text-input"
                placeholder="e.g. http://venus.sod.asu.edu/WSRepository/Services/ImageVerifierService/Service.svc?wsdl" />
        </div>
        <asp:Button ID="VerifyWsdlButton" runat="server" Text="Verify WSDL" CssClass="invoke-button" OnClick="VerifyWsdlButton_Click" />
        <table class="result-table">
            <tr><th>Result</th><td><asp:Label ID="WsdlResultLabel" runat="server" Text="-" /></td></tr>
        </table>
        <asp:Label ID="WsdlErrorLabel" runat="server" CssClass="error" />
    </div>
</asp:Content>
