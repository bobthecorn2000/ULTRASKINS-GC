using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace UltraSkins.Configuration
{

    public class SparseUserSettingsFile
    {
        public string Version;
        public Dictionary<string,object> UserOverrides;
    }


    public class SParseSettingsSource
    {
        public string Version;
        public string Header;

        public List<Page> Pages;


    }


    public class SParseObject
    {
        [JsonProperty(Order = -2)]
        public string Label;
    }

   

    public  class Page : SParseObject
    {
        public string PageID;
        public List<Category> Catagories;

    }

    public class Category : SParseObject
    {
        
        bool IsDisablable { get; set; }
        bool DisabledByDefault { get; set; }

        public string SubLabel { get; set; }
        public string Decor { get; set; }
        public List<Widget> Widgets { get; set; }
    }


    [JsonConverter(typeof(SParseWidgetHandler))]
    public class Widget : SParseObject
    {
        
        public WidgetType WidgetType { get; set; }
        public string ID { get; set; }
        public string Disclaimer { get; set; }
        public bool NoResetButton { get; set; }
        public object DefaultValue { get; set; }


        public Type GetStoredDataType()
        {
            return DefaultValue.GetType();
        }
    }

    public class DropWidget : Widget
    {
        public List<string> Options { get; set; }
    }

    public class SliderWidget : Widget
    {
        public int MinValue { get; set; }
        public int MaxValue { get; set; }

        public int Step { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum WidgetType
    {
        Bool,
        Int,
        Float,
        Slider,
        DropDown,
        String,
        Vector3,
        Vector4,
        Action,


    }

}
