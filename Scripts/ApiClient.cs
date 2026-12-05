using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>Kết quả một lần gọi API: ok + text khi thành công; error là câu báo lỗi để hiện lên màn hình.</summary>
public class ApiResult
{
    public bool ok;
    public long status;   // mã HTTP (0 khi không tới được máy chủ)
    public string text;   // nội dung JSON trả về
    public string error;  // câu báo lỗi (rỗng khi ok)
}

/// <summary>
/// Nơi DUY NHẤT trong game dùng UnityWebRequest (giống lib/api.js của web). Gắn script này lên GameObject "Api".
/// Token chỉ giữ trong một biến của lớp: không ghi ra file, không lưu mật khẩu.
/// </summary>
public class ApiClient : MonoBehaviour
{
    public const string ConnectionErrorMessage = "Không kết nối được máy chủ API. Hãy kiểm tra BE đã chạy chưa.";

    [Tooltip("Địa chỉ Game API, không có dấu / ở cuối. Phải khớp cổng http trong Properties/launchSettings.json của BE.")]
    [SerializeField] private string baseUrl = "http://localhost:5254";

    [Tooltip("Số giây chờ tối đa cho mỗi request.")]
    [SerializeField] private int timeoutSeconds = 10;

    private string token = "";

    public bool HasToken => !string.IsNullOrEmpty(token);

    public void SetToken(string value)
    {
        token = value ?? "";
    }

    public void ClearToken()
    {
        token = "";
    }

    public void Get(string path, Action<ApiResult> onDone)
    {
        StartCoroutine(Send("GET", path, null, onDone));
    }

    /// <summary>POST chuỗi JSON. API không có body (thăng cấp) thì gửi "{}".</summary>
    public void Post(string path, string json, Action<ApiResult> onDone)
    {
        StartCoroutine(Send("POST", path, json, onDone));
    }

    /// <summary>Coroutine gửi request: phương thức, đường dẫn (ví dụ /api/characters), chuỗi JSON body (có thể rỗng), callback.</summary>
    public IEnumerator Send(string method, string path, string jsonBody, Action<ApiResult> onDone)
    {
        string url = baseUrl.TrimEnd('/') + path;
        ApiResult result = new ApiResult();

        // Post phải dùng bản 3 tham số để có Content-Type: application/json (bản 2 tham số gửi dạng form → ASP.NET trả 415).
        using (UnityWebRequest request = method == "POST"
                   ? UnityWebRequest.Post(url, string.IsNullOrEmpty(jsonBody) ? "{}" : jsonBody, "application/json")
                   : UnityWebRequest.Get(url))
        {
            request.timeout = timeoutSeconds;
            if (!string.IsNullOrEmpty(token))
            {
                request.SetRequestHeader("Authorization", "Bearer " + token); // đúng một dấu cách sau Bearer
            }

            yield return request.SendWebRequest();

            // Đọc hết dữ liệu trước khi ra khỏi khối using (request bị giải phóng ở cuối khối).
            result.status = request.responseCode;
            result.text = request.downloadHandler != null ? request.downloadHandler.text : "";

            switch (request.result)
            {
                case UnityWebRequest.Result.Success:
                    result.ok = true;
                    result.error = "";
                    break;
                case UnityWebRequest.Result.ConnectionError:
                    // BE tắt, sai cổng, gõ https thay vì http, hoặc quá thời gian chờ.
                    result.status = 0;
                    result.error = ConnectionErrorMessage;
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    // Máy chủ trả 4xx / 5xx: lấy câu "message" của API, không có thì "Lỗi" + mã.
                    result.error = ReadErrorMessage(result.text, request.responseCode);
                    break;
                default:
                    result.error = "Lỗi xử lý dữ liệu: " + request.error;
                    break;
            }
        }

        if (onDone != null)
        {
            onDone(result);
        }
    }

    private static string ReadErrorMessage(string text, long status)
    {
        if (!string.IsNullOrEmpty(text))
        {
            try
            {
                ErrorDto error = JsonUtility.FromJson<ErrorDto>(text);
                if (error != null && !string.IsNullOrEmpty(error.message))
                {
                    return error.message;
                }
            }
            catch (ArgumentException)
            {
                // Nội dung không phải JSON – dùng câu mặc định bên dưới.
            }
        }

        return "Lỗi " + status;
    }
}
