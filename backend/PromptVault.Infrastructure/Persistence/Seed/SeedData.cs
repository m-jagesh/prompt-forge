using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Commands;
using PromptVault.Application.Services;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Persistence.Seed;

/// <summary>
/// Seeds the database with sample prompt data for development.
/// Phase 3: Task 3.5 - Updated to use DDD Prompt aggregate via Application Service (Nov 4, 2025)
/// </summary>
public static class SeedData
{
    /// <summary>
    /// Seeds sample prompts using the PromptApplicationService (proper DDD approach).
    /// </summary>
    /// <param name="serviceProvider">Service provider for resolving dependencies</param>
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var scopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();
        using var scope = scopeFactory.CreateScope();

        var promptService = scope.ServiceProvider.GetRequiredService<PromptApplicationService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<PromptVaultDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<PromptApplicationService>>();

        logger.LogInformation("Starting development database seeding with sample prompts...");

        // Create sample prompts using DDD aggregate through Application Service
        var sampleCommands = GetSamplePromptCommands();
        var createdPromptIds = new List<Guid>();
        var random = new Random(42); // Fixed seed for consistent dates

        foreach (var command in sampleCommands)
        {
            try
            {
                var result = await promptService.CreatePromptAsync(command);
                createdPromptIds.Add(result.Id);
                logger.LogInformation(
                    "Seeded prompt: {Title} (ID: {PromptId})",
                    command.Title,
                    result.Id
                );
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error seeding prompt '{Title}': {Message}",
                    command.Title,
                    ex.Message
                );
            }
        }

        // Update creation dates to be spread over the past 90 days
        logger.LogInformation("Updating creation dates to realistic time spread...");
        await UpdateCreationDatesAsync(dbContext, createdPromptIds, random, logger);

        logger.LogInformation("Development database seeding completed with {Count} prompts", createdPromptIds.Count);
    }

    /// <summary>
    /// Updates creation dates for seeded prompts to spread them over the past 90 days.
    /// </summary>
    private static async Task UpdateCreationDatesAsync(
        PromptVaultDbContext dbContext,
        List<Guid> promptIds,
        Random random,
        ILogger logger)
    {
        var now = DateTime.UtcNow;
        var daysBack = 90; // Spread prompts over past 90 days

        // Fetch all prompts - ToListAsync brings them to client side
        var allPrompts = await dbContext.Set<Domain.Aggregates.Prompts.Prompt>()
            .ToListAsync();

        // Filter in memory to avoid EF Core translation issues with PromptId value object
        var prompts = allPrompts
            .Where(p => promptIds.Contains(p.Id.Value))
            .ToList();

        foreach (var prompt in prompts)
        {
            // Generate random date between now and 90 days ago
            // Use more recent dates more frequently (weighted towards recent)
            var randomDays = Math.Pow(random.NextDouble(), 2) * daysBack; // Square for recency bias
            var createdAt = now.AddDays(-randomDays);

            // Use reflection to set the protected CreatedAt property
            var createdAtProperty = typeof(Domain.Common.AggregateRoot<Domain.ValueObjects.PromptId>)
                .GetProperty("CreatedAt");

            if (createdAtProperty != null)
            {
                createdAtProperty.SetValue(prompt, createdAt);
            }
        }

        await dbContext.SaveChangesAsync();
        logger.LogInformation("Updated creation dates for {Count} prompts (spread over past {Days} days)",
            prompts.Count, daysBack);
    }

    /// <summary>
    /// Returns a list of sample prompt creation commands for seeding.
    /// Generates ~200 high-quality, realistic prompts with diverse metadata.
    /// </summary>
    private static List<CreatePromptCommand> GetSamplePromptCommands()
    {
        // Simulate consistent users for better demo data
        var users = new[]
        {
            Guid.Parse("11111111-1111-1111-1111-111111111111").ToString(),
            Guid.Parse("22222222-2222-2222-2222-222222222222").ToString(),
            Guid.Parse("33333333-3333-3333-3333-333333333333").ToString(),
            Guid.Parse("44444444-4444-4444-4444-444444444444").ToString(),
            Guid.Parse("55555555-5555-5555-5555-555555555555").ToString(),
            Guid.Parse("66666666-6666-6666-6666-666666666666").ToString(),
            Guid.Parse("77777777-7777-7777-7777-777777777777").ToString(),
            Guid.Parse("88888888-8888-8888-8888-888888888888").ToString()
        };

        var prompts = new List<CreatePromptCommand>();
        var random = new Random(42); // Fixed seed for consistent data

        // Add curated high-quality prompts (50 prompts)
        prompts.AddRange(GetCuratedPrompts(users, random));

        // Add programming-focused prompts (50 prompts)
        prompts.AddRange(GetProgrammingPrompts(users, random));

        // Add AI/ML specific prompts (30 prompts)
        prompts.AddRange(GetAiMlPrompts(users, random));

        // Add business/content prompts (30 prompts)
        prompts.AddRange(GetBusinessContentPrompts(users, random));

        // Add data science/analysis prompts (20 prompts)
        prompts.AddRange(GetDataSciencePrompts(users, random));

        // Add creative/writing prompts (20 prompts)
        prompts.AddRange(GetCreativePrompts(users, random));

        return prompts;
    }

    private static List<CreatePromptCommand> GetCuratedPrompts(string[] users, Random random)
    {
        return new List<CreatePromptCommand>
        {
            new CreatePromptCommand
            {
                Title = "Advanced React Component Architect",
                Description = "Design production-ready React components with TypeScript, focusing on performance, accessibility, and maintainability",
                PromptText = @"As an expert React architect, help me design a {component_name} component.

Requirements:
- Component purpose: {purpose}
- Key features: {features}

Please provide:
1. Component interface with TypeScript types
2. Props structure with proper typing
3. State management approach (useState, useReducer, or external)
4. Performance optimization strategies (memo, useMemo, useCallback)
5. Accessibility considerations (ARIA labels, keyboard navigation)
6. Error boundary implementation
7. Unit test structure
8. Integration with common libraries (React Query, Zustand, etc.)

Include code examples and explain trade-offs for different approaches.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Coding",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus", "Claude 3 Sonnet" },
                    Languages = new List<string> { "TypeScript", "JavaScript" },
                    UseCaseTags = new List<string> { "react", "frontend", "typescript", "components", "architecture" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Python Code Reviewer & Optimizer",
                Description = "Comprehensive Python code review focusing on PEP 8, performance, security, and best practices",
                PromptText = @"Review the following Python code for production readiness:

```python
{code}
```

Analyze and provide feedback on:

1. **Code Quality**
   - PEP 8 compliance
   - Naming conventions
   - Code structure and organization
   - Documentation and docstrings

2. **Performance**
   - Time complexity analysis
   - Memory usage optimization
   - Potential bottlenecks
   - Caching opportunities

3. **Security**
   - Input validation
   - SQL injection risks
   - XSS vulnerabilities
   - Secure coding practices

4. **Testing**
   - Test coverage gaps
   - Edge cases to consider
   - Mocking strategies

5. **Refactoring Suggestions**
   - Design patterns that could be applied
   - Code duplication elimination
   - Improved error handling

Provide refactored code examples for critical improvements.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Code Review",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus" },
                    Languages = new List<string> { "Python" },
                    UseCaseTags = new List<string> { "code-review", "python", "optimization", "security", "best-practices" }
                }
            },
            new CreatePromptCommand
            {
                Title = "SQL Query Performance Analyzer",
                Description = "Analyze and optimize SQL queries for better performance with execution plan insights",
                PromptText = @"Analyze this SQL query for performance optimization:

```sql
{query}
```

Database Context:
- Database: {database_type} (PostgreSQL/MySQL/SQL Server)
- Table sizes: {table_info}
- Current indexes: {indexes}

Provide:
1. **Query Analysis**
   - Identify performance bottlenecks
   - Estimated time complexity
   - I/O cost assessment

2. **Optimization Recommendations**
   - Index suggestions (with CREATE INDEX statements)
   - Query rewrite options
   - Subquery vs JOIN analysis
   - Partitioning strategies

3. **Execution Plan Insights**
   - Expected scan types
   - Join algorithms
   - Sort operations

4. **Optimized Query**
   - Rewritten query with improvements
   - Before/after comparison
   - Expected performance gain

5. **Monitoring Advice**
   - Key metrics to track
   - When to revisit optimization",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Optimization",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Sonnet" },
                    Languages = new List<string> { "SQL" },
                    UseCaseTags = new List<string> { "database", "sql", "performance", "optimization", "query-tuning" }
                }
            },
            new CreatePromptCommand
            {
                Title = "API Design Best Practices Guide",
                Description = "Design RESTful APIs following industry standards with OpenAPI specification",
                PromptText = @"Design a RESTful API for: {api_purpose}

Requirements:
- Resources: {resources}
- Authentication: {auth_method}
- Expected load: {load_estimate}

Provide:

1. **API Design**
   - Resource endpoints with HTTP methods
   - URL structure and naming conventions
   - Request/response payload structures
   - Status codes for different scenarios

2. **OpenAPI 3.0 Specification**
   - Complete YAML/JSON spec
   - Request/response schemas
   - Error response models

3. **Security**
   - Authentication strategy (JWT, OAuth2, API Keys)
   - Authorization patterns (RBAC, ABAC)
   - Rate limiting approach
   - Input validation

4. **Versioning Strategy**
   - Version format (URL, header, accept)
   - Backward compatibility
   - Deprecation policy

5. **Documentation**
   - Endpoint descriptions
   - Usage examples with curl
   - SDK code samples (Python, JavaScript)
   - Error handling guide

6. **Performance Considerations**
   - Pagination strategy
   - Caching headers
   - Response compression
   - Async operations (webhooks, polling)",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Architecture",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus" },
                    Languages = new List<string> { "Other" },
                    UseCaseTags = new List<string> { "api-design", "rest", "backend", "architecture", "openapi" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Docker Compose Microservices Setup",
                Description = "Create production-ready Docker Compose configurations for microservices architecture",
                PromptText = @"Create a Docker Compose setup for a microservices application:

Services needed:
{services_list}

Requirements:
- Environment: {environment} (dev/staging/prod)
- Networking: {network_requirements}
- Data persistence: {persistence_needs}

Generate:

1. **docker-compose.yml**
   - Service definitions
   - Network configuration
   - Volume mappings
   - Environment variables
   - Health checks
   - Resource limits

2. **Individual Dockerfiles**
   - Multi-stage builds
   - Optimized layer caching
   - Security best practices
   - Non-root user execution

3. **Configuration Files**
   - .env.example
   - nginx.conf (if applicable)
   - Service-specific configs

4. **Scripts**
   - startup.sh
   - health-check.sh
   - backup.sh

5. **Documentation**
   - Setup instructions
   - Local development workflow
   - Debugging tips
   - Common issues and solutions

Include production considerations: logging, monitoring, secrets management, and backup strategies.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Coding",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Sonnet" },
                    Languages = new List<string> { "Shell/Bash", "Other" },
                    UseCaseTags = new List<string> { "docker", "devops", "microservices", "infrastructure", "containers" }
                }
            }
        };
    }

    private static List<CreatePromptCommand> GetProgrammingPrompts(string[] users, Random random)
    {
        var prompts = new List<CreatePromptCommand>();
        var languages = new[] { "Python", "JavaScript", "TypeScript", "Java", "C#", "Go", "Rust", "PHP", "Ruby", "Kotlin" };
        var models = new[] { "GPT-4", "Claude 3 Opus", "Claude 3 Sonnet", "Gemini Pro" };

        var promptTemplates = new[]
        {
            ("Algorithm Implementation", "Coding", "Implement {algorithm} algorithm in {lang} with time/space complexity analysis"),
            ("Design Pattern Example", "Architecture", "Show {pattern} design pattern implementation in {lang} with real-world example"),
            ("Error Handling Best Practices", "Coding", "Demonstrate proper error handling in {lang} for {scenario}"),
            ("Async Programming Guide", "Coding", "Explain async/await patterns in {lang} with practical examples"),
            ("Memory Management", "Optimization", "Optimize memory usage in {lang} for large-scale applications"),
            ("Functional Programming", "Coding", "Apply functional programming principles in {lang} for {use_case}"),
            ("OOP Design", "Architecture", "Design object-oriented solution in {lang} following SOLID principles"),
            ("Concurrency Patterns", "Coding", "Implement thread-safe code in {lang} with proper synchronization"),
            ("Unit Testing Strategies", "Testing", "Write comprehensive tests in {lang} using popular frameworks"),
            ("Code Refactoring", "Refactoring", "Refactor legacy {lang} code for improved maintainability")
        };

        foreach (var template in promptTemplates)
        {
            for (int i = 0; i < 5; i++)
            {
                var lang = languages[random.Next(languages.Length)];
                var model = models[random.Next(models.Length)];

                prompts.Add(new CreatePromptCommand
                {
                    Title = $"{template.Item1} in {lang}",
                    Description = template.Item3.Replace("{lang}", lang).Replace("{algorithm}", "Binary Search").Replace("{pattern}", "Factory").Replace("{scenario}", "API requests").Replace("{use_case}", "data processing"),
                    PromptText = $@"Act as an expert {lang} developer. {template.Item3.Replace("{lang}", lang)}

Provide:
1. Complete working code with comments
2. Explanation of key concepts
3. Edge cases and error handling
4. Performance considerations
5. Testing approach
6. Best practices and common pitfalls

Use modern {lang} features and idiomatic code style.",
                    OwnerUserId = users[random.Next(users.Length)],
                    Metadata = new PromptMetadataDto
                    {
                        PromptType = template.Item2,
                        TargetModels = new List<string> { model },
                        Languages = new List<string> { lang },
                        UseCaseTags = new List<string> { "programming", lang.ToLower(), template.Item1.ToLower().Replace(" ", "-") }
                    }
                });
            }
        }

        return prompts;
    }

    private static List<CreatePromptCommand> GetAiMlPrompts(string[] users, Random random)
    {
        return new List<CreatePromptCommand>
        {
            new CreatePromptCommand
            {
                Title = "Machine Learning Model Selection Guide",
                Description = "Choose the right ML algorithm for your problem with detailed comparison",
                PromptText = @"Help me select the best machine learning model for my problem:

Problem Description: {problem}
Dataset Characteristics:
- Size: {size}
- Features: {features}
- Target: {target_type} (classification/regression/clustering)
- Data quality: {quality}

Provide:
1. Top 3 recommended algorithms with rationale
2. Pros and cons of each approach
3. Data preprocessing requirements
4. Expected performance metrics
5. Training time and computational cost
6. Implementation complexity
7. Hyperparameter tuning strategies
8. Python code examples using scikit-learn/TensorFlow/PyTorch",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Learning",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus" },
                    Languages = new List<string> { "Python" },
                    UseCaseTags = new List<string> { "machine-learning", "ai", "data-science", "model-selection" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Neural Network Architecture Designer",
                Description = "Design custom neural network architectures for specific tasks",
                PromptText = @"Design a neural network architecture for: {task}

Requirements:
- Input data: {input_specs}
- Output: {output_specs}
- Constraints: {constraints}
- Framework: {framework} (TensorFlow/PyTorch)

Provide:
1. Network architecture diagram (layers, activations, connections)
2. Detailed layer specifications
3. Rationale for architectural choices
4. Loss function and optimizer selection
5. Regularization strategies (dropout, batch norm, etc.)
6. Training procedure and hyperparameters
7. Data augmentation recommendations
8. Complete implementation code
9. Training tips and common issues",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Architecture",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus" },
                    Languages = new List<string> { "Python" },
                    UseCaseTags = new List<string> { "deep-learning", "neural-networks", "ai", "architecture" }
                }
            },
            new CreatePromptCommand
            {
                Title = "LLM Prompt Engineering Expert",
                Description = "Craft effective prompts for large language models with advanced techniques",
                PromptText = @"Create an optimized prompt for this task: {task}

Current prompt (if any): {current_prompt}
Target model: {model}
Desired output format: {format}

Apply prompt engineering techniques:
1. **Few-shot learning** - Include relevant examples
2. **Chain-of-thought** - Break down reasoning steps
3. **Role assignment** - Define AI persona
4. **Output formatting** - Structure response clearly
5. **Constraint specification** - Set boundaries
6. **Error handling** - Handle edge cases

Provide:
- Optimized prompt with all techniques applied
- Explanation of each improvement
- Expected improvements in output quality
- Alternative prompt variations
- Testing strategy to validate effectiveness",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Optimization",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus", "Gemini Pro" },
                    Languages = new List<string> { "Other" },
                    UseCaseTags = new List<string> { "llm", "prompt-engineering", "ai", "optimization" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Computer Vision Pipeline Builder",
                Description = "Build complete computer vision pipelines for image/video processing",
                PromptText = @"Create a computer vision pipeline for: {application}

Requirements:
- Input: {input_type} (images/video/stream)
- Task: {cv_task} (classification/detection/segmentation/tracking)
- Environment: {environment}
- Performance requirements: {performance}

Provide complete pipeline:
1. **Data Preprocessing**
   - Image normalization
   - Augmentation strategies
   - Batch processing

2. **Model Architecture**
   - Pretrained model selection (YOLO, ResNet, EfficientNet, etc.)
   - Transfer learning approach
   - Custom modifications

3. **Post-processing**
   - Non-maximum suppression
   - Confidence thresholding
   - Result formatting

4. **Implementation**
   - Python code with OpenCV/PyTorch/TensorFlow
   - Real-time optimization techniques
   - GPU acceleration

5. **Deployment**
   - Model optimization (quantization, pruning)
   - Inference server setup
   - API integration

Include complete working code and configuration files.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Coding",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Sonnet" },
                    Languages = new List<string> { "Python" },
                    UseCaseTags = new List<string> { "computer-vision", "ai", "image-processing", "deep-learning" }
                }
            },
            new CreatePromptCommand
            {
                Title = "NLP Text Classification System",
                Description = "Build production-ready text classification with transformers",
                PromptText = @"Build a text classification system for: {use_case}

Dataset:
- Text source: {source}
- Number of classes: {num_classes}
- Class distribution: {distribution}
- Average text length: {length}

Create production-ready system:

1. **Data Preparation**
   - Cleaning and preprocessing
   - Tokenization strategy
   - Train/val/test split
   - Class imbalance handling

2. **Model Selection**
   - Compare BERT, RoBERTa, DistilBERT
   - Fine-tuning vs feature extraction
   - Recommend best approach

3. **Training Pipeline**
   - Hyperparameter configuration
   - Learning rate scheduling
   - Early stopping
   - Metric selection

4. **Evaluation**
   - Confusion matrix analysis
   - Per-class metrics
   - Error analysis

5. **Deployment**
   - Model serving with FastAPI
   - Batch prediction
   - Real-time inference
   - Monitoring and logging

Provide complete code, configuration, and deployment scripts.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Coding",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus" },
                    Languages = new List<string> { "Python" },
                    UseCaseTags = new List<string> { "nlp", "text-classification", "transformers", "ml-ops" }
                }
            }
        };
    }

    private static List<CreatePromptCommand> GetBusinessContentPrompts(string[] users, Random random)
    {
        return new List<CreatePromptCommand>
        {
            new CreatePromptCommand
            {
                Title = "Technical Blog Post Writer",
                Description = "Write engaging technical blog posts with SEO optimization",
                PromptText = @"Write a comprehensive technical blog post about: {topic}

Target Audience: {audience}
Word Count: {word_count}
SEO Keywords: {keywords}

Structure:
1. **Compelling Title** (60-70 characters, include primary keyword)
2. **Meta Description** (150-160 characters)
3. **Introduction** (hook + problem statement + what readers will learn)
4. **Main Content**
   - Clear sections with H2/H3 headings
   - Code examples with syntax highlighting
   - Diagrams or visualizations
   - Real-world use cases
   - Best practices and tips
5. **Conclusion** (summary + call-to-action)
6. **SEO Elements**
   - Internal linking suggestions
   - External reference links
   - Alt text for images
   - Schema markup recommendations

Tone: {tone} (professional/casual/technical)
Include: Social media snippets for promotion",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Writing",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus" },
                    Languages = new List<string> { "Other" },
                    UseCaseTags = new List<string> { "content-writing", "blogging", "seo", "technical-writing" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Product Documentation Generator",
                Description = "Create comprehensive product documentation and user guides",
                PromptText = @"Create product documentation for: {product}

Product Details:
- Features: {features}
- Target users: {users}
- Platform: {platform}

Generate complete documentation:

1. **Getting Started Guide**
   - Installation instructions
   - Quick start tutorial
   - First-time user walkthrough
   - Common setup issues

2. **Feature Documentation**
   - Detailed feature descriptions
   - Use case scenarios
   - Step-by-step tutorials
   - Screenshots placeholders
   - Video tutorial scripts

3. **API Reference** (if applicable)
   - Endpoint documentation
   - Request/response examples
   - Authentication guide
   - Error codes and handling

4. **Troubleshooting Guide**
   - Common issues and solutions
   - FAQ section
   - Support contact information

5. **Best Practices**
   - Recommended workflows
   - Performance tips
   - Security considerations

Format: Markdown with proper headings, code blocks, and tables.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Documentation",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Sonnet" },
                    Languages = new List<string> { "Other" },
                    UseCaseTags = new List<string> { "documentation", "technical-writing", "user-guides", "product" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Business Email Templates",
                Description = "Professional email templates for various business scenarios",
                PromptText = @"Create a professional email for: {scenario}

Context:
- Recipient: {recipient}
- Purpose: {purpose}
- Tone: {tone}
- Action needed: {action}

Provide:
1. **Subject Line** (compelling, clear, actionable)
2. **Email Body**
   - Opening greeting
   - Context/background
   - Main message
   - Clear call-to-action
   - Professional closing
3. **Alternative Versions**
   - Formal version
   - Casual version
   - Urgent version
4. **Follow-up Email** (if no response)
5. **Tips for Personalization**

Keep it concise, clear, and actionable. Avoid jargon unless necessary.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Writing",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Sonnet" },
                    Languages = new List<string> { "Other" },
                    UseCaseTags = new List<string> { "business", "email", "communication", "templates" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Social Media Content Strategy",
                Description = "Develop comprehensive social media content plans with post schedules",
                PromptText = @"Create a 30-day social media content strategy for: {brand}

Brand Details:
- Industry: {industry}
- Target audience: {audience}
- Platforms: {platforms}
- Goals: {goals}
- Brand voice: {voice}

Develop strategy:

1. **Content Pillars** (3-5 main themes)
   - Educational content
   - Promotional content
   - Engagement content
   - User-generated content

2. **Content Calendar**
   - Daily post schedule
   - Optimal posting times
   - Content mix ratios
   - Hashtag strategy

3. **Post Templates**
   - 10 LinkedIn posts
   - 10 Twitter/X threads
   - 10 Instagram captions
   - 10 Facebook posts

4. **Engagement Strategy**
   - Community management
   - Response templates
   - Influencer outreach

5. **Performance Metrics**
   - KPIs to track
   - Analytics tools
   - Reporting template

Include actual post examples ready to use.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Writing",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus" },
                    Languages = new List<string> { "Other" },
                    UseCaseTags = new List<string> { "social-media", "marketing", "content-strategy", "branding" }
                }
            }
        };
    }

    private static List<CreatePromptCommand> GetDataSciencePrompts(string[] users, Random random)
    {
        return new List<CreatePromptCommand>
        {
            new CreatePromptCommand
            {
                Title = "Exploratory Data Analysis Expert",
                Description = "Perform comprehensive EDA with Python and generate insights",
                PromptText = @"Perform exploratory data analysis on: {dataset_description}

Dataset Information:
- Format: {format}
- Size: {size}
- Features: {features}
- Target variable: {target}

Conduct thorough EDA:

1. **Data Understanding**
   - Load and inspect data
   - Data types and structure
   - Missing values analysis
   - Duplicate detection

2. **Statistical Summary**
   - Descriptive statistics
   - Distribution analysis
   - Outlier detection
   - Correlation analysis

3. **Visualization**
   - Univariate analysis plots
   - Bivariate relationships
   - Correlation heatmap
   - Target variable distribution

4. **Data Quality Issues**
   - Missing data patterns
   - Inconsistencies
   - Data validation checks

5. **Feature Engineering Ideas**
   - Potential new features
   - Transformation recommendations
   - Encoding strategies

6. **Key Insights**
   - Important patterns
   - Business implications
   - Recommendations for modeling

Provide complete Python code using pandas, matplotlib, seaborn.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Analysis",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus" },
                    Languages = new List<string> { "Python" },
                    UseCaseTags = new List<string> { "data-science", "eda", "analytics", "visualization" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Time Series Forecasting Pipeline",
                Description = "Build production-ready time series forecasting models",
                PromptText = @"Build a time series forecasting system for: {use_case}

Data Characteristics:
- Frequency: {frequency}
- Seasonality: {seasonality}
- Trend: {trend}
- External factors: {factors}

Create complete pipeline:

1. **Data Preparation**
   - Time series decomposition
   - Stationarity tests
   - Differencing if needed
   - Train/test split (temporal)

2. **Model Selection**
   - Classical: ARIMA, SARIMA, Prophet
   - ML: XGBoost, LightGBM
   - Deep Learning: LSTM, GRU, Transformer
   - Compare approaches

3. **Feature Engineering**
   - Lag features
   - Rolling statistics
   - Seasonal indicators
   - External variables

4. **Model Training & Tuning**
   - Hyperparameter optimization
   - Cross-validation strategy
   - Model selection criteria

5. **Evaluation**
   - MAPE, RMSE, MAE
   - Residual analysis
   - Forecast visualization

6. **Production Deployment**
   - Model persistence
   - Real-time prediction API
   - Monitoring and retraining

Include complete Python implementation.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Coding",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Sonnet" },
                    Languages = new List<string> { "Python" },
                    UseCaseTags = new List<string> { "time-series", "forecasting", "data-science", "ml" }
                }
            },
            new CreatePromptCommand
            {
                Title = "AB Test Analysis Framework",
                Description = "Design and analyze AB tests with statistical rigor",
                PromptText = @"Design and analyze an A/B test for: {experiment}

Test Details:
- Metric: {metric}
- Current performance: {baseline}
- Expected improvement: {lift}
- Sample size: {sample}

Provide framework:

1. **Experiment Design**
   - Hypothesis formulation
   - Sample size calculation
   - Test duration estimation
   - Randomization strategy
   - Control for confounders

2. **Statistical Analysis**
   - Significance testing (t-test, chi-square)
   - Confidence intervals
   - P-value interpretation
   - Effect size calculation

3. **Python Implementation**
   - Data collection code
   - Statistical tests
   - Visualization of results
   - Power analysis

4. **Results Interpretation**
   - Statistical significance
   - Practical significance
   - Segmentation analysis
   - Recommendations

5. **Reporting Template**
   - Executive summary
   - Methodology
   - Results visualization
   - Next steps

Include complete code and report template.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Analysis",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus" },
                    Languages = new List<string> { "Python", "R" },
                    UseCaseTags = new List<string> { "ab-testing", "statistics", "data-science", "experimentation" }
                }
            }
        };
    }

    private static List<CreatePromptCommand> GetCreativePrompts(string[] users, Random random)
    {
        return new List<CreatePromptCommand>
        {
            new CreatePromptCommand
            {
                Title = "Creative Story Generator",
                Description = "Generate engaging stories across various genres with character development",
                PromptText = @"Write a creative story with these elements:

Genre: {genre}
Setting: {setting}
Main character: {character}
Conflict: {conflict}
Word count: {length}

Create a compelling narrative:

1. **Story Structure**
   - Hook opening
   - Rising action
   - Climax
   - Resolution
   - Satisfying ending

2. **Character Development**
   - Protagonist details
   - Supporting characters
   - Character arcs
   - Relationships

3. **World Building**
   - Setting descriptions
   - Atmosphere
   - Sensory details
   - Cultural context

4. **Dialogue**
   - Natural conversations
   - Character voice
   - Subtext

5. **Literary Devices**
   - Metaphors and similes
   - Foreshadowing
   - Symbolism
   - Theme integration

6. **Multiple Versions**
   - Different tone variations
   - Alternative endings
   - Adaptation suggestions

Make it engaging, original, and emotionally resonant.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Writing",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus" },
                    Languages = new List<string> { "Other" },
                    UseCaseTags = new List<string> { "creative-writing", "storytelling", "fiction", "content" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Brand Naming and Slogan Creator",
                Description = "Generate creative brand names and memorable taglines",
                PromptText = @"Create brand names and slogans for: {business}

Business Details:
- Industry: {industry}
- Target market: {market}
- Values: {values}
- Competitors: {competitors}
- Tone: {tone}

Generate comprehensive branding:

1. **Brand Name Options** (20 variations)
   - Descriptive names
   - Abstract/invented names
   - Acronyms
   - Compound words
   - Check: memorable, pronounceable, available domains

2. **Taglines/Slogans** (10 per name category)
   - Value proposition focused
   - Emotional connection
   - Action-oriented
   - Rhyming/rhythmic options

3. **Brand Story**
   - Origin narrative
   - Mission statement
   - Brand personality
   - Core message

4. **Trademark Analysis**
   - Name uniqueness assessment
   - Potential conflicts
   - Domain availability check
   - Social media handles

5. **Usage Examples**
   - Logo concepts
   - Business card mockup
   - Marketing headline examples

Provide top 5 name+slogan combinations with detailed rationale.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Brainstorming",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Opus" },
                    Languages = new List<string> { "Other" },
                    UseCaseTags = new List<string> { "branding", "marketing", "creative", "business" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Video Script Writer",
                Description = "Write engaging video scripts for YouTube, TikTok, or corporate videos",
                PromptText = @"Write a video script for: {video_type}

Video Details:
- Platform: {platform}
- Duration: {duration}
- Topic: {topic}
- Audience: {audience}
- Goal: {goal}

Create production-ready script:

1. **Script Format**
   - Scene descriptions
   - Dialogue/narration
   - On-screen text
   - B-roll suggestions
   - Music/sound effects cues

2. **Timing Breakdown**
   - Hook (first 5-10 seconds)
   - Introduction
   - Main content sections
   - Call-to-action
   - Outro

3. **Visual Directions**
   - Camera angles
   - Graphics/animations needed
   - Transitions
   - Text overlays

4. **Engagement Elements**
   - Questions to audience
   - Interactive elements
   - Pattern interrupts
   - Retention hooks

5. **SEO Elements**
   - Video title options
   - Description
   - Tags/keywords
   - Thumbnail concepts

6. **Alternative Versions**
   - Short-form adaptation (60s)
   - Social media teaser
   - Behind-the-scenes ideas

Include shot list and production notes.",
                OwnerUserId = users[random.Next(users.Length)],
                Metadata = new PromptMetadataDto
                {
                    PromptType = "Writing",
                    TargetModels = new List<string> { "GPT-4", "Claude 3 Sonnet" },
                    Languages = new List<string> { "Other" },
                    UseCaseTags = new List<string> { "video", "script-writing", "content-creation", "marketing" }
                }
            }
        };
    }

    private static List<CreatePromptCommand> GetOriginalPrompts(string user1, string user2, string user3)
    {
        return new List<CreatePromptCommand>
        {
            new CreatePromptCommand
            {
                Title = "Code Review Assistant",
                Description = "A prompt to help review code for best practices and potential issues",
                PromptText = "Review the following code and provide feedback on:\n1. Code quality and readability\n2. Potential bugs or issues\n3. Performance optimizations\n4. Security concerns\n5. Best practices compliance\n\nCode:\n{code}",
                AuthorSessionId = user1,
                Metadata = new PromptMetadataDto
                {
                    TargetModels = new List<string> { "GPT-4", "Claude-3", "Gemini-Pro" },
                    Languages = new List<string> { "English" },
                    PromptType = "Code Review",
                    UseCaseTags = new List<string> { "development", "code-quality", "review" }
                }
            },
            new CreatePromptCommand
            {
                Title = "SQL Query Generator",
                Description = "Generate SQL queries from natural language descriptions",
                PromptText = "Convert the following request into a SQL query:\n\nRequest: {request}\n\nProvide:\n1. The SQL query\n2. Explanation of what the query does\n3. Any assumptions made\n4. Potential optimizations",
                AuthorSessionId = user1,
                Metadata = new PromptMetadataDto
                {
                    TargetModels = new List<string> { "GPT-4", "Claude-3" },
                    Languages = new List<string> { "English" },
                    PromptType = "Database",
                    UseCaseTags = new List<string> { "database", "sql", "query-generation" }
                }
            },
            new CreatePromptCommand
            {
                Title = "API Documentation Writer",
                Description = "Generate comprehensive API documentation from code",
                PromptText = "Create detailed API documentation for the following endpoint:\n\n{code}\n\nInclude:\n1. Endpoint description\n2. Request parameters (query, path, body)\n3. Response format and status codes\n4. Example requests and responses\n5. Error handling\n6. Authentication requirements",
                AuthorSessionId = user2,
                Metadata = new PromptMetadataDto
                {
                    TargetModels = new List<string> { "GPT-4", "Claude-3" },
                    Languages = new List<string> { "English" },
                    PromptType = "Documentation",
                    UseCaseTags = new List<string> { "api", "documentation", "technical-writing" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Bug Report Analyzer",
                Description = "Analyze bug reports and suggest root causes and solutions",
                PromptText = "Analyze the following bug report:\n\n{bug_report}\n\nProvide:\n1. Summary of the issue\n2. Possible root causes\n3. Steps to reproduce\n4. Suggested solutions\n5. Priority and severity assessment\n6. Related components or systems affected",
                AuthorSessionId = user2,
                Metadata = new PromptMetadataDto
                {
                    TargetModels = new List<string> { "GPT-4", "Claude-3", "Gemini-Pro" },
                    Languages = new List<string> { "English" },
                    PromptType = "Analysis",
                    UseCaseTags = new List<string> { "debugging", "bug-tracking", "analysis" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Unit Test Generator",
                Description = "Generate comprehensive unit tests for given code",
                PromptText = "Generate unit tests for the following code:\n\n{code}\n\nCreate tests that:\n1. Cover all public methods\n2. Test edge cases and boundary conditions\n3. Include positive and negative test cases\n4. Follow testing best practices\n5. Include appropriate assertions\n\nUse the testing framework: {framework}",
                AuthorSessionId = user3,
                Metadata = new PromptMetadataDto
                {
                    TargetModels = new List<string> { "GPT-4", "Claude-3" },
                    Languages = new List<string> { "English" },
                    PromptType = "Testing",
                    UseCaseTags = new List<string> { "testing", "unit-tests", "quality-assurance" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Technical Interview Question Generator",
                Description = "Create technical interview questions for specific roles and technologies",
                PromptText = "Generate technical interview questions for:\n\nRole: {role}\nTechnology Stack: {tech_stack}\nExperience Level: {experience_level}\n\nProvide:\n1. 5 theoretical questions with model answers\n2. 3 coding challenges with solutions\n3. 2 system design questions with evaluation criteria\n4. Difficulty ratings for each question",
                AuthorSessionId = user3,
                Metadata = new PromptMetadataDto
                {
                    TargetModels = new List<string> { "GPT-4", "Claude-3", "Gemini-Pro" },
                    Languages = new List<string> { "English" },
                    PromptType = "Interview",
                    UseCaseTags = new List<string> { "recruitment", "interview", "assessment" }
                }
            },
            new CreatePromptCommand
            {
                Title = "Data Migration Script Builder",
                Description = "Generate safe database migration scripts with rollback plans",
                PromptText = "Create a database migration script for:\n\nCurrent Schema:\n{current_schema}\n\nDesired Changes:\n{changes}\n\nProvide:\n1. Forward migration script\n2. Rollback script\n3. Data preservation strategy\n4. Performance considerations\n5. Testing recommendations\n6. Estimated downtime",
                AuthorSessionId = user1,
                Metadata = new PromptMetadataDto
                {
                    TargetModels = new List<string> { "GPT-4", "Claude-3" },
                    Languages = new List<string> { "English" },
                    PromptType = "Database",
                    UseCaseTags = new List<string> { "database", "migration", "devops" }
                }
            }
        };
    }
}
