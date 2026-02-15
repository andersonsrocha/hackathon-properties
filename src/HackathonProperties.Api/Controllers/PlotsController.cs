using HackathonProperties.Application.Plots.Commands;
using HackathonProperties.Application.Plots.Queries;
using HackathonProperties.Domain.Dto;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackathonProperties.Api.Controllers;

[Route("api/[controller]")]
public class PlotsController(ILogger<PlotsController> logger, IMediator mediator) : BaseController(logger)
{
    [HttpGet]
    [Authorize("Admin")]
    [Route("{id:Guid}")]
    [ProducesResponseType(typeof(PlotDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id)
        => await Send(mediator.Send(new GetByIdRequest(id)));
    
    [HttpGet]
    [Authorize("Admin")]
    [ProducesResponseType(typeof(PlotDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get()
        => await Send(mediator.Send(new GetAllRequest()));
    
    [HttpPost]
    [Authorize("Admin")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post([FromBody] CreatePlotRequest request)
        => await Send(mediator.Send(request));
    
    [HttpPut]
    [Authorize("Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Put([FromBody] UpdatePlotRequest request)
        => await Send(mediator.Send(request));
}