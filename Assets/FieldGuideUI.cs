using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;

/// <summary>Builds a touch-friendly field guide and its synthesized AR sound effects.</summary>
public sealed class FieldGuideUI : MonoBehaviour
{
    const float PanelWidth = 560f;
    const float PanelHeight = 264f;

    enum SoundKind { Pikachu, Dragon, Volcano, Toggle }

    static readonly Color Ink = new Color32(13, 19, 29, 248);
    static readonly Color Muted = new Color32(205, 216, 228, 255);
    static readonly Color Cyan = new Color32(72, 213, 219, 255);
    static readonly Color Orange = new Color32(255, 143, 72, 255);

    Text description;
    Text soundLabel;
    Text effectStatus;
    AudioSource audioSource;
    RectTransform[] soundBars;
    bool soundEnabled = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateForARScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "SampleScene" || FindFirstObjectByType<FieldGuideUI>())
            return;

        GameObject root = new GameObject("AR Field Guide");
        DontDestroyOnLoad(root);
        root.AddComponent<FieldGuideUI>();
    }

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0.9f;
        if (!FindFirstObjectByType<AudioListener>() && Camera.main)
            Camera.main.gameObject.AddComponent<AudioListener>();
        BuildInterface();
    }

    void Update()
    {
        if (soundBars == null || effectStatus == null)
            return;

        bool playing = soundEnabled && audioSource != null && audioSource.isPlaying;
        effectStatus.text = !soundEnabled ? "MUTED" : playing ? "SOUND PLAYING" : "READY";
        for (int i = 0; i < soundBars.Length; i++)
        {
            float wave = Mathf.Abs(Mathf.Sin(Time.unscaledTime * 18f + i * 0.78f));
            soundBars[i].sizeDelta = new Vector2(5f, playing ? 4f + wave * 18f : 3f);
            soundBars[i].GetComponent<Image>().color = playing ? Cyan : Muted;
        }
    }

    void BuildInterface()
    {
        if (!FindFirstObjectByType<EventSystem>())
        {
            GameObject eventObject = new GameObject("AR UI Event System", typeof(EventSystem));
            if (UnityEngine.InputSystem.InputSystem.settings != null)
                eventObject.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            else
                eventObject.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObject = new GameObject("AR Field Guide Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform panel = CreateRect("Field Guide Panel", canvas.transform);
        panel.anchorMin = new Vector2(0.5f, 0f);
        panel.anchorMax = new Vector2(0.5f, 0f);
        panel.pivot = new Vector2(0.5f, 0f);
        panel.anchoredPosition = new Vector2(0f, 28f);
        panel.sizeDelta = new Vector2(PanelWidth, PanelHeight);
        panel.gameObject.AddComponent<Image>().color = Ink;

        RectTransform accent = CreateRect("Accent", panel);
        accent.anchorMin = new Vector2(0f, 1f);
        accent.anchorMax = new Vector2(1f, 1f);
        accent.pivot = new Vector2(0.5f, 1f);
        accent.sizeDelta = new Vector2(0f, 5f);
        accent.anchoredPosition = Vector2.zero;
        accent.gameObject.AddComponent<Image>().color = Cyan;

        Text title = MakeText("AR FIELD GUIDE", panel, 23, Color.white, FontStyle.Bold);
        Place(title.rectTransform, new Vector2(22f, -19f), new Vector2(270f, 34f), new Vector2(0f, 1f));
        Text hint = MakeText("SCAN A CARD TO BRING IT TO LIFE", panel, 14, Muted, FontStyle.Bold);
        Place(hint.rectTransform, new Vector2(23f, -53f), new Vector2(350f, 22f), new Vector2(0f, 1f));

        effectStatus = MakeText("READY", panel, 13, Muted, FontStyle.Bold);
        effectStatus.alignment = TextAnchor.MiddleRight;
        Place(effectStatus.rectTransform, new Vector2(350f, -18f), new Vector2(184f, 21f), new Vector2(0f, 1f));
        soundBars = new RectTransform[12];
        for (int i = 0; i < soundBars.Length; i++)
        {
            RectTransform bar = CreateRect("Sound Wave " + i, panel);
            bar.anchorMin = new Vector2(1f, 1f);
            bar.anchorMax = new Vector2(1f, 1f);
            bar.pivot = new Vector2(1f, 0.5f);
            bar.anchoredPosition = new Vector2(-25f - i * 9f, -49f);
            bar.sizeDelta = new Vector2(5f, 3f);
            bar.gameObject.AddComponent<Image>().color = Muted;
            soundBars[i] = bar;
        }

        MakeButton("PIKACHU SPARK", panel, new Vector2(22f, -82f), Cyan,
            () => SelectEntry("PIKACHU", "Electric type - a bright, crackling spark. Scan its image card to see it in AR.", SoundKind.Pikachu));
        MakeButton("CHARIZARD ROAR", panel, new Vector2(196f, -82f), Orange,
            () => SelectEntry("CHARIZARD", "Hear a deep dragon roar, then scan its image card to see Charizard in AR.", SoundKind.Dragon));
        MakeButton("VOLCANO RUMBLE", panel, new Vector2(370f, -82f), new Color32(226, 100, 65, 255),
            () => SelectEntry("VOLCANO", "Hear a low rumble with crackling lava and drifting volcanic smoke.", SoundKind.Volcano));

        description = MakeText("Point your camera at a Pokemon or volcano image to start.", panel, 16, Color.white, FontStyle.Normal);
        Place(description.rectTransform, new Vector2(23f, -139f), new Vector2(385f, 70f), new Vector2(0f, 1f));
        soundLabel = MakeButton("SOUND: ON", panel, new Vector2(418f, -145f), new Color32(51, 67, 83, 255), ToggleSound);
        soundLabel.alignment = TextAnchor.MiddleCenter;
        soundLabel.fontSize = 15;
        soundLabel.rectTransform.sizeDelta = new Vector2(118f, 42f);

        Text footer = MakeText("TAP A BUTTON TO HEAR ITS SOUND EFFECT", panel, 12, Muted, FontStyle.Normal);
        Place(footer.rectTransform, new Vector2(23f, -226f), new Vector2(360f, 20f), new Vector2(0f, 1f));
    }

    void SelectEntry(string title, string details, SoundKind sound)
    {
        description.text = title + "\n" + details;
        PlayEffect(sound);
    }

    void ToggleSound()
    {
        soundEnabled = !soundEnabled;
        soundLabel.text = soundEnabled ? "SOUND: ON" : "SOUND: OFF";
        if (soundEnabled)
            PlayEffect(SoundKind.Toggle);
        else if (audioSource)
            audioSource.Stop();
    }

    void PlayEffect(SoundKind kind)
    {
        if (!soundEnabled)
            return;

        const int sampleRate = 44100;
        float duration = kind == SoundKind.Dragon ? 2.2f : kind == SoundKind.Volcano ? 1.8f : kind == SoundKind.Pikachu ? 0.72f : 0.2f;
        int count = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        float[] samples = new float[count];
        float phase = 0f;
        float filteredNoise = 0f;
        uint randomState = 0x6D2B79F5u;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)sampleRate;
            float progress = i / (float)count;
            randomState ^= randomState << 13;
            randomState ^= randomState >> 17;
            randomState ^= randomState << 5;
            float noise = (randomState & 0x00FFFFFFu) / 8388607.5f - 1f;
            float sample;

            if (kind == SoundKind.Pikachu || kind == SoundKind.Toggle)
            {
                float frequency = kind == SoundKind.Toggle ? 620f : Mathf.Lerp(420f, 1160f, progress);
                phase += 2f * Mathf.PI * frequency / sampleRate;
                float pulse = kind == SoundKind.Toggle ? 1f : 0.55f + 0.45f * Mathf.Max(0f, Mathf.Sin(t * 32f));
                float envelope = Mathf.Exp(-4f * progress) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(progress * 4f));
                sample = (Mathf.Sin(phase) + 0.24f * Mathf.Sin(phase * 2f)) * envelope * pulse;
            }
            else if (kind == SoundKind.Dragon)
            {
                float frequency = 92f - 34f * progress + 9f * Mathf.Sin(t * 19f);
                phase += 2f * Mathf.PI * frequency / sampleRate;
                filteredNoise += 0.055f * (noise - filteredNoise);
                float attack = Mathf.SmoothStep(0f, 1f, progress * 11f);
                float release = 1f - Mathf.SmoothStep(0.58f, 1f, progress);
                float growl = 0.7f + 0.3f * Mathf.Sin(t * 38f);
                float voice = Mathf.Sin(phase) + 0.38f * Mathf.Sin(phase * 1.92f) + 0.2f * Mathf.Sin(phase * 3.07f);
                sample = (voice * 0.7f + filteredNoise * 1.5f) * attack * release * growl;
            }
            else
            {
                float frequency = 48f + 11f * Mathf.Sin(t * 8f);
                phase += 2f * Mathf.PI * frequency / sampleRate;
                filteredNoise += 0.025f * (noise - filteredNoise);
                float envelope = Mathf.Sin(Mathf.PI * progress) * (0.65f + 0.35f * Mathf.Sin(t * 5f));
                float crackle = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * 21f)), 18f) * 0.5f;
                sample = (Mathf.Sin(phase) * 0.7f + filteredNoise * 2f + crackle) * envelope;
            }

            samples[i] = Mathf.Clamp(sample * 0.48f, -1f, 1f);
        }

        AudioClip clip = AudioClip.Create(kind + " AR Sound Effect", count, 1, sampleRate, false);
        clip.SetData(samples, 0);
        audioSource.Stop();
        audioSource.PlayOneShot(clip);
        Destroy(clip, duration + 0.25f);
    }

    static RectTransform CreateRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static Text MakeText(string value, Transform parent, int size, Color color, FontStyle style)
    {
        GameObject go = new GameObject(value, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Text text = go.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.color = color;
        text.fontStyle = style;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        outline.effectDistance = new Vector2(1f, -1f);
        return text;
    }

    Text MakeButton(string label, Transform parent, Vector2 position, Color color, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(158f, 46f);
        Image image = go.GetComponent<Image>();
        image.color = color;
        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        ColorBlock colors = button.colors;
        colors.highlightedColor = Color.Lerp(color, Color.white, 0.2f);
        colors.pressedColor = Color.Lerp(color, Color.black, 0.2f);
        button.colors = colors;

        Text text = MakeText(label, go.transform, 14, Color.white, FontStyle.Bold);
        text.alignment = TextAnchor.MiddleCenter;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(4f, 0f);
        text.rectTransform.offsetMax = new Vector2(-4f, 0f);
        return text;
    }

    static void Place(RectTransform rect, Vector2 position, Vector2 size, Vector2 pivot)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
