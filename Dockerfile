FROM mcr.microsoft.com/dotnet/sdk:10.0 AS source
WORKDIR /src
COPY Directory.Build.props *.sln ./
COPY Carglass.TechnicalAssessment.Backend.Api/*.csproj Carglass.TechnicalAssessment.Backend.Api/
COPY Carglass.TechnicalAssessment.Backend.BL/*.csproj Carglass.TechnicalAssessment.Backend.BL/
COPY Carglass.TechnicalAssessment.Backend.DL/*.csproj Carglass.TechnicalAssessment.Backend.DL/
COPY Carglass.TechnicalAssessment.Backend.Dtos/*.csproj Carglass.TechnicalAssessment.Backend.Dtos/
COPY Carglass.TechnicalAssessment.Backend.Entities/*.csproj Carglass.TechnicalAssessment.Backend.Entities/
COPY tests/Carglass.TechnicalAssessment.Backend.UnitTests/*.csproj tests/Carglass.TechnicalAssessment.Backend.UnitTests/
COPY tests/Carglass.TechnicalAssessment.Backend.IntegrationTests/*.csproj tests/Carglass.TechnicalAssessment.Backend.IntegrationTests/
RUN dotnet restore
COPY . .

FROM source AS test
RUN dotnet test --no-restore --configuration Release

FROM source AS publish
RUN dotnet publish Carglass.TechnicalAssessment.Backend.Api --no-restore --configuration Release --output /app -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled AS final
WORKDIR /app
COPY --from=publish /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Carglass.TechnicalAssessment.Backend.Api.dll"]
