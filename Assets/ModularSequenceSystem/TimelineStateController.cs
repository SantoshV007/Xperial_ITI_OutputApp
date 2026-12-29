using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace ModularSequenceSystem
{
    /// <summary>
    /// Coordinates the state machine and reads the modular list of sequence nodes.
    /// Supports cutscenes, minigames, retries, hints, and traversal.
    /// </summary>
    public class TimelineStateController : MonoBehaviour
    {
        public static TimelineStateController Instance { get; private set; }

        [Header("Sequence Settings")]
        [Tooltip("Define, shuffle, and add/remove sequence nodes here in execution order.")]
        public List<SequenceNode> sequenceNodes = new List<SequenceNode>();

        [Tooltip("If set, sequence starts from the node with this Node Name instead of index 0. Case-sensitive, must exactly match SequenceNode.nodeName. Leave empty to start at 0.")]
        public string startNodeName = "";

        [Header("References")]
        [Tooltip("The PlayableDirector used to play all the timeline cutscenes, hints, and prompts.")]
        public PlayableDirector playableDirector;

        [Header("Pause / Resume Buttons")]
        [Tooltip("Button that pauses the current timeline when clicked.")]
        public Button pauseButton;

        [Tooltip("Button that resumes the current timeline when clicked.")]
        public Button resumeButton;

        [Header("State Machine Status (Read Only)")]
        [SerializeField] private string currentStateName;
        [SerializeField] private int currentNodeIndex = 0;

        private ISequenceState currentState;

        // Cached States to avoid extra memory allocations
        public CutscenePlayState CutsceneState { get; private set; }
        public MinigameState MinigameState { get; private set; }
        public TraversalState TraversalState { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            // Create and cache states
            CutsceneState = new CutscenePlayState(this);
            MinigameState = new MinigameState(this);
            TraversalState = new TraversalState(this);

            HookPauseResumeButtons();
        }

        private void OnDestroy()
        {
            UnhookPauseResumeButtons();
            if (Instance == this)
                Instance = null;
        }

        private void Start()
        {
            if (playableDirector == null)
            {
                playableDirector = GetComponent<PlayableDirector>();
            }

            if (playableDirector == null)
            {
                Debug.LogError("TimelineStateController: PlayableDirector reference is missing! Please assign one.");
                return;
            }

            if (sequenceNodes == null || sequenceNodes.Count == 0)
            {
                Debug.LogWarning("TimelineStateController: No sequence nodes defined in the list!");
                return;
            }

            int startIndex = 0;
            if (!string.IsNullOrWhiteSpace(startNodeName))
            {
                int found = sequenceNodes.FindIndex(n => n != null && n.nodeName == startNodeName);
                if (found >= 0) startIndex = found;
                else Debug.LogWarning($"TimelineStateController: startNodeName '{startNodeName}' not found in sequenceNodes, starting at index 0.");
            }
            currentNodeIndex = startIndex;
            StartNode(currentNodeIndex);
            UpdatePauseResumeButtons(false); // playing -> pause enabled, resume disabled
        }

        private void Update()
        {
            if (currentState != null)
            {
                currentState.Update();
            }

            MonitorExternalPauseState();
        }

        /// <summary>
        /// Transitions the state machine to a new state.
        /// </summary>
        public void TransitionTo(ISequenceState nextState)
        {
            if (currentState != null)
            {
                currentState.Exit();
            }

            currentState = nextState;
            currentStateName = nextState != null ? nextState.GetType().Name : "None";

            if (currentState != null)
            {
                currentState.Enter();
            }
        }

        /// <summary>
        /// Gets the current sequence node.
        /// </summary>
        public SequenceNode GetCurrentNode()
        {
            if (currentNodeIndex >= 0 && currentNodeIndex < sequenceNodes.Count)
            {
                return sequenceNodes[currentNodeIndex];
            }
            return null;
        }

        /// <summary>
        /// Gets the current index of the active sequence node.
        /// </summary>
        public int GetCurrentNodeIndex()
        {
            return currentNodeIndex;
        }

        /// <summary>
        /// Starts execution of the sequence node at the specified index.
        /// </summary>
        public void StartNode(int index)
        {
            if (index < 0 || index >= sequenceNodes.Count)
            {
                Debug.Log("TimelineStateController: Entire sequence has completed!");
                TransitionTo(null);
                currentStateName = "Finished";
                return;
            }

            currentNodeIndex = index;
            isPausedByUser = false;
            isPausedExternally = false;
            SequenceNode node = sequenceNodes[currentNodeIndex];

            Debug.Log($"Starting Sequence Step [{currentNodeIndex}]: {node.nodeName} ({node.nodeType})");

            if (node.nodeType == NodeType.Cutscene)
            {
                TransitionTo(CutsceneState);
            }
            else if (node.nodeType == NodeType.Minigame)
            {
                TransitionTo(MinigameState);
            }
        }

        /// <summary>
        /// Advances sequence to the next node in the list.
        /// </summary>
        public void NextNode()
        {
            StartNode(currentNodeIndex + 1);
        }

        public void JumpToNode(int index)
        {

            StartNode(index);
            //Resume();
        }

        #region Public APIs for Minigames

        /// <summary>
        /// Call this method when the user solves the current minigame successfully.
        /// </summary>
        public void OnMinigameSuccess()
        {
            if (currentState == MinigameState)
            {
                MinigameState.HandleSuccess();
            }
            else
            {
                Debug.LogWarning("OnMinigameSuccess called, but state machine is not in MinigameState.");
            }
        }

        /// <summary>
        /// Call this method when the user makes a mistake in the current minigame.
        /// </summary>
        /// <param name="triggerTraversal">If true, triggers a traversal/replay back to a previous reminder cutscene.</param>
        public void OnMinigameFailure(bool triggerTraversal = false)
        {
            if (currentState == MinigameState)
            {
                MinigameState.HandleFailure(triggerTraversal);
            }
            else
            {
                Debug.LogWarning("OnMinigameFailure called, but state machine is not in MinigameState.");
            }
        }

        #endregion

        #region Pause / Resume

        private double pausedTime;
        private bool isPausedByUser;
        private bool isPausedExternally;

        private void HookPauseResumeButtons()
        {
            if (pauseButton != null)
                pauseButton.onClick.AddListener(OnPauseButtonClicked);
            if (resumeButton != null)
                resumeButton.onClick.AddListener(Resume);
            UpdatePauseResumeButtons(false);
        }

        private void UnhookPauseResumeButtons()
        {
            if (pauseButton != null)
                pauseButton.onClick.RemoveListener(OnPauseButtonClicked);
            if (resumeButton != null)
                resumeButton.onClick.RemoveListener(Resume);
        }

        private void OnPauseButtonClicked()
        {
            isPausedByUser = true;
            Pause();
        }

        /// <summary>
        /// Watches the active PlayableDirector so the pause/resume buttons reflect
        /// pauses and resumes that were not triggered by the user.
        /// </summary>
        private void MonitorExternalPauseState()
        {
            SequenceNode node = GetCurrentNode();
            if (node == null || node.playableDirector == null)
                return;

            PlayableDirector director = node.playableDirector;

            if (director.state == PlayState.Playing)
            {
                // Timeline is running (normally, or resumed by itself after an
                // external pause) -> make sure the user can pause it again.
                bool buttonsNeedRefresh = isPausedByUser || isPausedExternally;
                isPausedByUser = false;
                isPausedExternally = false;

                if (buttonsNeedRefresh)
                    UpdatePauseResumeButtons(false);

                SetPauseResumeButtonsInteractable(true);
                return;
            }

            if (director.state == PlayState.Paused && !isPausedByUser && !isPausedExternally)
            {
                // Paused externally -> disable both buttons and keep the pause
                // button visible until the timeline resumes on its own.
                isPausedExternally = true;
                pausedTime = director.time;

                UpdatePauseResumeButtons(false);
                SetPauseResumeButtonsInteractable(false);
            }
        }

        /// <summary>
        /// Pauses the currently playing SequenceNode's PlayableDirector.
        /// </summary>
        public void Pause()
        {
            SequenceNode node = GetCurrentNode();
            if (node == null || node.playableDirector == null)
            {
                Debug.LogError("TimelineStateController: No active PlayableDirector to pause.");
                return;
            }

            pausedTime = node.playableDirector.time;
            node.playableDirector.Pause();

            if (isPausedByUser)
            {
                isPausedExternally = false;
                UpdatePauseResumeButtons(true);
            }
        }

        /// <summary>
        /// Resumes the currently playing SequenceNode's PlayableDirector from where it was paused.
        /// </summary>
        public void Resume()
        {
            Debug.Log("resume.");
            SequenceNode node = GetCurrentNode();
            if (node == null || node.playableDirector == null)
            {
                Debug.LogError("TimelineStateController: No active PlayableDirector to resume.");
                return;
            }


            if (node.playableDirector.state != PlayState.Playing)
            {
                node.playableDirector.time = pausedTime;
                node.playableDirector.Resume();
            }

            isPausedByUser = false;
            isPausedExternally = false;
            UpdatePauseResumeButtons(false);
            SetPauseResumeButtonsInteractable(true);
        }

        private void UpdatePauseResumeButtons(bool isPaused)
        {
            // Same position swap to look like a single button
            if (pauseButton != null)
            {
                pauseButton.gameObject.SetActive(!isPaused);
                pauseButton.interactable = true;
            }
            if (resumeButton != null)
            {
                resumeButton.gameObject.SetActive(isPaused);
                resumeButton.interactable = true;
            }
        }

        private void SetPauseResumeButtonsInteractable(bool interactable)
        {
            if (pauseButton != null)
                pauseButton.interactable = interactable;
            if (resumeButton != null)
                resumeButton.interactable = interactable;
        }

        #endregion

        public void TriggerButtonClick(Button button)
        {
            if (button == null)
            {
                Debug.LogError("TimelineStateController: Button reference is null.");
                return;
            }

            button.onClick.Invoke();

        }

        /// <summary>
        /// Jump to and start the node with the given name at runtime.
        /// </summary>
        public bool StartNodeByName(string nodeName)
        {
            if (string.IsNullOrWhiteSpace(nodeName) || sequenceNodes == null)
                return false;
            int idx = sequenceNodes.FindIndex(n => n != null && n.nodeName == nodeName);
            if (idx < 0)
            {
                Debug.LogWarning($"TimelineStateController: StartNodeByName '{nodeName}' not found.");
                return false;
            }
            StartNode(idx);
            return true;
        }
    }
}
