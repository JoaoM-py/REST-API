using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.ClientController
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly ClientService _service;

        public ClientController(ClientService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Client>>> Get()
        {
            var clients = await _service.GetClients();
            return Ok(clients);
        }

         [HttpGet("{id}")]
          public async Task<ActionResult<Client>> GetById(string id)
          {
              var client = await _service.GetClientById(id);
              if (client == null)
              {
                  return NotFound();
              }
              return Ok(client);
          }

        [HttpPost]
        public async Task<ActionResult> Create(Client client)
        {
            await _service.CreateClient(client);
            return Ok(client);
        }

        // [HttpPut("{id}")]
        // public async Task<ActionResult> Update(string id, Client client)
        // {
        //     var existingClient = await _service.GetClientById(id);
        //     if (existingClient == null)
        //     {
        //         return NotFound();
        //     }
        //     await _service.UpdateClient(id, client);
        //     return NoContent();
        // }

        // [HttpDelete("{id}")]
        // public async Task<ActionResult> Delete(string id)
        // {
        //     var existingClient = await _service.GetClientById(id);
        //     if (existingClient == null)
        //     {
        //         return NotFound();
        //     }
        //     await _service.DeleteClientAsync(id);
        //     return NoContent();
        // }
    }
}