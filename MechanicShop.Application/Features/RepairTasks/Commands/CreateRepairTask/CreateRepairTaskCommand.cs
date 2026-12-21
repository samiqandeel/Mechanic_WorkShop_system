using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.domain.Common.Results;
using MechanicShop.domain.RepairTasks.Enums;

using MediatR;

namespace MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask;

public sealed record CreateRepairTaskCommand(
    string? Name,
    decimal LaborCost,
    RepairDurationInMinutes? EstimatedDurationInMins,
    List<CreateRepairTaskPartCommand> Parts
) : IRequest<Result<RepairTaskDto>>;