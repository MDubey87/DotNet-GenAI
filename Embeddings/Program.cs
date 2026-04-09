using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;
using System.Numerics.Tensors;

IConfigurationRoot configuration = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
var credentials = new ApiKeyCredential(configuration["GitHubModels:Token"] ?? throw new InvalidOperationException("API key not found."));
var options = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.github.ai/inference")
};
IChatClient client = new OpenAIClient(credentials, options).GetChatClient("openai/gpt-4.1-mini").AsIChatClient();

IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator = new OpenAIClient(credentials, options).GetEmbeddingClient("text-embedding-3-small").AsIEmbeddingGenerator();
//1- Generate Single Embedding
//var embeddings = await embeddingGenerator.GenerateVectorAsync("Hello World!");
//Console.WriteLine($"Embedding Dimensions:{embeddings.Span.Length}");
//foreach (var value in embeddings.Span)
//{
//    Console.Write("{0:0.00}, ", value);
//}

//2- Compare multiple embeddings using cosine similarity
var catVector = await embeddingGenerator.GenerateVectorAsync("cat");
var dogVector = await embeddingGenerator.GenerateVectorAsync("dog");
var kittenVector = await embeddingGenerator.GenerateVectorAsync("kitten");
Console.WriteLine($"Cosine Similarity between cat and dog: {TensorPrimitives.CosineSimilarity(catVector.Span, dogVector.Span):F2}");
Console.WriteLine($"Cosine Similarity between cat and kitten: {TensorPrimitives.CosineSimilarity(catVector.Span, kittenVector.Span):F2}");
Console.WriteLine($"Cosine Similarity between dog and kitten: {TensorPrimitives.CosineSimilarity(dogVector.Span, kittenVector.Span):F2}");