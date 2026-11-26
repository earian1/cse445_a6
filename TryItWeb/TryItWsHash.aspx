<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TryItWsHash.aspx.cs" Inherits="TryItWeb.TryItWsHash" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="op-section">
        <h2>Service 10: WsHashOperations (SOAP)</h2>
        <p>Parses the WSDL at the given URL and returns a dictionary of operation name to "return type, parameter types".</p>
        <div class="op-meta">
            <div><span class="label">Address:</span> <asp:Literal ID="AddressLiteral" runat="server" /></div>
            <div><span class="label">Signature:</span> Dictionary&lt;string,string&gt; WsHashOperations(string wsdlUrl)</div>
        </div>
        <div class="op-field">
            <label for="WsdlUrlInput">WSDL URL</label>
            <asp:TextBox ID="WsdlUrlInput" runat="server" CssClass="text-input" placeholder="http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page2/WsHashService.svc?wsdl" />
        </div>
        <asp:Button ID="InvokeButton" runat="server" Text="Invoke" CssClass="invoke-button" OnClick="InvokeButton_Click" />
        <asp:Literal ID="OutputLiteral" runat="server" />
    </div>
</asp:Content>
