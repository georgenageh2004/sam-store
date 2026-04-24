using System;
using System.Data.Common;
using System.Dynamic;
using System.Reflection;

namespace Core.Entities;

public class Shopping_cart
{
    public required string Id{get;set;}
    public List<CartItem>Items{get;set;}=[];

}

