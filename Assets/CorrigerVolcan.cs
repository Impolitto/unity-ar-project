using System.Collections.Generic;
using UnityEngine;

// A placer sur l'objet "volcan". Agit pendant le mode Play.
public class CorrigerVolcan : MonoBehaviour
{
    public Texture2D textureLave;            // glisser lave.png ici si le sol est uni
    public float lumiereSoleil = 0.9f;
    public float lueurLave = 0.8f;

    readonly List<Transform> fumees = new List<Transform>();
    readonly List<Vector3> departs = new List<Vector3>();

    void Start()
    {
        // 1. lumières : on éteint tout sauf les directionnelles de la scène
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (l.transform.IsChildOf(transform) || l.type != LightType.Directional)
                l.gameObject.SetActive(false);
            else
                l.intensity = lumiereSoleil;
        }
        // 2. caméras importées
        foreach (var c in GetComponentsInChildren<Camera>(true))
            c.gameObject.SetActive(false);

        // 3. couleurs
        var fumee = new Material(Shader.Find("Sprites/Default"));
        fumee.color = new Color(0.35f, 0.31f, 0.29f, 0.3f);

        foreach (var r in GetComponentsInChildren<Renderer>(true))
        {
            if (r.name.StartsWith("Fumee"))
            {
                r.gameObject.SetActive(true);
                r.sharedMaterial = fumee;
                fumees.Add(r.transform);
                departs.Add(r.transform.position - transform.position);
                continue;
            }
            foreach (var m in r.materials)
            {
                if (m.name.StartsWith("Roche"))
                    Regler(m, new Color(0.23f, 0.17f, 0.14f), Color.black, null);
                else if (m.name.StartsWith("Feu"))
                    Regler(m, new Color(1f, 0.5f, 0.15f), new Color(1f, 0.4f, 0.08f), null);
                else if (m.name.StartsWith("Lave"))
                {
                    Texture t = textureLave ? textureLave : m.mainTexture;
                    Color c = t ? Color.white : new Color(0.8f, 0.22f, 0.03f);
                    Regler(m, c * 0.5f, c * lueurLave, t);
                }
            }
        }
    }

    void Regler(Material m, Color couleur, Color emission, Texture t)
    {
        couleur.a = 1f;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", couleur);
        if (m.HasProperty("_Color")) m.SetColor("_Color", couleur);
        if (t)
        {
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", t);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", t);
            if (m.HasProperty("_EmissionMap")) m.SetTexture("_EmissionMap", t);
        }
        m.EnableKeyword("_EMISSION");
        if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", emission);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.1f);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
    }

    // petit mouvement de la fumée
    void LateUpdate()
    {
        float amplitude = 0.04f * transform.lossyScale.x;
        for (int i = 0; i < fumees.Count; i++)
            fumees[i].position = transform.position + departs[i]
                + transform.up * Mathf.Sin(Time.time * 2f + i) * amplitude;
    }
}
