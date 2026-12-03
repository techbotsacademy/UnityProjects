using UnityEngine;

public class PlacedObjectInteractionFeedback : MonoBehaviour
{
    private Renderer objRenderer;
    private Color originalColor;

    private void Awake()
    {
        objRenderer = GetComponentInChildren<Renderer>();
        if (objRenderer != null)
        {
            originalColor = objRenderer.material.color;
        }
    }

    public void OnHoverEnter()
    {
        if (objRenderer != null)
        {
            objRenderer.material.color = Color.yellow;
        }
    }

    public void OnHoverExit()
    {
        if (objRenderer != null)
        {
            objRenderer.material.color = originalColor;
        }
    }
}