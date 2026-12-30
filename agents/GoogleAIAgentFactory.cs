using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using SimpleAIAgent.tools;

namespace SimpleAIAgent.agents
{
    public sealed class GoogleAIAgentFactory
    {
        private readonly string _endpoint;
        public readonly string _apiKey;
        public readonly string _modelName;

        public GoogleAIAgentFactory(IConfiguration configuration)
        {
            _endpoint = configuration.GetValue<string>("OpenRouter:Endpoint")
                ?? throw new InvalidOperationException("Endpoint is not set.");

            _apiKey = configuration.GetValue<string>("OpenRouter:ApiKey")
                ?? throw new InvalidOperationException("API key is not set.");

            _modelName = configuration.GetValue<string>("OpenRouter:Model")
                ?? throw new InvalidOperationException("Model is not set.");
        }

        public AIAgent Create()
        {
            // Configure the OpenAI client options with the endpoint URL (OpenRouter URL)
            var clientOptions = new OpenAIClientOptions
            {
                Endpoint = new Uri(_endpoint)
            };

            OpenAIClient client = new OpenAIClient(new ApiKeyCredential(_apiKey), clientOptions);
            var chatClient = client.GetChatClient(_modelName);

            // Create weather tools instance
            var weatherTools = new WeatherTools();

            AIAgent agent = chatClient.AsAIAgent(
                name: "simple-AI-agent",
                instructions: "You are a simple AI agent that responds to user queries.",
                tools: [AIFunctionFactory.Create(weatherTools.GetCurrentTemperature)] // Add tools for agent
            );

            return agent;
        }
    }
}
