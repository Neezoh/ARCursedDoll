using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARFloorPlacement : MonoBehaviour
{
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private Camera arCamera;
    [SerializeField] private GameObject placementIndicator;
    [SerializeField] private GameObject environmentTemplate;
    [SerializeField] private Text statusText;

    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
    private GameObject placedEnvironment;

    private void Awake()
    {
        if (raycastManager == null || planeManager == null || arCamera == null ||
            placementIndicator == null || environmentTemplate == null || statusText == null)
        {
            Debug.LogError("AR floor placement is missing one or more Inspector references.", this);
            enabled = false;
            return;
        }

        planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;
        placementIndicator.SetActive(false);
    }

    private void Update()
    {
        if (ARSession.state == ARSessionState.Unsupported)
        {
            placementIndicator.SetActive(false);
            statusText.text = "AR is not supported on this device.";
            return;
        }

        if (placedEnvironment != null)
        {
            placementIndicator.SetActive(false);
            statusText.text = "Environment placed. Reset to choose another location.";
            return;
        }

        if (ARSession.state != ARSessionState.SessionTracking)
        {
            placementIndicator.SetActive(false);
            statusText.text = "Starting AR. Allow camera access and move your phone slowly.";
            return;
        }

        Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        bool hasCenterHit = TryGetFloorPose(screenCenter, out Pose centerPose);
        placementIndicator.SetActive(hasCenterHit);
        if (hasCenterHit)
        {
            placementIndicator.transform.SetPositionAndRotation(centerPose.position, centerPose.rotation);
        }

        statusText.text = hasCenterHit
            ? "Floor found. Tap a detected floor to place."
            : "Move your phone slowly to scan the floor.";

        if (!TryGetTap(out Vector2 touchPosition))
        {
            return;
        }

        if (IsOverUI(touchPosition) || !TryGetFloorPose(touchPosition, out Pose touchPose))
        {
            return;
        }

        Vector3 direction = arCamera.transform.position - touchPose.position;
        direction.y = 0f;
        Quaternion rotation = direction.sqrMagnitude > 0.0001f
            ? Quaternion.LookRotation(direction.normalized, Vector3.up)
            : Quaternion.identity;

        placedEnvironment = Instantiate(environmentTemplate, touchPose.position, rotation);
        placedEnvironment.name = environmentTemplate.name + " (Placed)";
        placedEnvironment.SetActive(true);
        placementIndicator.SetActive(false);
    }

    // True on the frame the player taps the screen, with the tapped position.
    private bool TryGetTap(out Vector2 position)
    {
#if UNITY_EDITOR
        // A laptop has no touchscreen, so a left click counts as a tap while testing.
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            position = mouse.position.ReadValue();
            return true;
        }
#endif

        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen != null &&
            touchscreen.primaryTouch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began)
        {
            position = touchscreen.primaryTouch.position.ReadValue();
            return true;
        }

        position = default;
        return false;
    }

    public void ResetPlacement()
    {
        if (placedEnvironment != null)
        {
            Destroy(placedEnvironment);
            placedEnvironment = null;
        }

        placementIndicator.SetActive(false);
    }

    private bool TryGetFloorPose(Vector2 screenPosition, out Pose pose)
    {
        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            foreach (ARRaycastHit hit in hits)
            {
                ARPlane plane = planeManager.GetPlane(hit.trackableId);
                if (plane != null && plane.alignment == PlaneAlignment.HorizontalUp &&
                    plane.trackingState == TrackingState.Tracking)
                {
                    pose = hit.pose;
                    return true;
                }
            }
        }

        pose = default;
        return false;
    }

    private bool IsOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null)
        {
            return false;
        }

        var eventData = new PointerEventData(EventSystem.current) { position = screenPosition };
        uiHits.Clear();
        EventSystem.current.RaycastAll(eventData, uiHits);
        foreach (RaycastResult hit in uiHits)
        {
            if (hit.module is GraphicRaycaster)
            {
                return true;
            }
        }

        return false;
    }
}
