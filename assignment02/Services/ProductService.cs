using assignment02.Entities;

public async Task<PaginatedResult<Product>> GetAllAsync(int pageNumber, int pageSize, string? search)
{
    var query = _repo.Query();

    if (!string.IsNullOrEmpty(search))
        query = query.Where(p => p.Name.Contains(search));

    var totalRecords = await query.CountAsync();

    var data = await query
        .Include(p => p.Category)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return new PaginatedResult<Product>
    {
        PageNumber = pageNumber,
        PageSize = pageSize,
        TotalRecords = totalRecords,
        TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize),
        Data = data
    };
}