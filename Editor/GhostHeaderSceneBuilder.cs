// TÙY CHỌN – công cụ dựng sẵn màn hình ASM 2 (Mục 21) để đỡ kéo thả tay.
// Menu: Ghost Header → Dựng màn hình ASM 2. Công cụ chỉ chạy trong Editor (thư mục Editor), không vào bản build.
// Nếu Console báo lỗi biên dịch ở file này, cứ xóa file và dựng màn hình bằng tay theo HUONG-DAN-UNITY.md.
using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class GhostHeaderSceneBuilder
{
    private static readonly Color PanelColor = new Color(0.067f, 0.102f, 0.180f, 1f);   // #111A2E – trời đêm
    private static readonly Color BoxColor = new Color(0.090f, 0.133f, 0.224f, 1f);     // #172239
    private static readonly Color TextColor = new Color(0.925f, 0.902f, 0.839f, 1f);    // #ECE6D6
    private static readonly Color MutedColor = new Color(0.663f, 0.722f, 0.800f, 1f);   // #A9B8CC
    private static readonly Color LanternColor = new Color(0.949f, 0.663f, 0.231f, 1f); // #F2A93B

    private const float FieldHeight = 72f;
    private const float FontSize = 32f;

    [MenuItem("Ghost Header/Dựng màn hình ASM 2")]
    public static void Build()
    {
        if (GameObject.Find("PanelLogin") != null || GameObject.Find("PanelGame") != null)
        {
            EditorUtility.DisplayDialog("Ghost Header", "Scene đã có PanelLogin / PanelGame. Xóa Canvas cũ trước khi dựng lại.", "OK");
            return;
        }

        if (UnityEngine.Resources.Load<TMP_Settings>("TMP Settings") == null)
        {
            EditorUtility.DisplayDialog("Ghost Header", "Chưa có TMP Essentials. Vào Window → TextMeshPro → Import TMP Essential Resources rồi chạy lại.", "OK");
            return;
        }

        TMP_FontAsset vietnameseFont = FindVietnameseFont();
        TMP_DefaultControls.Resources resources = GetResources();

        // ---- Canvas + Canvas Scaler (1920 × 1080, Match 0.5) ----
        GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasObject, "Dựng màn hình ASM 2");
        canvasObject.layer = LayerMask.NameToLayer("UI");
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        EnsureEventSystem();

        // ---- PanelLogin ----
        GameObject panelLogin = CreatePanel("PanelLogin", canvasObject.transform);
        GameObject loginBox = CreateBox("LoginBox", panelLogin.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 640f));
        TMP_Text loginTitle = CreateText("TextLoginTitle", loginBox.transform, resources, vietnameseFont, "Ghost Header", 56f, TextAlignmentOptions.Center);
        loginTitle.color = LanternColor;
        Place(loginTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(660f, 80f));

        TMP_InputField inputUsername = CreateInput("InputUsername", loginBox.transform, resources, vietnameseFont, "Tên đăng nhập");
        Place((RectTransform)inputUsername.transform, new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(620f, FieldHeight));

        TMP_InputField inputPassword = CreateInput("InputPassword", loginBox.transform, resources, vietnameseFont, "Mật khẩu");
        inputPassword.contentType = TMP_InputField.ContentType.Password;
        inputPassword.ForceLabelUpdate();
        Place((RectTransform)inputPassword.transform, new Vector2(0.5f, 1f), new Vector2(0f, -260f), new Vector2(620f, FieldHeight));

        Button buttonLogin = CreateButton("ButtonLogin", loginBox.transform, resources, vietnameseFont, "Đăng nhập");
        Place((RectTransform)buttonLogin.transform, new Vector2(0.5f, 1f), new Vector2(0f, -360f), new Vector2(620f, FieldHeight));

        TMP_Text textLoginStatus = CreateText("TextLoginStatus", loginBox.transform, resources, vietnameseFont, "", 28f, TextAlignmentOptions.Center);
        textLoginStatus.color = MutedColor;
        Place(textLoginStatus.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -470f), new Vector2(660f, 110f));

        // ---- PanelGame ----
        GameObject panelGame = CreatePanel("PanelGame", canvasObject.transform);

        TMP_Text textWelcome = CreateText("TextWelcome", panelGame.transform, resources, vietnameseFont, "Xin chào … · Số dư: … Xu", 40f, TextAlignmentOptions.Left);
        Place(textWelcome.rectTransform, new Vector2(0f, 1f), new Vector2(560f, -70f), new Vector2(1000f, 70f));

        Button buttonLogout = CreateButton("ButtonLogout", panelGame.transform, resources, vietnameseFont, "Đăng xuất");
        Place((RectTransform)buttonLogout.transform, new Vector2(1f, 1f), new Vector2(-180f, -70f), new Vector2(260f, FieldHeight));

        // Khung trái: tạo nhân vật
        GameObject createBox = CreateBox("CreateBox", panelGame.transform, new Vector2(0f, 0.5f), new Vector2(480f, -40f), new Vector2(800f, 760f));
        TMP_Text createTitle = CreateText("TextCreateTitle", createBox.transform, resources, vietnameseFont, "Tạo nhân vật", 40f, TextAlignmentOptions.Left);
        Place(createTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(700f, 60f));

        TMP_InputField inputCharacterName = CreateInput("InputCharacterName", createBox.transform, resources, vietnameseFont, "Tên nhân vật (2–50 ký tự)");
        inputCharacterName.characterLimit = 50;
        Place((RectTransform)inputCharacterName.transform, new Vector2(0.5f, 1f), new Vector2(0f, -160f), new Vector2(700f, FieldHeight));

        TMP_Dropdown dropdownClass = CreateDropdown("DropdownClass", createBox.transform, resources, vietnameseFont);
        Place((RectTransform)dropdownClass.transform, new Vector2(0.5f, 1f), new Vector2(0f, -260f), new Vector2(700f, FieldHeight));

        Button buttonCreate = CreateButton("ButtonCreate", createBox.transform, resources, vietnameseFont, "Tạo nhân vật");
        Place((RectTransform)buttonCreate.transform, new Vector2(0.5f, 1f), new Vector2(0f, -360f), new Vector2(700f, FieldHeight));

        // Khung phải: nhân vật và thăng cấp
        GameObject heroBox = CreateBox("CharacterBox", panelGame.transform, new Vector2(1f, 0.5f), new Vector2(-520f, -40f), new Vector2(880f, 760f));
        TMP_Dropdown dropdownCharacters = CreateDropdown("DropdownCharacters", heroBox.transform, resources, vietnameseFont);
        Place((RectTransform)dropdownCharacters.transform, new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(780f, FieldHeight));

        TMP_Text textStats = CreateText("TextStats", heroBox.transform, resources, vietnameseFont, "Cấp, HP, Công, Thủ", 36f, TextAlignmentOptions.TopLeft);
        Place(textStats.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -290f), new Vector2(780f, 320f));

        Button buttonLevelUp = CreateButton("ButtonLevelUp", heroBox.transform, resources, vietnameseFont, "THĂNG CẤP");
        Place((RectTransform)buttonLevelUp.transform, new Vector2(0.5f, 1f), new Vector2(0f, -520f), new Vector2(780f, 90f));
        buttonLevelUp.GetComponent<Image>().color = LanternColor;
        buttonLevelUp.GetComponentInChildren<TMP_Text>().color = new Color(0.106f, 0.071f, 0.031f, 1f);
        buttonLevelUp.GetComponentInChildren<TMP_Text>().fontSize = 40f;

        TMP_Text textGameStatus = CreateText("TextGameStatus", heroBox.transform, resources, vietnameseFont, "", 30f, TextAlignmentOptions.Center);
        textGameStatus.color = MutedColor;
        Place(textGameStatus.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -650f), new Vector2(780f, 100f));

        panelGame.SetActive(false);

        // ---- GameObject Api (ApiClient) và GameUI trên Canvas ----
        GameObject apiObject = new GameObject("Api");
        Undo.RegisterCreatedObjectUndo(apiObject, "Dựng màn hình ASM 2");
        ApiClient apiClient = apiObject.AddComponent<ApiClient>();

        GameUI gameUI = canvasObject.AddComponent<GameUI>();
        SerializedObject serialized = new SerializedObject(gameUI);
        Assign(serialized, "api", apiClient);
        Assign(serialized, "panelLogin", panelLogin);
        Assign(serialized, "panelGame", panelGame);
        Assign(serialized, "inputUsername", inputUsername);
        Assign(serialized, "inputPassword", inputPassword);
        Assign(serialized, "buttonLogin", buttonLogin);
        Assign(serialized, "textLoginStatus", textLoginStatus);
        Assign(serialized, "textWelcome", textWelcome);
        Assign(serialized, "inputCharacterName", inputCharacterName);
        Assign(serialized, "dropdownClass", dropdownClass);
        Assign(serialized, "buttonCreate", buttonCreate);
        Assign(serialized, "dropdownCharacters", dropdownCharacters);
        Assign(serialized, "textStats", textStats);
        Assign(serialized, "buttonLevelUp", buttonLevelUp);
        Assign(serialized, "textGameStatus", textGameStatus);
        Assign(serialized, "buttonLogout", buttonLogout);
        serialized.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(canvasObject.scene);
        Selection.activeGameObject = canvasObject;

        string fontNote = vietnameseFont != null
            ? "Đã gán font " + vietnameseFont.name + " cho mọi chữ."
            : "CHƯA thấy font asset nào trong Assets/Fonts: chữ Việt có thể hiện ô vuông. Tạo font asset (Mục 20.1) rồi gán lại, hoặc đặt làm Default Font Asset.";
        EditorUtility.DisplayDialog("Ghost Header", "Đã dựng Canvas, PanelLogin, PanelGame, Api và gắn GameUI. " + fontNote + "\n\nNhấn Ctrl + S để lưu scene.", "OK");
    }

    // ---------- Tạo thành phần ----------

    private static GameObject CreatePanel(string name, Transform parent)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.layer = parent.gameObject.layer;
        panel.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)panel.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = PanelColor;
        return panel;
    }

    private static GameObject CreateBox(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        GameObject box = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        box.layer = parent.gameObject.layer;
        box.transform.SetParent(parent, false);
        box.GetComponent<Image>().color = BoxColor;
        Place((RectTransform)box.transform, anchor, position, size);
        return box;
    }

    private static TMP_Text CreateText(string name, Transform parent, TMP_DefaultControls.Resources resources, TMP_FontAsset font, string text, float size, TextAlignmentOptions alignment)
    {
        GameObject go = TMP_DefaultControls.CreateText(resources);
        go.name = name;
        go.transform.SetParent(parent, false);
        TMP_Text label = go.GetComponent<TMP_Text>();
        label.text = text;
        label.fontSize = size;
        label.color = TextColor;
        label.alignment = alignment;
        ApplyFont(label, font);
        return label;
    }

    private static TMP_InputField CreateInput(string name, Transform parent, TMP_DefaultControls.Resources resources, TMP_FontAsset font, string placeholder)
    {
        GameObject go = TMP_DefaultControls.CreateInputField(resources);
        go.name = name;
        go.transform.SetParent(parent, false);
        TMP_InputField field = go.GetComponent<TMP_InputField>();
        field.textComponent.fontSize = FontSize;
        field.textComponent.alignment = TextAlignmentOptions.MidlineLeft;
        ApplyFont(field.textComponent, font);
        if (font != null)
        {
            field.fontAsset = font;
        }

        TMP_Text placeholderText = field.placeholder as TMP_Text;
        if (placeholderText != null)
        {
            placeholderText.text = placeholder;
            placeholderText.fontSize = FontSize;
            placeholderText.alignment = TextAlignmentOptions.MidlineLeft;
            ApplyFont(placeholderText, font);
        }

        field.pointSize = FontSize;
        return field;
    }

    private static Button CreateButton(string name, Transform parent, TMP_DefaultControls.Resources resources, TMP_FontAsset font, string text)
    {
        GameObject go = TMP_DefaultControls.CreateButton(resources);
        go.name = name;
        go.transform.SetParent(parent, false);
        TMP_Text label = go.GetComponentInChildren<TMP_Text>();
        label.text = text;
        label.fontSize = FontSize;
        ApplyFont(label, font);
        return go.GetComponent<Button>();
    }

    private static TMP_Dropdown CreateDropdown(string name, Transform parent, TMP_DefaultControls.Resources resources, TMP_FontAsset font)
    {
        GameObject go = TMP_DefaultControls.CreateDropdown(resources);
        go.name = name;
        go.transform.SetParent(parent, false);
        TMP_Dropdown dropdown = go.GetComponent<TMP_Dropdown>();
        dropdown.ClearOptions(); // bỏ Option A, B, C – code đổ dữ liệu từ API vào

        if (dropdown.captionText != null)
        {
            dropdown.captionText.fontSize = FontSize;
            dropdown.captionText.text = "";
            ApplyFont(dropdown.captionText, font);
        }

        if (dropdown.itemText != null)
        {
            dropdown.itemText.fontSize = FontSize;
            ApplyFont(dropdown.itemText, font);

            // Dòng mẫu cao 20 px là quá thấp cho chữ cỡ 32 → nâng lên 60 px, khung thả xuống cao 360 px.
            RectTransform item = dropdown.itemText.transform.parent as RectTransform;
            if (item != null)
            {
                item.sizeDelta = new Vector2(item.sizeDelta.x, 60f);
                RectTransform content = item.parent as RectTransform;
                if (content != null)
                {
                    content.sizeDelta = new Vector2(content.sizeDelta.x, 60f);
                }
            }
        }

        if (dropdown.template != null)
        {
            dropdown.template.sizeDelta = new Vector2(dropdown.template.sizeDelta.x, 360f);
        }

        return dropdown;
    }

    // ---------- Tiện ích ----------

    private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void ApplyFont(TMP_Text text, TMP_FontAsset font)
    {
        if (text != null && font != null)
        {
            text.font = font;
        }
    }

    private static void Assign(SerializedObject serialized, string field, UnityEngine.Object value)
    {
        SerializedProperty property = serialized.FindProperty(field);
        if (property == null)
        {
            Debug.LogWarning("GameUI không có field " + field + " – hãy kéo thả tay trong Inspector.");
            return;
        }

        property.objectReferenceValue = value;
    }

    private static TMP_FontAsset FindVietnameseFont()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Fonts")) return null;
        string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { "Assets/Fonts" });
        if (guids.Length == 0) return null;
        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
    }

    private static TMP_DefaultControls.Resources GetResources()
    {
        TMP_DefaultControls.Resources resources = new TMP_DefaultControls.Resources();
        resources.standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        resources.background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        resources.inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd");
        resources.knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        resources.checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd");
        resources.dropdown = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd");
        resources.mask = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UIMask.psd");
        return resources;
    }

    /// <summary>Tạo EventSystem dùng Input System UI Input Module (Unity 6 mặc định dùng Input System Package).</summary>
    private static void EnsureEventSystem()
    {
        if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() != null) return;

        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem));
        Undo.RegisterCreatedObjectUndo(eventSystem, "Dựng màn hình ASM 2");

        // Tìm module của Input System bằng tên để file này vẫn biên dịch được khi project chưa cài gói Input System.
        Type inputSystemModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputSystemModule != null)
        {
            eventSystem.AddComponent(inputSystemModule);
        }
        else
        {
            eventSystem.AddComponent<StandaloneInputModule>();
        }
    }
}
