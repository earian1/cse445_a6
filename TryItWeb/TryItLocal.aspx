<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TryItLocal.aspx.cs" Inherits="TryItWeb.TryItLocal" %>
<%@ Register Src="~/CaptchaControl.ascx" TagPrefix="uc" TagName="Captcha" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="op-section">
        <h2>Local Component 1: HashLib.dll (PasswordHasher)</h2>
        <p>
            A class library (DLL) referenced by this site. It creates a random salt and hashes a password with
            PBKDF2 (Rfc2898DeriveBytes, SHA-256, 10000 iterations, 32-byte output). Verify recomputes the hash and
            compares it in constant time. It will be used to hash Member.xml passwords.
        </p>
        <div class="op-meta">
            <div><span class="label">Signature:</span> string PasswordHasher.GenerateSalt()</div>
            <div><span class="label">Signature:</span> string PasswordHasher.HashPassword(string password, string salt)</div>
            <div><span class="label">Signature:</span> bool PasswordHasher.VerifyPassword(string password, string salt, string storedHash)</div>
        </div>
        <div class="op-field">
            <label for="<%= PasswordInput.ClientID %>">Password</label>
            <asp:TextBox ID="PasswordInput" runat="server" CssClass="text-input" placeholder="e.g. Secret123!" />
        </div>
        <asp:Button ID="HashButton" runat="server" Text="Hash" CssClass="invoke-button" OnClick="HashButton_Click" />
        <table class="result-table">
            <tr><th>Salt (Base64)</th><td><asp:Label ID="SaltLabel" runat="server" Text="-" /></td></tr>
            <tr><th>Hash (Base64)</th><td><asp:Label ID="HashLabel" runat="server" Text="-" /></td></tr>
        </table>
        <br />
        <div class="op-field">
            <label for="<%= VerifyInput.ClientID %>">Password to verify against the last salt and hash</label>
            <asp:TextBox ID="VerifyInput" runat="server" CssClass="text-input" placeholder="e.g. Secret123!" />
        </div>
        <asp:Button ID="VerifyButton" runat="server" Text="Verify" CssClass="invoke-button" OnClick="VerifyButton_Click" />
        <table class="result-table">
            <tr><th>Verify result</th><td><asp:Label ID="VerifyLabel" runat="server" Text="-" /></td></tr>
        </table>
        <asp:Label ID="HashErrorLabel" runat="server" CssClass="error" />
    </div>

    <div class="op-section">
        <h2>Local Component 2: Global.asax event handlers</h2>
        <p>The application file Global.asax handles four events and keeps the results in Application state.</p>
        <div class="op-meta">
            <div><span class="label">Event:</span> void Application_Start(object sender, EventArgs e) - stores the start time, sets TotalVisits and ActiveSessions to 0.</div>
            <div><span class="label">Event:</span> void Session_Start(object sender, EventArgs e) - increments TotalVisits and ActiveSessions (Application.Lock/UnLock).</div>
            <div><span class="label">Event:</span> void Session_End(object sender, EventArgs e) - decrements ActiveSessions (Application.Lock/UnLock); fires when an in-process session times out (20 min).</div>
            <div><span class="label">Event:</span> void Application_Error(object sender, EventArgs e) - saves the last unhandled error message as LastError.</div>
        </div>
        <asp:Button ID="RefreshButton" runat="server" Text="Refresh" CssClass="invoke-button" OnClick="RefreshButton_Click" />
        <table class="result-table">
            <tr><th>Application start time</th><td><asp:Label ID="StartTimeLabel" runat="server" Text="-" /></td></tr>
            <tr><th>Total visits</th><td><asp:Label ID="TotalVisitsLabel" runat="server" Text="-" /></td></tr>
            <tr><th>Active sessions</th><td><asp:Label ID="ActiveSessionsLabel" runat="server" Text="-" /></td></tr>
            <tr><th>Last error</th><td><asp:Label ID="LastErrorLabel" runat="server" Text="-" /></td></tr>
        </table>
        <asp:Label ID="GlobalErrorLabel" runat="server" CssClass="error" />
    </div>
        <div class="op-section">
        <h2>Local Component 3: CaptchaControl.ascx</h2>
        <p>
            Captcha for user control
        </p>
        <div class="op-meta">
            <div><span class="label">Property:</span> bool CaptchaControl.IsVerified</div>
            <div><span class="label">Property:</span> int CaptchaControl.CodeLength (default 5)</div>
        </div>
        <uc:Captcha ID="Captcha1" runat="server" />
        <br />
        <asp:Button ID="CaptchaStatusButton" runat="server" Text="Check IsVerified" CssClass="invoke-button" OnClick="CaptchaStatusButton_Click" />
        <table class="result-table">
            <tr><th>IsVerified</th><td><asp:Label ID="CaptchaStatusLabel" runat="server" Text="-" /></td></tr>
        </table>
    </div>
        <div class="op-section">
        <h2>Local Component 4: UserState.cs</h2>
        <p>
            used to track cookie and session histories
        </p>
        <div class="op-meta">
            <div><span class="label">Signature:</span> void UserState.save_last_url(HttpResponse response, string url)</div>
            <div><span class="label">Signature:</span> string UserState.get_last_url(HttpRequest request)</div>
            <div><span class="label">Signature:</span> void UserState.clear_cookie(HttpResponse response)</div>
            <div><span class="label">Signature:</span> void UserState.add_check(HttpSessionState session, string url, bool isValid)</div>
            <div><span class="label">Signature:</span> List&lt;check_record&gt; UserState.get_history(HttpSessionState session)</div>
            <div><span class="label">Signature:</span> void UserState.clear_history(HttpSessionState session)</div>
        </div>
        <div class="op-field">
            <label for="<%= StateUrlInput.ClientID %>">WSDL URL to check and remember</label>
            <asp:TextBox ID="StateUrlInput" runat="server" CssClass="text-input" placeholder="e.g. http://.../Service.svc?wsdl" />
        </div>
        <asp:Button ID="RememberButton" runat="server" Text="Check and remember" CssClass="invoke-button" OnClick="RememberButton_Click" />
        <asp:Button ID="ClearStateButton" runat="server" Text="Clear cookie and history" CssClass="invoke-button" OnClick="ClearStateButton_Click" />
        <table class="result-table">
            <tr><th>Last check result</th><td><asp:Label ID="StateResultLabel" runat="server" Text="-" /></td></tr>
            <tr><th>Cookie value (last URL)</th><td><asp:Label ID="CookieValueLabel" runat="server" Text="-" /></td></tr>
            <tr><th>Session history (newest first)</th><td><asp:Literal ID="HistoryLiteral" runat="server" Text="-" /></td></tr>
        </table>
        <asp:Label ID="StateErrorLabel" runat="server" CssClass="error" />
    </div>

    <div class="op-section">
        <h2>Local Component 5: Access control and password hashing (HashLib + Member.xml)</h2>
        <p>
            AccessControl.cs stores members in App_Data/Member.xml and staff in App_Data/Staff.xml. Only a random salt and the
            PasswordHasher hash are saved, never the password itself. Login.aspx uses the same class with Forms authentication.
        </p>
        <div class="op-meta">
            <div><span class="label">Signature:</span> string AccessControl.AddMember(string username, string password)</div>
            <div><span class="label">Signature:</span> bool AccessControl.ValidateMember(string username, string password)</div>
            <div><span class="label">Signature:</span> string[] AccessControl.GetMemberRecord(string username)</div>
        </div>
        <div class="op-field">
            <label for="<%= AcUsernameInput.ClientID %>">Username (3-20 letters, digits or underscores)</label>
            <asp:TextBox ID="AcUsernameInput" runat="server" CssClass="text-input" placeholder="e.g. test_member" />
        </div>
        <div class="op-field">
            <label for="<%= AcPasswordInput.ClientID %>">Password (at least 6 characters)</label>
            <asp:TextBox ID="AcPasswordInput" runat="server" CssClass="text-input" TextMode="Password" />
        </div>
        <asp:Button ID="AddMemberButton" runat="server" Text="Add test member" CssClass="invoke-button" OnClick="AddMemberButton_Click" />
        <asp:Button ID="ValidateMemberButton" runat="server" Text="Validate member" CssClass="invoke-button" OnClick="ValidateMemberButton_Click" />
        <asp:Button ID="ShowRecordButton" runat="server" Text="Show stored record" CssClass="invoke-button" OnClick="ShowRecordButton_Click" />
        <table class="result-table">
            <tr><th>Add result</th><td><asp:Label ID="AddMemberLabel" runat="server" Text="-" /></td></tr>
            <tr><th>Validate result</th><td><asp:Label ID="ValidateMemberLabel" runat="server" Text="-" /></td></tr>
            <tr><th>Stored salt (Member.xml)</th><td><asp:Label ID="StoredSaltLabel" runat="server" Text="-" /></td></tr>
            <tr><th>Stored hash (Member.xml)</th><td><asp:Label ID="StoredHashLabel" runat="server" Text="-" /></td></tr>
        </table>
        <asp:Label ID="AccessErrorLabel" runat="server" CssClass="error" />
    </div>

</asp:Content>
