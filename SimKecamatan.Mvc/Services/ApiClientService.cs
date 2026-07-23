using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using SimKecamatan.Mvc.Models;

namespace SimKecamatan.Mvc.Services;

// Hasil generik dari pemanggilan API: sukses/gagal + data + pesan error dari backend
public class ApiResult<T>
{
    public bool Sukses { get; set; }
    public T? Data { get; set; }
    public string? PesanError { get; set; }
    public int StatusCode { get; set; }
}

public interface IApiClientService
{
    Task<ApiResult<T>> GetAsync<T>(string path);
    Task<ApiResult<T>> PostAsync<T>(string path, object body);
    Task<ApiResult<bool>> PostNoContentAsync(string path, object body);
    Task<ApiResult<bool>> PutAsync(string path, object body);
    Task<ApiResult<bool>> DeleteAsync(string path);
}

// Wrapper HttpClient terpusat: menyisipkan JWT Bearer token dari Session ke setiap request ke Web API
public class ApiClientService : IApiClientService
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _accessor;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public ApiClientService(HttpClient http, IHttpContextAccessor accessor)
    {
        _http = http;
        _accessor = accessor;
        ApplyBearerToken();
    }

    private void ApplyBearerToken()
    {
        var user = _accessor.HttpContext?.Session.GetObject<SessionUser>("SessionUser");
        if (user is not null && !string.IsNullOrEmpty(user.Token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", user.Token);
        }
    }

    public async Task<ApiResult<T>> GetAsync<T>(string path)
    {
        var response = await _http.GetAsync(path);
        return await BuildResult<T>(response);
    }

    public async Task<ApiResult<T>> PostAsync<T>(string path, object body)
    {
        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        var response = await _http.PostAsync(path, content);
        return await BuildResult<T>(response);
    }

    public async Task<ApiResult<bool>> PostNoContentAsync(string path, object body)
    {
        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        var response = await _http.PostAsync(path, content);
        return await BuildResult<bool>(response, treatSuccessAsTrue: true);
    }

    public async Task<ApiResult<bool>> PutAsync(string path, object body)
    {
        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        var response = await _http.PutAsync(path, content);
        return await BuildResult<bool>(response, treatSuccessAsTrue: true);
    }

    public async Task<ApiResult<bool>> DeleteAsync(string path)
    {
        var response = await _http.DeleteAsync(path);
        return await BuildResult<bool>(response, treatSuccessAsTrue: true);
    }

    private async Task<ApiResult<T>> BuildResult<T>(HttpResponseMessage response, bool treatSuccessAsTrue = false)
    {
        var result = new ApiResult<T> { StatusCode = (int)response.StatusCode, Sukses = response.IsSuccessStatusCode };

        if (response.IsSuccessStatusCode)
        {
            if (treatSuccessAsTrue)
            {
                result.Data = (T)(object)true;
                return result;
            }

            var json = await response.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(json))
            {
                try { result.Data = JsonSerializer.Deserialize<T>(json, JsonOpts); }
                catch { /* biarkan Data default jika body kosong/berbeda bentuk */ }
            }
        }
        else
        {
            var errBody = await response.Content.ReadAsStringAsync();
            try
            {
                using var doc = JsonDocument.Parse(errBody);
                if (doc.RootElement.TryGetProperty("message", out var msg))
                    result.PesanError = msg.GetString();
                else
                    result.PesanError = errBody;
            }
            catch { result.PesanError = string.IsNullOrWhiteSpace(errBody) ? response.ReasonPhrase : errBody; }
        }

        return result;
    }
}
