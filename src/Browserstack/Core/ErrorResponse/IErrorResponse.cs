using System.Threading;
using System.Threading.Tasks;
using Browserstack.Core.Models;

namespace Browserstack.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
