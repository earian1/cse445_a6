using System;

namespace TryItWeb
{
    public static class InputCheck
    {
        // Returns an error message if wsdlUrl (string) is not a full http/https URL, or null if it is usable (string).
        public static string UrlError(string wsdlUrl)
        {
            if (string.IsNullOrWhiteSpace(wsdlUrl))
                return "The WSDL address is empty.";

            Uri uri;
            if (!Uri.TryCreate(wsdlUrl.Trim(), UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                return "The WSDL address must be a full http:// or https:// URL, for example http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page2/WsHashService.svc?wsdl";

            return null;
        }

        // Returns an error message if keyword (string) is empty, or null if it is usable (string).
        public static string KeywordError(string keyword)
        {
            return string.IsNullOrWhiteSpace(keyword) ? "The search keyword is empty." : null;
        }
    }
}
