#!/usr/bin/env bash
set -e

SOLUTION="TrafficAccidents"

echo "🚀 Creando solución $SOLUTION"

dotnet new sln -n $SOLUTION

# src
dotnet new webapi -n TrafficAccidents.Api -o src/TrafficAccidents.Api
dotnet new classlib -n TrafficAccidents.Application -o src/TrafficAccidents.Application
dotnet new classlib -n TrafficAccidents.Domain -o src/TrafficAccidents.Domain
dotnet new classlib -n TrafficAccidents.Infrastructure -o src/TrafficAccidents.Infrastructure

# tests
dotnet new xunit -n TrafficAccidents.UnitTests -o tests/TrafficAccidents.UnitTests

# agregar a la solución
dotnet sln add src/TrafficAccidents.Api
dotnet sln add src/TrafficAccidents.Application
dotnet sln add src/TrafficAccidents.Domain
dotnet sln add src/TrafficAccidents.Infrastructure
dotnet sln add tests/TrafficAccidents.UnitTests

echo "📦 Agregando referencias"

dotnet add src/TrafficAccidents.Application reference src/TrafficAccidents.Domain
dotnet add src/TrafficAccidents.Infrastructure reference src/TrafficAccidents.Application
dotnet add src/TrafficAccidents.Infrastructure reference src/TrafficAccidents.Domain
dotnet add src/TrafficAccidents.Api reference src/TrafficAccidents.Application
dotnet add src/TrafficAccidents.Api reference src/TrafficAccidents.Infrastructure
dotnet add tests/TrafficAccidents.UnitTests reference src/TrafficAccidents.Domain
dotnet add tests/TrafficAccidents.UnitTests reference src/TrafficAccidents.Application

echo "📦 Instalando paquetes"

dotnet add src/TrafficAccidents.Application package MediatR
dotnet add src/TrafficAccidents.Application package FluentValidation
dotnet add src/TrafficAccidents.Application package FluentValidation.DependencyInjectionExtensions

dotnet add src/TrafficAccidents.Infrastructure package Microsoft.EntityFrameworkCore
dotnet add src/TrafficAccidents.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL

dotnet add src/TrafficAccidents.Api package Swashbuckle.AspNetCore

dotnet add tests/TrafficAccidents.UnitTests package FluentAssertions

echo "📁 Creando carpetas"

mkdir -p \
src/TrafficAccidents.Api/{Controllers,Middleware} \
src/TrafficAccidents.Application/Common/Pagination \
src/TrafficAccidents.Application/Abstractions/{Persistence,Clock} \
src/TrafficAccidents.Application/Accidents/Commands/CreateAccident \
src/TrafficAccidents.Application/Accidents/Queries/GetAccidents \
src/TrafficAccidents.Domain/{Common,Accidents} \
src/TrafficAccidents.Infrastructure/Persistence/{Entities,Configurations,Repositories,Read} \
src/TrafficAccidents.Infrastructure/Services \
tests/TrafficAccidents.UnitTests/{Domain,Application,TestDoubles} \
docs/adr

echo "✅ Proyecto creado correctamente"
echo "👉 Abre con: code ."

