using MediatR;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}
