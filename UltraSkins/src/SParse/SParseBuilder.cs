using BatonPassLogger;
using BepInEx;
using Newtonsoft.Json;
using SettingsMenu.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UltraSkins.Configuration
{
    public class SParseMenu : MonoBehaviour
    {
        GameObject container;

        
        List<GameObject> pageObjects;

        GameObject NavRail;



        //currently hardcoded
        GameObject GeneralButton;

        GameObject GeneralPage;


        void Start()
        {
            Init();
        }
        


        private void Init()
        {
            SParseSettingsSource SPSS = SParse.RequestSPSS();
            List<Page> pages = SPSS.Pages;
            Dictionary<string, object> DataBase = new Dictionary<string, object>();
            foreach (Page page in pages)
            {
                //eventually this will contain code for the dynamically generated pages
                //right now there is only a general one. so its just hardcoded

                BatonPass.Debug($"Found Page:{page.PageID}. this does nothing right now and can be ignored");
                if (page.PageID == "General")
                {
                    SParsePageBuilder pagebuilder = GeneralPage.GetComponent<SParsePageBuilder>();
                    pagebuilder.Build(page);
                }
            }
        }

    }


    public class SParsePageBuilder : MonoBehaviour
    {
        SParseWidgetCollection SWC;
        public void Build(Page page)
        {
            foreach (Category cat in page.Catagories)
            {
                BatonPass.Debug($"Found Catagory:{cat.Label}. Processing Widgets...");
                SParseCategoryBuilder CatObject = GameObject.Instantiate(SWC.sparseCatagoryPrefab, this.transform);
                CatObject.SetText(cat);
                foreach (Widget widget in cat.Widgets)
                {
                    BatonPass.Debug($"Got:{widget.ID}.");
                    


                }
            }
        }
    }

    public class SParseCategoryBuilder : MonoBehaviour
    {
        public TextMeshProUGUI textbox;
        public void SetText(Category cat)
        {
            
            string decor;
            string Title;
            //string SubTitle;

            if (cat.Decor == null)
            {
                decor = "--";
            }
            else
            {
                decor = cat.Decor;
            }

            if (cat.Label == null)
            {
                Title = "{CATEGORY}";
            }
            else
            {
                Title = cat.Label;
            }
            // dude why is ultrakills built in way of doing this so jank. what do they have against multiple textboxs
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append($"{decor} {Title} {decor}");
            if (!string.IsNullOrEmpty(cat.SubLabel))
            {
                stringBuilder.Append("\n<size=16>");
                stringBuilder.Append(cat.SubLabel);
                stringBuilder.Append("</size>");
            }

            textbox.text = stringBuilder.ToString();
            


        }


    }
    public class SParseBlockBuilder : MonoBehaviour
    {
        TextMeshProUGUI SettingName;
        TextMeshProUGUI SettingDisclaimer;

        public void MakeBlock(Widget widget)
        {
            if (!string.IsNullOrEmpty(widget.Label))
            {
                SettingName.text = widget.Label;
            }
            if (!string.IsNullOrEmpty(widget.Disclaimer))
            {
                SettingDisclaimer.text = widget.Disclaimer;
            }
            else
            {
                SettingDisclaimer.text = "";
            }

            // gross branch thing

            switch (widget.WidgetType)
            {
                case WidgetType.Bool:
                    SetupCheckBox(widget);
                    break;
                case WidgetType.Int:
                case WidgetType.Float:
                case WidgetType.String:
                    SetupInputBox(widget);
                    break;
                case WidgetType.Vector3:
                case WidgetType.Vector4:
                    BatonPass.Warn($"Vectors are not supported by sparse GUI yet. {widget.ID} will not be configurable via the menu");
                    break;
                case WidgetType.Action:
                    BatonPass.Warn($"Actions are not supported by sparse GUI yet. {widget.ID} will not be clickable via the menu");
                    break;
                case WidgetType.Slider:
                    SetupSliderBox((SliderWidget)widget);
                    break;
                case WidgetType.DropDown:
                    SetupDropDownBox((DropWidget)widget);
                    break;
            }



        }



        private void SetupCheckBox(Widget BoolWidget)
        {

        }
        private void SetupInputBox(Widget InputWidget)
        {
            
        }
        private void SetupSliderBox(SliderWidget SlideWidget)
        {

        }
        private void SetupDropDownBox(DropWidget DropDownWidget)
        {

        }

    }

    public abstract class SParseBuilder : MonoBehaviour
    {
        protected bool configured = false;

        void OnEnable()
        {
            if (configured)
            {
                Sync();
            }

        }

        public virtual void Sync()
        {
            BatonPass.Warn($"SparseBuilder Sync was called but there was nothing to sync");


        }

        public virtual void Stage()
        {
            BatonPass.Warn($"SparseBuilder stage was called but there was nothing to stage");


        }


    }

    public class SParseInput : SParseBuilder
    {

        Widget widget;
        public TMP_InputField input;

        Type CommitType;

        void Awake()
        {
            input.onEndEdit.AddListener((text) => Stage());
        }

        void OnDestroy()
        {
            //this probably isnt needed but i want it anyway
            input.onEndEdit.RemoveAllListeners();
        }

        public void Configure(Widget InWidget)
        {
            widget = InWidget;
            if (widget.WidgetType == WidgetType.Float)
            {
                input.characterValidation = TMP_InputField.CharacterValidation.Decimal;
                CommitType = typeof(float);
            }
            else if (widget.WidgetType == WidgetType.Int)
            {
                input.characterValidation = TMP_InputField.CharacterValidation.Integer;
                CommitType = typeof(int);
            }
            else if (widget.WidgetType == WidgetType.String)
            {
                input.characterValidation = TMP_InputField.CharacterValidation.Alphanumeric;
                CommitType = typeof(string);
            }

            configured = true;
            Sync();
        }

        public override void Sync()
        {
            string BoxText = SParse.GetValueAs<string>(widget.ID);
            input.SetTextWithoutNotify(BoxText);
            input.ForceLabelUpdate();
        }

        public override void Stage()
        {

            

            if (widget.WidgetType == WidgetType.String)
            {
                SParse.StageSetValue(widget.ID, input.text);
            }
            else if (widget.WidgetType == WidgetType.Float)
            {
                if (float.TryParse(input.text, out float fNum ))
                {
                    SParse.StageSetValue(widget.ID, fNum);
                }
                else
                {
                    BatonPass.Error($"{widget.ID} failed to parse and was not staged");
                }
                
            }
            else if (widget.WidgetType == WidgetType.Int)
            {
                if (int.TryParse(input.text, out int iNum))
                {
                    SParse.StageSetValue(widget.ID, iNum);
                }
                else
                {
                    BatonPass.Error($"{widget.ID} failed to parse and was not staged");
                }
                
            }


        }


    }

    public class SParseDrop : SParseBuilder
    {
        TMP_Dropdown dropdown;
        DropWidget dropWidget;

        void Awake()
        {
            dropdown.onValueChanged.AddListener((num) => Stage());
        }

        void OnDestroy()
        {
            dropdown.onValueChanged.RemoveAllListeners();
        }

        public void Configure(DropWidget widget)
        {
            dropWidget = widget;
            List<string> dropdownOptions = widget.Options;
            dropdown.AddOptions(dropdownOptions);


            configured = true;
            Sync();
        }

        public override void Sync()
        {
            string selected = SParse.GetValueAs<string>(dropWidget.ID);
            int index = dropdown.options.FindIndex(option => option.text == selected);
            if (index != -1)
            {
                dropdown.SetValueWithoutNotify(index);
                dropdown.RefreshShownValue();
            }
            else
            {
                BatonPass.Error($"{dropWidget.ID} dropdown widget has an invalid value saved on it. and cannot be read, CODE-\"SPARSEBUILDER-DROPDOWN-INVALID_SYNC_VALUE\"");
                dropdown.captionText.text = $"INVALID: {selected}";
                
            }
        }

        public override void Stage()
        {
            int value = dropdown.value;
            SParse.StageSetValue(dropWidget.ID, dropdown.options[value].text);
        }


    }

    public class SParseBool : SParseBuilder
    {

    }

    public class SParseSlider : SParseBuilder
    {

    }
    
    public class SParseVector : SParseBuilder
    {
        //NOT IMPLEMENTED
    }

    public class SParseAction : SParseBuilder
    {
        //NotImplemented
    }

    public class SParseDefaultGetter : MonoBehaviour
    {
        Button button;
        Widget widget;
        void Awake()
        {
            button.onClick.AddListener(() => ToDefault());
        }

        void OnDestroy()
        {
            button.onClick.RemoveAllListeners();
        }

        void ToDefault()
        {
            BatonPass.Warn("Default was called. but its not hooked up to anything yet");
        }
    }

    [CreateAssetMenu(fileName = "WidgetCollection", menuName = "Ultraskins/MenuAssets")]
    public class SParseWidgetCollection : ScriptableObject
    {
        public SParseCategoryBuilder sparseCatagoryPrefab;
        public SParseBuilder sparseBoolPrefab;
        public SParseBuilder sparseNumberPrefab;
        public SParseBuilder sparseDropdownPrefab;
        public SParseBuilder sparseSliderPrefab;


    }

}
