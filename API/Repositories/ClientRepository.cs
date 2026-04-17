using MongoDB.Driver;

public class ClientRepository
{
    private readonly IMongoCollection<Client> _clients;

    public ClientRepository()
    {
        var client = new MongoClient("mongodb connection string");

        var database = client.GetDatabase("database");

        _clients = database.GetCollection<Client>("Clients");
    }

    public async Task<List<Client>> GetAsync()
    {
        return await _clients.Find(_ => true).ToListAsync();
    }

    public async Task<Client> GetByIdAsync(string id)
    {
        return await _clients.Find(p => p.Id == id).FirstOrDefaultAsync();
    }

    public async Task CreateAsync(Client client)
    {
        await _clients.InsertOneAsync(client);
    }

    public async Task UpdateAsync(string id, Client client)
    {
        await _clients.ReplaceOneAsync(p => p.Id == id, client);
    }

    public async Task DeleteAsync(string id)
    {
        await _clients.DeleteOneAsync(p => p.Id == id);
    }
}
