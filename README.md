# AI Task Manager

> AI-powered task management API with natural language processing using LLaMA

A professional .NET Core Web API that uses Ollama/LLaMA to parse natural language text and automatically create structured tasks in SQLite database.

## Features

🤖 **AI-Powered Parsing** - Natural language input converted to structured tasks  
📝 **RESTful API** - Complete CRUD operations  
🗄️ **SQLite Database** - Lightweight, serverless storage  
📊 **Task Statistics** - View insights about your tasks  
🔍 **Filtering** - Filter by priority, status, assignee  
📖 **Swagger UI** - Interactive API documentation  

## Tech Stack

- **.NET 9.0** - Modern web framework
- **ASP.NET Core Web API** - RESTful API
- **Entity Framework Core** - ORM
- **SQLite** - Database
- **Ollama/LLaMA** - AI natural language processing
- **AutoMapper** - Object mapping
- **Swagger/OpenAPI** - API documentation

## Architecture

Clean Architecture with clear separation of concerns:

```
AITaskManager/
├── API Layer           # Controllers, middleware
├── Application Layer   # Business logic, DTOs
├── Infrastructure      # Database, AI service
└── Core Layer          # Entities, interfaces
```

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- [Ollama](https://ollama.ai) with LLaMA model

## Installation

### 1. Install Ollama

```bash
# Download and install Ollama from https://ollama.ai

# Pull LLaMA model
ollama pull llama3.2
```

### 2. Clone and Setup

```bash
# Clone repository
git clone
cd AITaskManager

# Restore packages
dotnet restore

# Run migrations (automatic on first run)
dotnet ef database update --project src/AITaskManager.Infrastructure --startup-project src/AITaskManager.API

# Run API
cd src/AITaskManager.API
dotnet run
```

## Usage

### 1. Start Ollama

```bash
ollama serve
# Verify at http://localhost:11434
```

### 2. Start API

```bash
cd src/AITaskManager.API
dotnet run
# API runs on http://localhost:5192
```

### 3. Open Swagger UI

```
http://localhost:5192/swagger
```

## Running with Docker

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop) installed
- Ollama running on host machine (see Installation section)

### Quick Start

```bash
# Build and start container
docker-compose up --build

# Or run in background
docker-compose up -d

# View logs
docker-compose logs -f

# Stop container
docker-compose down
```

### Verification

1. **Check API is running:**
   ```
   http://localhost:5192/swagger
   ```

2. **Test AI parsing:**
   ```bash
   curl -X POST http://localhost:5192/api/tasks/parse \
     -H "Content-Type: application/json" \
     -d '{"text": "Call client tomorrow, high priority"}'
   ```

3. **Verify database persistence:**
   - Tasks are saved in `./data/tasks.db`
   - Database persists across container restarts

### Docker Configuration

The Docker setup includes:
- **Multi-stage build** - Optimized image size
- **Volume mounting** - SQLite database persistence in `./data/`
- **Host networking** - Connects to Ollama on host via `host.docker.internal`
- **Auto-restart** - Container restarts unless manually stopped

### Troubleshooting Docker

**Container can't reach Ollama:**
- Ensure Ollama is running on host: `ollama serve`
- Verify Ollama is accessible: `curl http://localhost:11434`
- Check Docker Desktop network settings allow host access

**Database not persisting:**
- Verify `./data` folder exists and has write permissions
- Check volume mount: `docker-compose config`

**Port conflict:**
- If port 5192 is in use, edit `docker-compose.yml`:
  ```yaml
  ports:
    - "5193:8080"  # Change 5192 to different port
  ```

## API Endpoints

### Create Task from Text (AI Parsing)

```http
POST /api/tasks/parse
Content-Type: application/json

{
  "text": "Call the client tomorrow about the project, high priority, assign to Sarah"
}
```

