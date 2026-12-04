using System.Threading;
using System.Threading.Tasks;
using Sense6.Core.Models;

namespace Sense6.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
