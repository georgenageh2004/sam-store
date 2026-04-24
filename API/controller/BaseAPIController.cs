using System;
using API.RequesrPagination;
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Writers;

namespace API.controller;

[ApiController]
[Route("api/[controller]")]

public class BaseAPIController:ControllerBase
{
protected async Task<ActionResult> CreateResult<T>(IGenericReposatory<T> repo
, ISpesifacation<T> spec, int pageIndex, int PageSize) where T : Base_class
    {
        var items = await repo.ListAsync(spec);
        var count = await repo.CountAsync(spec);
        var pagination = new Pagination<T>(pageIndex, PageSize, count, items);
        return Ok(pagination);
    }

}