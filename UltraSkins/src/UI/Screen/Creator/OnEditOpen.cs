using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UltraSkins.Configuration;
using System;

namespace UltraSkins.UI.Creator
{
    public class OnEditOpen : MonoBehaviour
    {
        // Start is called before the first frame update
        void OnEnable()
        {
            Legacy.Configuration.SettingsManager.Instance.ShowPreviewWireFrame(true);
            Legacy.Configuration.SettingsManager.Instance.ShowSettingsAssets(true);
        }
        void OnDisable()
        {
            Legacy.Configuration.SettingsManager.Instance.ShowPreviewWireFrame(false);
            Legacy.Configuration.SettingsManager.Instance.ShowSettingsAssets(false);
        }
    }
}
