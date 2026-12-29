using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;

namespace DesignPatterns.Quiz
{
    public static class QuizFontManager
    {
        private static readonly Dictionary<string, FontAsset> cache = new Dictionary<string, FontAsset>();

        /// <summary>
        /// Loads a DYNAMIC TextCore font asset (required for Advanced Text Generator
        /// complex-script shaping of Devanagari/Telugu). Preference order:
        /// 1) builds one from a TTF in StreamingAssets/Fonts (fileName) - retains shaping tables.
        /// 2) a pre-built dynamic FontAsset in Resources (resourcesPath).
        /// 3) a pre-built static FontAsset in Resources (resourcesPath) - last resort, may not shape.
        /// </summary>
        public static FontAsset GetFont(string fileName, string resourcesPath)
        {
            string key = (fileName ?? "") + "|" + (resourcesPath ?? "");
            if (cache.TryGetValue(key, out FontAsset cached))
                return cached;

            FontAsset fontAsset = null;

            if (!string.IsNullOrEmpty(fileName))
            {
                string path = Path.Combine(Application.streamingAssetsPath, "Fonts", fileName);
                if (File.Exists(path))
                {
                    fontAsset = FontAsset.CreateFontAsset(path, 0, 90, 8, GlyphRenderMode.SDFAA, 1024, 1024);
                    if (fontAsset != null)
                        Debug.Log($"[QuizFont] Created dynamic FontAsset from '{path}' (ATG-compatible).");
                    else
                        Debug.LogWarning($"[QuizFont] Failed to create font asset from {path}");
                }
                else
                {
                    Debug.LogWarning($"[QuizFont] Dynamic font TTF not found at {path}");
                }
            }

            if (fontAsset == null && !string.IsNullOrEmpty(resourcesPath))
            {
                var candidate = Resources.Load<FontAsset>(resourcesPath);
                if (candidate != null)
                {
                    fontAsset = candidate;
                    if (candidate.atlasPopulationMode == AtlasPopulationMode.Dynamic)
                        Debug.Log($"[QuizFont] Loaded dynamic FontAsset '{resourcesPath}'.");
                    else
                        Debug.LogWarning($"[QuizFont] '{resourcesPath}' is a STATIC font asset; ATG cannot shape it. Provide the TTF in StreamingAssets/Fonts instead.");
                }
                else
                {
                    Debug.LogWarning($"[QuizFont] No FontAsset at Resources '{resourcesPath}'. Provide a TTF in StreamingAssets/Fonts (e.g. 'HindiFonts/Noto-Sans-Devanagari-Regular.ttf').");
                }
            }

            cache[key] = fontAsset;
            return fontAsset;
        }

        public static void ClearCache()
        {
            cache.Clear();
        }
    }
}