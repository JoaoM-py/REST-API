using ServiceReference;

public class CalculatorService
{
    private readonly CalculatorSoapClient _client;

    public CalculatorService()
    {
        _client = new CalculatorSoapClient(
            CalculatorSoapClient.EndpointConfiguration.CalculatorSoap);
    }

    public async Task<int> Somar(int a, int b)
    {
        var response = await _client.AddAsync(a, b);
        return response;
    }
}