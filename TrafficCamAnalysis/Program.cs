using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;
using TrafficCamAnalysis;

IConfigurationRoot configuration = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

var credentials = new ApiKeyCredential(configuration["GitHubModels:Token"] ?? throw new InvalidOperationException("API key not found."));
var options = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.github.ai/inference")
};

IChatClient chatClient = new OpenAIClient(credentials, options).GetChatClient("openai/gpt-4.1-mini").AsIChatClient();
foreach (var imagePath in Directory.GetFiles("images", "*.jpg"))
{
    var name = Path.GetFileNameWithoutExtension(imagePath);

    var message = new ChatMessage(ChatRole.User, $$"""
        Extract information from this image from camera {{name}}.
        
            Respond with a JSON object in this form: {
            "Status": string // One of these values: "Clear", "Flowing", "Congested", "Blocked",
            "NumCars": number,
            "NumTrucks": number
        }
        """);
    message.Contents.Add(new DataContent(File.ReadAllBytes(imagePath), "image/jpg"));

    var response = await chatClient.GetResponseAsync<TrafficCamResult>([message]);

    if (response.TryGetResult(out var result))
    {
        Console.WriteLine($"{name} status: {result.Status} (cars: {result.NumCars}, trucks: {result.NumTrucks})");
    }
}