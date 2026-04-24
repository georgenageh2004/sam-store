using System;
using API.DTOs;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace API.controller;

public class BuggyController:BaseAPIController
{
[HttpGet("unauthorized")]
public IActionResult GetUnAuthrized()
    {
        return Unauthorized();
    }

[HttpGet("badrequest")]
public IActionResult GetBadRequest()
    {
        return BadRequest("too bad request");
    }


[HttpGet("notfound")]
public IActionResult GetNotFound()
    {
        return NotFound("request not found");
    }
[HttpGet("internalerror")]
public IActionResult GetInternalError()
    {
        throw new Exception("this is an internal server error");
    }

    [HttpPost("validationerror")]
    public IActionResult GetValidationError(CreateProductDTO product)
    {
        return Ok();
    }

}