**Response:**
```json
{
  "id": 1,
  "title": "Call the client about the project",
  "description": "",
  "priority": "High",
  "deadline": "2026-02-09T00:00:00Z",
  "assignedTo": "Sarah",
  "category": "Call",
  "isCompleted": false,
  "createdAt": "2026-02-08T10:30:00Z",
  "completedAt": null,
  "rawInput": "Call the client tomorrow about the project, high priority, assign to Sarah",
  "aiConfidence": 0.92
}
```

### Get All Tasks

```http
GET /api/tasks
GET /api/tasks?priority=High
GET /api/tasks?isCompleted=false
GET /api/tasks?assignedTo=Sarah
```

### Get Task by ID

```http
GET /api/tasks/1
```

### Update Task

```http
PUT /api/tasks/1
Content-Type: application/json

{
  "title": "Updated title",
  "description": "Updated description",
  "priority": "Medium",
  "deadline": "2026-02-15T00:00:00Z",
  "assignedTo": "John",
  "category": "Meeting"
}
```

### Delete Task

```http
DELETE /api/tasks/1
```

### Mark Task as Completed

```http
PATCH /api/tasks/1/complete
```

### Get Statistics

```http
GET /api/tasks/stats
```

**Response:**
```json
{
  "totalTasks": 15,
  "completedTasks": 7,
  "pendingTasks": 8,
  "byPriority": {
    "high": 3,
    "medium": 8,
    "low": 4
  },
  "averageAIConfidence": 0.87
}
```

## Database Verification

### Method 1: Via Swagger UI
1. Open `http://localhost:5192/swagger`
2. Execute `GET /api/tasks` to see all tasks
3. Execute `GET /api/tasks/stats` for overview

### Method 2: Via SQLite Browser
1. Download [DB Browser for SQLite](https://sqlitebrowser.org/)
2. Open `tasks.db` from project root
3. Browse `Tasks` table

## Example Use Cases

**Simple task:**
```json
{ "text": "Buy milk" }
```
Result: Task created with default priority (Medium)

**Task with deadline:**
```json
{ "text": "Submit report by Friday" }
```
Result: Deadline parsed to next Friday

**Complex task:**
```json
{ "text": "Fix the login bug by next Monday, assign to Alex, high priority, users cannot log in" }
```
Result: All fields extracted - title, description, deadline, assignee, priority, category

**Meeting:**
```json
{ "text": "Team meeting tomorrow at 10 AM" }
```
Result: Category auto-detected as "Meeting"

## Configuration

Edit `appsettings.json`:

```json
{
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "Model": "llama3.2",
    "TimeoutSeconds": 30
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=tasks.db"
  }
}
```

## Testing

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true
```

## Project Structure

```
AITaskManager/
├── src/
│   ├── AITaskManager.API/              # REST endpoints
│   ├── AITaskManager.Core/             # Domain entities
│   ├── AITaskManager.Application/      # Business logic
│   └── AITaskManager.Infrastructure/   # Data access, AI
├── tests/
│   └── AITaskManager.Tests/            # Unit & integration tests
├── docs/                               # Additional documentation
└── README.md
```

## Troubleshooting

**Ollama not reachable:**
- Ensure Ollama is running: `ollama serve`
- Check URL in `appsettings.json`
- Verify model is pulled: `ollama list`

**Database errors:**
- Delete `tasks.db` and restart API (migrations auto-apply)
- Check write permissions in project directory

**Build errors:**
- Ensure .NET 9.0 SDK is installed: `dotnet --version`
- Restore packages: `dotnet restore`

## Development

Built with professional software engineering practices:

✅ Clean Architecture  
✅ SOLID Principles  
✅ Repository Pattern  
✅ Dependency Injection  
✅ RESTful API Design  
✅ Comprehensive Documentation  

## License

MIT License

## Author

Created as a portfolio project demonstrating:
- .NET Core Web API expertise
- AI/ML integration (Ollama/LLaMA)
- Clean Architecture implementation
- Professional software development practices

---

**Portfolio Statement:**
> AI Task Manager: A .NET Core Web API that uses LLaMA AI to parse natural language and automatically create structured tasks. Demonstrates clean architecture, AI integration, and RESTful API design. Built with .NET 9, Entity Framework Core, and Ollama.
