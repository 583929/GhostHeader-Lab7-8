using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Màn hình ASM 2: đăng nhập → tạo nhân vật → thăng cấp. Gắn lên Canvas rồi kéo thả đủ các ô trong Inspector.
/// Mọi con số trên màn hình lấy từ kết quả API – Unity không tự cộng cấp hay chỉ số. API lỗi thì giữ nguyên số cũ.
/// </summary>
public class GameUI : MonoBehaviour
{
    private const int MaxLevel = 100;
    private const string SessionExpiredMessage = "Phiên đăng nhập hết hạn, hãy đăng nhập lại.";

    [Header("Gọi API")]
    [SerializeField] private ApiClient api;

    [Header("Hai panel")]
    [SerializeField] private GameObject panelLogin;
    [SerializeField] private GameObject panelGame;

    [Header("PanelLogin")]
    [SerializeField] private TMP_InputField inputUsername;
    [SerializeField] private TMP_InputField inputPassword;
    [SerializeField] private Button buttonLogin;
    [SerializeField] private TMP_Text textLoginStatus;

    [Header("PanelGame")]
    [SerializeField] private TMP_Text textWelcome;
    [SerializeField] private TMP_InputField inputCharacterName;
    [SerializeField] private TMP_Dropdown dropdownClass;
    [SerializeField] private Button buttonCreate;
    [SerializeField] private TMP_Dropdown dropdownCharacters;
    [SerializeField] private TMP_Text textStats;
    [SerializeField] private Button buttonLevelUp;
    [SerializeField] private TMP_Text textGameStatus;
    [SerializeField] private Button buttonLogout;

    // Vị trí trong Dropdown ứng với vị trí trong danh sách.
    private readonly List<ClassDto> classes = new List<ClassDto>();
    private readonly List<CharacterDto> characters = new List<CharacterDto>();

    // Tăng mỗi lần đăng nhập / đăng xuất: kết quả API về muộn của phiên cũ sẽ bị bỏ qua.
    private int sessionId;
    private bool levelingUp;

    // ---------- 23.1. Khi bắt đầu ----------

    private void Start()
    {
        panelLogin.SetActive(true);
        panelGame.SetActive(false);
        textLoginStatus.text = "";
        textGameStatus.text = "";

        buttonLogin.onClick.AddListener(OnLoginClicked);
        inputPassword.onSubmit.AddListener(OnPasswordSubmit); // bấm Enter ở ô mật khẩu = Đăng nhập
        buttonCreate.onClick.AddListener(OnCreateClicked);
        buttonLevelUp.onClick.AddListener(OnLevelUpClicked);
        buttonLogout.onClick.AddListener(OnLogoutClicked);
        dropdownCharacters.onValueChanged.AddListener(OnCharacterSelected);
    }

    // ---------- 23.2. Đăng nhập ----------

    private void OnPasswordSubmit(string _)
    {
        if (buttonLogin.interactable)
        {
            OnLoginClicked();
        }
    }

    private void OnLoginClicked()
    {
        string username = inputUsername.text.Trim();
        string password = inputPassword.text;
        if (username.Length == 0 || password.Length == 0)
        {
            textLoginStatus.text = "Hãy nhập tên đăng nhập và mật khẩu.";
            return;
        }

        buttonLogin.interactable = false;
        textLoginStatus.text = "Đang đăng nhập…";

        LoginRequest body = new LoginRequest { username = username, password = password };
        api.Post("/api/auth/login", JsonUtility.ToJson(body), result =>
        {
            buttonLogin.interactable = true; // dù thành công hay lỗi đều mở lại nút

            if (!result.ok)
            {
                textLoginStatus.text = result.status == 401 ? "Sai tên đăng nhập hoặc mật khẩu" : result.error;
                return;
            }

            LoginResponse login = JsonUtility.FromJson<LoginResponse>(result.text);
            api.SetToken(login.token);
            sessionId++;

            inputPassword.text = "";
            textLoginStatus.text = "";
            textGameStatus.text = "";
            panelLogin.SetActive(false);
            panelGame.SetActive(true);
            LoadGameData();
        });
    }

    // ---------- 23.3. Tải dữ liệu sau khi đăng nhập ----------

    private void LoadGameData()
    {
        textWelcome.text = "Đang tải…";
        textStats.text = "";
        buttonLevelUp.interactable = false;
        buttonCreate.interactable = false;

        LoadAccount();
        LoadClasses();
        LoadCharacters(0);
    }

