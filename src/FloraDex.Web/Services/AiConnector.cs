using System;
using System.Text.Json;
using FloraDex.Web.dto;
using FloraDex.Web.Exceptions;
using Google.GenAI;
using Google.GenAI.Types;
using DataType = Google.GenAI.Types.Type;

namespace FloraDex.Web.Services;

public class AiConnector
{
    private readonly IConfiguration _configuration;
    private readonly Client _client;

    public AiConnector(IConfiguration configuration)
    {
        _configuration = configuration;
        _client = new Client(apiKey: _configuration["GeminiApiKey"]);
    }

    public async Task<AnalyzePlantResponseDto> GetPlantInfo(byte[] imageData, string language = "en-US")
    {
        var plantInfo = new Schema
        {
            Properties = new Dictionary<string, Schema>
            {
                {
                    "plantName", new Schema { Type = DataType.String, Title = "Name" }
                },
                {
                    "description", new Schema { Type = DataType.String, Title = "Description" }
                },
                {
                    "careInstructions", new Schema { Type = DataType.String, Title = "CareInstructions" }
                }
            },
            PropertyOrdering = new List<string> { "plantName", "description", "careInstructions" },
            Required = new List<string> { "plantName", "description", "careInstructions" },
            Title = "PlantInfo",
            Type = DataType.Object
        };

        var generateContentConfig = new GenerateContentConfig
        {
            SystemInstruction = new Content
            {
                Parts = new List<Part> {
                    new Part {Text = $"You are a professional botanist. Always provide your responses in the language with ISO code: {language}."}
                }
            },
            ResponseMimeType = "application/json",
            ResponseSchema = plantInfo
        };

        var response = await _client.Models.GenerateContentAsync(
            //model: "gemini-2.5-flash",
            model: "gemini-2.5-flash-lite",
            contents: new List<Content>
            {
                new Content
                {
                    Parts = new List<Part>
                    {
                        new Part { Text = "Analyze the following plant image and provide its name, description, and care instructions." },
                        new Part { InlineData = new Blob { Data = imageData, MimeType = "image/jpeg" } }
                    }
                }
            },
            config: generateContentConfig
        );

        if(response is null || response.Candidates?.Count == 0)
            throw new NoResponseFromAiException("No response from AI model.");

        var firstCandidate = response.Candidates?.FirstOrDefault();

        if(firstCandidate is null)
            throw new NoResponseFromAiException("No candidates in AI response.");

        if(firstCandidate?.Content?.Parts == null || firstCandidate.Content.Parts.Count == 0)
            throw new NoResponseFromAiException("AI response does not contain expected content parts.");

        string text = firstCandidate.Content.Parts.FirstOrDefault()?.Text 
            ?? throw new NoResponseFromAiException("AI response content part does not contain text.");

        var options = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var parsedText = JsonSerializer.Deserialize<AnalyzePlantResponseDto>(text, options);

        if(parsedText is null)
            throw new NoResponseFromAiException("Failed to parse AI response into expected format.");

        return parsedText;
    }
}