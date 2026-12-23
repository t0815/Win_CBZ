using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        
        public T GetDefaultRomajiEditorConfig<T>() where T : RomajiEditorConfig, new()
        {
            return new T()
            {
                Label = "Default",
                Url = "https://www.google.com/search",
                Method = RomajiEditorConfig.MethodGet,
                Parameter = "q={0}",
                Description = "Default Google Search",
                ContentType = "text/html",
                HtmlElementSelector = "#search .g .rc .r a",
                IsHTML = true
            };
        }

        public T GetEditorConfig<T>(String[] xml) 
        {
            T config = new T();

            switch (typeof(T))
            {
                case Type t when t == typeof(RomajiEditorConfig):
                    return (T)(object)GetDefaultRomajiEditorConfig<RomajiEditorConfig>();
            
                default:
                    throw new ApplicationException($"Error! ConfigObjectHelper.GetEditorConfig() - Type '{typeof(T).Name}' not supported!", false);
            }

         
        }

        public String[] ConfigToXml<T>(T config)
        {
                        
        }
    }
}
