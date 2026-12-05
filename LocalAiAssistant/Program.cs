using System.Net.Http.Json;
using LocalAiAssistant.Dtos;

using var client = new HttpClient();
client.BaseAddress = new Uri("http://localhost:11434"); // Dirección base de la API

// Request es la instancia de OllamaRequestDto
var request = new OllamaRequestDto();

while (true)
{
    Console.WriteLine("Haz una pregunta");
    string? userInput = Console.ReadLine();

    if (userInput == "exit")
    {
        break;
    }

    // Message es el objeto de tipo MessageDto
    var message = new MessageDto
    {
        Role = "user",
        Content = userInput
    };

    request.Messages.Add(message);

    // Petición HTTP. Se utiliza POST para que el servidor procese la información.
    // PostAsJsonAsync(), al usar await, devuelve un objeto HttpResponseMessage.
    var response = await client.PostAsJsonAsync("api/chat", request);

    // Código de estado HTTP
    Console.WriteLine(response.StatusCode);

    /*
    Ya no es necesario leer el JSON completo:

    // Leer respuesta
    var json = await response.Content.ReadAsStringAsync();

    // Mostrar en consola
    Console.WriteLine(json);
    */

    // Deserializar el JSON
    var ollamaResponse =
        await response.Content.ReadFromJsonAsync<OllamaResponseDto>();

    // Valida y agrega el mensaje del asistente
    if (ollamaResponse != null)
    {
        request.Messages.Add(ollamaResponse.Message);
    }

    // Mostrar en consola
    Console.WriteLine(ollamaResponse?.Message.Content);
}