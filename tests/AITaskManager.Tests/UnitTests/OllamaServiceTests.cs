using AITaskManager.Core.Interfaces;
using AITaskManager.Infrastructure.AI;
using FluentAssertions;
using Moq;
using Moq.Protected;
using System.Net;
using System.Text.Json;

namespace AITaskManager.Tests.UnitTests;

public class OllamaServiceTests
{
    [Fact]
    public async Task ParseTextAsync_WithValidResponse_ShouldReturnParsedResult()
    {
        // Arrange
        var aiResponse = new
        {
            response = JsonSerializer.Serialize(new
            {
                title = "Call client",
                description = "Discuss project details",
                priority = "High",
                deadline = "2026-02-10",
                assignedTo = "John",
                category = "Call"
            })
        };

        var httpClientMock = CreateMockHttpClient(HttpStatusCode.OK, JsonSerializer.Serialize(aiResponse));
        var service = new OllamaService(httpClientMock, "llama3.2");

        // Act
        var result = await service.ParseTextAsync("Call client about project");

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Call client");
        result.Description.Should().Be("Discuss project details");
        result.Priority.Should().Be("High");
        result.Deadline.Should().Be("2026-02-10");
        result.AssignedTo.Should().Be("John");
        result.Category.Should().Be("Call");
        result.Confidence.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task ParseTextAsync_WhenOllamaFails_ShouldReturnFallback()
    {
        // Arrange
        var httpClientMock = CreateMockHttpClient(HttpStatusCode.ServiceUnavailable, "");
        var service = new OllamaService(httpClientMock, "llama3.2");
        var inputText = "Some task description";

        // Act
        var result = await service.ParseTextAsync(inputText);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().NotBeEmpty();
        result.Priority.Should().Be("Medium");
        result.Confidence.Should().Be(0.3);
    }

    [Fact]
    public async Task ParseTextAsync_WithInvalidJson_ShouldReturnFallback()
    {
        // Arrange
        var invalidResponse = new { response = "Not a valid JSON" };
        var httpClientMock = CreateMockHttpClient(HttpStatusCode.OK, JsonSerializer.Serialize(invalidResponse));
        var service = new OllamaService(httpClientMock, "llama3.2");

        // Act
        var result = await service.ParseTextAsync("Test task");

        // Assert
        result.Should().NotBeNull();
        result.Priority.Should().Be("Medium");
        result.Confidence.Should().Be(0.3);
    }

    [Fact]
    public async Task ParseTextAsync_WithPartialData_ShouldCalculateConfidence()
    {
        // Arrange
        var partialResponse = new
        {
            response = JsonSerializer.Serialize(new
            {
                title = "Test task",
                priority = "Medium"
                // Missing other fields
            })
        };

        var httpClientMock = CreateMockHttpClient(HttpStatusCode.OK, JsonSerializer.Serialize(partialResponse));
        var service = new OllamaService(httpClientMock, "llama3.2");

        // Act
        var result = await service.ParseTextAsync("Test task");

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Test task");
        result.Confidence.Should().BeLessThan(1.0);
        result.Confidence.Should().BeGreaterThan(0);
    }

    private HttpClient CreateMockHttpClient(HttpStatusCode statusCode, string content)
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = new StringContent(content)
            });

        return new HttpClient(handlerMock.Object)
        {
            BaseAddress = new Uri("http://localhost:11434")
        };
    }
}
