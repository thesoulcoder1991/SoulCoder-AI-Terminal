using System.Text;
using System.Text.Json;

public class GeminiService
{
    // KEEP YOUR KEY HERE (I cleaned it for you)
    private readonly string _apiKey = "AIzaSyBFDuBs1V6Baowz-FEwhiZ9UUelPEg0Nuk".Trim();
    private readonly HttpClient _httpClient;

    public GeminiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GetAnswerFromSoulCoderAsync(string userQuestion, string resumeText)
    {
        // UPDATED TO GEMINI 2.5 (The 2026 Standard)
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";

        var systemPrompt = $@"
            You are 'The SoulCoder' (A .NET Expert & Ex-Math Teacher).
            RESUME CONTEXT: {resumeText}
            USER QUESTION: {userQuestion}
            Keep it short, tech-focused, and cool.";

        var payload = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = systemPrompt } } }
            }
        };

        var jsonPayload = JsonSerializer.Serialize(payload);
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return $"ERROR ({response.StatusCode}): {error}";
            }

            var jsonResponse = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonResponse);

            if (doc.RootElement.TryGetProperty("candidates", out var candidates))
            {
                return candidates[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
            }
            return "System rebooting...";
        }
        catch
        {
            return "Connection Lost. Check Internet.";
        }
    }
}