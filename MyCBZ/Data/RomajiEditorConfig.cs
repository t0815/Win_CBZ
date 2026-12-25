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

        public string Label { get; set; }

        public string Url { get; set; }

        public string Method { get; set; } = MethodGet;

        public string Parameter { get; set; }

        public string Description { get; set; }

        public string ContentType { get; set; }

        public string HtmlElementSelector { get; set; }

        public bool IsHTML { get; set; }

        public bool AuthorizationRequired { get; set; }

        public string AuthorizationHeader { get; set; }

        public override string ToString()
        {
            return Label;
        }
    }
}
