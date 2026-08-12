using API.Infrastructure.DataContext;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

internal class Program
{
    private static async Task Main(string[] args)
    {
        
        StoreContext _context = new StoreContext(new DbContextOptions<StoreContext>());
        //_context.
        var p = await _context.Products.Where(p => p.Id == 2).ToListAsync();
    }
}
