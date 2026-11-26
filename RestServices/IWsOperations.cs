using System.ServiceModel;
using System.ServiceModel.Web;

namespace RestServices
{
    [ServiceContract]
    public interface IWsOperations
    {
        // Returns one display string per operation of the WSDL at wsdlUrl (string), in WSDL order (string[]); bad input gives HTTP 400 with the error message as the only array item.
        [OperationContract]
        [WebGet(UriTemplate = "GetWsOperations?wsdlUrl={wsdlUrl}", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        string[] GetWsOperations(string wsdlUrl);
    }
}
