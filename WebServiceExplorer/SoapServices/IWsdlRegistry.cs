using System.ServiceModel;

namespace SoapServices
{
    [ServiceContract]
    public interface IWsdlRegistry
    {
        // Parses wsdlUrl (string), stores its first snapshot and returns a confirmation message (string); says to use RefreshService if already saved.
        [OperationContract]
        string AddService(string wsdlUrl);

        // Returns the WSDL addresses of every saved service (string[]).
        [OperationContract]
        string[] ListServices();

        // Returns one line per saved snapshot of wsdlUrl (string) with its timestamp, operation count and changes versus the previous snapshot (string[]).
        [OperationContract]
        string[] GetHistory(string wsdlUrl);

        // Returns "wsdlUrl -> signature" for every operation in each service's latest snapshot whose name contains keyword (string), case-insensitive (string[]).
        [OperationContract]
        string[] SearchByOperation(string keyword);

        // Re-parses wsdlUrl (string), compares it to the latest snapshot and returns an Added/Removed/Changed report (string); appends a snapshot unless there were no changes.
        [OperationContract]
        string RefreshService(string wsdlUrl);

        // Removes the saved service at wsdlUrl (string) and returns true if it was found, false otherwise (bool).
        [OperationContract]
        bool RemoveService(string wsdlUrl);
    }
}
