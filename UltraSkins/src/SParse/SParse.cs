using BatonPassLogger;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UltraSkins.Utils;
using System.Reflection;
using System.Resources;
using BatonPassLogger.EX;

namespace UltraSkins.Configuration
{
    //SParse is loosly based off of the base games preference system
    public class SParse
    {
        public static SParse Instance;

        private Dictionary<string, object> UserSettings;
        private Dictionary<string, object> DefaultSettings;

        private Dictionary<string, object> Staging;

        private SParseSettingsSource SPSS;

        public static ServiceStartPackage StartService(SParse SelfObject)
        {
            //Early return if sparce already exists
            if (Instance != null)
            {
                BatonPass.Warn("SParse has already started and cannot be started again!");
                return new ServiceStartPackage(false, "SParse has already started and cannot be started again");
            }

            SelfObject.SPSS = InternalConfigLoader.GetSParseSettingsSource();
            BatonPass.Info("Building Config Database...");
            SelfObject.DefaultSettings = ConvertSPSStoDefaults(SelfObject.SPSS);
            Instance = SelfObject;
            return new ServiceStartPackage(true, "SParse was started Correctly");
        }

        
        private static Dictionary<string,object> ConvertSPSStoDefaults(SParseSettingsSource spSetSource)
        {
            List<Page> pages = spSetSource.Pages;
            Dictionary<string, object> DataBase = new Dictionary<string, object>();
            foreach (Page page in pages)
            {
                BatonPass.Debug($"Found Page:{page.PageID}. Processing Catagories...");
                foreach (Category cat in page.Catagories)
                {
                    BatonPass.Debug($"Found Catagory:{cat.Label}. Processing Widgets...");
                    foreach (Widget widget in cat.Widgets)
                    {
                        BatonPass.Debug($"Got:{widget.ID}.");
                        if (!DataBase.ContainsKey(widget.ID))
                        {
                            DataBase.Add(widget.ID, widget.DefaultValue);
                        }
                        else
                        {
                            BatonPass.Warn($"The Key {widget.ID} already exists in the database. Skipping...");
                        }
                        
                        
                    }
                }
            }
            return DataBase;
        }


        public static SParseSettingsSource RequestSPSS()
        {
            if (Instance == null)
            {
                BatonPass.Error("Cannot build settings menu. Sparse service doesnt exist");
                throw new BPServiceNotStarted("Sparse", "Cannot build settings menu. Sparse service doesnt exist");
            }
            return Instance.SPSS;
        }



        public static T GetValueAs<T>(string key)
        {
            try
            {
                if (Instance.UserSettings.TryGetValue(key, out object value))
                {
                    return (T)value;
                }
                if (Instance.DefaultSettings.TryGetValue(key, out object Defaultvalue))
                {
                    return (T)Defaultvalue;
                }
                BatonPass.Warn($"Setting {key} does not exist, using default for primitive type");
                return (T)default;


            } catch (Exception ex)
            {
                BatonPass.Error($"Attempted to get {key} but failed, using default for primitive type");
                BatonPass.Error(ex.Message);
                BatonPass.Error(ex.StackTrace);
                return (T)default;
            }
        }


        public static void InitializeStaging()
        {
            Instance.Staging = new Dictionary<string, object>();
            BatonPass.Debug("Staging Cache was Initialized");
        }



        /// <summary>
        /// Sets Staging to a Null value.
        /// </summary>
        public static void PurgeStaging()
        {
            //im not entirely sure why we need this but im sure someone will do something useful with it
            Instance.Staging = null;
        }


        /// <summary>
        /// Set a value in the staging area
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void StageSetValue(string key, object value)
        {
            Instance.Staging[key] = value;
        }


        /// <summary>
        /// commits current staging to the active user settings
        /// </summary>
        public static void Commit()
        {
            if (Instance.Staging == null)
            {
                BatonPass.Debug("Staging is null. nothing was committed");
                return;
            }
        }


        /// <summary>
        /// writes the users settings to the user settings file
        /// </summary>
        public static void Push()
        {

        }


        /// <summary>
        /// gets the current file and pulls it to the user settings
        /// </summary>
        public static void Pull()
        {

        }

        /// <summary>
        /// pulls the full user settings file into the staging dictionary. 
        /// THIS OVERRIDES AND CURRENT STAGED CHANGES WILL BE LOST
        /// </summary>
        public static void PullToStaging()
        {

        }


        /// <summary>
        /// This exists but probably isnt recommended to use over the staging system
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="PushImmediate"></param>
        public static void CommitImmediate(string key,object value,bool PushImmediate = false)
        {
            Instance.UserSettings[key] = value;

            if (PushImmediate)
            {
                //TODO write code to actually save to file
            }

        }





    }






    [Obsolete("I dont know why this is here. please ignore it")]
    class SettingEntry
    {
        [JsonProperty("ID")]
        public string ID { get; set; }

        [JsonProperty("Label")]
        public string Label { get; set; }

        [JsonProperty("Type")]
        public string Type { get; set; }

        [JsonProperty("Disclaimer")]
        public string Disclaimer { get; set; }

        [JsonProperty("Default", Required = Required.Default)]
        public object Default { get; set; }

        [JsonProperty("Options", Required = Required.Default)]
        public List<string> Options { get; set; }





    }




    [Obsolete("I dont know why this is here. please ignore it")]
    public class SavedSetting
    {
        [JsonProperty("ID")]
        public string ID { get; set; }

        // One of these two will be populated depending on the setting type
        [JsonProperty("SavedValue", Required = Required.Default)]
        public object SavedValue { get; set; }



    }

    [Obsolete("I dont know why this is here. please ignore it")]
    public class UserData
    {
        [JsonProperty("Version")]
        public int Version;
        [JsonProperty("Settings")]
        public Dictionary<string,object> savedSettings;
    }
}
