using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using System.Text;
using Azure.Messaging.ServiceBus;
using OnlineStore.CommonComponent.Kafka.Models;
using Microsoft.Extensions.Options;
using OnlineStore.CommonComponent.Kafka.Events.ShopEvents;
using OnlineStore.CommonComponent.Kafka.Events;

namespace OnlineStore.ProductService.Core.ServiceBusMessaging;

public class ServiceBusTopicSubscription : IServiceBusTopicSubscription
{
    private readonly IProcessData _processData;
    private readonly IConfiguration _configuration;
    private readonly ServiceBusClient _serviceBusClient;
    private readonly List<ServiceBusProcessor> _serviceBusProcessors;
    private readonly KafkaConfiguration _kafkaConfiguration;

    private const string TOPIC_PATH = "test-topic";
    private const string SUBSCRIPTION_NAME = "mytopicsubscription";
    private readonly ILogger _logger;

    public ServiceBusTopicSubscription(IProcessData processData,
        IConfiguration configuration,
        ILogger<ServiceBusTopicSubscription> logger,
        IOptions<KafkaConfiguration> kafkaConfigurationOptions)
    {
        _processData = processData;
        _configuration = configuration;
        _logger = logger;
        _kafkaConfiguration = kafkaConfigurationOptions?.Value ?? throw new ArgumentException(nameof(kafkaConfigurationOptions));

        _serviceBusClient = new ServiceBusClient(Environment.GetEnvironmentVariable("SERVICE_BUS_CONNECTION_STRING"));

        _serviceBusProcessors = new List<ServiceBusProcessor>();

        if (Environment.GetEnvironmentVariable("SERVICE_BUS_TYPE") == "topic")
        {
            _serviceBusProcessors.Add(_serviceBusClient.CreateProcessor(CommonEventHelper<ShopEvent>.GetTopicName(), _kafkaConfiguration.ConsumerGroup));
        }
        else if(Environment.GetEnvironmentVariable("SERVICE_BUS_TYPE") == "queue")
        {
            _serviceBusProcessors.Add(_serviceBusClient.CreateProcessor(CommonEventHelper<ShopEvent>.GetTopicName()));
        }
        else
        {
            throw new ArgumentException("Invalid service bus type");
        }
    }

    public async Task RegisterOnMessageHandlerAndReceiveMessages()
    {
        foreach (var processor in _serviceBusProcessors)
        {
            processor.ProcessMessageAsync += ProcessMessagesAsync;
            processor.ProcessErrorAsync += ExceptionReceivedHandler;

            await processor.StartProcessingAsync();
        }
    }

    private async Task ProcessMessagesAsync(ProcessMessageEventArgs args)
    {
        var message = args.Message;
        var body = Encoding.UTF8.GetString(message.Body);
        var messageType = message.ApplicationProperties["message-type"].ToString();
        _processData.Handle(body, messageType);
        await args.CompleteMessageAsync(message);
    }

    private Task ExceptionReceivedHandler(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Message handler encountered an exception");
        return Task.CompletedTask;
    }

    public async Task CloseSubscriptionClientAsync()
    {
        foreach (var processor in _serviceBusProcessors)
        {
            await processor.StopProcessingAsync();
            await processor.DisposeAsync();
        }

        await _serviceBusClient.DisposeAsync();
    }
}
