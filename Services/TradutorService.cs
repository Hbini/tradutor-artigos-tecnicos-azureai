using Azure.AI.OpenAI;
using TradutorArtigosTecnicos.Configuration;
using TradutorArtigosTecnicos.Models;
using System.Diagnostics;

namespace TradutorArtigosTecnicos.Services
{
    public class TradutorService
    {
        private readonly OpenAIClient _client;
        private readonly TraductorConfig _config;
        private readonly ILogger<TradutorService> _logger;

        public TradutorService(OpenAIClient client, TraductorConfig config, ILogger<TradutorService> logger)
        {
            _client = client;
            _config = config;
            _logger = logger;
        }

        public async Task<TranslationResponse> TranslateArticleAsync(ArticleRequest request)
        {
            var stopwatch = Stopwatch.StartNew();
            var response = new TranslationResponse
            {
                SourceLanguage = request.SourceLanguage,
                TargetLanguage = request.TargetLanguage
            };

            try
            {
                if (!request.IsValid())
                {
                    response.Status = "Error";
                    response.ErrorMessage = "Requisicao invalida";
                    return response;
                }

                _logger.LogInformation($"Traduzindo artigo do dominio: {request.TechnicalDomain}");

                var chatCompletionsOptions = new ChatCompletionsOptions
                {
                    DeploymentName = _config.DeploymentName,
                    Messages =
                    {
                        new ChatMessage(ChatRole.System, CriarPromptTrad ucao(request)),
                        new ChatMessage(ChatRole.User, request.Content)
                    },
                    Temperature = 0.3f,
                    MaxTokens = 4000,
                    TopP = 0.95f
                };

                var chatCompletion = await _client.GetChatCompletionsAsync(chatCompletionsOptions);
                response.TranslatedContent = chatCompletion.Value.Choices[0].Message.Content;
                response.TokensUsed = chatCompletion.Value.Usage.TotalTokens;
                response.Status = "Success";
                response.ConfidenceScore = 0.95f;

                _logger.LogInformation($"Traducao concluida com sucesso");
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.ErrorMessage = $"Erro: {ex.Message}";
                _logger.LogError(ex, "Erro durante traducao");
            }
            finally
            {
                stopwatch.Stop();
                response.ProcessingTimeMs = stopwatch.ElapsedMilliseconds;
            }

            return response;
        }

        private string CriarPromptTrad ucao(ArticleRequest request)
        {
            return $@"Voce e um tradutor especializado em artigos tecnicos de {request.TechnicalDomain}.
                INSTRUCOES CRITICAS:
                1. Mantenha TODOS os termos tecnicos precisos
                2. Use terminologia padrao da industria
                3. Preserve a estrutura e formatacao
                4. Mantenha nomes de produtos e APIs inalterados
                Idioma Destino: {request.TargetLanguage}
                Dominio: {request.TechnicalDomain}
                Traduza o seguinte artigo:";
        }
    }
}
