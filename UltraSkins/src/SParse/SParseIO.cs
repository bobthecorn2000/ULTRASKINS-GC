using BatonPassLogger;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;


namespace UltraSkins.Configuration
{

    class InternalConfigLoader
    {
        //Sparse Internal Config getter. returns null if there is an error
        public static SParseSettingsSource GetSParseSettingsSource()
        {
            BatonPass.Info("Loading Ultraskins Internal Config...");
            try
            {
                string rawData = LoadIntegratedUSGCToRaw();
                SParseSettingsSource SPSS = JsonConvert.DeserializeObject<SParseSettingsSource>(rawData);
                return SPSS;
            }
            catch (Exception ex)
            {
                BatonPass.Fatal(ex.Message);
                BatonPass.Fatal(ex.ToString());
                return null;
            }

        }

        private static string LoadIntegratedUSGCToRaw()
        {
            //eventually its probably best to split this into multiple classes. but for now its just one
            
            Assembly asm = Assembly.GetExecutingAssembly();
            using var resStream = asm.GetManifestResourceStream(USC.BASECONFIGDATA);
            if (resStream == null)
            {
                string message = "Internal Config information is missing. Ultraskins may have undefined behavior. Reinstalling the mod may fix this issue. CODE - \"SPARSE-INTEGRATED_SETTINGS_STREAM_NOT_FOUND\"";
                
                throw new FileNotFoundException(message);
            }
            using StreamReader reader = new StreamReader(resStream);
            string rawConfig = reader.ReadToEnd();
            if (rawConfig == "")
            {
                string message = "Internal Config information is empty. Ultraskins may have undefined behavior. Reinstalling the mod may fix this issue. CODE - \"SPARSE-INTEGRATED_SETTINGS_STREAM_EMPTY\"";
                
                throw new Exception(message);
            }
            return rawConfig;
        }

    }



    public class SParseUserConfig
    {
        public static void Save()
        {
            string confPath = Path.Combine(ProfileService.Instance.SaveDataDirectory, USC.SETTINGSFILE);

        }

        public static SparseUserSettingsFile Load()
        {
            string confPath = Path.Combine(ProfileService.Instance.SaveDataDirectory, USC.SETTINGSFILE);
            try
            {
                if (!File.Exists(confPath))
                {
                    BatonPass.Debug("Attempted to load User Overrides but they dont exist. Using Defaults");
                    return MakeEmptyObject();
                }
                using StreamReader reader = new StreamReader(confPath);
                string rawConfig = reader.ReadToEnd();
                SparseUserSettingsFile susf = JsonConvert.DeserializeObject<SparseUserSettingsFile>(rawConfig);
                //i probably dont need to validate this first RIGHTTTTTTTTTTTT
                //what could possibly go wrong
                return susf;
            }
            catch (JsonReaderException JExcept)
            {
                BatonPass.Error(JExcept.Message + " CODE-\"SPARSEIO-SUSF-LOAD-EX\"");
                BatonPass.Error("")
                BatonPass.Error(ex.StackTrace);
            }
            catch (Exception ex)
            {
                
                BatonPass.Error(ex.Message + " CODE-\"SPARSEIO-SUSF-LOAD-EX\"");
                BatonPass.Error(ex.StackTrace);
                return MakeEmptyObject();
            }
        }

        private static SparseUserSettingsFile MakeEmptyObject()
        {
            SparseUserSettingsFile SuSF = new SparseUserSettingsFile();
            SuSF.Version = USC.SParceVersion;
            SuSF.UserOverrides = new Dictionary<string, object>();
            return SuSF;
        }

        private static bool Validate(SparseUserSettingsFile susf)
        {
            bool GoodVersion = ValVersion(susf);
            bool GoodData = ValData(susf);

            //HACKY FIX DO NOT LEAVE IN.
            return true;
        }

        private static bool ValVersion(SparseUserSettingsFile susf)
        {
            if (susf.Version == USC.SParceVersion)
            {
                return true;
            }
            else
            {
                BatonPass.Warn($"UserConfig uses a different version then the current version of ultraskins, {susf.Version}:{USC.SParceVersion}");
                return false;
            }
        }
        private static bool ValData(SparseUserSettingsFile susf)
        {
            //susf.UserOverrides.

            //FIX THIS OMG
            return true;
        }

    }





    public class SParseWidgetHandler : JsonConverter<Widget>
    {

         

        public override bool CanWrite => false;

        public override Widget ReadJson(JsonReader reader, Type objectType, Widget existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            try
            {
                if (reader.TokenType == JsonToken.Null)
                {
                    return null;
                }

                JObject jobject = JObject.Load(reader);

                if (!jobject.TryGetValue(nameof(Widget.WidgetType), StringComparison.OrdinalIgnoreCase, out JToken typeToken))
                {
                    throw new JsonSerializationException("Sparse tried to parse a Widget but could not find its WidgetType field, CODE - \"SPARSEIO-WIDGETHANDLE-READ-TYPE_NOT_FOUND\"");
                }

                WidgetType wt = typeToken.ToObject<WidgetType>(serializer);
                Widget widget = wt switch
                {
                    WidgetType.Bool or WidgetType.Int or WidgetType.Float or WidgetType.String or WidgetType.Action => new Widget(),
                    WidgetType.Slider or WidgetType.Vector3 or WidgetType.Vector4 => new SliderWidget(),
                    WidgetType.DropDown => new DropWidget(),
                    _ => throw new JsonSerializationException($"Sparse tried to parse a Widget but its type wasnt valid CODE - \"SPARSEIO-WIDGETHANDLE-READ-TYPE_INVALID\"")

                };
                return widget;
                
            }
            catch(Exception ex)
            {
                BatonPass.Error(ex.Message);
                BatonPass.Error(ex.StackTrace);
                return null;
            }


            
        }

        public override void WriteJson(JsonWriter writer, Widget value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Sparse Writer is intended for internal tooling only and generally should not be used for interactions done by the player
    /// </summary>
    public class SParseWriter
    {
        
    }
}
