using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.ServiceModel.Web;
using WebServiceExplorer.Wsdl;

namespace RestServices
{
    public class WsOperationsService : IWsOperations
    {
        // Returns one display string per operation of the WSDL at wsdlUrl (string), in WSDL order (string[]); bad input gives HTTP 400 with the error message as the only array item.
        public string[] GetWsOperations(string wsdlUrl)
        {
            List<WsdlOperation> operations;
            try
            {
                operations = new WsdlParser().GetOperations(wsdlUrl);
            }
            catch (WsdlParseException ex)
            {
                WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.BadRequest;
                return new[] { ex.Message };
            }

            return operations.Select(o => o.ToDisplayString()).ToArray();
        }
    }
}
