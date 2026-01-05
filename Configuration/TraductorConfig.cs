using Azure;
using Azure.AI.OpenAI;

namespace TradutorArtigosTecnicos.Configuration
{
    public class TraductorConfig
    {
        public string Endpoint { get; set; }
        public string ApiKey { get; set; }
        public string DeploymentName { get; set; }
        public string ApiVersion { get; set; }

        public static TraductorConfig FromConfiguration(IConfiguration config)
        {
            var section = config.GetSection("AzureOpenAI");
            return new TraductorConfig
            {
                Endpoint = section["Endpoint"],
                ApiKey = section["ApiKey"],
                DeploymentName = section["DeploymentName"],
                ApiVersion = section["ApiVersion"]
            };
        }

        public OpenAIClient CreateOpenAIClient()
        {
            return new OpenAIClient(
                new Uri(Endpoint),
                new AzureKeyCredential(ApiKey)
            );
        }
    }
}
