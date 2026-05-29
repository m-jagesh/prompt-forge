# PromptVault.Contracts

This project contains all API contracts (DTOs) for the PromptVault application. Contracts define the data structures used for communication between the client and server.

## 📁 Organization Structure

The contracts are organized by **feature** (domain concept), with each feature containing:

```
FeatureName/
├── Requests/        # Input DTOs for API endpoints
├── Responses/       # Output DTOs from API endpoints
└── Events/          # (Optional) Event messages for real-time updates
```

## 📂 Current Features

| Feature | Description | Files |
|---------|-------------|-------|
| **Admin** | Administrative operations (roles, moderation actions, dashboard) | 8 |
| **Audit** | Audit event tracking and logging | 1 |
| **Auth** | Authentication and authorization (login, register, password reset) | 8 |
| **Bookmarks** | User bookmark management | 2 |
| **Comments** | Comment creation and voting | 3 |
| **Common** | Shared DTOs used across features (pagination, stats) | 2 |
| **Moderation** | Content moderation (flags, reviews, analytics) | 8 |
| **Ownership** | Prompt ownership claims and session management | 4 |
| **Prompts** | Core prompt CRUD operations | 5 |
| **Ratings** | Prompt rating system | 2 |
| **Versioning** | Prompt version history and restoration | 5 |
| **Voting** | Prompt upvote/downvote system | 2 |

**Total**: 48 contract files across 12 features

## 📋 Naming Conventions

### Requests (Input DTOs)
- **Pattern**: `{Action}{Entity}Request.cs`
- **Examples**:
  - `CreatePromptRequest.cs`
  - `UpdatePromptRequest.cs`
  - `LoginRequest.cs`
  - `FlagSubmissionRequest.cs`

### Responses (Output DTOs)
- **Pattern**: `{Entity}{Purpose}Response.cs`
- **Examples**:
  - `PromptDetailResponse.cs`
  - `LoginResponse.cs`
  - `ModerationQueueItemResponse.cs`
  - `AdminDashboardStatsResponse.cs`

### Events (Real-time Updates)
- **Pattern**: `{Entity}{Action}Event.cs`
- **Examples**:
  - `ClaimProgressEvent.cs`

## ✅ Best Practices

### 1. **Feature-Based Organization**
Group contracts by domain feature, not by type (Request/Response). This keeps related contracts together.

✅ **Good**:
```
Prompts/
├── Requests/CreatePromptRequest.cs
├── Requests/UpdatePromptRequest.cs
└── Responses/PromptDetailResponse.cs
```

❌ **Avoid**:
```
Requests/
├── CreatePromptRequest.cs
└── UpdatePromptRequest.cs
Responses/
└── PromptDetailResponse.cs
```

### 2. **Consistent Subfolder Structure**
Every feature should have:
- `Requests/` - For input DTOs
- `Responses/` - For output DTOs
- `Events/` - (Optional) For real-time event messages

### 3. **Shared Contracts**
Common DTOs used across multiple features belong in the `Common/` folder:
- Pagination models (`PaginationMetaResponse`)
- Shared statistics (`ProfileStatsResponse`)
- Base response types

### 4. **Validation Attributes**
Use data annotations for validation:
```csharp
public class CreatePromptRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(10000, MinimumLength = 10)]
    public string PromptText { get; set; } = string.Empty;
}
```

### 5. **XML Documentation**
Document all public properties:
```csharp
/// <summary>
/// Request to create a new prompt
/// </summary>
public class CreatePromptRequest
{
    /// <summary>
    /// The title of the prompt (3-200 characters)
    /// </summary>
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;
}
```

### 6. **Immutability**
Response DTOs should be immutable when possible:
```csharp
public class PromptDetailResponse
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required DateTime CreatedAt { get; init; }
}
```

### 7. **Nullable Reference Types**
Use nullable reference types appropriately:
- `string?` for optional string properties
- `string` for required string properties
- Use `= string.Empty` for non-nullable strings

## 🆕 Adding New Contracts

### Step 1: Choose the Feature
Determine which feature your contract belongs to. If it's a new domain concept, create a new feature folder.

### Step 2: Create the Folder Structure
```bash
cd PromptVault.Contracts
mkdir -p NewFeature/Requests
mkdir -p NewFeature/Responses
```

### Step 3: Create the Contract File
Place requests in `Requests/` and responses in `Responses/`:

```csharp
// NewFeature/Requests/CreateNewEntityRequest.cs
namespace PromptVault.Contracts.NewFeature.Requests;

/// <summary>
/// Request to create a new entity
/// </summary>
public class CreateNewEntityRequest
{
    /// <summary>
    /// The name of the entity
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
```

### Step 4: Follow Naming Conventions
- Use descriptive names that match the API endpoint
- Include the action/purpose in the name
- End with `Request` or `Response`

### Step 5: Add Validation
Apply appropriate data annotations for validation.

### Step 6: Document with XML Comments
Add XML documentation for the class and all public properties.

## 🔍 Finding Contracts

### By Feature
All contracts for a feature are in the same folder:
```
PromptVault.Contracts.Auth.*
PromptVault.Contracts.Prompts.*
PromptVault.Contracts.Moderation.*
```

### By Purpose
- API Inputs: Look in `{Feature}/Requests/`
- API Outputs: Look in `{Feature}/Responses/`
- Events: Look in `{Feature}/Events/`

## 🚫 Anti-Patterns to Avoid

### ❌ Don't Mix Concerns
Each contract should have a single, clear purpose.

### ❌ Don't Include Business Logic
Contracts are data structures only - no methods, no logic:
```csharp
// ❌ Bad
public class PromptRequest
{
    public string Title { get; set; }
    
    // Don't add business logic
    public bool IsValid() => !string.IsNullOrEmpty(Title);
}

// ✅ Good - Use validators instead
public class PromptRequest
{
    [Required]
    public string Title { get; set; } = string.Empty;
}
```

### ❌ Don't Share Contracts Between Requests and Responses
Create separate DTOs even if they look similar:
```csharp
// ✅ Good - Separate concerns
public class CreatePromptRequest { ... }
public class PromptResponse { ... }

// ❌ Bad - Reusing the same DTO
public class PromptDto { ... } // Used for both input and output
```

### ❌ Don't Use Entity Models Directly
Contracts should be separate from database entities:
```csharp
// ❌ Bad - Using entity directly
public PromptEntity GetPrompt(Guid id);

// ✅ Good - Using dedicated response DTO
public PromptDetailResponse GetPrompt(Guid id);
```

## 📖 Related Documentation

- **API Design Guidelines**: See `/docs/architecture/`
- **Validation Rules**: See `.github/instructions/dotnet-architecture-good-practices.instructions.md`
- **Entity Models**: See `PromptVault.Data/Entities/`
- **Service Interfaces**: See `PromptVault.Core/Interfaces/Services/`

## 🎯 Design Principles

1. **Single Responsibility**: Each contract has one clear purpose
2. **Explicit over Implicit**: Be explicit about what data is required
3. **Versioning**: When breaking changes are needed, create new contracts
4. **Documentation**: All public members should have XML documentation
5. **Validation**: Use data annotations for input validation
6. **Separation**: Keep contracts separate from entities and business logic

---

**Last Updated**: November 1, 2025  
**Maintained By**: PromptVault Development Team
