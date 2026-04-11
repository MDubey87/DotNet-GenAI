using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;

IConfigurationRoot configuration = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

var credentials = new ApiKeyCredential(configuration["GitHubModels:Token"] ?? throw new InvalidOperationException("API key not found."));
var options = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.github.ai/inference")
};

IChatClient chatClient= new OpenAIClient(credentials, options).GetChatClient("openai/gpt-4.1-mini").AsIChatClient();

// user prompts
var promptDescribeImage = "Describe the image in detail.";
var promptAnalyzeImage = "How many red cars are in the picture? and what other car colors are there?";

var systemPrompt = "You are an assistant that analyzes images and provides detailed descriptions and insights about the content of the image.";
List<ChatMessage> messages = new List<ChatMessage>
{
    new ChatMessage(ChatRole.System, systemPrompt),
    //new ChatMessage(ChatRole.User, promptDescribeImage),
    new ChatMessage(ChatRole.User, promptAnalyzeImage)
};
// read the image bytes, create a new image content part and add it to the messages
var imageFileName = "cars.png";
string image = Path.Combine(Directory.GetCurrentDirectory(), "Images", imageFileName);


AIContent aiContent= new DataContent(File.ReadAllBytes(image), "image/png");
messages.Add(new ChatMessage(ChatRole.User, new List<AIContent> { aiContent }));

// send the messages to the assistant
var response = await chatClient.GetResponseAsync(messages);
//Console.WriteLine($"Prompt: {promptDescribeImage}");
Console.WriteLine($"Prompt: {promptAnalyzeImage}");
Console.WriteLine($"Image: {imageFileName}");
Console.WriteLine($"Response: {response.Messages[0]}");