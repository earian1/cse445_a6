using System.Collections.Generic;
using System.ServiceModel;
using WebServiceExplorer.Wsdl;

namespace SoapServices
{
    public class WsHashService : IWsHashService
    {
        // Returns the operations of the WSDL file at wsdlUrl (string, http/https) as a Dictionary<string,string> of operation name to "return type, parameter types"; bad input gives a SOAP fault.
        public Dictionary<string, string> WsHashOperations(string wsdlUrl)
        {
            List<WsdlOperation> operations;
            try
            {
                operations = new WsdlParser().GetOperations(wsdlUrl);
            }
            catch (WsdlParseException ex)
            {
                throw new FaultException(ex.Message);
            }

            var table = new Dictionary<string, string>();
            foreach (WsdlOperation operation in operations)
            {
                string key = operation.Name;
                int copy = 2;
                while (table.ContainsKey(key))
                {
                    key = operation.Name + " (" + copy + ")";
                    copy++;
                }
                table.Add(key, operation.ToHashValue());
            }

            return table;
        }
    }
}
