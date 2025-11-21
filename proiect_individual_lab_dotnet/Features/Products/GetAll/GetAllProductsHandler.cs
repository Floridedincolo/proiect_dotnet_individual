using AutoMapper;
using Microsoft.EntityFrameworkCore;
using proiect_individual_lab_dotnet.Data;
using proiect_individual_lab_dotnet.Dtos;

namespace proiect_individual_lab_dotnet.Features.Products.GetAll;

public class GetAllProductsHandler
{
    private readonly ApplicationContext _context;
    private readonly IMapper _mapper;

    public GetAllProductsHandler(ApplicationContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductProfileDto>> HandleAsync()
    {
        var products = await _context.Products.ToListAsync();
        return _mapper.Map<IEnumerable<ProductProfileDto>>(products);
    }
}