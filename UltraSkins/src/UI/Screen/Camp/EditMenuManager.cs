using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UltraSkins.UI.Creator;
using UltraSkins.UI.Migrator;
using UltraSkins.Weaver;
using BatonPassLogger;
using UltraSkins.Utils;
using System.Linq;
using UltraSkins.BatonTouchNotifier;
namespace UltraSkins.UI.Camp
{
    public class EditMenuManager : MonoBehaviour
    {
        // Start is called before the first frame update

        public SkinDetails skindetails;
        public CampCreator campCreator;
        public GameObject Editor;
        public EditMenuInfoBox editMenuInfoBox;

        public ThunderstoreHandle thunderstoreHandle;
        public MigrationPage MigrationPage;


        [Header("Tutorial Pages")]
        public GameObject NoSkinsDetectedPage;
        public GameObject NoneEquipedPage;
        public GameObject AllEquipedPage;


        [Header("Bottom Row Buttons")]
        public Button CreateButton;
        public Button ApplyButton;
        public Button PreviewButton;

        [Header("Special Buttons")]
        public Button RefreshButton;
        public Button SearchButton;
        public Button SettingsButton;

        [Header("Columns")]
        public GameObject disabledColumn;
        public GameObject EnabledColumn;

        [Header("Special Buttons for Versions")]
        public GameObject ThunderstoreFixButton;
        public GameObject MigrationToolButton;

        [Header("Audio Sources")]
        public AudioSource EnableMenuSound;

        [Header("Prefabs")]
        public GameObject UltraskinsButton;

        // used by the menu
        private List<GameObject> LoadedButtons;


        void Awake()
        {
            LoadedButtons = new List<GameObject>();
        }
        public void GenerateButtons() {
           
            IReadOnlyList<SearchableSkinProfileInfo> ROProfInfo = ProfileService.GetActiveSearchPaths();
            AppliedSkinSaveSerialization Serializer = new AppliedSkinSaveSerialization();
            AppliedSkinSaveInfo saves = Serializer.Load();
            HashSet<string> strings = saves.SkinLocation.ToHashSet();


            foreach (SearchableSkinProfileInfo searchableSkinProfileInfo in ROProfInfo)
            {
                BatonPass.Debug($"Starting work for : {searchableSkinProfileInfo.DirectoryType}, {searchableSkinProfileInfo.ProfileName},");
                if (searchableSkinProfileInfo.ShouldSearch)
                {
                    
                    foreach(SkinPackData packData in searchableSkinProfileInfo.GetSkinPacks())
                    {
                        GameObject Column;
                        if (strings.Contains(packData.path)) {

                            Column = EnabledColumn;
                        }
                        else
                        {
                            Column = disabledColumn;
                        }
                        GameObject button = Instantiate(UltraskinsButton, Column.transform);
                        ButtonEnableManager BEM = button.GetComponent<ButtonEnableManager>();
                        if (BEM != null)
                        {
                            BEM.ConfigureButtonInfo(packData);
                            BEM.skinDetails = skindetails;
                        }
                        else
                        {
                            BatonPass.Error("the ButtonEnableManager Object could not be found for Name:" + packData.Name + " CODE -\"EMM-MAINMENU-BEM_MISSING\"");
                        }
                    }
                }

            }
            bool NoSkinFlag = true;
            if (disabledColumn.transform.childCount > 0)
            {
                NoSkinFlag = false;
                NoSkinsDetectedPage.SetActive(false);
            }
            if (EnabledColumn.transform.childCount > 0)
            {
                NoneEquipedPage.SetActive(false);
                if(NoSkinFlag)
                {
                    NoSkinsDetectedPage.SetActive(false);
                    AllEquipedPage.SetActive(true);
                }
            }


            //Sort Enabled Column to users save
            string[] filepathrev = saves.SkinLocation.Reverse().ToArray();
            Dictionary<string, int> OrderByString = new Dictionary<string, int>();
            for (int i = 0; i < filepathrev.Length; i++)
            {
                OrderByString[filepathrev[i]] = i;
            }
            List<ButtonEnableManager> allButtons = EnabledColumn.GetComponentsInChildren<ButtonEnableManager>().ToList();
            Dictionary<int,ButtonEnableManager> orderedButtons = new Dictionary<int,ButtonEnableManager>();
            foreach (ButtonEnableManager BEM in allButtons)
            {

                if (OrderByString.TryGetValue(BEM.filePath, out int value))
                {
                    orderedButtons[value] = BEM;
                }

            }
            foreach (KeyValuePair<int, ButtonEnableManager> kvp in orderedButtons.OrderBy(x => x.Key))
            {
                kvp.Value.transform.SetSiblingIndex(kvp.Key);
            }


        }
        
        
        
        public void returntomenu()
        {
            editMenuInfoBox.gameObject.SetActive(false);
            Editor.SetActive(true);
            campCreator.ClearAllEntrys();

        } 
        // Update is called once per frame

    }
}
