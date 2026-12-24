using Il2CppTMPro;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlasII.Framework.UI;

/// <summary>
/// Useful methods to modify RectTransforms
/// </summary>
public static class RectExtensions
{
    // Application

    internal static RectTransform ApplyOptions(this RectTransform rect, RectCreationOptions options)
    {
        rect.name = options.Name;
        rect.SetParent(options.Parent, false);

        rect.SetPivot(options.Pivot)
            .SetAnchorX(options.AnchorX)
            .SetAnchorY(options.AnchorY)
            .SetPosition(options.Position)
            .SetSize(options.Size);

        if (options.OffsetX != Vector2.zero)
            rect.SetOffsetX(options.OffsetX);
        if (options.OffsetY != Vector2.zero)
            rect.SetOffsetY(options.OffsetY);

        return rect;
    }

    internal static RectCreationOptions CopyOptions(this RectTransform rect)
    {
        return new RectCreationOptions()
        {
            Name = rect.name,
            Parent = rect.parent,
            Pivot = rect.pivot,
            AnchorX = new Vector2(rect.anchorMin.x, rect.anchorMax.x),
            AnchorY = new Vector2(rect.anchorMin.y, rect.anchorMax.y),
            Position = rect.anchoredPosition,
            Size = rect.sizeDelta,
            // Don't copy the offset properties
        };
    }

    // Modification

    /// <summary> Updates the pivot property </summary>
    public static RectTransform SetPivot(this RectTransform rect, Vector2 pivot)
    {
        rect.pivot = pivot;
        return rect;
    }

    /// <summary> Updates the anchor properties </summary>
    public static RectTransform SetAnchorX(this RectTransform rect, Vector2 anchor)
    {
        rect.anchorMin = new Vector2(anchor.x, rect.anchorMin.y);
        rect.anchorMax = new Vector2(anchor.y, rect.anchorMax.y);
        return rect;
    }

    /// <summary> Updates the anchor properties </summary>
    public static RectTransform SetAnchorY(this RectTransform rect, Vector2 anchor)
    {
        rect.anchorMin = new Vector2(rect.anchorMin.x, anchor.x);
        rect.anchorMax = new Vector2(rect.anchorMax.x, anchor.y);
        return rect;
    }

    /// <summary> Updates the anchoredPosition property </summary>
    public static RectTransform SetPosition(this RectTransform rect, Vector2 position)
    {
        rect.anchoredPosition = position;
        return rect;
    }

    /// <summary> Modifies the anchoredPosition property </summary>
    public static RectTransform ChangePosition(this RectTransform rect, Vector2 position)
    {
        rect.anchoredPosition += position;
        return rect;
    }

    /// <summary> Updates the offset properties </summary>
    public static RectTransform SetOffsetX(this RectTransform rect, Vector2 offset)
    {
        rect.offsetMin = new Vector2(offset.x, rect.offsetMin.y);
        rect.offsetMax = new Vector2(offset.y, rect.offsetMax.y);
        return rect;
    }

    /// <summary> Updates the offset properties </summary>
    public static RectTransform SetOffsetY(this RectTransform rect, Vector2 offset)
    {
        rect.offsetMin = new Vector2(rect.offsetMin.x, offset.x);
        rect.offsetMax = new Vector2(rect.offsetMax.x, offset.y);
        return rect;
    }

    /// <summary> Updates the sizeDelta property </summary>
    public static RectTransform SetSize(this RectTransform rect, Vector2 size)
    {
        rect.sizeDelta = size;
        return rect;
    }

    // Addition

    /// <summary>
    /// Adds an Image component with the specified options
    /// </summary>
    public static Image AddImage(this RectTransform rect, ImageCreationOptions options)
    {
        return rect.gameObject.AddComponent<Image>().ApplyOptions(options);
    }

    /// <summary>
    /// Adds an Image component with default options
    /// </summary>
    public static Image AddImage(this RectTransform rect) => rect.AddImage(new ImageCreationOptions());

    /// <summary>
    /// Adds a TextMeshProUGUI component with the specified options
    /// </summary>
    public static TextMeshProUGUI AddText(this RectTransform rect, TextCreationOptions options)
    {
        return rect.gameObject.AddComponent<TextMeshProUGUI>().ApplyOptions(options);
    }

    /// <summary>
    /// Adds a TextMeshProUGUI component with default options
    /// </summary>
    public static TextMeshProUGUI AddText(this RectTransform rect) => rect.AddText(new TextCreationOptions());

    // Obsolete

    /// <summary> Updates the sizeDelta property </summary>
    [Obsolete("Pass in a vector instead")]
    public static RectTransform SetSize(this RectTransform rect, float width, float height) =>
        rect.SetSize(new Vector2(width, height));

    /// <summary> Updates the pivot property </summary>
    [Obsolete("Pass in a vector instead")]
    public static RectTransform SetPivot(this RectTransform rect, float x, float y) =>
        rect.SetPivot(new Vector2(x, y));

    /// <summary> Updates the anchoredPosition property </summary>
    [Obsolete("Pass in a vector instead")]
    public static RectTransform SetPosition(this RectTransform rect, float x, float y) =>
        rect.SetPosition(new Vector2(x, y));

    /// <summary> Modifies the anchoredPosition property </summary>
    [Obsolete("Pass in a vector instead")]
    public static RectTransform ChangePosition(this RectTransform rect, float x, float y) =>
        rect.ChangePosition(new Vector2(x, y));

    /// <summary> Updates the anchorMin.x and anchorMax.x properties </summary>
    [Obsolete("Use SetAnchorX instead")]
    public static RectTransform SetXRange(this RectTransform rect, float min, float max) =>
        rect.SetXRange(new Vector2(min, max));

    /// <summary> Updates the anchorMin.y and anchorMax.y properties </summary>
    [Obsolete("Use SetAnchorY instead")]
    public static RectTransform SetYRange(this RectTransform rect, float min, float max) =>
        rect.SetYRange(new Vector2(min, max));

    /// <summary> Updates the anchorMin.x and anchorMax.x properties </summary>
    [Obsolete("Use SetAnchorX instead")]
    public static RectTransform SetXRange(this RectTransform rect, Vector2 range)
    {
        rect.anchorMin = new Vector2(range.x, rect.anchorMin.y);
        rect.anchorMax = new Vector2(range.y, rect.anchorMax.y);
        return rect;
    }

    /// <summary> Updates the anchorMin.y and anchorMax.y properties </summary>
    [Obsolete("Use SetAnchorY instead")]
    public static RectTransform SetYRange(this RectTransform rect, Vector2 range)
    {
        rect.anchorMin = new Vector2(rect.anchorMin.x, range.x);
        rect.anchorMax = new Vector2(rect.anchorMax.x, range.y);
        return rect;
    }
}
