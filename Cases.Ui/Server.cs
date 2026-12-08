using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace Cases.Ui;

public sealed class Server : IDisposable
{
    private const int StartTimeoutSeconds = 40;

    private readonly Process process;
    private readonly string dbPath = Path.Combine(Path.GetTempPath(), $"cases-ui-{Guid.NewGuid():N}.db");

    public string Url { get; } = $"http://127.0.0.1:{FreePort()}";

    public Server()
    {
        var root = FindRoot();
        var config = new DirectoryInfo(AppContext.BaseDirectory.TrimEnd('/', '\\')).Parent!.Name;
        var web = Path.Combine(root, "Cases.Web");
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = web,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.ArgumentList.Add(Path.Combine(web, "bin", config, "net8.0", "Cases.Web.dll"));
        start.ArgumentList.Add("--urls");
        start.ArgumentList.Add(Url);
        start.Environment["ConnectionStrings__Db"] = $"Data Source={dbPath}";
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";

        process = Process.Start(start)!;
        process.OutputDataReceived += (_, _) => { };
        process.ErrorDataReceived += (_, _) => { };
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        WaitUntilReady();
    }

    public void Dispose()
    {
        process.Kill(true);
        process.Dispose();
        foreach (var file in Directory.GetFiles(Path.GetTempPath(), Path.GetFileName(dbPath) + "*"))
        {
            File.Delete(file);
        }
    }

    private void WaitUntilReady()
    {
        using var http = new HttpClient();
        var deadline = DateTime.UtcNow.AddSeconds(StartTimeoutSeconds);
        while (DateTime.UtcNow < deadline)
        {
            try
            {
                if (http.GetAsync(Url).Result.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch (AggregateException)
            {
                Thread.Sleep(300);
            }
        }
        throw new TimeoutException($"Сервер не запустився за {StartTimeoutSeconds} с");
    }

    private static int FreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private static string FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Cases.sln")))
        {
            dir = dir.Parent;
        }
        return dir?.FullName ?? throw new DirectoryNotFoundException("Не знайдено Cases.sln");
    }
}
