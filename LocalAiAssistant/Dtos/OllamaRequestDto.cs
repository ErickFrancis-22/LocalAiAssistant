using System.Collections.Generic;
namespace LocalAiAssistant.Dtos;

public class OllamaRequestDto
{
    public string Model {get; set;} = "qwen3:4b"; 
    public List<MessageDto> Messages { get; set; } = new(); //Para lista
    public bool Stream {get; set;} = false;
    public bool Think {get; set;} = true;
    public OptionsDto Options { get; set; } = new();
}