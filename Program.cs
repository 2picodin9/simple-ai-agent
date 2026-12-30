using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Caching.Distributed;
using SimpleAIAgent.agents;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDistributedMemoryCache();

// Register GoogleAIAgentFactory and AIAgent as singleton services
builder.Services.AddSingleton<GoogleAIAgentFactory>();
builder.Services.AddSingleton<AIAgent>(sp => sp.GetRequiredService<GoogleAIAgentFactory>().Create());

var app = builder.Build();

// Map the conversation endpoint for handling user messages
app.MapPost("/api/conversation/{id}", async (
    string id,
    ConversationRequest request,
    AIAgent agent,
    IDistributedCache cache,
    CancellationToken cancellationToken
) =>
{
    // Retrieve the saved conversation state from the cache if exists
    string? saved = await cache.GetStringAsync(id, cancellationToken);
    AgentSession session = saved is null 
        ? await agent.CreateSessionAsync(cancellationToken)
        : await agent.DeserializeSessionAsync(JsonSerializer.Deserialize<JsonElement>(saved), cancellationToken: cancellationToken);

    AgentResponse response = await agent.RunAsync(request.Message, session, cancellationToken: cancellationToken);
        
    // Set the updated conversation for the next request
    JsonElement state = await agent.SerializeSessionAsync(session, cancellationToken: cancellationToken);
    await cache.SetStringAsync(id, state.GetRawText(), token: cancellationToken);

    return Results.Ok(new { answer = response.Text });
});

app.Run();

record ConversationRequest(string Message);
