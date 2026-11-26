<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TryItRegistry.aspx.cs" Inherits="TryItWeb.TryItRegistry" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="op-section">
        <h2>AddService</h2>
        <p>Parses the WSDL at the given URL, stores its first snapshot, and returns a confirmation message.</p>
        <div class="op-meta">
            <div><span class="label">Address:</span> <asp:Literal ID="AddAddressLiteral" runat="server" /></div>
            <div><span class="label">Signature:</span> string AddService(string wsdlUrl)</div>
        </div>
        <div class="op-field">
            <label for="AddUrlInput">WSDL URL</label>
            <asp:TextBox ID="AddUrlInput" runat="server" CssClass="text-input" placeholder="http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page2/WsHashService.svc?wsdl" />
        </div>
        <asp:Button ID="AddButton" runat="server" Text="Invoke" CssClass="invoke-button" OnClick="AddButton_Click" />
        <asp:TextBox ID="AddOutputBox" runat="server" TextMode="MultiLine" ReadOnly="true" CssClass="output-box" Rows="4" ValidateRequestMode="Disabled" />
    </div>

    <div class="op-section">
        <h2>ListServices</h2>
        <p>Returns the WSDL addresses of every saved service.</p>
        <div class="op-meta">
            <div><span class="label">Address:</span> <asp:Literal ID="ListAddressLiteral" runat="server" /></div>
            <div><span class="label">Signature:</span> string[] ListServices()</div>
        </div>
        <asp:Button ID="ListButton" runat="server" Text="Invoke" CssClass="invoke-button" OnClick="ListButton_Click" />
        <asp:TextBox ID="ListOutputBox" runat="server" TextMode="MultiLine" ReadOnly="true" CssClass="output-box" Rows="4" ValidateRequestMode="Disabled" />
    </div>

    <div class="op-section">
        <h2>GetHistory</h2>
        <p>Returns one line per saved snapshot of the given service, with its timestamp, operation count, and changes versus the previous snapshot.</p>
        <div class="op-meta">
            <div><span class="label">Address:</span> <asp:Literal ID="HistoryAddressLiteral" runat="server" /></div>
            <div><span class="label">Signature:</span> string[] GetHistory(string wsdlUrl)</div>
        </div>
        <div class="op-field">
            <label for="HistoryUrlInput">WSDL URL</label>
            <asp:TextBox ID="HistoryUrlInput" runat="server" CssClass="text-input" placeholder="http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page2/WsHashService.svc?wsdl" />
        </div>
        <asp:Button ID="HistoryButton" runat="server" Text="Invoke" CssClass="invoke-button" OnClick="HistoryButton_Click" />
        <asp:TextBox ID="HistoryOutputBox" runat="server" TextMode="MultiLine" ReadOnly="true" CssClass="output-box" Rows="6" ValidateRequestMode="Disabled" />
    </div>

    <div class="op-section">
        <h2>SearchByOperation</h2>
        <p>Returns "wsdlUrl -&gt; signature" for every operation in each service's latest snapshot whose name contains the keyword, case-insensitive.</p>
        <div class="op-meta">
            <div><span class="label">Address:</span> <asp:Literal ID="SearchAddressLiteral" runat="server" /></div>
            <div><span class="label">Signature:</span> string[] SearchByOperation(string keyword)</div>
        </div>
        <div class="op-field">
            <label for="SearchKeywordInput">Keyword</label>
            <asp:TextBox ID="SearchKeywordInput" runat="server" CssClass="text-input" />
        </div>
        <asp:Button ID="SearchButton" runat="server" Text="Invoke" CssClass="invoke-button" OnClick="SearchButton_Click" />
        <asp:TextBox ID="SearchOutputBox" runat="server" TextMode="MultiLine" ReadOnly="true" CssClass="output-box" Rows="6" ValidateRequestMode="Disabled" />
    </div>

    <div class="op-section">
        <h2>RefreshService</h2>
        <p>Re-parses the given service, compares it to the latest snapshot, and returns an Added/Removed/Changed report. Appends a snapshot unless there were no changes.</p>
        <div class="op-meta">
            <div><span class="label">Address:</span> <asp:Literal ID="RefreshAddressLiteral" runat="server" /></div>
            <div><span class="label">Signature:</span> string RefreshService(string wsdlUrl)</div>
        </div>
        <div class="op-field">
            <label for="RefreshUrlInput">WSDL URL</label>
            <asp:TextBox ID="RefreshUrlInput" runat="server" CssClass="text-input" placeholder="http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page2/WsHashService.svc?wsdl" />
        </div>
        <asp:Button ID="RefreshButton" runat="server" Text="Invoke" CssClass="invoke-button" OnClick="RefreshButton_Click" />
        <asp:TextBox ID="RefreshOutputBox" runat="server" TextMode="MultiLine" ReadOnly="true" CssClass="output-box" Rows="6" ValidateRequestMode="Disabled" />
    </div>

    <div class="op-section">
        <h2>RemoveService</h2>
        <p>Removes the saved service at the given URL and reports whether it was found.</p>
        <div class="op-meta">
            <div><span class="label">Address:</span> <asp:Literal ID="RemoveAddressLiteral" runat="server" /></div>
            <div><span class="label">Signature:</span> bool RemoveService(string wsdlUrl)</div>
        </div>
        <div class="op-field">
            <label for="RemoveUrlInput">WSDL URL</label>
            <asp:TextBox ID="RemoveUrlInput" runat="server" CssClass="text-input" placeholder="http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page2/WsHashService.svc?wsdl" />
        </div>
        <asp:Button ID="RemoveButton" runat="server" Text="Invoke" CssClass="invoke-button" OnClick="RemoveButton_Click" />
        <asp:TextBox ID="RemoveOutputBox" runat="server" TextMode="MultiLine" ReadOnly="true" CssClass="output-box" Rows="4" ValidateRequestMode="Disabled" />
    </div>

</asp:Content>
