using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class XRRayARPlanePlacer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XRBaseInteractor inputInteractor;
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private GameObject placePrefab;
    [SerializeField] private ARAnchorManager anchorManager;

    [Header("Settings")]
    [SerializeField] private float defaultSpawnDistance = 1.5f; // Distance ahead if no plane is hit
    [SerializeField] private float minSecondsBetweenPlacements = 0.2f;
    [SerializeField] private bool enableDebugLogs = true;
    [SerializeField] private bool isPlacementArmed = false;

    private float lastPlacementTime;
    private static List<ARRaycastHit> s_Hits = new List<ARRaycastHit>();

    private void OnEnable()
    {
        ObjectPlacementSelectionUI.OnPlacementArmed += HandlePlacementArmed;
    }

    private void OnDisable()
    {
        ObjectPlacementSelectionUI.OnPlacementArmed -= HandlePlacementArmed;
    }

    private void HandlePlacementArmed(GameObject prefab)
    {
        placePrefab = prefab;
        isPlacementArmed = (prefab != null);
        if (enableDebugLogs)
        {
            Debug.Log($"[XRRayARPlanePlacer] Placement armed: {isPlacementArmed}, Prefab: {(prefab != null ? prefab.name : "None")}");
        }
    }

    private void Update()
    {
        if (!isPlacementArmed || inputInteractor == null) return;

        bool isSelectActive = false;
        bool hasSelection = false;

        var interactorType = inputInteractor.GetType();
        var selectActiveProp = interactorType.GetProperty("isSelectActive");
        var hasSelectionProp = interactorType.GetProperty("hasSelection");

        if (selectActiveProp != null) isSelectActive = (bool)selectActiveProp.GetValue(inputInteractor);
        if (hasSelectionProp != null) hasSelection = (bool)hasSelectionProp.GetValue(inputInteractor);

        if (isSelectActive)
        {
            if (hasSelection) return;
            if (Time.time - lastPlacementTime < minSecondsBetweenPlacements) return;

            TryPlaceObject();
        }
    }

    private void TryPlaceObject()
    {
        if (inputInteractor == null) return;

        Transform rayOriginTransform = inputInteractor.transform;
        var rayOriginProp = inputInteractor.GetType().GetProperty("rayOriginTransform");
        if (rayOriginProp != null)
        {
            rayOriginTransform = (Transform)rayOriginProp.GetValue(inputInteractor) ?? inputInteractor.transform;
        }

        Vector3 spawnPosition;
        Quaternion spawnRotation = rayOriginTransform.rotation;

        Ray ray = new Ray(rayOriginTransform.position, rayOriginTransform.forward);

        // Try raycasting against AR planes first; if none found, spawn free-air in front of controller
        if (raycastManager != null && raycastManager.Raycast(ray, s_Hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = s_Hits[0].pose;
            spawnPosition = hitPose.position;
            spawnRotation = hitPose.rotation;
        }
        else
        {
            spawnPosition = rayOriginTransform.position + (rayOriginTransform.forward * defaultSpawnDistance);
        }

        SpawnContent(spawnPosition, spawnRotation);
        
        lastPlacementTime = Time.time;
        isPlacementArmed = false;
    }

    private void SpawnContent(Vector3 position, Quaternion rotation)
    {
        GameObject prefabToSpawn = placePrefab;
        if (prefabToSpawn == null) return;

        GameObject spawnedObj = Instantiate(prefabToSpawn, position, rotation);
        
        ConfigureGrabInteraction(spawnedObj);

        if (enableDebugLogs)
        {
            Debug.Log($"[XRRayARPlanePlacer] Spawned {spawnedObj.name} at position {position}");
        }
    }

    private void ConfigureGrabInteraction(GameObject obj)
    {
        if (!obj.GetComponent<PlacedObject>()) obj.AddComponent<PlacedObject>();
        if (!obj.GetComponent<PlacedObjectSurface>()) obj.AddComponent<PlacedObjectSurface>();
        if (!obj.GetComponent<PlacedObjectInteractionFeedback>()) obj.AddComponent<PlacedObjectInteractionFeedback>();
        if (!obj.GetComponent<PlacedObjectPhysicsController>()) obj.AddComponent<PlacedObjectPhysicsController>();
        
        var grabInteractable = obj.GetComponent<XRGrabInteractable>();
        if (grabInteractable == null)
        {
            grabInteractable = obj.AddComponent<XRGrabInteractable>();
        }
    }
}