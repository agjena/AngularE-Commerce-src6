using API.Infrastructure.DataContext;

internal class Program
{
    private static async global::System.Threading.Tasks.Task Main(string[] args)
    {
        StoreContext _context = new StoreContext(new DbContextOptions<StoreContext>());

        var p = await _context.Products.Where(p => p.Id == 2).ToListAsync();
    }
}