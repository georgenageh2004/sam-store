using System;
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.controller;

public class CartController(ICartService cartService):BaseAPIController
{
    [HttpGet]
    public async Task<ActionResult<Shopping_cart>> GetCartById(string id)
    {
        var cart =await cartService.GetCartAsync(id);
        return Ok (cart ?? new Shopping_cart{Id=id});
    }
    [HttpPost]
    public async Task<ActionResult<Shopping_cart>> UpdateCart(Shopping_cart cart)
    {
        var updatecart= await cartService.SetCartAsync(cart);
        if(updatecart==null) return BadRequest("problem in cart");
        return updatecart;
    }
    [HttpDelete]
    public async Task<ActionResult> DeleteCart(string id)
    {
         var result =await cartService.DeleteCartAsync(id);
        if(!result) return BadRequest("problem delete cart");
        return Ok();
    }

}
