/* TEMPORARILY COMMENTED OUT - Swashbuckle incompatible with .NET 10.0 OpenApi 2.0.0
 * Story 02.02 will restore with Swashbuckle 9.x or update for OpenApi 2.0.0 if adopting built-in OpenAPI
 * 
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using PromptVault.Contracts.Comments.Requests;
using PromptVault.Contracts.Comments.Responses;
using PromptVault.Contracts.Prompts.Requests;
using PromptVault.Contracts.Prompts.Responses;
using PromptVault.Contracts.Ratings.Requests;
using PromptVault.Contracts.Ratings.Responses;
using PromptVault.Contracts.Voting.Requests;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace PromptVault.Api.Swagger;

/// <summary>
/// Schema filter to add example values to Swagger documentation
/// </summary>
public class ExampleSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type == typeof(CreatePromptRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["title"] = new OpenApiString("Unit Testing Best Practices for .NET"),
                ["description"] = new OpenApiString(
                    "A comprehensive guide to writing effective unit tests in C# using xUnit and Moq"
                ),
                ["promptText"] = new OpenApiString(
                    "You are a senior .NET developer specializing in test-driven development. Provide detailed guidance on unit testing best practices, including:\n\n1. Arrange-Act-Assert pattern\n2. Test naming conventions\n3. Mocking dependencies with Moq\n4. Testing async methods\n5. Using xUnit theories for parameterized tests\n\nInclude code examples for each concept."
                ),
                ["targetModels"] = new OpenApiArray
                {
                    new OpenApiString("GPT-4"),
                    new OpenApiString("Claude 3.5 Sonnet"),
                },
                ["languages"] = new OpenApiArray
                {
                    new OpenApiString("C#"),
                    new OpenApiString("English"),
                },
                ["useCaseTags"] = new OpenApiArray
                {
                    new OpenApiString("Testing"),
                    new OpenApiString("Unit Testing"),
                    new OpenApiString(".NET"),
                    new OpenApiString("Best Practices"),
                },
            };
        }
        else if (context.Type == typeof(UpdatePromptRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["title"] = new OpenApiString("Updated: Unit Testing Best Practices for .NET 8"),
                ["description"] = new OpenApiString("Updated guide with .NET 8 specific features"),
                ["promptText"] = new OpenApiString("Updated prompt text with .NET 8 examples..."),
                ["targetModels"] = new OpenApiArray
                {
                    new OpenApiString("GPT-4"),
                    new OpenApiString("Claude 3.5 Sonnet"),
                },
                ["languages"] = new OpenApiArray
                {
                    new OpenApiString("C#"),
                    new OpenApiString("English"),
                },
                ["useCaseTags"] = new OpenApiArray
                {
                    new OpenApiString("Testing"),
                    new OpenApiString("Unit Testing"),
                    new OpenApiString(".NET 8"),
                },
            };
        }
        else if (context.Type == typeof(CreateCommentRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["authorName"] = new OpenApiString("Jane Developer"),
                ["authorEmail"] = new OpenApiString("jane@example.com"),
                ["commentText"] = new OpenApiString(
                    "Excellent guide! The examples for mocking async methods were particularly helpful."
                ),
                ["parentCommentId"] = new OpenApiString("00000000-0000-0000-0000-000000000000"),
            };
        }
        else if (context.Type == typeof(VoteRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["voteType"] = new OpenApiString("upvote"),
                ["sessionId"] = new OpenApiString("550e8400-e29b-41d4-a716-446655440000"),
            };
        }
        else if (context.Type == typeof(RatingRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["ratingValue"] = new OpenApiInteger(5),
                ["sessionId"] = new OpenApiString("550e8400-e29b-41d4-a716-446655440000"),
            };
        }
        else if (context.Type == typeof(PromptDetailResponse))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                ["title"] = new OpenApiString("Unit Testing Best Practices for .NET"),
                ["description"] = new OpenApiString(
                    "A comprehensive guide to writing effective unit tests"
                ),
                ["promptText"] = new OpenApiString("You are a senior .NET developer..."),
                ["targetModels"] = new OpenApiArray
                {
                    new OpenApiString("GPT-4"),
                    new OpenApiString("Claude 3.5 Sonnet"),
                },
                ["languages"] = new OpenApiArray
                {
                    new OpenApiString("C#"),
                    new OpenApiString("English"),
                },
                ["useCaseTags"] = new OpenApiArray
                {
                    new OpenApiString("Testing"),
                    new OpenApiString("Unit Testing"),
                    new OpenApiString(".NET"),
                },
                ["upvotes"] = new OpenApiInteger(42),
                ["downvotes"] = new OpenApiInteger(3),
                ["viewCount"] = new OpenApiInteger(1250),
                ["averageRating"] = new OpenApiDouble(4.5),
                ["ratingCount"] = new OpenApiInteger(28),
                ["copyCount"] = new OpenApiInteger(85),
                ["authorSessionId"] = new OpenApiString("550e8400-e29b-41d4-a716-446655440000"),
                ["createdAt"] = new OpenApiString("2025-01-15T10:30:00Z"),
                ["updatedAt"] = new OpenApiString("2025-01-20T14:45:00Z"),
            };
        }
        else if (context.Type == typeof(PromptListItemResponse))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                ["title"] = new OpenApiString("Unit Testing Best Practices for .NET"),
                ["description"] = new OpenApiString(
                    "A comprehensive guide to writing effective unit tests"
                ),
                ["targetModels"] = new OpenApiArray
                {
                    new OpenApiString("GPT-4"),
                    new OpenApiString("Claude 3.5 Sonnet"),
                },
                ["languages"] = new OpenApiArray { new OpenApiString("C#") },
                ["useCaseTags"] = new OpenApiArray
                {
                    new OpenApiString("Testing"),
                    new OpenApiString("Unit Testing"),
                },
                ["upvotes"] = new OpenApiInteger(42),
                ["downvotes"] = new OpenApiInteger(3),
                ["viewCount"] = new OpenApiInteger(1250),
                ["averageRating"] = new OpenApiDouble(4.5),
                ["ratingCount"] = new OpenApiInteger(28),
                ["createdAt"] = new OpenApiString("2025-01-15T10:30:00Z"),
            };
        }
        else if (context.Type == typeof(CommentResponse))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("7c9e6679-7425-40de-944b-e07fc1f90ae7"),
                ["promptId"] = new OpenApiString("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                ["authorName"] = new OpenApiString("Jane Developer"),
                ["authorEmail"] = new OpenApiString("jane@example.com"),
                ["commentText"] = new OpenApiString("Excellent guide! Very helpful."),
                ["parentCommentId"] = new OpenApiString(null),
                ["createdAt"] = new OpenApiString("2025-01-18T09:15:00Z"),
            };
        }
    }
}
END OF COMMENTED OUT ExampleSchemaFilter */
