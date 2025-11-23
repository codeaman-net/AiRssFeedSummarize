using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace AiRssFeedSummarize;

public class AiService(IOptions<OpenRouterConfig> openRouterConfig)
{
    public async Task<List<NewsSummary>> Summarize(string rssUrl)
    {
        var apiKey = openRouterConfig.Value.ApiKey;

        var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
        
        var requestBody = new
        {
            model = "google/gemini-2.5-flash",
            messages = new[]
            {
                new { role = "system", content = $"Sen bir API yanıt üreticisindir. Gelen RSS bağlantısında yer alan {DateOnly.FromDateTime(DateTime.Now).ToString("dd.MM.yyyy")} tarihinde yayınlanmış en güncel ilk 10 haberin içeriklerini 3-4 cümleyle özetle ve çıktıyı sadece Türkçe olarak, aşağıdaki JSON formatında üret. Başlık ve bağlantı bilgilerini sana verilen bilgiden al, özeti ise ürettiğin özetten al." },
                new { role = "user", content = $"{rssUrl}\nÖzetle ve JSON olarak döndür.\n\n{{\n\"title\": HABER_BASLIGI\n\"link\": HABER_BAGLANTISI\n\"summary\": HABER_METNI\n}}" }
            }
        };

        var jsonContent = new StringContent(
            JsonSerializer.Serialize(requestBody),
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PostAsync("https://openrouter.ai/api/v1/chat/completions", jsonContent);

        if (!response.IsSuccessStatusCode) return [];
        
        var content = await response.Content.ReadAsStringAsync();
        
        var result = JsonSerializer.Deserialize<OpenRouterResponse>(content);
        
        var summary = result?.choices[0].message.content;
        
        var newsSummaryList = JsonSerializer.Deserialize<List<NewsSummary>>(summary!);
        
        return newsSummaryList ?? [];
    }
}