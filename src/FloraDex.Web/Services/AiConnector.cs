using System;
using FloraDex.Web.dto;
using Google.GenAI;
using Google.GenAI.Types;
using DataType = Google.GenAI.Types.Type;

namespace FloraDex.Web.Services;

public class AiConnector
{
    public async Task<AnalyzePlantResponseDto> GetPlantInfo(byte[] imageData)
    {
        var client = new Client(apiKey: "AIzaSyCPCpvF35WsRlYAVlHL7LTcUSrkMfaYUzU");

        var plantInfo = new Schema
        {
            Properties = new Dictionary<string, Schema>
            {
                {
                    "name", new Schema { Type = DataType.String, Title = "Name" }
                },
                {
                    "description", new Schema { Type = DataType.Integer, Title = "Description" }
                },
                {
                    "careInstructions", new Schema { Type = DataType.String, Title = "CareInstructions" }
                }
            },
            PropertyOrdering = new List<string> { "name", "description", "careInstructions" },
            Required = new List<string> { "name", "description", "careInstructions" },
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

        var response = await client.Models.GenerateContentAsync(
            model: "gemini-2.5-flash",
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


        return new AnalyzePlantResponseDto
        {
            PlantName = "Sample Plant",
            Description = "A beautiful plant.",
            CareInstructions = "Water regularly."
        };
    }
}