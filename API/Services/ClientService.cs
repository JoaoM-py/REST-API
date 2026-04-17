public class ClientService
{
    private readonly ClientRepository _repo;

    public ClientService(ClientRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Client>> GetClients()
    {
        return await _repo.GetAsync();
    }

    public async Task CreateClient(Client client)
    {
        await _repo.CreateAsync(client);
    }

    public async Task<Client> GetClientById(string id)
    {
        return await _repo.GetByIdAsync(id);
    }
}