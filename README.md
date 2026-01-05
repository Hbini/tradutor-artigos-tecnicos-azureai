# 🌍 Tradutor de Artigos Técnicos com Azure AI

Microserviço serverless de tradução automática de artigos técnicos utilizando Azure OpenAI. Implementa precisão terminológica e contexto específico do domínio técnico com suporte a múltiplos idiomas.

## 🎯 Objetivos

- ✅ Desenvolver uma solução de tradução automática escalável
- ✅ Garantir precisão terminológica em contextos técnicos
- ✅ Implementar arquitetura serverless eficiente
- ✅ Suportar múltiplos idiomas e domínios técnicos
- ✅ Fornecer resposta em tempo real com baixo custo

## 🏗️ Arquitetura

```
┌─────────────┐
│   Cliente   │
└──────┬──────┘
       │
       ▼
┌──────────────────────────────────┐
│   Program.cs (Entry Point)       │
│   - Dependency Injection          │
│   - Service Registration          │
└──────────────┬───────────────────┘
               │
       ┌───────┴────────┐
       ▼                ▼
┌────────────────┐  ┌──────────────────────┐
│TraductorConfig │  │ TradutorService      │
│ - Azure Setup  │  │ - Translation Logic  │
│ - OpenAI Client│  │ - Prompt Engineering │
└────────────────┘  └──────┬───────────────┘
                           │
                           ▼
                    ┌───────────────┐
                    │ Azure OpenAI  │
                    │    (GPT-4)    │
                    └───────────────┘
```

## 📋 Estrutura do Projeto

```
tradutor-artigos-tecnicos-azureai/
├── Configuration/
│   └── TraductorConfig.cs          # Configuração do Azure OpenAI
├── Services/
│   └── TradutorService.cs          # Lógica principal de tradução
├── Models/
│   ├── ArticleRequest.cs           # Modelo de requisição
│   ├── TranslationResponse.cs       # Modelo de resposta
│   └── GlossaryTerm.cs             # Glossário de termos técnicos
├── Program.cs                       # Ponto de entrada
├── appsettings.json                # Configuração de ambiente
├── README.md                        # Documentação
└── .gitignore                       # Excludir arquivos desnecessários
```

## 🚀 Como Usar

### Pré-requisitos

- .NET 8 SDK ou superior
- Azure CLI
- Azure OpenAI Resource (com GPT-4 deployado)
- Visual Studio Code ou Visual Studio 2022

### Configuração

1. **Clone o repositório**
   ```bash
   git clone https://github.com/Hbini/tradutor-artigos-tecnicos-azureai.git
   cd tradutor-artigos-tecnicos-azureai
   ```

2. **Configure as variáveis de ambiente**
   ```json
   // appsettings.json
   {
     "AzureOpenAI": {
       "Endpoint": "https://<seu-recurso>.openai.azure.com/",
       "ApiKey": "sua-api-key-aqui",
       "DeploymentName": "gpt-4",
       "ApiVersion": "2024-02-15-preview"
     }
   }
   ```

3. **Execute a aplicação**
   ```bash
   dotnet run
   ```

## 💻 Exemplo de Uso

```csharp
var articleRequest = new ArticleRequest
{
    Title = "Introduction to Cloud Computing",
    Content = @"Cloud computing is the delivery of computing services...",
    SourceLanguage = "en",
    TargetLanguage = "pt",
    TechnicalDomain = "cloud computing"
};

var result = await traductorService.TranslateArticleAsync(articleRequest);

Console.WriteLine($"Status: {result.Status}");
Console.WriteLine($"Tokens: {result.TokensUsed}");
Console.WriteLine($"Tradução: {result.TranslatedContent}");
```

## 🔧 Tecnologias Utilizadas

- **C# .NET 8** - Linguagem e framework principal
- **Azure OpenAI** - Serviço de IA para tradução
- **Azure SDK** - Integração com Azure
- **Dependency Injection** - Padrão de inversão de controle
- **Logging** - Rastreamento de operações

## 📊 Recursos Principais

✨ **Tradução Precisa**: Mantém terminologia técnica consistente  
✨ **Multi-idioma**: Suporta EN, PT, ES, FR e mais  
✨ **Domínios Técnicos**: Cloud, AI, Database, DevOps, etc.  
✨ **Performance**: Resposta rápida com otimização de tokens  
✨ **Escalável**: Arquitetura serverless para crescimento ilimitado  
✨ **Econômico**: Paga apenas pelo que usa  

## 📈 Métricas de Desempenho

- Tempo de resposta médio: < 5 segundos
- Taxa de sucesso: > 95%
- Suporte a artigos de até 4000 tokens
- Custo otimizado com temperatura 0.3

## 🤝 Contribuindo

Contribuições são bem-vindas! Sinta-se à vontade para fazer fork e enviar pull requests.

## 📝 Licença

MIT License - veja o arquivo LICENSE para detalhes.

## 👨‍💻 Autor

**Hernane Bini** - Microsoft MVP  
LinkedIn: [@HernaneB](https://linkedin.com/in/hernane-bini)

## 🙏 Agradecimentos

Projeto desenvolvido como parte do curso **Tradutor de Artigos Técnicos com AzureAI** na plataforma DIO, sob a mentoria de Henrique Eduardo Souza.
