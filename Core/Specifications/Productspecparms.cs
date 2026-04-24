using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Specifications;

public class Productspecparms
{
    private const int maxPageSize = 50;
    public int pageIndex { get; set; } = 1;
    private int _pageSize = 6;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = (value > maxPageSize) ? maxPageSize : value;
    }
    
    private List<string> _types = new List<string>();
    public List<string> Types
    {
        get => _types;
        set
        {
            _types = (value ?? new List<string>())
                .SelectMany(x => x.Split(',', StringSplitOptions.RemoveEmptyEntries))
                .Select(x => x.Trim())                 // إزالة أي مسافات فارغة
                .Where(x => !string.IsNullOrEmpty(x)) // تجاهل العناصر الفارغة
                .ToList();
        }
    }
    public string? Sort { get; set; }
    

    private string? _search;
    public string Search
    {
        get => _search ?? "";
        set => _search = value?.ToLower();
    }
    
}
