using Microsoft.EntityFrameworkCore;
using PlazaAPI.Model;

namespace PlazaAPI.Repository
{
    public class ShopRepository : IShopRepository
    {
        private readonly ApplicationDbContext _db;
        public ShopRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Shop> CreateAsync(Shop model)
        {
            var shop = await _db.Shops.AddAsync(model);
            await _db.SaveChangesAsync();
            return shop.Entity;
        }

        public async Task DeleteAsync(int id)
        {
            _db.Shops.Remove(await GetByIdAsync(id));
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Shop>> GetAllAsync()
        {
            return await _db.Shops.ToListAsync();
        }

        public async Task<Shop> GetByIdAsync(int id)
        {
            return await _db.Shops.FirstOrDefaultAsync(t=> t.Id == id);
        }

        public async Task<Shop> UpdateAsync(Shop model)
        {
            var shop =  _db.Shops.Update(model);
            await _db.SaveChangesAsync();
            return shop.Entity;


        }
    }
}
