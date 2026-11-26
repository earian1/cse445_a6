using System.Collections.Generic;
using System.Linq;

namespace WebServiceExplorer.Wsdl
{
    public class WsdlParameter
    {
        public string Name { get; set; }
        public string Type { get; set; }
    }

    public class WsdlOperation
    {
        public string Name { get; set; }
        public string ReturnType { get; set; }
        public List<WsdlParameter> Parameters { get; set; }

        // Creates an operation with an empty parameter list, no parameters, returns the new WsdlOperation.
        public WsdlOperation()
        {
            Parameters = new List<WsdlParameter>();
        }

        // Returns the one-line signature such as "string GetData(int)", no parameters (string).
        public string ToDisplayString()
        {
            return ReturnType + " " + Name + "(" + string.Join(", ", Parameters.Select(p => p.Type)) + ")";
        }

        // Returns the return type followed by the parameter types such as "string, int", no parameters (string).
        public string ToHashValue()
        {
            return string.Join(", ", new[] { ReturnType }.Concat(Parameters.Select(p => p.Type)));
        }
    }
}
