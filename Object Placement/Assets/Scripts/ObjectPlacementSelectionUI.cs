using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class ObjectPlacementSelectionUI : MonoBehaviour
{
    [Header("UI Buttons & Prefabs")]
    [SerializeField] private List<Button> optionButtons = new List<Button>();
    [SerializeField] private List<GameObject> optionPrefabs = new List<GameObject>();
    
    [Header("Control Buttons")]
    [SerializeField] private Button closeButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private Button physicsButton;

    [Header("Placers")]
    [SerializeField] private List<XRRayARPlanePlacer> placers = new List<XRRayARPlanePlacer>();

    [Header("Following")]
    [SerializeField] private Transform followTarget;
    [SerializeField] private Vector3 viewOffset = new Vector3(0, -0.18f, 0.7f);
    [SerializeField] private float positionFollowSpeed = 8f;
    [SerializeField] private float rotationFollowSpeed = 10f;
    [SerializeField] private Vector3 lookRotationOffsetEuler = new Vector3(0, 180, 0);

    [Header("Settings")]
    [SerializeField] private bool enableDebugLogs = true;

    public delegate void PlacementArmedHandler(GameObject prefabToPlace);
    public static event PlacementArmedHandler OnPlacementArmed;

    public UnityEvent OnResetPressed;

    private void OnEnable()
    {
        SubscribeButtonEvents();
        if (closeButton != null) closeButton.onClick.AddListener(CancelPlacement);
        if (resetButton != null) resetButton.onClick.AddListener(ResetPlacedObjects);
        if (physicsButton != null) physicsButton.onClick.AddListener(TogglePhysics);
    }

    private void OnDisable()
    {
        UnsubscribeButtonEvents();
        if (closeButton != null) closeButton.onClick.RemoveListener(CancelPlacement);
        if (resetButton != null) resetButton.onClick.RemoveListener(ResetPlacedObjects);
        if (physicsButton != null) physicsButton.onClick.RemoveListener(TogglePhysics);
    }

    private void Update()
    {
        if (followTarget != null)
        {
            Vector3 targetPosition = followTarget.position + followTarget.TransformDirection(viewOffset);
            transform.position = Vector3.Lerp(transform.position, targetPosition, positionFollowSpeed * Time.deltaTime);

            Vector3 directionToCamera = followTarget.position - transform.position;
            if (directionToCamera != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToCamera) * Quaternion.Euler(lookRotationOffsetEuler);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationFollowSpeed * Time.deltaTime);
            }
        }
    }

    private void SubscribeButtonEvents()
    {
        for (int i = 0; i < optionButtons.Count; i++)
        {
            int index = i;
            if (optionButtons[index] != null)
            {
                optionButtons[index].onClick.AddListener(() => BeginPlacementForIndex(index));
            }
        }
    }

    private void UnsubscribeButtonEvents()
    {
        for (int i = 0; i < optionButtons.Count; i++)
        {
            int index = i;
            if (optionButtons[index] != null)
            {
                optionButtons[index].onClick.RemoveListener(() => BeginPlacementForIndex(index));
            }
        }
    }

    public void BeginPlacementForIndex(int index)
    {
        if (index >= 0 && index < optionPrefabs.Count && optionPrefabs[index] != null)
        {
            GameObject selectedPrefab = optionPrefabs[index];
            OnPlacementArmed?.Invoke(selectedPrefab);
            ApplyUIState(true);

            if (enableDebugLogs)
            {
                Debug.Log($"[ObjectPlacementSelectionUI] Armed placement for prefab: {selectedPrefab.name}");
            }
        }
    }

    public void CancelPlacement()
    {
        OnPlacementArmed?.Invoke(null);
        ApplyUIState(false);

        if (enableDebugLogs)
        {
            Debug.Log("[ObjectPlacementSelectionUI] Cancelled placement.");
        }
    }

    public void ResetPlacedObjects()
    {
        OnResetPressed?.Invoke();
        PlacedObject[] spawnedObjects = Object.FindObjectsByType<PlacedObject>(FindObjectsInactive.Exclude);
        foreach (var obj in spawnedObjects)
        {
            Destroy(obj.gameObject);
        }

        if (enableDebugLogs)
        {
            Debug.Log("[ObjectPlacementSelectionUI] Reset all placed objects.");
        }
    }

    public void TogglePhysics()
    {
        PlacedObjectPhysicsController[] controllers = Object.FindObjectsByType<PlacedObjectPhysicsController>(FindObjectsInactive.Exclude);
        foreach (var ctrl in controllers)
        {
            ctrl.TogglePhysics();
        }

        if (enableDebugLogs)
        {
            Debug.Log("[ObjectPlacementSelectionUI] Toggled physics on all placed objects.");
        }
    }

    private void ApplyUIState(bool isPlacing)
    {
        foreach (var btn in optionButtons)
        {
            if (btn != null) btn.gameObject.SetActive(!isPlacing);
        }
        if (closeButton != null) closeButton.gameObject.SetActive(isPlacing);
        if (resetButton != null) resetButton.gameObject.SetActive(!isPlacing);
        if (physicsButton != null) physicsButton.gameObject.SetActive(!isPlacing);
    }
}