using Repository.Interface;
using Service.Implementation;
using Service.Interface;
using Web.Mapper;
using Web.BackgroundServices;
namespace Web.Extensions;

public static class CommunicationServiceExtensions
{
    public static IServiceCollection AddCommunicationServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        //privremeno prazen real-time, se menuva so SignalR podocna
        services.AddScoped<IRealtimeNotifier, NullRealtimeNotifier>();

        // Notifikacii
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<NotificationMapper>();
        
        // Chat
        services.AddScoped<IConversationService, ConversationService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<ConversationMapper>();

        // Plakjanja
        services.AddScoped<IPaymentGateway, FakePaymentGateway>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<PaymentMapper>();
        services.AddHostedService<PaymentProcessorBackgroundService>();

        return services;
    }
}