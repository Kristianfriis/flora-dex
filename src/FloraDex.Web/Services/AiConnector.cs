using System;
using System.Text.Json;
using FloraDex.Web.dto;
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

    public async Task<AnalyzePlantResponseDto> GetPlantInfo(byte[] imageData)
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
                    new Part {Text = "You are a professional botanist."}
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

        string text = response.Candidates[0].Content.Parts[0].Text;
        var options = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var parsedText = JsonSerializer.Deserialize<AnalyzePlantResponseDto>(text, options);

        return parsedText;
    }
}