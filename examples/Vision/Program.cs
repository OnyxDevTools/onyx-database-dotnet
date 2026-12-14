using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

static string Env(string key) => Environment.GetEnvironmentVariable(key)
    ?? throw new InvalidOperationException($"Set {key}.");

var url = args.Length == 0
    ? "https://raw.githubusercontent.com/pytorch/hub/master/images/dog.jpg"
    : "data:image/jpeg;base64," + Convert.ToBase64String(await File.ReadAllBytesAsync(args[0]));
var endpoint = "https://ai.onyx.dev/v1/chat/completions?databaseId="
    + Uri.EscapeDataString(Env("ONYX_DATABASE_ID"));
using var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });
client.DefaultRequestHeaders.Add("x-onyx-key", Env("ONYX_DATABASE_API_KEY"));
client.DefaultRequestHeaders.Add("x-onyx-secret", Env("ONYX_DATABASE_API_SECRET"));
using var response = await client.PostAsJsonAsync(endpoint, new {
    model = "tier:fast:codex",
    messages = new[] { new { role = "user", content = new object[] {
        new { type = "text", text = "Describe the photo in one sentence." },
        new { type = "image_url", image_url = new { url, detail = "auto" } }
    } } }
});
response.EnsureSuccessStatusCode();
var reply = await response.Content.ReadFromJsonAsync<JsonElement>();
Console.WriteLine(reply.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString());
