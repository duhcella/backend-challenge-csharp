using BackendChallenge.Api.Configuration;
using BackendChallenge.Api.Contracts.Requests;
using BackendChallenge.Api.Contracts.Responses;
using BackendChallenge.Api.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BackendChallenge.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[Route("users")]
public sealed class UsersController : ControllerBase
{
    private readonly UserQueryService _userQueryService;
    private readonly DataLoadState _dataLoadState;
    private readonly PaginationOptions _paginationOptions;

    public UsersController(
        UserQueryService userQueryService,
        DataLoadState dataLoadState,
        IOptions<PaginationOptions> paginationOptions)
    {
        _userQueryService = userQueryService;
        _dataLoadState = dataLoadState;
        _paginationOptions = paginationOptions.Value;
    }

    [HttpGet]
    [ProducesResponseType(typeof(GetUsersResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetUsers(
        [FromQuery] string? region,
        [FromQuery] string? type,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 0)
    {
        if (_dataLoadState.HasError)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                message = "Falha ao carregar os dados iniciais.",
                details = _dataLoadState.ErrorMessage
            });
        }

        if (!_dataLoadState.IsLoaded)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                message = "Os dados ainda estão sendo carregados."
            });
        }

        var normalizedPageNumber = pageNumber <= 0 ? 1 : pageNumber;
        var normalizedPageSize = pageSize <= 0
            ? _paginationOptions.DefaultPageSize
            : pageSize;

        try
        {
            var response = _userQueryService.Query(new UserQueryRequest
            {
                Region = region,
                Type = type,
                PageNumber = normalizedPageNumber,
                PageSize = normalizedPageSize
            });

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}