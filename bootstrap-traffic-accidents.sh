#!/usr/bin/env bash
set -e

echo "🚀 Creando estructura TrafficAccidents"

# Root files
touch TrafficAccidents.sln README.md docker-compose.yml .gitignore

# API
mkdir -p src/TrafficAccidents.Api/{Controllers,Middleware}
touch src/TrafficAccidents.Api/TrafficAccidents.Api.csproj
touch src/TrafficAccidents.Api/Program.cs
touch src/TrafficAccidents.Api/appsettings.json
touch src/TrafficAccidents.Api/appsettings.Development.json
touch src/TrafficAccidents.Api/Controllers/AccidentsController.cs
touch src/TrafficAccidents.Api/Middleware/ExceptionHandlingMiddleware.cs

# Application
mkdir -p src/TrafficAccidents.Application/Common/Pagination
mkdir -p src/TrafficAccidents.Application/Accidents/Commands/CreateAccident
mkdir -p src/TrafficAccidents.Application/Accidents/Queries/GetAccidents
mkdir -p src/TrafficAccidents.Application/Abstractions/{Clock,Persistence}

touch src/TrafficAccidents.Application/TrafficAccidents.Application.csproj
touch src/TrafficAccidents.Application/DependencyInjection.cs
touch src/TrafficAccidents.Application/Common/Result.cs
touch src/TrafficAccidents.Application/Common/Pagination/PageRequest.cs
touch src/TrafficAccidents.Application/Common/Pagination/PagedResult.cs

touch src/TrafficAccidents.Application/Accidents/Commands/CreateAccident/CreateAccidentCommand.cs
touch src/TrafficAccidents.Application/Accidents/Commands/CreateAccident/CreateAccidentCommandHandler.cs
touch src/TrafficAccidents.Application/Accidents/Commands/CreateAccident/CreateAccidentCommandValidator.cs
touch src/TrafficAccidents.Application/Accidents/Commands/CreateAccident/CreateAccidentResponse.cs

touch src/TrafficAccidents.Application/Accidents/Queries/GetAccidents/GetAccidentsQuery.cs
touch src/TrafficAccidents.Application/Accidents/Queries/GetAccidents/GetAccidentsQueryHandler.cs
touch src/TrafficAccidents.Application/Accidents/Queries/GetAccidents/AccidentListItemDto.cs
touch src/TrafficAccidents.Application/Accidents/Queries/GetAccidents/GetAccidentsQueryValidator.cs

touch src/TrafficAccidents.Application/Abstractions/Clock/IClock.cs
touch src/TrafficAccidents.Application/Abstractions/Persistence/IAccidentRepository.cs
touch src/TrafficAccidents.Application/Abstractions/Persistence/IAccidentReadService.cs

# Domain
mkdir -p src/TrafficAccidents.Domain/Common
mkdir -p src/TrafficAccidents.Domain/Accidents

touch src/TrafficAccidents.Domain/TrafficAccidents.Domain.csproj
touch src/TrafficAccidents.Domain/Common/DomainException.cs
touch src/TrafficAccidents.Domain/Common/Entity.cs
touch src/TrafficAccidents.Domain/Common/ValueObject.cs

touch src/TrafficAccidents.Domain/Accidents/Accident.cs
touch src/TrafficAccidents.Domain/Accidents/AccidentId.cs
touch src/TrafficAccidents.Domain/Accidents/AccidentType.cs
touch src/TrafficAccidents.Domain/Accidents/Department.cs
touch src/TrafficAccidents.Domain/Accidents/City.cs

# Infrastructure
mkdir -p src/TrafficAccidents.Infrastructure/Persistence/{Entities,Configurations,Repositories,Read}
mkdir -p src/TrafficAccidents.Infrastructure/Services

touch src/TrafficAccidents.Infrastructure/TrafficAccidents.Infrastructure.csproj
touch src/TrafficAccidents.Infrastructure/DependencyInjection.cs
touch src/TrafficAccidents.Infrastructure/Persistence/AppDbContext.cs
touch src/TrafficAccidents.Infrastructure/Persistence/Entities/AccidentEntity.cs
touch src/TrafficAccidents.Infrastructure/Persistence/Configurations/AccidentEntityConfiguration.cs
touch src/TrafficAccidents.Infrastructure/Persistence/Repositories/AccidentRepository.cs
touch src/TrafficAccidents.Infrastructure/Persistence/Read/AccidentReadService.cs
touch src/TrafficAccidents.Infrastructure/Services/SystemClock.cs

# Tests
mkdir -p tests/TrafficAccidents.UnitTests/{Domain,Application,TestDoubles}
touch tests/TrafficAccidents.UnitTests/TrafficAccidents.UnitTests.csproj
touch tests/TrafficAccidents.UnitTests/Domain/AccidentTests.cs
touch tests/TrafficAccidents.UnitTests/Application/CreateAccidentHandlerTests.cs
touch tests/TrafficAccidents.UnitTests/TestDoubles/FakeAccidentRepository.cs

# Docs
mkdir -p docs/adr
touch docs/api.md
touch docs/domain-model.md
touch docs/adr/ADR-001-clean-architecture-cqrs.md
touch docs/adr/ADR-002-efcore-postgresql.md
touch docs/adr/ADR-003-problemdetails-errors.md

echo "✅ Estructura completa creada"
echo "👉 Siguiente paso: pegar el contenido archivo por archivo"

