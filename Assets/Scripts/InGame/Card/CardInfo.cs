using UnityEngine;
using System.Collections.Generic;
using System.Text.RegularExpressions;

/// <summary>
/// カードの名前と説明文
/// </summary>
public class CardInfo : MonoBehaviour
{
    [Tooltip("空ならPrefabの名前を使う")]
    [SerializeField] private string displayName;
    [SerializeField, TextArea(2, 6)] private string description;
    [Tooltip("レベルごとの説明。空の欄なら、基本の説明を使う")]
    [SerializeField, TextArea(2, 6)] private string[] descriptionByLevel;

    [Tooltip("数値を読み取る効果のPrefab。空ならCardDragから取得する")]
    [SerializeField] private GameObject effectPrefab;

    private static readonly Regex Placeholder = new Regex(@"\{(\w+)\}");

    public string GetName()
    {
        if (!string.IsNullOrEmpty(displayName))
        {
            return displayName;
        }
        return name.Replace("(Clone)", "").Trim();
    }

    public string GetDescription(int level)
    {
        string text = description;

        if (descriptionByLevel != null && descriptionByLevel.Length > 0)
        {
            string byLevel = descriptionByLevel[Mathf.Clamp(level, 1, descriptionByLevel.Length) - 1];
            if (!string.IsNullOrEmpty(byLevel))
            {
                text = byLevel;
            }
        }

        if (string.IsNullOrEmpty(text))
        {
            return text;
        }
        return ReplaceStats(text, level);
    }

    /// <summary>
    /// 説明文の {名前} を、効果の数値に置き換えます
    /// </summary>
    private string ReplaceStats(string text, int level)
    {
        Dictionary<string, string> stats = CollectStats(level);
        if (stats.Count == 0)
        {
            return text;
        }

        return Placeholder.Replace(text, match =>
        {
            string key = match.Groups[1].Value;
            return stats.TryGetValue(key, out string value) ? value : match.Value;
        });
    }

    private Dictionary<string, string> CollectStats(int level)
    {
        Dictionary<string, string> result = new Dictionary<string, string>();

        GameObject source = effectPrefab;
        if (source == null)
        {
            CardDrag drag = GetComponent<CardDrag>();
            if (drag != null)
            {
                source = drag.magicEffectPrefab;
            }
        }
        if (source == null)
        {
            return result;
        }

        foreach (ICardStats stats in source.GetComponentsInChildren<ICardStats>(true))
        {
            foreach (var pair in stats.GetStats(level))
            {
                result[pair.Key] = pair.Value;
            }
        }
        return result;
    }
}
