using AuraWealth.BuildingBlocks.Domain;

namespace AuraWealth.Identity.Domain.Users.Events
{
    public sealed record UserLockedOutDomainEvent(
    Guid UserId,
    DateTime LockedUntilUtc) : DomainEvent;
}
