using OnlineStore.CommonComponent.Kafka.Models;
using OnlineStore.ProductService.Core.EventConfiguration;
using OnlineStore.ProductService.Core.EventSubscribers;

namespace OnlineStore.ProductService.Api.Extensions;

public static class KafkaRegistrator
{
    public static void AddKafkaService(this WebApplicationBuilder builder)
    {
        var kafkaConfig = builder.Configuration.GetSection(nameof(KafkaConfiguration));

        kafkaConfig["Brokers"] = Environment.GetEnvironmentVariable("KAFKA_BROKERS") ?? "kafka:9092";
        kafkaConfig["SchemaRegistryUrl"] = Environment.GetEnvironmentVariable("SCHEMA_REGISTRY_URL") ?? "http://host.docker.internal:8081/";

        builder.Services.Configure<KafkaConfiguration>(kafkaConfig);

        builder.Services
                .AddSilverback()
                .WithConnectionToMessageBroker(
                    options => options
                        .AddKafka())
                .AddEndpointsConfigurator<EndpointsConfigurator>()
                .AddSingletonSubscriber<ShopSubscriber>();
    }
}