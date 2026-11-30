using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Forbury.Integrations.API;
using Forbury.Integrations.API.v1.Interfaces;
using Forbury.Integrations.API.v1.Interfaces.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

static class Program
{
    static int Main() => Run().GetAwaiter().GetResult();

    static async Task<int> Run()
    {
        var port = 58000 + Environment.Version.Major;
        var baseUrl = $"http://localhost:{port}/";
        string tokenBody = null, authHeader = null, apiPath = null;

        var listener = new HttpListener();
        listener.Prefixes.Add(baseUrl);
        listener.Start();
        _ = Task.Run(async () =>
        {
            while (listener.IsListening)
            {
                var ctx = await listener.GetContextAsync();
                string body;
                if (ctx.Request.Url.AbsolutePath == "/connect/token")
                {
                    tokenBody = new StreamReader(ctx.Request.InputStream).ReadToEnd();
                    body = "{\"access_token\":\"tok-123\",\"expires_in\":3600,\"token_type\":\"Bearer\"}";
                }
                else
                {
                    authHeader = ctx.Request.Headers["Authorization"];
                    apiPath = ctx.Request.Url.PathAndQuery;
                    body = "{\"Items\":[{\"Id\":7,\"Name\":\"Smoke Team\"}],\"TotalItems\":1,\"RequestedAmount\":20,\"RequestPage\":1}";
                }
                var bytes = Encoding.UTF8.GetBytes(body);
                ctx.Response.ContentType = "application/json";
                ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
                ctx.Response.Close();
            }
        });

        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string>
        {
            ["Forbury:Api:Url"] = baseUrl,
            ["Forbury:Api:Version"] = "1",
            ["Forbury:Authentication:Url"] = baseUrl,
            ["Forbury:Authentication:Clients:smoke:ClientId"] = "id",
            ["Forbury:Authentication:Clients:smoke:ClientSecret"] = "secret",
        }).Build();

        var sp = new ServiceCollection().AddForburyApi(config).BuildServiceProvider();
        foreach (var t in new[] { typeof(IForburyTeamApiClient), typeof(IForburyProductApiClient), typeof(IForburyPropertyApiClient),
                                  typeof(IForburyModelApiClient), typeof(IForburyModelDatumApiClient),
                                  typeof(IForburyModelCommercialApiClient), typeof(IForburyModelRetaillApiClient) })
            if (sp.GetService(t) == null) return Fail($"{t.Name} not registered");

        var teams = await sp.GetRequiredService<IForburyTeamApiClient>().GetTeams();
        listener.Stop();

        var asm = typeof(IForburyTeamApiClient).Assembly;
        Console.WriteLine($"[{System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}] loaded {asm.GetName().Version}");
        Console.WriteLine($"  token body: {tokenBody}\n  auth: {authHeader}\n  path: {apiPath}");
        if (tokenBody == null || !tokenBody.Contains("grant_type=client_credentials") || !tokenBody.Contains("client_id=id")) return Fail("bad token request");
        if (authHeader != "Bearer tok-123") return Fail("bad Authorization header");
        if (teams?.Items?.Count != 1 || teams.Items[0].Name != "Smoke Team") return Fail("bad deserialisation");
        Console.WriteLine("  PASS");
        return 0;
    }

    static int Fail(string m) { Console.WriteLine("  FAIL: " + m); return 1; }
}
