using System;
using System.Text.Json;
using FloraDex.Web.Domain.Errors;
using FloraDex.Web.Domain.Exceptions;
using FloraDex.Web.Api.Dto;
using FluentResults;
using Google;
using Google.GenAI;
using Google.GenAI.Types;
using DataType = Google.GenAI.Types.Type;

namespace FloraDex.Web.Infrastructure.External;

public class AiConnector
{
    private readonly IConfiguration _configuration;
    private readonly Client _client;

    public AiConnector(IConfiguration configuration)
    {
        _configuration = configuration;
        _client = new Client(apiKey: _configuration["GeminiApiKey"]);
    }

    public async Task<Result<AnalyzePlantResponseDto>> GetPlantInfo(byte[] imageData, string language = "en-US")
    {
        var plantInfo = new Schema
        {
            Properties = new Dictionary<string, Schema>
            {
                {
                    "commonName", new Schema { Type = DataType.String, Title = "CommonName", Description = "The common name for the plant, or known as name" }
                },
                {
                    "scientificName", new Schema { Type = DataType.String, Title = "ScientificName", Description = "The scientific name of the plant" }
                },
                {
                    "description", new Schema { Type = DataType.String, Title = "Description" }
                },
                {
                    "careInstructions", new Schema { Type = DataType.String, Title = "CareInstructions" }
                },
                {
                    "immediateCareInstructions", new Schema { Type = DataType.String, Title = "ImmediateCareInstructions", Description = "The immediate care instructions for the plant, if any." }
                },
                {
                    "isAPlant", new Schema { Type = DataType.Boolean, Title = "IsAPlant", Description = "Indicates whether the image is of a plant or not." }
                }
            },
            PropertyOrdering = new List<string> { "commonName", "scientificName", "description", "careInstructions", "immediateCareInstructions", "isAPlant" },
            Required = new List<string> { "commonName", "scientificName", "description", "careInstructions", "isAPlant" },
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

        try
        {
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

            if (response is null || response.Candidates?.Count == 0)
                return Result.Fail(new NoResponseFromAiError());

            var firstCandidate = response.Candidates?.FirstOrDefault();

            if (firstCandidate is null)
                return Result.Fail(new NoResponseFromAiError());

            if (firstCandidate?.Content?.Parts == null || firstCandidate.Content.Parts.Count == 0)
                return Result.Fail(new NoResponseFromAiError());

            var firstPart = firstCandidate.Content.Parts.FirstOrDefault();

            if (firstPart is null || string.IsNullOrEmpty(firstPart.Text))
                return Result.Fail(new NoResponseFromAiError());

            var options = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var parsedText = JsonSerializer.Deserialize<AiImageEntity>(firstPart.Text, options);

            if (parsedText is null)
                return Result.Fail(new NoResponseFromAiError());

            var analyzePlantResponseDto = new AnalyzePlantResponseDto
            {
                PlantName = $"{parsedText.CommonName} ({parsedText.ScientificName})",
                Description = parsedText.Description,
                CareInstructions = parsedText.CareInstructions,
                //ImmediateCareInstructions = parsedText.ImmediateCareInstructions,
                IsAPlant = parsedText.IsAPlant
            };


            return Result.Ok(analyzePlantResponseDto);
        }
        catch (GoogleApiException ex)
        {
            if (ex.Message.Contains("This model is currently experiencing high demand")
                || ex.Message.Contains("The model is currently overloaded"))
            {
                return Result.Fail(new OverLoadAiError().CausedBy(new NoResponseFromAiException("The AI model is currently overloaded.", ex)));
            }

            return Result.Fail(new NoResponseFromAiError().CausedBy(new NoResponseFromAiException("An error occurred while communicating with the AI model.", ex)));
        }
        catch (Exception ex)
        {
            return Result.Fail(new NoResponseFromAiError().CausedBy(new NoResponseFromAiException("An error occurred while communicating with the AI model.", ex)));
        }
    }
}