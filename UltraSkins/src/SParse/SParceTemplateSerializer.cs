#if DEBUG

using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text;
using UltraSkins;
using System.IO;
using BatonPassLogger;


namespace UltraSkins.Configuration.Debug
{
    internal class SparseTemplateSerializer
    {
        public string GenerateTemplate(bool outputToFile = false)
        {
            BatonPass.Info("Generating Template...");

            Category General = new Category();
            BatonPass.Debug("Created General Catagory Object");

            List<Category> catagories = new List<Category>();
            BatonPass.Debug("Created Catagory List");

            General.Label = "General";
            BatonPass.Debug("General Label Named");

            Widget v1Color = new Widget();
            BatonPass.Debug("Widget Object Created");
            v1Color.ID = "V1Color";
            v1Color.WidgetType = WidgetType.Bool;
            v1Color.DefaultValue = true;
            v1Color.Disclaimer = "Requires Restart";
            BatonPass.Debug("Params set");

            SParseSettingsSource sss = new SParseSettingsSource();
            BatonPass.Debug("SSS created");
            sss.Header = "UltraSkins";
            sss.Version = USC.SParceVersion;
            BatonPass.Debug("Params set");
            General.Widgets = new List<Widget>(); 
            General.Widgets.Add(v1Color);
            BatonPass.Debug("widget added to catagory");
            catagories.Add(General);
            BatonPass.Debug("catagory added to list");
            Page genPage = new Page();
            BatonPass.Debug("Page Created");
            genPage.PageID = "General";
            genPage.Label = "General";
            genPage.Catagories = catagories;
            BatonPass.Debug("Params set");
            sss.Pages = new List<Page>();
            sss.Pages.Add(genPage);
            BatonPass.Debug("Page added to SSS");
            BatonPass.Info("Serializing...");
            string sparseJson = JsonConvert.SerializeObject(sss);
            BatonPass.Success("Done");
            BatonPass.Success(sparseJson);
            return sparseJson;
        }
    }
}
#endif