using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PortfolioApi.Models;

namespace PortfolioApi.Repositories
{
    public class PortfolioRepository : IRepository<Portfolio>
    {
        private readonly IMongoCollection<Portfolio> _collection;

        public PortfolioRepository(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _collection = database.GetCollection<Portfolio>(settings.Value.CollectionName);
        }

        public async Task<List<Portfolio>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<Portfolio?> GetByIdAsync(string id)
        {
            return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(Portfolio entity)
        {
            await _collection.InsertOneAsync(entity);
        }

        public async Task UpdateAsync(string id, Portfolio entity)
        {
            await _collection.ReplaceOneAsync(x => x.Id == id, entity);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(x => x.Id == id);
        }
    }
}
