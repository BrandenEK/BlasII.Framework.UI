using BlasII.ModdingAPI;
using BlasII.ModdingAPI.Helpers;
using HarmonyLib;
using Il2CppTGK.Game.Components.UI;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using static MelonLoader.MelonLogger;

namespace BlasII.Framework.UI;

/// <summary>
/// Framework that allows other mods to easily create UI
/// </summary>
public class UIFramework : BlasIIMod
{
    internal UIFramework() : base(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_AUTHOR, ModInfo.MOD_VERSION) { }

    private bool _initialized = false;

    /// <summary>
    /// Initialize storages when loading menu
    /// </summary>
    protected override void OnSceneLoaded(string _)
    {
        if (_initialized || !SceneHelper.MenuSceneLoaded)
            return;

        UIModder.Fonts.Initialize();
        UIModder.Parents.Initialize();
        _initialized = true;
    }

    private Sprite _circleSprite;

    private RectTransform _background;
    private UIPixelTextWithShadow _text;
    //private Image[] _images;

    private Dictionary<BlasIIMod, Image> _images = new();
    private Dictionary<BlasIIMod, long> _ticks = new();

    private Color[] sliceColors = {
        new Color32(66, 133, 244, 255),
        new Color32(234, 67, 53, 255),
        new Color32(251, 188, 5, 255),
        new Color32(52, 168, 83, 255)
    };

    public void UpdateTicks(BlasIIMod mod, long ticks)
    {
        _ticks[mod] = ticks;
    }

    protected override void OnAllInitialized()
    {
        foreach (var mod in ModHelper.LoadedMods)
        {
            _images.Add(mod, null);
            _ticks.Add(mod, 0);
        }

        FileHandler.LoadDataAsSprite("circle.png", out _circleSprite);
    }

    protected override void OnLateUpdate()
    {
        if (_background == null)
            CreateUI();

        if (Time.frameCount % 120 == 0)
            UpdateUI();
    }

    private void UpdateUI()
    {
        var sb = new StringBuilder();
        float total = _ticks.Sum(x => x.Value);
        float currentZRotation = 0f;
        //int index = 0;

        ModLog.Info("Total ticks: " + total);

        foreach (var mod in ModHelper.LoadedMods)
        {
            float percentage = _ticks[mod] / total;
            Image image = _images[mod];
            image.fillAmount = percentage;
            image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -currentZRotation);

            currentZRotation += percentage * 360f;
            ModLog.Warn(mod.Name + ": " + _ticks[mod] + " - " + percentage + "%");
            sb.AppendLine($"{mod.Name}: {_ticks[mod]} ts");
        }

        _text.SetText(sb.ToString());
    }

    private void CreateUI()
    {
        _background = UIModder.Create(new RectCreationOptions()
        {
            Name = "Background",
            Parent = UIModder.Parents.GameLogic,
            Pivot = new Vector2(1, 0),
            AnchorX = Vector2.one,
            Position = new Vector2(-80, 30),
            Size = new Vector2(200, 200),
        });

        _text = UIModder.Create(new RectCreationOptions()
        {
            Name = "Text",
            Parent = UIModder.Parents.GameLogic,
            Pivot = new Vector2(1, 1),
            AnchorX = Vector2.one,
            Position = new Vector2(-80, -30),
            Size = new Vector2(200, 200),
        }).AddText(new TextCreationOptions()
        {
            Alignment = Il2CppTMPro.TextAlignmentOptions.Top,
            FontSize = 24,
        }).AddShadow();

        int index = 0;

        //_images = new Image[ModHelper.LoadedMods.Count()];

        foreach (var mod in ModHelper.LoadedMods)
        {
            ModLog.Info("Creating pie image for " + mod.Name);

            var image = UIModder.Create(new RectCreationOptions()
            {
                Name = $"Pie_{mod.Name}",
                Parent = _background,
                AnchorX = new Vector2(0, 1),
                AnchorY = new Vector2(0, 1),
            }).AddImage(new ImageCreationOptions()
            {
                Sprite = _circleSprite,
                Color = sliceColors[index % sliceColors.Length],
                Type = Image.Type.Filled,
            });

            image.fillClockwise = true;
            image.fillMethod = Image.FillMethod.Radial360;
            image.fillOrigin = 0;
            image.fillAmount = (index * 5) / 100f;

            _images[mod] = image;
            index++;
        }
    }
}

[HarmonyPatch(typeof(BlasIIMod), "OnUpdateInternal")]
class y
{
    //private static Stopwatch _watch = new();

    //public static void Prefix(out Stopwatch __state)
    //{
    //    __state = Stopwatch.StartNew();
    //    //_watch.Restart();
    //}

    //public static void Postfix(BlasIIMod __instance, Stopwatch __state)
    //{
    //    __state.Stop();
    //    Main.UIFramework.UpdateTicks(__instance, __state.Elapsed.Ticks);
    //}

    public static void Prefix(out long __state)
    {
        __state = Stopwatch.GetTimestamp();
    }

    public static void Postfix(BlasIIMod __instance, long __state)
    {
        long ticks = (Stopwatch.GetTimestamp() - __state);
        //double elapsedMs = (Stopwatch.GetTimestamp() - __state) * 1000.0 / Stopwatch.Frequency;
        Main.UIFramework.UpdateTicks(__instance, ticks);
    }
}

//[HarmonyPatch(typeof(UIFramework), "OnLateUpdate")]
//class y
//{
//    //private static Stopwatch _watch = new();

//    //public static void Prefix(out Stopwatch __state)
//    //{
//    //    __state = Stopwatch.StartNew();
//    //    //_watch.Restart();
//    //}

//    //public static void Postfix(BlasIIMod __instance, Stopwatch __state)
//    //{
//    //    __state.Stop();
//    //    Main.UIFramework.UpdateTicks(__instance, __state.Elapsed.Ticks);
//    //}

//    public static void Prefix(out long __state)
//    {
//        __state = Stopwatch.GetTimestamp();
//    }

//    public static void Postfix(UIFramework __instance, long __state)
//    {
//        long ticks = (Stopwatch.GetTimestamp() - __state);
//        //double elapsedMs = (Stopwatch.GetTimestamp() - __state) * 1000.0 / Stopwatch.Frequency;
//        Main.UIFramework.UpdateTicks(__instance, ticks);
//    }
//}
