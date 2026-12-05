namespace LocalAiAssistant.Dtos;

public class OllamaResponseDto
{
    public string Model  { get; set; } = string.Empty; //Viene desde Ollama 
    public MessageDto Message { get; set; } = new();
    public bool Done {get; set;} //Ollama proporciona true o false
}