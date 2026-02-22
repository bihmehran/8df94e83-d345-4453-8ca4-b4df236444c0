FROM mcr.microsoft.com/dotnet/sdk:8.0 AS restore
WORKDIR /app
COPY LIS.sln ./
COPY src/LIS.Core/LIS.Core.csproj src/LIS.Core/
COPY tests/LIS.Tests/LIS.Tests.csproj tests/LIS.Tests/
RUN dotnet restore

FROM restore AS test
COPY . .
WORKDIR /app
CMD ["dotnet","test","-c","Release","--no-restore","--collect:XPlat Code Coverage","--results-directory","/app/TestResults"]