    private void LoadAccount()
    {
        int session = sessionId;
        api.Get("/api/accounts/me", result =>
        {
            if (session != sessionId || HandleUnauthorized(result)) return;
            if (!result.ok)
            {
                textWelcome.text = result.error;
                return;
            }

            AccountDto me = JsonUtility.FromJson<AccountDto>(result.text);
            textWelcome.text = "Xin chào " + me.username + " · Số dư: " + FormatNumber(me.balance) + " Xu";
        });
    }

    private void LoadClasses()
    {
        int session = sessionId;
        api.Get("/api/classes", result =>
        {
            if (session != sessionId || HandleUnauthorized(result)) return;
            if (!result.ok)
            {
                textGameStatus.text = result.error;
                return;
            }

            // API trả về mảng → bọc thành {"items": [...]} để JsonUtility đọc được.
            ClassList list = JsonUtility.FromJson<ClassList>("{\"items\":" + result.text + "}");
            classes.Clear();
            if (list != null && list.items != null)
            {
                classes.AddRange(list.items);
            }

            List<string> names = new List<string>();
            foreach (ClassDto item in classes)
            {
                names.Add(item.name);
            }

            dropdownClass.ClearOptions();
            dropdownClass.AddOptions(names);
            dropdownClass.SetValueWithoutNotify(0);
            dropdownClass.RefreshShownValue();
            buttonCreate.interactable = classes.Count > 0;
        });
    }

    /// <summary>Tải danh sách nhân vật rồi chọn nhân vật có Id = selectId (0 = chọn dòng đầu).</summary>
    private void LoadCharacters(int selectId)
    {
        int session = sessionId;
        api.Get("/api/characters", result =>
        {
            if (session != sessionId || HandleUnauthorized(result)) return;
            if (!result.ok)
            {
                textGameStatus.text = result.error;
                return;
            }

            CharacterList list = JsonUtility.FromJson<CharacterList>("{\"items\":" + result.text + "}");
            characters.Clear();
            if (list != null && list.items != null)
            {
                characters.AddRange(list.items);
            }

            int index = characters.FindIndex(item => item.id == selectId);
            RefreshCharacterDropdown(index < 0 ? 0 : index);
        });
    }

    /// <summary>Vẽ lại DropdownCharacters từ danh sách, chọn dòng selectedIndex và hiện chỉ số của dòng đó.</summary>
    private void RefreshCharacterDropdown(int selectedIndex)
    {
        List<string> labels = new List<string>();
        foreach (CharacterDto item in characters)
        {
            labels.Add(CharacterLabel(item));
        }

        dropdownCharacters.ClearOptions();
        dropdownCharacters.AddOptions(labels);
        dropdownCharacters.interactable = characters.Count > 0;

        if (characters.Count > 0)
        {
            int index = Mathf.Clamp(selectedIndex, 0, characters.Count - 1);
            dropdownCharacters.SetValueWithoutNotify(index);
            dropdownCharacters.RefreshShownValue();
        }

        ShowSelectedCharacter();
    }

    private void OnCharacterSelected(int index)
    {
        ShowSelectedCharacter();
    }

    private void ShowSelectedCharacter()
    {
        CharacterDto selected = GetSelectedCharacter();
        if (selected == null)
        {
            textStats.text = "Chưa có nhân vật – hãy tạo ở khung bên trái";
            buttonLevelUp.interactable = false;
            return;
        }

        textStats.text =
            selected.name + " – " + selected.className + "\n" +
            "Cấp: " + selected.level + (selected.level >= MaxLevel ? " (tối đa)" : "") + "\n" +
            "HP: " + selected.hp + "\n" +
            "Công: " + selected.attack + "\n" +
            "Thủ: " + selected.defense;
        buttonLevelUp.interactable = !levelingUp && selected.level < MaxLevel;
    }

    // ---------- 23.4. Tạo nhân vật ----------

