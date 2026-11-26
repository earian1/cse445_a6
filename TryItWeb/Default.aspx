<%@ Page Title="Web Service Explorer" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="TryItWeb.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="home-page">
        <div class="home-banner">
            <h1>Web Service Explorer</h1>
            <p>Track any WSDL service: preview its operations, save snapshots, and see what changed.</p>
        </div>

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
                        <td>Returns one display line per operation of a WSDL.</td>
                        <td><a class="tryit-link" href="~/TryItWsOperations.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>SOAP (WSDL) service (WsHashOperations)</td>
                        <td>WsHashOperations</td>
                        <td>string wsdlUrl</td>
                        <td>Dictionary&lt;string,string&gt;</td>
                        <td>Maps each operation name to "return type, parameter types".</td>
                        <td><a class="tryit-link" href="~/TryItWsHash.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>SOAP (WSDL) service (WsdlRegistry)</td>
                        <td>AddService</td>
                        <td>string wsdlUrl</td>
                        <td>string</td>
                        <td>Saves a WSDL link with its first timestamped snapshot in the XML registry file.</td>
                        <td><a class="tryit-link" href="~/TryItRegistry.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>SOAP (WSDL) service (WsdlRegistry)</td>
                        <td>ListServices</td>
                        <td>none</td>
                        <td>string[]</td>
                        <td>Lists every WSDL link saved in the XML registry file.</td>
                        <td><a class="tryit-link" href="~/TryItRegistry.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>SOAP (WSDL) service (WsdlRegistry)</td>
                        <td>GetHistory</td>
                        <td>string wsdlUrl</td>
                        <td>string[]</td>
                        <td>Returns the timestamped snapshots of a saved WSDL and the changes in each.</td>
                        <td><a class="tryit-link" href="~/TryItRegistry.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>SOAP (WSDL) service (WsdlRegistry)</td>
                        <td>SearchByOperation</td>
                        <td>string keyword</td>
                        <td>string[]</td>
                        <td>Finds saved WSDLs that have an operation matching the keyword.</td>
                        <td><a class="tryit-link" href="~/TryItRegistry.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>SOAP (WSDL) service (WsdlRegistry)</td>
                        <td>RefreshService</td>
                        <td>string wsdlUrl</td>
                        <td>string</td>
                        <td>Re-reads a saved WSDL, stores a new snapshot, and reports added, removed, or changed operations.</td>
                        <td><a class="tryit-link" href="~/TryItRegistry.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>SOAP (WSDL) service (WsdlRegistry)</td>
                        <td>RemoveService</td>
                        <td>string wsdlUrl</td>
                        <td>bool</td>
                        <td>Deletes a saved WSDL and its snapshots from the XML registry file; returns false if it was not found.</td>
                        <td><a class="tryit-link" href="~/TryItRegistry.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>DLL class library (HashLib PasswordHasher)</td>
                        <td>GenerateSalt</td>
                        <td>none</td>
                        <td>string</td>
                        <td>Creates a random 16-byte salt and returns it as Base64.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>DLL class library (HashLib PasswordHasher)</td>
                        <td>HashPassword</td>
                        <td>string password, string salt</td>
                        <td>string</td>
                        <td>Hashes a password with PBKDF2-SHA256 and returns the hash as Base64.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>DLL class library (HashLib PasswordHasher)</td>
                        <td>VerifyPassword</td>
                        <td>string password, string salt, string storedHash</td>
                        <td>bool</td>
                        <td>Checks a password against a stored hash in constant time.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Global.asax event handler</td>
                        <td>Application_Start</td>
                        <td>object sender, EventArgs e</td>
                        <td>void</td>
                        <td>Records the start time and sets the visit and active-session counters to 0.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Global.asax event handler</td>
                        <td>Session_Start</td>
                        <td>object sender, EventArgs e</td>
                        <td>void</td>
                        <td>Counts a visit and adds one active session.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Global.asax event handler</td>
                        <td>Session_End</td>
                        <td>object sender, EventArgs e</td>
                        <td>void</td>
                        <td>Removes one active session when a session ends.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Global.asax event handler</td>
                        <td>Application_Error</td>
                        <td>object sender, EventArgs e</td>
                        <td>void</td>
                        <td>Records the last unhandled error.</td>
                        <td><a class="tryit-link" href="~/TryItLocal.aspx" runat="server">TryIt</a></td>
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
                        <td>Home page with the app description, test inputs, Service Directory, and this summary table.</td>
                        <td>Site.Master, Content/Site.css, ~/ relative links</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>Deployed services (WebStrar)</td>
                        <td>Base URL: <span class="code-text">http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/</span></td>
                        <td>Page1 = RestServices, Page2 = SoapServices</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>TryItWsOperations.aspx, REST service</td>
                        <td>WsOperations.GetWsOperations lists the operations of a WSDL as display lines.</td>
                        <td>WCF webHttp endpoint, [WebGet] with JSON response, WsdlParser.dll (HttpWebRequest, XDocument)</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>TryItWsHash.aspx, SOAP (WSDL) service</td>
                        <td>WsHashOperations returns a dictionary of operation name to "return type, parameter types".</td>
                        <td>WCF basicHttpBinding, Dictionary&lt;string,string&gt;, WsdlParser.dll</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>TryItRegistry.aspx, SOAP (WSDL) service</td>
                        <td>WsdlRegistry (AddService, ListServices, GetHistory, SearchByOperation, RefreshService, RemoveService) saves WSDL links with timestamped snapshots and reports added, removed, or changed operations.</td>
                        <td>WCF basicHttpBinding, XDocument, App_Data/registry.xml, WsdlParser.dll, FaultException</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>TryItLocal.aspx, DLL class library</td>
                        <td>HashLib PasswordHasher (GenerateSalt, HashPassword, VerifyPassword) hashes and verifies passwords.</td>
                        <td>RNGCryptoServiceProvider, Rfc2898DeriveBytes (PBKDF2-SHA256, 10000 iterations), Convert.ToBase64String</td>
                    </tr>
                    <tr>
                        <td>Aaron Shih</td>
                        <td>TryItLocal.aspx, Global.asax event handlers</td>
                        <td>Application_Start, Session_Start, Session_End, Application_Error count visits and active sessions and record the last error.</td>
                        <td>HttpApplicationState (Application.Lock/UnLock), InProc session state, Server.GetLastError</td>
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
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
