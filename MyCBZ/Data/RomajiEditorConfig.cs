using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Win_CBZ.Data
{
    [Serializable]
    [XmlRoot("RomajiEditorConfig")]
    public class RomajiEditorConfig
    {
        public const string MethodGet = "GET";

        public const string MethodPost = "POST";

        public const string AuthorizationHeaderBearer = "Bearer";

        public const string AuthorizationHeaderBasic = "Basic";

        public const string AuthorizationHeaderCustom = "Custom";

        public string Label { get; set; }

        public string Url { get; set; }

        public string Method { get; set; } = MethodGet;

        public string Parameter { get; set; }

        public string Description { get; set; }

        public string ContentType { get; set; }

        public string HtmlElementSelector { get; set; }

        public string AccessToken { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public bool AuthorizationRequired { get; set; }

        public string AuthorizationType { get; set; } = AuthorizationHeaderBearer;

        public List<string> TrimContent { get; set; } = new List<string>();

        public string AuthorizationHeaderKey { get; set; } = "Authorization";

        public override string ToString()
        {
            return Label;
        }
    }
}
