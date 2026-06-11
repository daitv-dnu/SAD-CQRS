using EventConsumerService;
using EventConsumerService.Handlers;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

var builder = Host.CreateDefaultBuilder(args)
	.ConfigureServices((context, services) =>
	{
		BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
		var mongoSettings = MongoClientSettings.FromConnectionString(
			context.Configuration.GetConnectionString("MongoDb")!);
		services.AddSingleton<IMongoClient>(new MongoClient(mongoSettings));
		services.AddSingleton<UserCreatedHandler>();
		services.AddHostedService<Worker>();
	});
await builder.RunConsoleAsync();