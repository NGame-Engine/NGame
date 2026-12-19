$OutputPath = "./LocalNugetFeed"
$version = Get-Date -Format "0.0.1-yyyyMMdd.HHmmss"

echo ""
echo "Generating packages with version $version"

echo ""
dotnet pack ./src/NGame.Contracts/ -o $OutputPath --version $version /p:ContinuousIntegrationBuild=true
echo ""
dotnet pack ./src/NGame.Engine/ -o $OutputPath --version $version /p:ContinuousIntegrationBuild=true
echo ""
dotnet pack ./src/NGame.Platform.Desktop/ -o $OutputPath --version $version /p:ContinuousIntegrationBuild=true
echo ""
dotnet pack ./src/NGame.Platform.Android/ -o $OutputPath --version $version /p:ContinuousIntegrationBuild=true
