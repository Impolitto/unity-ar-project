using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Vuforia;

public static class CreateCharizardTarget
{
    const string ModelPath = "Assets/models/charizard-flying-animation/source/Charzard Flying.glb";
    const string ImagePath = "Assets/photos/Charizard.png";

    [MenuItem("Tools/AR/Create Charizard Image Target")]
    public static void Create()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Stop Play Mode before creating the Charizard target.");
            return;
        }

        var scene = SceneManager.GetActiveScene();
        var pikachuTarget = Array.Find(UnityEngine.Object.FindObjectsByType<ImageTargetBehaviour>(FindObjectsSortMode.None),
            target => target.TargetName == "Pikachu");
        if (!pikachuTarget)
        {
            Debug.LogError("Could not find the Pikachu ImageTarget in the open scene.");
            return;
        }

        var image = AssetDatabase.LoadAssetAtPath<Texture2D>(ImagePath);
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        if (!image || !model)
        {
            AssetDatabase.ImportAsset(ImagePath, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(ModelPath, ImportAssetOptions.ForceUpdate);
            image = AssetDatabase.LoadAssetAtPath<Texture2D>(ImagePath);
            model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        }
        if (!image || !model)
        {
            Debug.LogError($"Could not load Charizard image or model. Image: {image}, model: {model}");
            return;
        }

        foreach (var existing in UnityEngine.Object.FindObjectsByType<ImageTargetBehaviour>(FindObjectsSortMode.None))
        {
            if (existing.TargetName == "Charizard")
            {
                Debug.Log("A Charizard ImageTarget already exists; no duplicate was created.");
                return;
            }
        }

        var targetObject = UnityEngine.Object.Instantiate(pikachuTarget.gameObject);
        Undo.RegisterCreatedObjectUndo(targetObject, "Create Charizard Image Target");
        targetObject.name = "ImageTarget_Charizard";
        targetObject.transform.SetParent(pikachuTarget.transform.parent, false);
        targetObject.transform.localPosition = pikachuTarget.transform.localPosition;
        targetObject.transform.localRotation = pikachuTarget.transform.localRotation;
        targetObject.transform.localScale = pikachuTarget.transform.localScale;

        var targetTransform = targetObject.transform;
        for (var i = targetTransform.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(targetTransform.GetChild(i).gameObject);

        var targetBehaviour = targetObject.GetComponent<ImageTargetBehaviour>();
        var targetSerialized = new SerializedObject(targetBehaviour);
        targetSerialized.FindProperty("mTrackableName").stringValue = "Charizard";
        targetSerialized.FindProperty("mRuntimeTexture").objectReferenceValue = image;
        var height = 0.2f;
        var width = height * image.width / image.height;
        targetSerialized.FindProperty("mWidth").floatValue = width;
        targetSerialized.FindProperty("mHeight").floatValue = height;
        targetSerialized.FindProperty("mAspectRatio").floatValue = (float)image.height / image.width;
        targetSerialized.FindProperty("mInitializedInEditor").boolValue = true;
        targetSerialized.ApplyModifiedPropertiesWithoutUndo();

        var preview = targetObject.GetComponent("ImageTargetPreview");
        if (preview)
        {
            var previewSerialized = new SerializedObject(preview);
            previewSerialized.FindProperty("mTargetName").stringValue = "Charizard";
            previewSerialized.ApplyModifiedPropertiesWithoutUndo();
        }

        var rootAnimator = targetObject.GetComponent<Animator>();
        if (rootAnimator)
            Undo.DestroyObjectImmediate(rootAnimator);

        var charizard = PrefabUtility.InstantiatePrefab(model, scene) as GameObject;
        if (!charizard)
        {
            charizard = UnityEngine.Object.Instantiate(model);
            SceneManager.MoveGameObjectToScene(charizard, scene);
        }
        Undo.RegisterCreatedObjectUndo(charizard, "Add Charizard model");
        charizard.name = "Charizard (AR)";
        charizard.transform.SetParent(targetTransform, false);

        var renderers = charizard.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length > 0)
        {
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers)
                bounds.Encapsulate(renderer.bounds);
            var scale = bounds.size.y > 0.0001f ? 0.32f / bounds.size.y : 0.2f;
            charizard.transform.localScale = Vector3.one * scale;
            charizard.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
        }
        else
        {
            charizard.transform.localScale = Vector3.one * 0.2f;
            charizard.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = targetObject;
        Debug.Log("Created ImageTarget_Charizard with the Charizard image and model.");
    }
}
