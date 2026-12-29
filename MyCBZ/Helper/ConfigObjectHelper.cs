using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Win_CBZ.Data;

namespace Win_CBZ.Helper
{
    internal class ConfigObjectHelper
    {

        private static ConfigObjectHelper instance;


        public static ConfigObjectHelper GetInstance()
        {
            instance ??= new ConfigObjectHelper();
            
            return instance;
        }

        private ConfigObjectHelper()
        {
        }

        public List<RomajiEditorConfig> GetDefaultRomajiEditorConfigs()
        {
            return new List<RomajiEditorConfig>  
            {
                new RomajiEditorConfig()
                {
                    Label = "romajidesu.com",
                    Url = "https://www.romajidesu.com/romaji_kana",
                    Method = RomajiEditorConfig.MethodGet,
                    Parameter = "text={0}",
                    Description = Properties.Lang.Strings.RomajiServiceDefaultDescription,
                    ContentType = "text/html",
                    HtmlElementSelector = "#main-content .page-read dl div:nth-child(3) dd span",
                },
                new RomajiEditorConfig()
                {
                    Label = "<Custom>",
                    Url = "",
                    Method = RomajiEditorConfig.MethodPost,
                    Parameter = "q={0}",
                    Description = Properties.Lang.Strings.RomajiServiceCustomDescription,
                    ContentType = "application/json",
                    HtmlElementSelector = "romaji",
                }
            };
        }

        public T GetDefaultRomajiEditorConfig<T>() where T : RomajiEditorConfig, new()
        {
            return new T()
            {
                Label = "romajidesu.com",
                Url = "https://www.romajidesu.com/romaji_kana",
                Method = RomajiEditorConfig.MethodGet,
                Parameter = "text={0}",
                Description = Properties.Lang.Strings.RomajiServiceDefaultDescription,
                ContentType = "text/html",
                HtmlElementSelector = "#main-content .page-read dl div:nth-child(3) dd span",
            };
        }

        public T GetEditorConfig<T>(String[] xml) where T : new()
        {
            if (xml == null || xml.Length == 0)
            {
                return GetDefaultConfig<T>();
            }

            string xmlContent = string.Join(Environment.NewLine, xml);

            if (string.IsNullOrWhiteSpace(xmlContent))
            {
                return GetDefaultConfig<T>();
            }

            try
            {
                var serializer = new XmlSerializer(typeof(T));
                using var reader = new StringReader(xmlContent);
                return (T)serializer.Deserialize(reader);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(string.Format(Properties.Lang.Strings.ErrorConfigDeserialize, typeof(T).Name, ex.Message), false);
            }
        }

        public String[] ConfigToXml<T>(T config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            var serializer = new XmlSerializer(typeof(T));
            var settings = new XmlWriterSettings
            {
                Indent = true,
                OmitXmlDeclaration = false,
                Encoding = Encoding.UTF8
            };

            using var stringWriter = new StringWriter();
            using (var xmlWriter = XmlWriter.Create(stringWriter, settings))
            {
                serializer.Serialize(xmlWriter, config);
            }

            return stringWriter.ToString().Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        }

        private T GetDefaultConfig<T>() where T : new()
        {
            switch (typeof(T))
            {
                case Type t when t == typeof(RomajiEditorConfig):
                    return (T)(object)GetDefaultRomajiEditorConfig<RomajiEditorConfig>();

                default:
                    throw new ApplicationException(string.Format(Properties.Lang.Strings.ErrorConfigTypeNotSupported, typeof(T).Name), false);
            }
        }
    }
}
