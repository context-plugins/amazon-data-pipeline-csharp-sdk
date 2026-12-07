using System.Threading;
using System.Threading.Tasks;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
