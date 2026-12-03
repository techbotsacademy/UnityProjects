using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.EventSystems;

public class RaycastProjectileShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XRBaseInputInteractor inputInteractor;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Settings")]
    [SerializeField] private float launchSpeed = 8f;
    [SerializeField] private float projectileLifetimeSeconds = 7f;
    [SerializeField] private float spawnForwardOffset = 0.06f;
    [SerializeField] private bool blockWhilePointerOverUI = true;
    [SerializeField] private bool allowSelectFallbackForActivation = true;
    [SerializeField] private float minSecondsBetweenShots = 0.3f;
    [SerializeField] private bool enableDebugLogs = true;

    private float lastShootTime;

    private void Update()
    {
        if (inputInteractor == null) return;

        if (blockWhilePointerOverUI && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        bool isActivated = false;
        var interactorType = inputInteractor.GetType();

        var activatedProp = interactorType.GetProperty("isActivated");
        if (activatedProp != null)
        {
            isActivated = (bool)activatedProp.GetValue(inputInteractor);
        }

        if (!isActivated && allowSelectFallbackForActivation)
        {
            var selectProp = interactorType.GetProperty("isSelectActive");
            if (selectProp != null)
            {
                isActivated = (bool)selectProp.GetValue(inputInteractor);
            }
        }

        if (isActivated)
        {
            if (Time.time - lastShootTime < minSecondsBetweenShots) return;
            ShootProjectile();
            lastShootTime = Time.time;
        }
    }

    private void ShootProjectile()
    {
        if (projectilePrefab == null || inputInteractor == null) return;

        Transform origin = inputInteractor.transform;
        var rayOriginProp = inputInteractor.GetType().GetProperty("rayOriginTransform");
        if (rayOriginProp != null)
        {
            origin = (Transform)rayOriginProp.GetValue(inputInteractor) ?? inputInteractor.transform;
        }

        Vector3 spawnPosition = origin.position + (origin.forward * spawnForwardOffset);
        GameObject projectile = Instantiate(projectilePrefab, spawnPosition, origin.rotation);

        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = origin.forward * launchSpeed;
        }

        if (projectileLifetimeSeconds > 0)
        {
            Destroy(projectile, projectileLifetimeSeconds);
        }

        if (enableDebugLogs)
        {
            Debug.Log($"[RaycastProjectileShooter] Shot projectile {projectile.name} at speed {launchSpeed}");
        }
    }
}