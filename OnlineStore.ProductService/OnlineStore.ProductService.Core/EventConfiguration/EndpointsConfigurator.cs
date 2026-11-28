using Confluent.Kafka;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.CommonComponent.Kafka.Events;
using OnlineStore.CommonComponent.Kafka.Events.ShopEvents;
using OnlineStore.CommonComponent.Kafka.Models;
using Silverback.Messaging.Configuration;

namespace OnlineStore.ProductService.Core.EventConfiguration;

public class EndpointsConfigurator : IEndpointsConfigurator
{
    private readonly KafkaConfiguration _kafkaConfiguration;
    private readonly IFeatureManager _featureManager;

    public EndpointsConfigurator(IOptions<KafkaConfiguration> kafkaConfigurationOptions, IFeatureManager featureManager)
    {
        _kafkaConfiguration = kafkaConfigurationOptions?.Value ?? throw new ArgumentException(nameof(kafkaConfigurationOptions));
        _featureManager = featureManager;
    }

    public void Configure(IEndpointsConfigurationBuilder builder)
    {
        if (_featureManager.IsEnabledAsync(FeatureFlags.Kafka).Result)
        {
            builder
            .AddKafkaEndpoints(
                endpoints => endpoints
                    .Configure(
                        config =>
                        {
                            config.BootstrapServers =
                                $"PLAINTEXT://{_kafkaConfiguration.Brokers}";
                        })

                    .AddInbound<ShopEvent>(
                        endpoint => endpoint
                            .ConsumeFrom(CommonEventHelper<ShopEvent>.GetTopicName())
                            .DeserializeJsonUsingNewtonsoft(x =>
                            {
                                x.UseFixedType<ShopEvent>();
                            })
                            .Configure(
                                config =>
                                {
                                    config.GroupId = _kafkaConfiguration.ConsumerGroup;
                                    config.AutoOffsetReset =
                                        AutoOffsetReset.Earliest;
                                }))
                    );
        }
    }
}