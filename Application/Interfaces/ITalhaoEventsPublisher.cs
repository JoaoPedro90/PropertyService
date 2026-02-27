using Shared.Events;

namespace PropertyService.Application.Interfaces;

public interface ITalhaoEventsPublisher
{
    Task PublishTalhaoCreatedAsync(TalhaoCreatedEvent evt, CancellationToken ct = default);
}
