using MediatR;

namespace AuraWealth.Identity.Contracts.Events
{
    public class UserRegisteredIntegrationEvent : INotification
    {
        public Guid UserId { get; init; }
    }
}