    private void OnCreateClicked()
    {
        string characterName = inputCharacterName.text.Trim();
        if (characterName.Length < 2 || characterName.Length > 50)
        {
            textGameStatus.text = "Tên nhân vật phải từ 2 đến 50 ký tự.";
            return;
        }

        if (classes.Count == 0)
        {
            textGameStatus.text = "Chưa tải được danh sách lớp.";
            return;
        }

        ClassDto selectedClass = classes[dropdownClass.value]; // vị trí trong Dropdown = vị trí trong danh sách
        CreateCharacterRequest body = new CreateCharacterRequest { name = characterName, classId = selectedClass.id };

        buttonCreate.interactable = false;
        textGameStatus.text = "Đang tạo nhân vật…";
        int session = sessionId;
        api.Post("/api/characters", JsonUtility.ToJson(body), result =>
        {
            if (session != sessionId || HandleUnauthorized(result)) return;
            buttonCreate.interactable = classes.Count > 0;

            if (!result.ok)
            {
                textGameStatus.text = result.error; // 400: message của API
                return;
            }

            CharacterDto created = JsonUtility.FromJson<CharacterDto>(result.text);
            characters.Add(created);
            RefreshCharacterDropdown(characters.Count - 1); // chọn nhân vật mới
            inputCharacterName.text = "";
            textGameStatus.text = "Đã tạo " + created.name + " (" + created.className + ")";
        });
    }

    // ---------- 23.5. Thăng cấp ----------

    private void OnLevelUpClicked()
    {
        CharacterDto selected = GetSelectedCharacter();
        if (selected == null || levelingUp) return;

        levelingUp = true;
        buttonLevelUp.interactable = false; // khóa nút trong lúc gửi
        textGameStatus.text = "Đang thăng cấp…";
        int session = sessionId;
        int characterId = selected.id;

        api.Post("/api/characters/" + characterId + "/level-up", "{}", result =>
        {
            if (session != sessionId) return;
            levelingUp = false;
            if (HandleUnauthorized(result)) return;

            if (result.ok)
            {
                // Thay nhân vật trong danh sách bằng đối tượng API trả về (cấp và chỉ số do server tính).
                CharacterDto updated = JsonUtility.FromJson<CharacterDto>(result.text);
                int index = characters.FindIndex(item => item.id == updated.id);
                if (index >= 0)
                {
                    characters[index] = updated;
                    RefreshCharacterDropdown(index);
                }

                textGameStatus.text = "Lên cấp " + updated.level + " thành công" +
                    (updated.level >= MaxLevel ? " – nhân vật đã đạt cấp tối đa (100)" : "");
                return;
            }

            textGameStatus.text = result.error;
            if (result.status == 404 || result.status == 409)
            {
                // 404: nhân vật vừa bị xóa trên web. 409: đã cấp 100 (có thể do sửa trong database) →
                // tải lại danh sách để màn hình hiện đúng số liệu mới nhất; cấp 100 thì nút tự bị khóa.
                LoadCharacters(characterId);
            }
            else
            {
                ShowSelectedCharacter(); // lỗi khác: giữ nguyên số cũ, mở lại nút
            }
        });
    }

    // ---------- 23.6. Đăng xuất và phiên hết hạn ----------

    private void OnLogoutClicked()
    {
        Logout();
        textLoginStatus.text = "";
    }

    private void Logout()
    {
        sessionId++;
        levelingUp = false;
        api.ClearToken();
        classes.Clear();
        characters.Clear();
        dropdownClass.ClearOptions();
        dropdownCharacters.ClearOptions();
        inputPassword.text = "";
        inputCharacterName.text = "";
        textWelcome.text = "";
        textStats.text = "";
        textGameStatus.text = "";
        buttonLogin.interactable = true;
        panelGame.SetActive(false);
        panelLogin.SetActive(true);
    }

    /// <summary>Bất kỳ lời gọi nào trả 401 (token hết hạn, BE đổi Jwt:Key) → đăng xuất và báo phiên hết hạn.</summary>
    private bool HandleUnauthorized(ApiResult result)
    {
        if (result.status != 401) return false;
        Logout();
        textLoginStatus.text = SessionExpiredMessage;
        return true;
    }

    // ---------- Tiện ích ----------

    private CharacterDto GetSelectedCharacter()
    {
        if (characters.Count == 0) return null;
        int index = Mathf.Clamp(dropdownCharacters.value, 0, characters.Count - 1);
        return characters[index];
    }

    private static string CharacterLabel(CharacterDto item)
    {
        return item.name + " – " + item.className + " (Lv " + item.level + ")";
    }

    /// <summary>1100 → "1.100" (dấu chấm ngăn cách hàng nghìn như trên web).</summary>
    private static string FormatNumber(int value)
    {
        return value.ToString("N0", CultureInfo.InvariantCulture).Replace(",", ".");
    }
}
