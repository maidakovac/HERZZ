using Herzz.Model.Messages;

namespace Herzz.Services.Messaging;

public interface IEmailPublisher
{
    Task PublishAsync(EmailMessage email, CancellationToken cancellationToken);
}
