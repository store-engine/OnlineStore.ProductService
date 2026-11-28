namespace OnlineStore.ProductService.Core.Abstractions;

public interface IServiceBusTopicSubscription
{
    Task RegisterOnMessageHandlerAndReceiveMessages();
    Task CloseSubscriptionClientAsync();
}
