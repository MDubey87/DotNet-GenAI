using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.InMemory;
using OpenAI;
using System.ClientModel;
using VectorSearch;

IConfigurationRoot configuration = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
var credentials = new ApiKeyCredential(configuration["GitHubModels:Token"] ?? throw new InvalidOperationException("API key not found."));
var options = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.github.ai/inference")
};
IChatClient client = new OpenAIClient(credentials, options).GetChatClient("openai/gpt-4.1-mini").AsIChatClient();

IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator = new OpenAIClient(credentials, options)
    .GetEmbeddingClient("text-embedding-3-small").AsIEmbeddingGenerator();

var vectorStore = new InMemoryVectorStore();
var movieStore = vectorStore.GetCollection<int, Movie>("movies");
await movieStore.EnsureCollectionExistsAsync();

foreach (var movie in MovieData.Movies)
{
    var embedding = await embeddingGenerator.GenerateVectorAsync(movie.Description);
    movie.Vector = embedding;
    await movieStore.UpsertAsync(movie);
}
//1-Embed the user’s query
//2-Vectorized search
//3-Returns the records

// generate the embedding vector for the user's prompt
//var query = "I want to see family friendly movie";
var query = "A science fiction movie about space travel";
var queryEmbedding = await embeddingGenerator.GenerateVectorAsync(query);
var searchResults = movieStore.SearchAsync(queryEmbedding, top:2);
await foreach (var result in searchResults)
{ 
    Console.WriteLine($"Title: {result.Record.Title}");
    Console.WriteLine($"Description: {result.Record.Description}");
    Console.WriteLine($"Score: {result.Score}");
    Console.WriteLine();
}
