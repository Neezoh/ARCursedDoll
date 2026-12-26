using System;
using System.Linq;
using UnityEditor;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.ARCore;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Management;

public static class ARAndroidSetup
{
    private const string SettingsDirectory = "Assets/XR/Settings";
    private const string MobileRendererPath = "Assets/Settings/Mobile_Renderer.asset";

    [MenuItem("Tools/AR Cursed Doll/Configure Android AR")]
    public static void Configure()
    {
        var renderer = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(MobileRendererPath);
        if (renderer == null)
        {
            Debug.LogError("Cannot configure AR: the mobile renderer was not found at " + MobileRendererPath);
            return;
        }

        XRGeneralSettingsPerBuildTarget settings = GetOrCreateSettings();
        if (settings == null)
        {
            return;
        }

        const BuildTargetGroup target = BuildTargetGroup.Android;
        if (!settings.HasManagerSettingsForBuildTarget(target))
        {
            settings.CreateDefaultManagerSettingsForBuildTarget(target);
        }

        XRManagerSettings manager = settings.ManagerSettingsForBuildTarget(target);
        if (!manager.activeLoaders.Any(loader => loader is ARCoreLoader))
        {
            if (manager.activeLoaders.Count != 0)
            {
                Debug.LogError("Android already has XR providers configured. Enable ARCore in XR Plug-in Management without replacing those providers.");
                return;
            }

            if (!XRPackageMetadataStore.AssignLoader(manager, typeof(ARCoreLoader).FullName, target) ||
                !manager.activeLoaders.Any(loader => loader is ARCoreLoader))
            {
                Debug.LogError("Could not enable the Android ARCore provider.");
                return;
            }
        }

        settings.SettingsForBuildTarget(target).InitManagerOnStart = true;
        EditorUtility.SetDirty(settings.SettingsForBuildTarget(target));
        AddRendererFeature<ARBackgroundRendererFeature>(renderer);
        AddRendererFeature<ARCommandBufferSupportRendererFeature>(renderer);
        AssetDatabase.SaveAssets();
        Debug.Log("Android ARCore and the mobile AR renderer features are configured. Check XR Plug-in Management > Project Validation for Android.");
    }

    private static XRGeneralSettingsPerBuildTarget GetOrCreateSettings()
    {
        if (EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey,
                out XRGeneralSettingsPerBuildTarget settings) && settings != null)
        {
            return settings;
        }

        string[] existing = AssetDatabase.FindAssets("t:XRGeneralSettingsPerBuildTarget");
        if (existing.Length > 1)
        {
            Debug.LogError("Multiple XR settings assets exist. Configure ARCore in XR Plug-in Management instead.");
            return null;
        }

        if (existing.Length == 1)
        {
            settings = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(
                AssetDatabase.GUIDToAssetPath(existing[0]));
        }
        else
        {
            if (!AssetDatabase.IsValidFolder("Assets/XR"))
            {
                AssetDatabase.CreateFolder("Assets", "XR");
            }

            if (!AssetDatabase.IsValidFolder(SettingsDirectory))
            {
                AssetDatabase.CreateFolder("Assets/XR", "Settings");
            }

            settings = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            string path = AssetDatabase.GenerateUniqueAssetPath(SettingsDirectory + "/XRGeneralSettingsPerBuildTarget.asset");
            AssetDatabase.CreateAsset(settings, path);
        }

        if (settings == null)
        {
            Debug.LogError("Cannot load XR Plug-in Management settings.");
            return null;
        }

        EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, settings, true);
        return settings;
    }

    private static void AddRendererFeature<T>(ScriptableRendererData renderer) where T : ScriptableRendererFeature
    {
        if (renderer.rendererFeatures.Any(feature => feature is T))
        {
            return;
        }

        var feature = ScriptableObject.CreateInstance<T>();
        feature.name = typeof(T).Name;
        AssetDatabase.AddObjectToAsset(feature, renderer);
        if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out string _, out long localId))
        {
            throw new InvalidOperationException("Could not identify the new renderer feature " + feature.name);
        }

        var serialized = new SerializedObject(renderer);
        var features = serialized.FindProperty("m_RendererFeatures");
        var featureMap = serialized.FindProperty("m_RendererFeatureMap");
        features.arraySize++;
        features.GetArrayElementAtIndex(features.arraySize - 1).objectReferenceValue = feature;
        featureMap.arraySize++;
        featureMap.GetArrayElementAtIndex(featureMap.arraySize - 1).longValue = localId;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        renderer.SetDirty();
        EditorUtility.SetDirty(renderer);
    }
}
