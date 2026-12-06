namespace Kesitci.Core.Infrastructure;

/// <summary>Araç ve model indirmeleri için ortak, yüzde bildiren dosya indirici.</summary>
public static class HttpDownload
{
    public static HttpClient Client { get; } = CreateClient();

    public static async Task ToFileAsync(string url, string target, Action<int> onPercent, CancellationToken ct)
    {
        using var response = await Client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();

        var total = response.Content.Headers.ContentLength;
        await using var source = await response.Content.ReadAsStreamAsync(ct);
        await using var file = File.Create(target);

        var buffer = new byte[81920];
        long done = 0;
        var lastPercent = -1;
        int read;
        while ((read = await source.ReadAsync(buffer, ct)) > 0)
        {
            await file.WriteAsync(buffer.AsMemory(0, read), ct);
            done += read;
            if (total is > 0)
            {
                var percent = (int)(done * 100 / total.Value);
                if (percent != lastPercent)
                {
                    lastPercent = percent;
                    onPercent(percent);
                }
            }
        }

        if (total is > 0 && done != total) throw new IOException($"Eksik indirme: {done}/{total} bayt.");
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(60) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Kesitci/1.0");
        return client;
    }
}
