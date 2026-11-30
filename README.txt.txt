How to run
1. Open WebServiceExplorer\WebServiceExplorer.slnx in Visual Studio.
2. Build > Rebuild Solution.
3. Right-click TryItWeb > Set as Startup Project.
4. Press Ctrl+F5. The Default page opens at https://localhost:44319/ (accept the local
   IIS Express certificate if asked). 
 
Deployed services (WebStrar site 83)
- Link to Deployed Site:
  https://webstrarportal.fulton.asu.edu/sites/website83/Page0/Default.aspx
- Service 9, REST (WsOperations):
  http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page1/WsOperations.svc/GetWsOperations?wsdlUrl=...
- Service 10, SOAP (WsHashService) and the registry (WsdlRegistry):
  http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page2/WsHashService.svc?wsdl
  http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page2/WsdlRegistry.svc?wsdl
 
Pages (TryItWeb)
- Default.aspx: intro, how to test, Service Directory, Application and Components Summary Table
- TryItWsOperations.aspx, TryItWsHash.aspx, TryItRegistry.aspx: TryIt pages for the three services
- TryItLocal.aspx: TryIt page for the HashLib DLL and the Global.asax handlers
- Member.aspx, Staff.aspx: placeholders for Assignment 6
 
Projects
- WsdlParser  class library shared by the services
- HashLib     DLL class library (password hashing)
- SoapServices WsHashService and WsdlRegistry (SOAP)
- RestServices WsOperations (REST)
- TryItWeb    ASP.NET Web Forms application (.NET Framework)
