using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;
try
{


    // Get the API key from user secrets
    IConfigurationRoot configuration = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
    var credentials = new ApiKeyCredential(configuration["GitHubModels:Token"] ?? throw new InvalidOperationException("API key not found."));
    var options = new OpenAIClientOptions()
    {
        Endpoint = new Uri("https://models.github.ai/inference")

    };

    IChatClient client = new ChatClientBuilder(new OpenAIClient(credentials, options).GetChatClient("openai/gpt-4.1-mini").AsIChatClient())
        .UseFunctionInvocation()
        .Build();

    var chatOption = new ChatOptions()
    {
        Tools = [AIFunctionFactory.Create((string location, string unit) => {
        var temperature = Random.Shared.Next(5,20);
        var condition = Random.Shared.Next(0, 2) == 0 ? "sunny" : "rainy";
        return $"The weather in {location} is {condition} with a temperature of {temperature}°C.";
    },
    "getWeather",
    "Get the current weather for a given location"
    )]
    };

    List<ChatMessage> chatHistory = [new(ChatRole.System, """
    You are a hiking enthusiast who helps people discover fun hikes in their area. 
    You are upbeat and friendly.
    """)];

    // Weather conversation relevant to the registered function.
    chatHistory.Add(new(ChatRole.User, """
    I live in Istanbul and I'm looking for a moderate intensity hike. 
    What's the current weather like? 
    """));

    Console.WriteLine($"{chatHistory.Last().Role} >>> {chatHistory.Last()}");

    ChatResponse response = await client.GetResponseAsync(chatHistory, chatOption);

    chatHistory.Add(new(ChatRole.Assistant, response.Text));

    Console.WriteLine($"{chatHistory.Last().Role} >>> {chatHistory.Last()}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}