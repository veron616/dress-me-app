using DressMe.Models.DTOs;
using DressMe.Services.Ai;
using DressMe.Services.Interfaces;
using OpenAI.Chat;
using System.Text.Json;


public class OllamaAiService(ChatClient chatClient) : IAiVisionService
{
    public async Task<AiClothingAnalysisDto?> AnalyzeClothingAsync(
        byte[] imageBytes,
        string mimeType,
        CancellationToken ct = default)
    {
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(AiPrompts.ClothingRecognitionSystemPrompt),
            new UserChatMessage(
                ChatMessageContentPart.CreateTextPart("Определи тип вещи, цвет, сезонность и температурный диапазон."),
                ChatMessageContentPart.CreateImagePart(BinaryData.FromBytes(imageBytes), mimeType)
            )
        };

        var options = new ChatCompletionOptions
        {
            Temperature = 0.1f,
            ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat()
        };

        ChatCompletion completion = await chatClient.CompleteChatAsync(messages, options, ct);
        string json = completion.Content[0].Text;

        return JsonSerializer.Deserialize<AiClothingAnalysisDto>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }
}