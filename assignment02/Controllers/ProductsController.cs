using assignment02.DTOs;
using assignment02.Entities;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    private readonly IMapper _mapper;

    public ProductsController(IProductService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _service.GetAllAsync();
        var result = _mapper.Map<IEnumerable<ProductDto>>(products);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var product = _mapper.Map<Product>(dto);
        var result = await _service.CreateAsync(product);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10, string? search = null)
    {
        var result = await _service.GetAllAsync(pageNumber, pageSize, search);

        var mapped = _mapper.Map<IEnumerable<ProductDto>>(result.Data);

        var response = new PaginatedResult<ProductDto>
        {
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords,
            TotalPages = result.TotalPages,
            Data = mapped
        };

        _logger.LogInformation("Fetched products");

        return Ok(Result<PaginatedResult<ProductDto>>.Success(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);

        if (product == null)
            return NotFound(Result<string>.Failure("Not found"));

        return Ok(Result<Product>.Success(product));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var product = _mapper.Map<Product>(dto);
        var result = await _service.CreateAsync(product);

        return Ok(Result<Product>.Success(result));
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateProductDto dto)
    {
        var product = _mapper.Map<Product>(dto);

        var success = await _service.UpdateAsync(product);

        if (!success)
            return NotFound(Result<string>.Failure("Update failed"));

        return Ok(Result<string>.Success("Updated"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _service.DeleteAsync(id);

        if (!success)
            return NotFound(Result<string>.Failure("Delete failed"));

        return Ok(Result<string>.Success("Deleted"));
    }


}