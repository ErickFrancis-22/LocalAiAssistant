using System.Text.Json.Serialization;
namespace LocalAiAssistant.Dtos;

public class OptionsDto
{
    [JsonPropertyName("num_ctx")] //Atributo, permite indicar comod ebe llamarse una propiedad cuando se convierte a JSON
    public int NumCtx { get; set; }= 4096;
}