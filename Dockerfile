FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# сначала только csproj — слой restore кэшируется
COPY PetFamily.sln ./
COPY Contracts/Contracts.csproj Contracts/
COPY PetFamily.Domain/PetFamily.Domain.csproj PetFamily.Domain/
COPY PetFamily.Application/PetFamily.Application.csproj PetFamily.Application/
COPY PetFamily.infrastructure/PetFamily.infrastructure.csproj PetFamily.infrastructure/
COPY PetFamily.Web/PetFamily.Web.csproj PetFamily.Web/
RUN dotnet restore PetFamily.Web/PetFamily.Web.csproj

COPY . .
RUN dotnet publish PetFamily.Web/PetFamily.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "PetFamily.Web.dll"]