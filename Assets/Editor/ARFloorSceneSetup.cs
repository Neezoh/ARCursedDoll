using System;
using System.IO;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public static class ARFloorSceneSetup
{
    private const string ScenePath = "Assets/Scenes/ARFloorTest.unity";

    [MenuItem("Tools/AR Cursed Doll/Create AR Floor Test Scene")]
    public static void CreateScene()
    {
        if (File.Exists(ScenePath))
        {
            Debug.LogError("AR floor test scene already exists; it was not overwritten.");
            return;
        }

        Scene previousScene = SceneManager.GetActiveScene();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        SceneManager.SetActiveScene(scene);

        try
        {
            new GameObject("AR Session", typeof(ARSession), typeof(ARInputManager));

            var originObject = new GameObject("XR Origin", typeof(XROrigin));
            var origin = originObject.GetComponent<XROrigin>();
            var cameraOffset = new GameObject("Camera Offset");
            cameraOffset.transform.SetParent(originObject.transform, false);

            var cameraObject = new GameObject("AR Camera", typeof(Camera), typeof(AudioListener),
                typeof(ARCameraManager), typeof(ARCameraBackground), typeof(TrackedPoseDriver));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(cameraOffset.transform, false);
            var arCamera = cameraObject.GetComponent<Camera>();
            arCamera.clearFlags = CameraClearFlags.Color;
            arCamera.backgroundColor = Color.black;
            arCamera.nearClipPlane = 0.1f;
            arCamera.farClipPlane = 20f;

            var poseDriver = cameraObject.GetComponent<TrackedPoseDriver>();
            var positionAction = new InputAction("Position", binding: "<XRHMD>/centerEyePosition",
                expectedControlType: "Vector3");
            positionAction.AddBinding("<HandheldARInputDevice>/devicePosition");
            var rotationAction = new InputAction("Rotation", binding: "<XRHMD>/centerEyeRotation",
                expectedControlType: "Quaternion");
            rotationAction.AddBinding("<HandheldARInputDevice>/deviceRotation");
            poseDriver.positionInput = new InputActionProperty(positionAction);
            poseDriver.rotationInput = new InputActionProperty(rotationAction);
            origin.Camera = arCamera;
            origin.CameraFloorOffsetObject = cameraOffset;

            var planeManager = originObject.AddComponent<ARPlaneManager>();
            planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;
            var raycastManager = originObject.AddComponent<ARRaycastManager>();

            var lightObject = new GameObject("Directional Light", typeof(Light));
            lightObject.GetComponent<Light>().type = LightType.Directional;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var indicator = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            indicator.name = "Floor Indicator";
            indicator.transform.localScale = new Vector3(0.2f, 0.003f, 0.2f);
            UnityEngine.Object.DestroyImmediate(indicator.GetComponent<Collider>());
            indicator.SetActive(false);

            var template = new GameObject("Environment Template (replace with your assets)");
            foreach (string slotName in new[] { "Doll", "Room", "Ritual Item 1", "Ritual Item 2", "Ritual Item 3" })
            {
                new GameObject(slotName).transform.SetParent(template.transform, false);
            }
            template.transform.Find("Ritual Item 1").localPosition = new Vector3(-0.75f, 0f, 0.75f);
            template.transform.Find("Ritual Item 2").localPosition = new Vector3(0.75f, 0f, 0.75f);
            template.transform.Find("Ritual Item 3").localPosition = new Vector3(0f, 0f, -0.75f);

            var placeholder = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            placeholder.name = "Temporary Placement Marker";
            placeholder.transform.SetParent(template.transform, false);
            placeholder.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            placeholder.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
            template.SetActive(false);

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var canvasObject = new GameObject("Placement UI", typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);

            Text status = CreateText(canvasObject.transform, "Status", 38, TextAnchor.MiddleCenter);
            status.raycastTarget = false;
            RectTransform statusRect = status.rectTransform;
            statusRect.anchorMin = new Vector2(0.05f, 0.86f);
            statusRect.anchorMax = new Vector2(0.95f, 0.98f);
            statusRect.offsetMin = Vector2.zero;
            statusRect.offsetMax = Vector2.zero;

            var buttonObject = new GameObject("Reset Button", typeof(RectTransform),
                typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(canvasObject.transform, false);
            var buttonRect = buttonObject.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.3f, 0.04f);
            buttonRect.anchorMax = new Vector2(0.7f, 0.11f);
            buttonRect.offsetMin = Vector2.zero;
            buttonRect.offsetMax = Vector2.zero;
            buttonObject.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.15f, 0.9f);
            Text buttonText = CreateText(buttonObject.transform, "Label", 40, TextAnchor.MiddleCenter);
            buttonText.text = "Reset placement";
            buttonText.raycastTarget = false;
            buttonText.rectTransform.anchorMin = Vector2.zero;
            buttonText.rectTransform.anchorMax = Vector2.one;
            buttonText.rectTransform.offsetMin = Vector2.zero;
            buttonText.rectTransform.offsetMax = Vector2.zero;

            var controllerObject = new GameObject("AR Floor Placement");
            var controller = controllerObject.AddComponent<ARFloorPlacement>();
            var serialized = new SerializedObject(controller);
            serialized.FindProperty("raycastManager").objectReferenceValue = raycastManager;
            serialized.FindProperty("planeManager").objectReferenceValue = planeManager;
            serialized.FindProperty("arCamera").objectReferenceValue = arCamera;
            serialized.FindProperty("placementIndicator").objectReferenceValue = indicator;
            serialized.FindProperty("environmentTemplate").objectReferenceValue = template;
            serialized.FindProperty("statusText").objectReferenceValue = status;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            UnityEventTools.AddPersistentListener(buttonObject.GetComponent<Button>().onClick,
                controller.ResetPlacement);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                throw new IOException("Could not save " + ScenePath);
            }

            Debug.Log("Created " + ScenePath + ". The existing scene and build list were not changed.");
        }
        finally
        {
            if (previousScene.IsValid() && previousScene.isLoaded)
            {
                SceneManager.SetActiveScene(previousScene);
            }

            EditorSceneManager.CloseScene(scene, true);
        }
    }

    private static Text CreateText(Transform parent, string name, int size, TextAnchor alignment)
    {
        var textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        var text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;
        return text;
    }
}
