using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using PixelCrushers.Wrappers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SWCDebugMode;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    private void Awake()
    {
        Harmony harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        harmony.PatchAll();
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }

    internal static float thirdEyeRadius = 3F;
    internal static GameObject thirdEyeSlider;
    
    [HarmonyPatch(typeof(AllowHacks), "Awake")]
    public class AllowHacksPatch
    {
        static void Postfix(AllowHacks __instance)
        {
            Logger.LogInfo("Enabling cheat object: " + __instance.gameObject.name);
            __instance.gameObject.SetActive(true);
            if (__instance.gameObject.name != "Dev Cheats Button")
            {
                return;
            }

            var panelTransform = __instance.transform.parent.parent.parent.Find("Dev Cheats Panel");
            if (panelTransform != null)
                CheatPanelAwake(panelTransform.gameObject);
        }
    }

    [HarmonyPatch(typeof(Vision), "EnableDemonVision")]
    public class VisionPatch
    {
        static void Prefix(Vision __instance)
        {
            __instance.cutoutRadius = thirdEyeRadius;
        }
    }

    static void CheatPanelAwake(GameObject devCheatsPanel)
    {
        EnableFirstPersonMoveButton(devCheatsPanel);
        AddThirdEyeRadiusSlider(devCheatsPanel);
    }

    static void EnableFirstPersonMoveButton(GameObject devCheatsPanel)
    {
        var moveInFirstPersonTransform = devCheatsPanel.transform.Find("Toggle: Move in First Person");
        if (moveInFirstPersonTransform == null)
            return;
        var hideUITransform = devCheatsPanel.transform.Find("Toggle: Hide Combat UI");
        var heartbreakTransform = devCheatsPanel.transform.Find("Toggle: Quick Charge Heartbreak");
        if(hideUITransform != null && heartbreakTransform != null)
            moveInFirstPersonTransform.position = new Vector3(heartbreakTransform.position.x, hideUITransform.position.y, moveInFirstPersonTransform.position.z);
        Logger.LogInfo("Re-enabled Move In First Person toggle");
        moveInFirstPersonTransform.gameObject.SetActive(true);
    }

    static void AddThirdEyeRadiusSlider(GameObject devCheatsPanel)
    {
        var firstPersonSlider = devCheatsPanel.transform.parent.Find("Accessibility Settings Panel").Find("Slider: First Person FOV");
        if (firstPersonSlider == null)
            return;
        var hideUITransform = devCheatsPanel.transform.Find("Toggle: Hide Combat UI");
        var storyLevelsTransform = devCheatsPanel.transform.Find("Story Levels Dropdown");
        var newObj = Instantiate(firstPersonSlider.gameObject, devCheatsPanel.transform, false);
        newObj.transform.position = new Vector3(storyLevelsTransform.position.x, hideUITransform.position.y - 300, 0);
        newObj.name = "Slider: Third Eye Radius";
        newObj.transform.Find("Text Label (TMP)")?.GetComponent<LocalizeUI>()?.enabled = false;
        newObj.transform.Find("Text Label (TMP)")?.GetComponent<TextMeshProUGUI>()?.text = "Third Eye Radius";
        newObj.GetComponent<AccessibilityDescription>()?.enabled = false;
        var slider = newObj.GetComponent<Slider>();
        if (slider == null)
            return;
        slider.minValue = 1F;
        slider.maxValue = 300F;
        slider.value = 3F;
        slider.wholeNumbers = false;
        thirdEyeSlider = newObj;
        slider.onValueChanged.AddListener(OnThirdEyeRadiusSliderChange);
        newObj.transform.Find("Value Text")?.Find("Text Label (TMP)").GetComponent<TextMeshProUGUI>()?.text = "3";
    }

    static void OnThirdEyeRadiusSliderChange(float value)
    {
        thirdEyeRadius = value;
        thirdEyeSlider.transform.Find("Value Text")?.Find("Text Label (TMP)").GetComponent<TextMeshProUGUI>()?.text = (Math.Round(value * 100) / 100).ToString();
    }
    
}