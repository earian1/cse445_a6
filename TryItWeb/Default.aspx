<%@ Page Title="Web Service Explorer" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="TryItWeb.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="home-page">
        <div class="home-banner">
            <h1>Web Service Explorer</h1>
            <p>Track any WSDL service: preview its operations, save snapshots, and see what changed.</p>
        </div>

        <asp:Panel ID="DeniedPanel" runat="server" CssClass="op-section" Visible="false">
            <span class="error">You are signed in, but your account does not have access to that page.</span>
        </asp:Panel>

        <div class="home-buttons">
            <button type="button" class="big-button" onclick="location.href='<%= ResolveUrl("~/Member.aspx") %>'">Member page</button>
            <button type="button" class="big-button" onclick="location.href='<%= ResolveUrl("~/Staff.aspx") %>'">Staff page</button>
        </div>

        <div class="op-section">
            <h2>About the app</h2>
            <p>
                Web Service Explorer is a revision-history tracker for WSDL services. Paste a WSDL URL to
                preview its operations, then save it to the registry, which keeps timestamped snapshots.
                Refreshing a saved service reports which operations were added, removed, or changed.
            </p>
        </div>

        <div class="op-section">
            <h2>Accounts and sign-up</h2>
            <ul>
                <li>The Member page needs a login. New users click <a href="~/SignUp.aspx" runat="server">Sign up</a> to create a member account; a captcha is required when signing up.</li>
                <li>Staff access is given by the administrator, who adds staff accounts on the Staff page or in App_Data/Staff.xml.</li>
                <li>A visitor who is not logged in is sent to the Login page, and a logged-in user never sees the Login page.</li>
                <li>Grader test staff account: username <span class="code-text">TA</span>, password <span class="code-text">Cse445!</span> (select Staff on the <a href="~/Login.aspx" runat="server">Login</a> page).</li>
            </ul>
        </div>

        <div class="op-section">
            <h2>How to test</h2>
            <ul>
                <li><a href="~/TryItWsOperations.aspx" runat="server">TryItWsOperations</a>: paste
                    <span class="code-text">http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page2/WsHashService.svc?wsdl</span>
                    and click Invoke; expect <span class="code-text">KeyValueOfstringstring[] WsHashOperations(string)</span>.</li>
                <li><a href="~/TryItWsHash.aspx" runat="server">TryItWsHash</a>: same URL; expect one row,
                    <span class="code-text">WsHashOperations</span> | <span class="code-text">KeyValueOfstringstring[], string</span>.</li>
                <li><a href="~/TryItRegistry.aspx" runat="server">TryItRegistry</a>: AddService with the same URL (expect "Saved ... with 1 operation(s)."),
                    then ListServices, GetHistory, SearchByOperation with <span class="code-text">Hash</span>,
                    RefreshService (expect "No changes"), and RemoveService (expect "Removed.", the service returned true).</li>
                <li><a href="~/TryItLocal.aspx" runat="server">TryItLocal</a> Hash: type <span class="code-text">Secret123!</span> and click Hash,
                    then Verify with <span class="code-text">Secret123!</span> (True) and <span class="code-text">secret123!</span> (False).</li>
                <li><a href="~/TryItLocal.aspx" runat="server">TryItLocal</a> Global.asax: click Refresh; Total visits increases when the page
                    is opened in a new private window or another browser (a new session).</li>
                <li>Staff: click Staff page, log in as <span class="code-text">TA</span> / <span class="code-text">Cse445!</span> with Staff selected,
                    add a staff account, and see the member list.</li>
                <li>Member: open <a href="~/SignUp.aspx" runat="server">Sign up</a>, type the captcha and click Verify, then enter
                    <span class="code-text">demo_member</span> / <span class="code-text">secret123</span> and click Sign Up
                    (use another name if taken). Log in with Member selected; the Member page shows your username.</li>
                <li>Sign-up checks: an unverified captcha, an existing username, or a password under 6 characters shows an error.</li>
                <li>Captcha control: on <a href="~/TryItLocal.aspx" runat="server">TryItLocal</a>, a correct answer shows
                    "Correct! Captcha verified." and a wrong one loads a new image.</li>
                <li>Access control: log in as a member and open <a href="~/Staff.aspx" runat="server">Staff page</a> directly; you are sent to
                    Default with an access message.</li>
                <li>Hashing and access control: on <a href="~/TryItLocal.aspx" runat="server">TryItLocal</a>, solve the captcha in section 3 and click Verify.
                    In section 5, add <span class="code-text">test_member</span> / <span class="code-text">secret1</span> (use another test_ name if taken),
                    click Show stored record, then re-enter the password and click Validate member (True).</li>
                <li>WSDL Verify: on <a href="~/TryItWsdlVerify.aspx" runat="server">WSDL Verify</a>, the WsHashService URL above shows "Valid WSDL document";
                    <span class="code-text">https://www.example.com</span> shows "Not a valid WSDL document".</li>
                <li>Cookie and session: on TryItLocal section 4, enter the same WsHashService URL and click Check and remember; the cookie value and history appear.
                    Reload from the address bar to see the URL pre-filled. Click Clear cookie and history to reset.</li>
                <li>Error handler: open <a href="NoSuchPage.aspx">a missing page</a>, return to TryItLocal, and click Refresh in section 2; Last error should show it.</li>
                <li>Staff functions: logging in as TA tests ValidateStaff and the account created by EnsureFiles. The Staff page tests AddStaff, ListMembers and ListStaff.</li>
            </ul>
        </div>

        <div class="op-section">
            <h2>Service Directory</h2>
            <table class="result-table directory-table">
                <thead>
                    <tr>
                        <th>Provider name</th>
                        <th>Component type</th>
                        <th>Operation name</th>
                        <th>Parameters and types</th>
                        <th>Return type</th>
                        <th>Function description</th>
                        <th>TryIt link</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>REST service (WsOperations)</td>
                        <td>GetWsOperations</td>
                        <td>string wsdlUrl</td>
                        <td>string[]</td>
                        <td>Lists the operations of a WSDL as display lines.</td>
                        <td><a class="tryit-link" href="~/TryItWsOperations.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>SOAP (WSDL) service (WsHashService)</td>
                        <td>WsHashOperations</td>
                        <td>string wsdlUrl</td>
                        <td>Dictionary&lt;string,string&gt;</td>
                        <td>Maps each WSDL operation to its return and parameter types.</td>
                        <td><a class="tryit-link" href="~/TryItWsHash.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>SOAP (WSDL) service (WsdlRegistry)</td>
                        <td>AddService / ListServices / GetHistory / SearchByOperation / RefreshService / RemoveService</td>
                        <td>string wsdlUrl / none / string wsdlUrl / string keyword / string wsdlUrl / string wsdlUrl</td>
                        <td>string / string[] / string[] / string[] / string / bool</td>
                        <td>Saves WSDL links with timestamped snapshots and reports operation changes.</td>
                        <td><a class="tryit-link" href="~/TryItRegistry.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>DLL class library (HashLib PasswordHasher)</td>
                        <td>GenerateSalt / HashPassword / VerifyPassword</td>
                        <td>none / string password, string salt / string password, string salt, string storedHash</td>
                        <td>string / string / bool</td>
                        <td>Creates salts and hashes and verifies passwords with PBKDF2-SHA256.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Global.asax event handlers</td>
                        <td>Application_Start / Session_Start / Session_End / Application_Error / Application_AuthenticateRequest</td>
                        <td>object sender, EventArgs e</td>
                        <td>void</td>
                        <td>Counts visits and sessions, records errors, and sets the role principal.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Local class (AccessControl.cs)</td>
                        <td>AddMember / AddStaff / EnsureFiles</td>
                        <td>string username, string password / string username, string password / none</td>
                        <td>string / string / void</td>
                        <td>Adds hashed accounts to Member.xml or Staff.xml and creates the files.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Local class (AccessControl.cs)</td>
                        <td>ValidateMember / ValidateStaff / ListMembers / ListStaff / GetMemberRecord</td>
                        <td>string username, string password / string username, string password / none / none / string username</td>
                        <td>bool / bool / string[] / string[] / string[]</td>
                        <td>Checks logins, lists usernames, and returns a member's salt and hash.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>ASPX page, Forms Security login (Login.aspx)</td>
                        <td>Log in</td>
                        <td>string username, string password, role (Member or Staff)</td>
                        <td>redirect</td>
                        <td>Checks the login and redirects to the requested or role page.</td>
                        <td><a class="tryit-link" href="~/Login.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>SOAP (WSDL) service (WsdlVerification)</td>
                        <td>verify_wsdl_url</td>
                        <td>string url</td>
                        <td>bool</td>
                        <td>Checks WSDL Url to see if it is valid</td>
                        <td><a class="tryit-link" href="~/TryItWsdlVerify.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>User control (CaptchaControl.ascx)</td>
                        <td>IsVerified</td>
                        <td>none (read-only property)</td>
                        <td>bool</td>
                        <td>True once the user has typed the captcha correctly. Other pages (such as Member sign-up) can read it.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>User control (CaptchaControl.ascx)</td>
                        <td>CodeLength</td>
                        <td>int (property, default 5)</td>
                        <td>int</td>
                        <td>Sets how many characters the captcha shows.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>Cookie (UserState class)</td>
                        <td>save_last_url / get_last_url / clear_cookie</td>
                        <td>HttpResponse response, string url / HttpRequest request / HttpResponse response</td>
                        <td>void / string / void</td>
                        <td>Saves the last WSDL URL checked in an HttpOnly cookie (30 days), reads it back to pre-fill the textbox, and deletes it.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>Session state (UserState class)</td>
                        <td>add_check / get_history / clear_history</td>
                        <td>HttpSessionState session, string url, bool isValid / HttpSessionState session / HttpSessionState session</td>
                        <td>void / List&lt;check_record&gt; / void</td>
                        <td>Keeps the last 10 WSDL checks (url, result, time) for the current session.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>ASPX page, self-registration (SignUp.aspx)</td>
                        <td>Sign Up</td>
                        <td>string username, string password, string captcha answer</td>
                        <td>redirect or error message</td>
                        <td>Registers a member after the captcha is verified.</td>
                        <td><a class="tryit-link" href="~/SignUp.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>ASPX page, members only (Member.aspx)</td>
                        <td>View account</td>
                        <td>void</td>
                        <td>page</td>
                        <td>Shows the signed-in member's username.</td>
                        <td><a class="tryit-link" href="~/Member.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>ASU Repository (public service)</td>
                        <td>SOAP (WSDL) service (ImageVerifier)</td>
                        <td>GetVerifierString / GetImage</td>
                        <td>string length / string text</td>
                        <td>string / Stream</td>
                        <td>Creates captcha text and its image.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div class="op-section">
            <h2>Application and Components Summary Table</h2>
            <p>Percentage of overall contribution: Aaron Shih 50%, Efaz Arian 50%</p>
            <table class="result-table directory-table">
                <thead>
                    <tr>
                        <th>Provider name</th>
                        <th>Page and component type</th>
                        <th>Component description</th>
                        <th>Actual resources and methods used</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Default.aspx, public ASPX page</td>
                        <td>Home page with description, test steps, directory and summary.</td>
                        <td>Site.Master, Content/Site.css, ~/ relative links</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Deployed services (WebStrar)</td>
                        <td>Base URL: <span class="code-text">http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/</span></td>
                        <td>Page0 = TryItWeb application (Default page: http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page0/Default.aspx), Page1 = RestServices, Page2 = SoapServices, Page3 = WsdlVerification service (Efaz Arian)</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>TryItWsOperations.aspx, REST service</td>
                        <td>GetWsOperations lists the operations of a WSDL.</td>
                        <td>WCF webHttp, [WebGet] JSON, WsdlParser.dll</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>TryItWsHash.aspx, SOAP (WSDL) service</td>
                        <td>WsHashOperations maps operations to return and parameter types.</td>
                        <td>WCF basicHttpBinding, Dictionary&lt;string,string&gt;, WsdlParser.dll</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>TryItRegistry.aspx, SOAP (WSDL) service</td>
                        <td>WsdlRegistry stores WSDL snapshots and reports operation changes.</td>
                        <td>WCF basicHttpBinding, XDocument, App_Data/registry.xml, WsdlParser.dll</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>TryItLocal.aspx, DLL class library</td>
                        <td>HashLib PasswordHasher hashes and verifies passwords.</td>
                        <td>RNGCryptoServiceProvider, Rfc2898DeriveBytes (PBKDF2-SHA256, 10000 iterations)</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>TryItLocal.aspx, Global.asax event handlers</td>
                        <td>Counts visits and sessions, records errors; Application_AuthenticateRequest builds the role principal.</td>
                        <td>Application.Lock/UnLock, InProc session, Server.GetLastError, GenericPrincipal</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Login.aspx, ASPX page with Forms Security login redirection</td>
                        <td>Logs in members or staff and redirects to the requested page.</td>
                        <td>Forms authentication and location rules in Web.config, FormsAuthenticationTicket</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>AccessControl.cs, access-control component</td>
                        <td>Stores members and staff with hashed passwords in XML files.</td>
                        <td>XDocument, App_Data/Member.xml and Staff.xml, HashLib PasswordHasher</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Staff.aspx, ASPX page restricted to the Staff role</td>
                        <td>Lists member and staff accounts and adds staff accounts.</td>
                        <td>BulletedList, AccessControl ListMembers / ListStaff / AddStaff</td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>TryItWsdlVerify.aspx, SOAP (WSDL) service</td>
                        <td>WsdlVerification.verify_wsdl_url returns true only if a URL serves a WSDL 1.1 or 2.0 document, and false for bad URLs, timeouts, oversized files, or non-WSDL content.</td>
                        <td>WCF basicHttpBinding, HttpWebRequest, XmlReaderSettings (DtdProcessing.Prohibit), XDocument. Deployed to WebStrar Page3.</td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>TryItLocal.aspx, user control (CaptchaControl.ascx)</td>
                        <td>Shows a captcha image and a textbox. Gets a random string and its image from the ASU ImageVerifier service, keeps the correct answer in Session on the server, and checks what the user types. Each captcha works only once.</td>
                        <td>WCF client for the ASU ImageVerifier service, Session state, data: URI image, Register directive</td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>TryItLocal.aspx, cookie and session state (UserState.cs)</td>
                        <td>A cookie remembers the last WSDL URL checked for 30 days, to pre-fill the textbox on the next visit. Session state keeps the last 10 checks of the current visit. Each check calls the WsdlVerification service.</td>
                        <td>HttpCookie (Expires, HttpOnly), HttpSessionState (InProc, 20 min timeout), WsdlVerification service client</td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>SignUp.aspx, ASPX self-registration page</td>
                        <td>Takes a username and password, requires a captcha, and creates a member.</td>
                        <td>CaptchaControl, AccessControl.AddMember, App_Data/Member.xml</td>
                    </tr>
                    <tr>
                        <td>Efaz Arian</td>
                        <td>Member.aspx, protected ASPX page</td>
                        <td>Shows account information to signed-in members.</td>
                        <td>FormsAuthentication, Web.config location rules</td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
