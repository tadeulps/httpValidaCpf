using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Text.Json;

namespace httpValidaCpf;

public class fnvalidacpf
{
    private readonly ILogger<fnvalidacpf> _logger;

    public fnvalidacpf(ILogger<fnvalidacpf> logger)
    {
        _logger = logger;
    }

    [Function("fnvalidacpf")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        _logger.LogInformation("Iniciando a validação do CPF.");

        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var data = JsonSerializer.Deserialize<JsonElement>(requestBody);
        
        if (!data.TryGetProperty("cpf", out JsonElement cpfElement) || string.IsNullOrEmpty(cpfElement.GetString()))
        {
            return new BadRequestObjectResult("Por favor retornar o cpf");
        }

        string cpf = cpfElement.GetString()!;
        
        if (ValidaCpf(cpf))
        {
            return new OkObjectResult("cpf valido");
        }
        else
        {
            return new BadRequestObjectResult("cpf invalido");
        }
    }

    private bool ValidaCpf(string cpf)
    {
        // Remove caracteres não numéricos
        cpf = new string(cpf.Where(char.IsDigit).ToArray());

        // CPF deve ter 11 dígitos
        if (cpf.Length != 11)
            return false;

        // Verifica se todos os dígitos são iguais (ex: 111.111.111-11)
        if (cpf.Distinct().Count() == 1)
            return false;

        // Calcula o primeiro dígito verificador
        int soma = 0;
        for (int i = 0; i < 9; i++)
            soma += (cpf[i] - '0') * (10 - i);
        
        int resto = soma % 11;
        int digito1 = resto < 2 ? 0 : 11 - resto;

        if (digito1 != (cpf[9] - '0'))
            return false;

        // Calcula o segundo dígito verificador
        soma = 0;
        for (int i = 0; i < 10; i++)
            soma += (cpf[i] - '0') * (11 - i);
        
        resto = soma % 11;
        int digito2 = resto < 2 ? 0 : 11 - resto;

        return digito2 == (cpf[10] - '0');
    }
}
