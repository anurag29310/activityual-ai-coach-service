using AiCoach.Consumers;
using AICoachService.BusinessLogic.Implementation;
using AICoachService.BusinessLogic.Interface;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHostedService<ActivityCompletedConsumer>();

builder.Services.AddSingleton<Kernel>(sp =>
{
    var kernelBuilder = Kernel.CreateBuilder();
    kernelBuilder.AddOllamaChatCompletion(
        modelId: "llama3",
        endpoint: new Uri("http://localhost:11434"));
    return kernelBuilder.Build();
});

var ollamaUrl = builder.Configuration["Ollama:BaseUrl"];

var chromaUrl = builder.Configuration["Chroma:BaseUrl"];

builder.Services.AddScoped<CoachService>();
builder.Services.AddScoped<IOllamaService, OllamaService>();
builder.Services.AddHttpClient<IVectorStoreService, VectorStoreService>();

builder.Services.AddHttpClient<ChromaDbService>(client =>
{
    client.BaseAddress =
        new Uri(chromaUrl!);
});

builder.Services.AddHttpClient<EmbeddingService>(
    client =>
    {
        client.BaseAddress =
            new Uri(ollamaUrl!);
    });

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


//using (var scope = app.Services.CreateScope())
//{
//    var dbContext = scope.ServiceProvider
//        .GetRequiredService<Icoac>();

//    dbContext.Database.Migrate();

//}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

builder.Services.AddAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
