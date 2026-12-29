using UnityEngine;

public class ComponentToggler : MonoBehaviour
{
    // Method to turn ON a component passed as a parameter
    public void TurnOn(Component targetComponent)
    {
        ToggleComponent(targetComponent, true);
    }

    // Method to turn OFF a component passed as a parameter
    public void TurnOff(Component targetComponent)
    {
        ToggleComponent(targetComponent, false);
    }

    // Helper method to handle the actual toggling based on component type
    private void ToggleComponent(Component target, bool state)
    {
        if (target == null) 
        {
            Debug.LogWarning("ComponentToggler: Target component is null!");
            return;
        }

        // Check the type of component and toggle its enabled state
        if (target is Behaviour behaviour) behaviour.enabled = state;
        else if (target is Renderer renderer) renderer.enabled = state;
        else if (target is Collider collider) collider.enabled = state;
        else if (target is LODGroup lod) lod.enabled = state;
        else Debug.LogWarning($"ComponentToggler: Cannot toggle component of type {target.GetType().Name}");
    }
}
