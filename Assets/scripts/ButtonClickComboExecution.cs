using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Watches a list of buttons and invokes a UnityEvent once every button in the
/// list has been clicked. The clicks can happen in any order and each button
/// only counts once.
/// </summary>
public class ButtonClickComboExecution : MonoBehaviour
{
    [Tooltip("Buttons that must all be clicked. Order does not matter and each button counts once.")]
    public List<Button> buttons = new List<Button>();

    [Tooltip("Invoked once, after every button in the list has been clicked.")]
    public UnityEvent onAllButtonsClicked;

    private class ButtonSubscription
    {
        public Button button;
        public UnityAction action;
    }

    private readonly List<ButtonSubscription> subscriptions = new List<ButtonSubscription>();
    private readonly HashSet<Button> trackedButtons = new HashSet<Button>();
    private readonly HashSet<Button> clickedButtons = new HashSet<Button>();

    private bool allButtonsClicked;

    /// <summary>True once every tracked button has been clicked.</summary>
    public bool AllButtonsClicked => allButtonsClicked;

    private void Awake()
    {
        ResetCombo();
    }

    private void OnEnable()
    {
        RegisterButtonListeners();
    }

    private void OnDisable()
    {
        UnregisterButtonListeners();
    }

    /// <summary>Clears the clicked state so the combo can be completed again.</summary>
    public void ResetCombo()
    {
        clickedButtons.Clear();
        allButtonsClicked = false;
    }

    private void RegisterButtonListeners()
    {
        UnregisterButtonListeners();
        trackedButtons.Clear();

        if (buttons == null)
        {
            return;
        }

        foreach (Button button in buttons)
        {
            if (button == null || !trackedButtons.Add(button))
            {
                continue;
            }

            Button capturedButton = button;
            UnityAction action = () => OnButtonClicked(capturedButton);

            capturedButton.onClick.AddListener(action);
            subscriptions.Add(new ButtonSubscription
            {
                button = capturedButton,
                action = action
            });
        }
    }

    private void UnregisterButtonListeners()
    {
        foreach (ButtonSubscription subscription in subscriptions)
        {
            if (subscription.button != null)
            {
                subscription.button.onClick.RemoveListener(subscription.action);
            }
        }

        subscriptions.Clear();
    }

    private void OnButtonClicked(Button button)
    {
        if (allButtonsClicked || button == null || !trackedButtons.Contains(button))
        {
            return;
        }

        clickedButtons.Add(button);

        if (clickedButtons.Count < trackedButtons.Count)
        {
            return;
        }

        // Mark complete before invoking so a listener that clicks a button
        // again cannot trigger the event a second time.
        allButtonsClicked = true;
        onAllButtonsClicked?.Invoke();
    }
}
