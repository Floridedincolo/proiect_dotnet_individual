using AutoMapper;
using Microsoft.EntityFrameworkCore;
using proiect_individual_lab_dotnet.Data;
using proiect_individual_lab_dotnet.Dtos;

namespace proiect_individual_lab_dotnet.Features.Products.GetBySku;

public class GetProductBySkuHandler
{
    private readonly ApplicationContext _context;
    private readonly IMapper _mapper;

    public GetProductBySkuHandler(ApplicationContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductProfileDto?> HandleAsync(GetProductBySkuRequest request)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.SKU == request.SKU);
        if (product == null) return null;

        return _mapper.Map<ProductProfileDto>(product);
    }
}