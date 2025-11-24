using romanunderground.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Bson;

namespace romanunderground.Services
{
    public class FighterService
    {
        private readonly IMongoCollection<Fighter> _fightersCollection;

        // 1. BARU: Variabel untuk menampung koleksi "Requests" (Surat Tantangan)
        private readonly IMongoCollection<SparringRequest> _requestsCollection;

        public FighterService(IConfiguration config)
        {
            var mongoClient = new MongoClient(config["MongoDBSettings:ConnectionString"]);
            var mongoDatabase = mongoClient.GetDatabase(config["MongoDBSettings:DatabaseName"]);

            _fightersCollection = mongoDatabase.GetCollection<Fighter>("Fighters");

            // 2. BARU: Hubungkan ke tabel/koleksi bernama "Requests"
            _requestsCollection = mongoDatabase.GetCollection<SparringRequest>("Requests");
        }

        // --- FUNGSI FIGHTER (TIDAK BERUBAH) ---

        public async Task<List<Fighter>> GetAllAsync() =>
            await _fightersCollection.Find(_ => true).ToListAsync();

        public async Task<Fighter?> GetByIdAsync(string id) =>
            await _fightersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Fighter newFighter) =>
            await _fightersCollection.InsertOneAsync(newFighter);

        public async Task UpdateAsync(string id, Fighter updatedFighter) =>
            await _fightersCollection.ReplaceOneAsync(x => x.Id == id, updatedFighter);

        public async Task RemoveAsync(string id) =>
            await _fightersCollection.DeleteOneAsync(x => x.Id == id);

        public async Task<Fighter?> LoginAsync(string username, string password)
        {
            return await _fightersCollection
                .Find(x => x.Username == username && x.Password == password)
                .FirstOrDefaultAsync();
        }

        // --- FUNGSI TANTANGAN / REQUEST (BARU) ---

        // Fungsi untuk menyimpan tantangan baru ke Database
        public async Task CreateRequestAsync(SparringRequest request) =>
            await _requestsCollection.InsertOneAsync(request);

        // (Nanti kita bisa tambah fungsi untuk melihat daftar tantangan disini)
    }
}