using Microsoft.EntityFrameworkCore;
using proiect_individual_lab_dotnet.Data;

namespace proiect_individual_lab_dotnet.Features.Products.Delete;

public class DeleteProductHandler
{
    private readonly ApplicationContext _context;

    public DeleteProductHandler(ApplicationContext context)
    {
        _context = context;
    }

    public async Task<bool> HandleAsync(DeleteProductRequest request)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.SKU == request.SKU);
        if (product == null) return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }
}