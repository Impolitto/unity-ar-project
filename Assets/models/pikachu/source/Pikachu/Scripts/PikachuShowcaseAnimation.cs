using UnityEngine;

/// <summary>Lightweight looping showcase motion for the included Pikachu rig.</summary>
[DisallowMultipleComponent]
public sealed class PikachuShowcaseAnimation : MonoBehaviour
{
    [Header("Motion")]
    [Min(0.1f)] public float cycleLength = 5.6f;
    [Min(0f)] public float motionScale = 1f;
    public bool playOnStart = true;

    Transform head, leftArm, rightArm, tail1, tail2, tail3, leftEar, rightEar;
    Vector3 rootPosition, rootScale;
    Quaternion headBase, leftArmBase, rightArmBase, tail1Base, tail2Base, tail3Base, leftEarBase, rightEarBase;
    float elapsed;

    void Awake()
    {
        rootPosition = transform.localPosition;
        rootScale = transform.localScale;
        head = Find("Head"); leftArm = Find("LArm"); rightArm = Find("RArm");
        tail1 = Find("Tail1"); tail2 = Find("Tail2"); tail3 = Find("Tail3");
        leftEar = Find("LEar1"); rightEar = Find("REar1");
        headBase = Base(head); leftArmBase = Base(leftArm); rightArmBase = Base(rightArm);
        tail1Base = Base(tail1); tail2Base = Base(tail2); tail3Base = Base(tail3);
        leftEarBase = Base(leftEar); rightEarBase = Base(rightEar);
    }

    void Update()
    {
        if (!playOnStart) return;
        elapsed += Time.deltaTime;
        float t = Mathf.Repeat(elapsed, Mathf.Max(0.1f, cycleLength));
        float idle = Mathf.Sin(elapsed * 2.5f);
        float greet = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.65f, 2.0f, t)) *
                      (1f - Mathf.SmoothStep(4.35f, 4.75f, t));
        float hop = Mathf.Pow(Mathf.Max(0f, Mathf.Sin((t - 4.75f) * Mathf.PI / 0.85f)), 1.4f);
        float s = motionScale;

        transform.localPosition = rootPosition + Vector3.up * (0.035f * idle + 0.20f * hop) * s;
        float squash = 1f + 0.035f * hop - 0.018f * (1f - hop) * Mathf.Max(0f, -idle);
        transform.localScale = Vector3.Scale(rootScale, new Vector3(1f / Mathf.Sqrt(squash), squash, 1f / Mathf.Sqrt(squash)));
        Set(head, headBase, new Vector3(0f, 0f, 4f * idle + 5f * greet));
        Set(leftArm, leftArmBase, new Vector3(-8f - 14f * greet, 0f, -12f - 48f * greet * Mathf.Sin(elapsed * 10f)));
        Set(rightArm, rightArmBase, new Vector3(-8f, 0f, 12f + 5f * idle));
        Set(tail1, tail1Base, new Vector3(0f, 8f * idle + 12f * greet, 5f * idle));
        Set(tail2, tail2Base, new Vector3(0f, 13f * idle + 17f * greet, 7f * idle));
        Set(tail3, tail3Base, new Vector3(0f, 18f * idle + 22f * greet, 8f * idle));
        Set(leftEar, leftEarBase, new Vector3(0f, 0f, -5f * idle - 8f * greet));
        Set(rightEar, rightEarBase, new Vector3(0f, 0f, 5f * idle + 6f * greet));
    }

    Transform Find(string boneName)
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
            if (child.name == boneName || child.name.StartsWith(boneName + "_")) return child;
        return null;
    }

    static Quaternion Base(Transform t) => t ? t.localRotation : Quaternion.identity;
    static void Set(Transform t, Quaternion baseline, Vector3 eulerOffset)
    {
        if (t) t.localRotation = baseline * Quaternion.Euler(eulerOffset);
    }

    void OnDisable()
    {
        transform.localPosition = rootPosition;
        transform.localScale = rootScale;
        Set(head, headBase, Vector3.zero); Set(leftArm, leftArmBase, Vector3.zero);
        Set(rightArm, rightArmBase, Vector3.zero); Set(tail1, tail1Base, Vector3.zero);
        Set(tail2, tail2Base, Vector3.zero); Set(tail3, tail3Base, Vector3.zero);
        Set(leftEar, leftEarBase, Vector3.zero); Set(rightEar, rightEarBase, Vector3.zero);
    }
}
