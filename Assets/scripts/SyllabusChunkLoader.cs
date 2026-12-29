using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Ceiling Fan Syllabus RAG Helper
/// Auto-generated from preprocessed syllabus chunks.
///
/// USAGE IN LLMForUnity:
/// 1. At startup: SyllabusChunkLoader.LoadChunks()
/// 2. On each question: var context = SyllabusChunkLoader.GetContext(question, maxChunks: 2)
/// 3. Pass context into your LLM prompt
/// </summary>
public static class SyllabusChunkLoader
{
    [Serializable]
    public class Chunk
    {
        public string id;
        public int module;
        public string module_title;
        public string type;
        public string text;
        public int tokens;
        public string[] tags;
        public string[] question_patterns; // only for DECISION_COMBO type
    }

    public static List<Chunk> AllChunks { get; private set; } = new List<Chunk>();

    // Priority weights per chunk type (higher = retrieved first for same score)
    private static readonly Dictionary<string, int> TypePriority = new Dictionary<string, int>
    {
        { "DECISION_COMBO", 10 },
        { "FAQ",            8  },
        { "PROCEDURE",      6  },
        { "DECISION",       5  },
        { "OBJECTIVE",      3  },
        { "SUMMARY",        2  },
        { "TOOL",           1  },
    };

    /// <summary>
    /// Call this once on app start. Loads chunks from StreamingAssets/syllabus_chunks.json
    /// </summary>
    public static void LoadChunks()
    {
        string path = System.IO.Path.Combine(Application.streamingAssetsPath, "syllabus_chunks.json");
        if (!System.IO.File.Exists(path))
        {
            Debug.LogError($"[SyllabusChunkLoader] File not found: {path}");
            return;
        }
        string json = System.IO.File.ReadAllText(path);
        // Unity's JsonUtility doesn't handle arrays at root; use wrapper
        var wrapper = JsonUtility.FromJson<ChunkList>("{\"chunks\":" + json + "}");
        AllChunks = wrapper.chunks;
        Debug.Log($"[SyllabusChunkLoader] Loaded {AllChunks.Count} chunks");
    }

    [Serializable]
    private class ChunkList { public List<Chunk> chunks; }

    /// <summary>
    /// Keyword-based retrieval. Returns top N chunks most relevant to the question.
    /// Replace this with your embedding similarity search if available.
    /// </summary>
    public static List<Chunk> GetRelevantChunks(string question, int maxChunks = 2)
    {
        string q = question.ToLower();
        string[] words = q.Split(new char[] { ' ', '?', ',', '.', '!' }, StringSplitOptions.RemoveEmptyEntries);

        var scored = new List<(Chunk chunk, float score)>();

        foreach (var chunk in AllChunks)
        {
            string t = chunk.text.ToLower();
            float score = 0f;

            // Word overlap score
            foreach (var word in words)
                if (word.Length > 3 && t.Contains(word))
                    score += 1f;

            // Boost DECISION_COMBO by pattern match
            if (chunk.type == "DECISION_COMBO" && chunk.question_patterns != null)
            {
                foreach (var pat in chunk.question_patterns)
                {
                    if (System.Text.RegularExpressions.Regex.IsMatch(q, pat,
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        score += 5f;
                        break;
                    }
                }
            }

            // Apply type priority as tiebreaker
            if (TypePriority.TryGetValue(chunk.type, out int prio))
                score += prio * 0.1f;

            if (score > 0.5f)
                scored.Add((chunk, score));
        }

        return scored
            .OrderByDescending(x => x.score)
            .Take(maxChunks)
            .Select(x => x.chunk)
            .ToList();
    }

    /// <summary>
    /// Returns a formatted context string ready for prompt injection.
    /// Stays under targetTokenBudget to keep prompt small.
    /// </summary>
    public static string GetContext(string question, int maxChunks = 2, int targetTokenBudget = 200)
    {
        var chunks = GetRelevantChunks(question, maxChunks * 2); // fetch extra, then trim by budget

        var selected = new List<Chunk>();
        int tokensSoFar = 0;

        foreach (var c in chunks)
        {
            if (tokensSoFar + c.tokens > targetTokenBudget) break;
            selected.Add(c);
            tokensSoFar += c.tokens;
        }

        if (selected.Count == 0 && chunks.Count > 0)
            selected.Add(chunks[0]); // always include at least one

        return string.Join("\n---\n", selected.Select(c => c.text));
    }

    /// <summary>
    /// Detects if a question is a decision/criteria type — retrieve more chunks for these.
    /// </summary>
    public static bool IsDecisionQuestion(string question)
    {
        string q = question.ToLower();
        string[] decisionKeywords = { "when to", "should i", "how do i know", "replace or",
                                       "fix or", "is it safe", "when should", "what if",
                                       "acceptable", "normal", "maximum", "minimum" };
        foreach (var kw in decisionKeywords)
            if (q.Contains(kw)) return true;
        return false;
    }

    /// <summary>
    /// Full prompt builder. Returns a compact prompt string.
    /// </summary>
    public static string BuildPrompt(string question)
    {
        int maxChunks = IsDecisionQuestion(question) ? 3 : 2;
        string context = GetContext(question, maxChunks, targetTokenBudget: 220);
        //return $"Answer using only the context below. Be brief and direct.\nContext:\n{context}\nQ: {question}\nA:";
        return context;
    }
}
