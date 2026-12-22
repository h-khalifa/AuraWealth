using AuraWealth.BuildingBlocks.Domain;

namespace AuraWealth.Identity.Domain.Users.Events
{
    public sealed record UserRegisteredDomainEvent(
    Guid UserId,
    string Email,
    DateTime OccurredAtUtc) : DomainEvent;
}
