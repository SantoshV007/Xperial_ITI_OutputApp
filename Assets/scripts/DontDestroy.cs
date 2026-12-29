using UnityEngine;

/// <summary>
/// Marks this GameObject to persist across scene loads.
/// Attach to any GameObject that should not be destroyed on scene transition.
/// </summary>
public class DontDestroy : MonoBehaviour
{
    private static DontDestroy instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
