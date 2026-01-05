using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TradutorArtigosTecnicos.Configuration;
using TradutorArtigosTecnicos.Models;
using TradutorArtigosTecnicos.Services;

var builder = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile("appsettings.Development.json", optional: true)
    .AddEnvironmentVariables();

var config = builder.Build();
var services = new ServiceCollection();
services.AddSingleton(config);
services.AddLogging(cfg => cfg.AddConsole());

var traductorConfig = TraductorConfig.FromConfiguration(config);
services.AddSingleton(traductorConfig);
services.AddSingleton(traductorConfig.CreateOpenAIClient());
services.AddScoped<TradutorService>();

var serviceProvider = services.BuildServiceProvider();
var traductorService = serviceProvider.GetRequiredService<TradutorService>();

var articleRequest = new ArticleRequest
{
    Title = "Introduction to Cloud Computing",
    Content = @"Cloud computing is the delivery of computing services over the internet.
    It includes servers, storage, databases, networking, software, analytics, and intelligence.
    Major providers include Amazon AWS, Microsoft Azure, and Google Cloud Platform.",
    SourceLanguage = "en",
    TargetLanguage = "pt",
    TechnicalDomain = "cloud computing"
};

var result = await traductorService.TranslateArticleAsync(articleRequest);

Console.WriteLine("=== RESULTADO DA TRADUcaO ===");
Console.WriteLine($"Status: {result.Status}");
Console.WriteLine($"Tempo de Processamento: {result.ProcessingTimeMs}ms");
Console.WriteLine($"Tokens Utilizados: {result.TokensUsed}");
Console.WriteLine($"\nTítulo Traduzido:\n{result.TranslatedTitle}");
Console.WriteLine($"\nConteúdo Traduzido:\n{result.TranslatedContent}");
