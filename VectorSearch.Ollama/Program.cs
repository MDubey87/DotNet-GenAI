using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel.Connectors.InMemory;
using OllamaSharp;
using VectorSearch.Ollama;

IEmbeddingGenerator<string,Embedding<float>> embeddingGenerator = new OllamaApiClient(new Uri("http://localhost:11434"), "all-minilm");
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
var searchResults = movieStore.SearchAsync(queryEmbedding, top: 2);
await foreach (var result in searchResults)
{
    Console.WriteLine($"Title: {result.Record.Title}");
    Console.WriteLine($"Description: {result.Record.Description}");
    Console.WriteLine($"Score: {result.Score}");
    Console.WriteLine();
}