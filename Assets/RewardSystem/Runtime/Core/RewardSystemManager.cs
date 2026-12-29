using System;
using System.Collections.Generic;
using UnityEngine;

namespace RewardSystem
{
    /// <summary>
    /// Central manager for the reward system (kept separate from the quiz system).
    /// Holds the per-type configuration (symbol images, total area + text) and tracks
    /// the total quantity the user owns for every reward type.
    ///
    /// Usage:
    ///   RewardSystemManager.Instance.AwardReward(RewardType.XP, 10);
    /// </summary>
    public class RewardSystemManager : MonoBehaviour
    {
        public static RewardSystemManager Instance { get; private set; }

        [Header("Reward Types")]
        [Tooltip("One entry per reward type. Symbol image, total area and total text are assigned here.")]
        [SerializeField]
        private List<RewardTypeData> rewardTypes = new List<RewardTypeData>();

        [Header("FX")]
        [Tooltip("Component that plays the default (XP) burst sequence: center popup + explosion + fly to total.")]
        [SerializeField]
        private RewardBurstEffect burstEffect;

        [Tooltip("Optional separate burst effect used for coins. Falls back to the default burst effect when not assigned.")]
        [SerializeField]
        private RewardBurstEffect coinBurstEffect;

        [Header("Persistence")]
        [Tooltip("If true, totals are saved to PlayerPrefs so they survive scene reloads / restarts.")]
        [SerializeField]
        private bool persistTotals = true;

        private readonly Dictionary<RewardType, int> totals = new Dictionary<RewardType, int>();
        private readonly Dictionary<RewardType, RewardTypeData> configByType = new Dictionary<RewardType, RewardTypeData>();

        private const string PrefsPrefix = "RewardSystem_";

        public event Action<RewardType, int> OnTotalChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            foreach (RewardTypeData data in rewardTypes)
            {
                if (data == null)
                    continue;
                configByType[data.type] = data;

                int total = data.startingTotal;
                if (persistTotals)
                    total = PlayerPrefs.GetInt(PrefsPrefix + data.type, data.startingTotal);

                totals[data.type] = total;
            }
        }

        private void Start()
        {
            foreach (RewardTypeData data in rewardTypes)
            {
                if (data == null)
                    continue;

                if (totals.TryGetValue(data.type, out int total))
                    RefreshTotalText(data, total);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public int GetTotal(RewardType type)
        {
            totals.TryGetValue(type, out int total);
            return total;
        }

        public void SetTotal(RewardType type, int value)
        {
            value = Mathf.Max(0, value);
            totals[type] = value;

            if (persistTotals)
                PlayerPrefs.SetInt(PrefsPrefix + type, value);

            if (configByType.TryGetValue(type, out RewardTypeData data))
                RefreshTotalText(data, value);

            OnTotalChanged?.Invoke(type, value);
        }

        /// <summary>
        /// Awards a quantity of a reward and plays the containing 'popup + scatter + fly to total'
        /// sequence. The total is only committed once the effect has finished.
        /// </summary>
        public void AwardReward(RewardType type, int amount, Action onComplete = null)
        {
            if (amount <= 0)
            {
                onComplete?.Invoke();
                return;
            }

            int oldTotal = GetTotal(type);
            int newTotal = oldTotal + amount;

            RewardBurstEffect effect = ResolveBurstEffect(type);

            if (effect != null && configByType.TryGetValue(type, out RewardTypeData data))
            {
                effect.PlayReward(data, amount, oldTotal, newTotal, () =>
                {
                    SetTotal(type, newTotal);
                    onComplete?.Invoke();
                });
            }
            else
            {
                if (effect == null)
                    Debug.LogWarning($"[RewardSystemManager] AwardReward({type}, {amount}): no burst effect assigned (burstEffect/coinBurstEffect). Total committed without animation.", this);
                else
                    Debug.LogWarning($"[RewardSystemManager] AwardReward({type}, {amount}): no RewardTypeData for '{type}' in 'rewardTypes'. Add one (with symbol + total area) to get the burst animation.", this);

                SetTotal(type, newTotal);
                onComplete?.Invoke();
            }
        }

        private RewardBurstEffect ResolveBurstEffect(RewardType type)
        {
            if (type == RewardType.Coins && coinBurstEffect != null)
                return coinBurstEffect;
            return burstEffect;
        }

        private static void RefreshTotalText(RewardTypeData data, int total)
        {
            if (data.totalText != null)
                data.totalText.SetText(total.ToString());
        }

        public void SetPopSoundEnabled(bool enabled)
        {
            if (burstEffect != null)
                burstEffect.SetPopSoundEnabled(enabled);
            if (coinBurstEffect != null)
                coinBurstEffect.SetPopSoundEnabled(enabled);
        }

        public void HideAllTotalAreas()
        {
            foreach (RewardTypeData data in rewardTypes)
            {
                if (data == null || data.totalArea == null)
                    continue;
                data.totalArea.gameObject.SetActive(false);
            }
        }

        #if UNITY_EDITOR
        public List<RewardTypeData> EditorGetRewardTypes() => rewardTypes;
        public void EditorSetBurstEffect(RewardBurstEffect effect) => burstEffect = effect;
        public void EditorSetCoinBurstEffect(RewardBurstEffect effect) => coinBurstEffect = effect;
        #endif
    }
}