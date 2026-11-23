using System.Threading;
using System.Threading.Tasks;

namespace DoorDashIntegration.Application.Common
{
public interface ICommandHandler<in TCommand, TResult>
{
    Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
}
