using System.Collections.Generic;
using System.ServiceModel;

namespace SoapServices
{
    [ServiceContract]
    public interface IWsHashService
    {
        // Returns the operations of the WSDL file at wsdlUrl (string, http/https) as a Dictionary<string,string> of operation name to "return type, parameter types"; bad input gives a SOAP fault.
        [OperationContract]
        Dictionary<string, string> WsHashOperations(string wsdlUrl);
    }
}
