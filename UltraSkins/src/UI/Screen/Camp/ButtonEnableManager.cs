using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UltraSkins.Weaver;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UltraSkins.UI.Camp

{
    public class ButtonEnableManager : MonoBehaviour
    {
        [SerializeField] private GameObject Exclaim;
        [SerializeField] private bool isEnabled = true;
        [SerializeField] public bool thunderstore = false;
        public Image border;
        public SkinDetails skinDetails;
        public TextMeshProUGUI Label;
        public Texture2D RawIcon;
        private Sprite Icon;
/*         public bool warning;
        public bool error; */
        private SkinPackData packDataRef;
        public ErrorType ET = ErrorType.None;

        public string filePath;

        public DetailObject DETOB = new DetailObject();

        public enum ErrorType
        {
            None,
            Error,
            Warning,
        }

/*         public bool IsEnabled
        {
            get => isEnabled;
            set
            {
                isEnabled = value;
                if (componentToToggle != null)
                    componentToToggle.enabled = isEnabled;
            }
        } */



        public void DecideColor()
        {
            switch (ET)
            {
                case ErrorType.Error:
                Exclaim.SetActive(true);
                Exclaim.GetComponent<Image>().color = Color.red;
                break;
                case ErrorType.Warning:
                Exclaim.SetActive(true);
                Exclaim.GetComponent<Image>().color = Color.yellow;
                break;
                case ErrorType.None:
                Exclaim.SetActive(false);
                break;
            }
        }
        void OnDestroy()
        {
            if (Icon)
            {
                Destroy(Icon);
            }
            

        }
        public void Toggle()
        {
/*             isEnabled = !isEnabled;
            if (componentToToggle != null)
                componentToToggle.enabled = isEnabled; */
        }


        public void ConfigureButtonInfo(SkinPackData packData)
        {
            packDataRef = packData;
            filePath = packData.path;
            SetDisplayName(packData.Name);
            DETOB.SkinDescription = packData.Description;
            DETOB.Author = packData.Author;
            Texture2D PackIcon = packData.RequestPackIcon();
            if (PackIcon != null)
            {
                RawIcon = PackIcon;

            }
            Icon = Sprite.Create(RawIcon, new Rect(0, 0, RawIcon.width, RawIcon.height), new Vector2(0.5f, 0.5f));
            border.color = packData.RequestAccentColor();
            DETOB.isPlugin = packData.hasPlugins;
            DETOB.versionNumber = packData.Version;
            IReadOnlyList<SkinPackNotice> notices = packData.RequestNotices();
            if (notices.Count > 0)
            {

                StringBuilder builder = new StringBuilder();
                foreach (SkinPackNotice notice in notices)
                {
                    builder.AppendJoin("\n", notice.GetNoticeString());

                }
                ET = ButtonEnableManager.ErrorType.Warning;
                DETOB.warningmessage = builder.ToString();
            }
            DecideColor();

        }

        void SetDisplayName(string Name)
        {
            DETOB.SkinName = Name;
            Label.text = Name;

        }


        public void callRefresh()
        {
            if (skinDetails != null)
            {

                skinDetails.OnRefreshDetails(DETOB);


            }

        }

        void OnValidate()
        {
/*             if (componentToToggle != null)
                componentToToggle.enabled = isEnabled; */
        }
    }
}