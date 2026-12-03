using UnityEngine;

public class CloseRangeGrabSelectFilter : MonoBehaviour
{
    [SerializeField] private float maxGrabDistance = 1.5f;

    public bool CanSelect(Transform interactorTransform, Transform targetTransform)
    {
        float distance = Vector3.Distance(interactorTransform.position, targetTransform.position);
        return distance <= maxGrabDistance;
    }
}