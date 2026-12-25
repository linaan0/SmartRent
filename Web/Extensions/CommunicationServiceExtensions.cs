using Repository.Interface;
using Service.Implementation;
using Service.Interface;
using Web.Mapper;

namespace Web.Extensions;

public static class CommunicationServiceExtensions
{
    public static IServiceCollection AddCommunicationServices(this IServiceCollection services)
    {
        // Заедничко: дупла регистрација од друг колега не прави штета.
        services.AddHttpContextAccessor();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        //privremeno prazen real-time, se menuva so SignalR podocna
        services.AddScoped<IRealtimeNotifier, NullRealtimeNotifier>();

        // Notifikacii
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<NotificationMapper>();

        return services;
    }
}