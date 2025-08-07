using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Models;
using server.Services;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
[ApiController]
[Route("[controller]")]
public class DrawingController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly string _geminiApiKey;
    private readonly DrawingService _drawingService;


    public DrawingController(IConfiguration configuration, DrawingService drawingService)
    {
        _httpClient = new HttpClient();
        _geminiApiKey = configuration["GeminiApiKey"];
        _drawingService = drawingService;
    }

    [HttpPost]
    public async Task<IActionResult> GenerateDrawing([FromBody] DrawingRequest request)
    {
        var prompt = request.Prompt;
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash-latest:generateContent?key={_geminiApiKey}";

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = @"
                You are an advanced drawing engine that creates complex illustrations from simple text prompts. 
                Your task is to generate a single JSON array of drawing commands. Each command is an object with specific properties.

                **Available Shapes:**
                - 'rectangle': Requires `x`, `y`, `width`, `height`, `color`.
                - 'circle': Requires `x`, `y`, `radius`, `color`.
                - 'line': Requires `startX`, `startY`, `endX`, `endY`, `color`, `lineWidth`.

                **Complex Shapes:**
                - To form complex shapes, combine multiple simple shapes. For example, a house can be a rectangle with a triangle (three lines) on top, or a snowman can be three circles of decreasing size.

                **Color Palette:**
                - Use a wide range of color names (e.g., 'red', 'blue', 'green', 'yellow', 'purple', 'orange') or hex codes (e.g., '#FF5733', '#C70039').

                **Positioning:**
                - Place the shapes in logical positions on a 500x500 canvas. Use relative positioning like 'center', 'top-left', 'bottom-right' in your logic.
                
                **Important Rules:**
                1.  Generate ONLY the JSON array. Do not include any other text, explanations, code blocks (like ```json), or markdown formatting.
                2.  The JSON must be a single, valid array of command objects.

                **Your drawing prompt is:** " + prompt  }
                    }
                }
            }
        };


        var jsonBody = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(url, content);
        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        }

        var responseContent = await response.Content.ReadAsStringAsync();
        var geminiResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);

        var generatedText = geminiResponse
                            .GetProperty("candidates")[0]
                            .GetProperty("content")
                            .GetProperty("parts")[0]
                            .GetProperty("text").GetString();


        var cleanedResponse = generatedText.Trim();
        if (cleanedResponse.StartsWith("```json"))
        {
            cleanedResponse = cleanedResponse.Replace("```json", "").Trim();
        }
        if (cleanedResponse.EndsWith("```"))
        {
            cleanedResponse = cleanedResponse.Substring(0, cleanedResponse.LastIndexOf("```")).Trim();
        }

        try
        {
            var drawingCommands = JsonSerializer.Deserialize<List<object>>(cleanedResponse);
            return Ok(drawingCommands);
        }
        catch (JsonException)
        {
            return BadRequest("Failed to parse JSON from Gemini response.");
        }
    }
    [HttpPost("save")]
    public async Task<IActionResult> SaveDrawing([FromBody] SaveDrawingRequest request)
    {
        int id=await _drawingService.SaveDrawingAsync(request.Name, request.CommandsJson, request.UserId);
        return Ok(new { message = "Drawing saved successfully.", id = id });

    }


    [HttpGet("{userId}")]
    public async Task<IActionResult> GetDrawingsByUserId(int userId)
    {
        var drawings = await _drawingService.GetDrawingsByUserIdAsync(userId);
        return Ok(drawings);
    }
}

public class DrawingRequest
{
    public string Prompt { get; set; }
}

public class SaveDrawingRequest
{
    public int UserId { get; set; } 
    public string Name { get; set; }
    public string CommandsJson { get; set; }
}
