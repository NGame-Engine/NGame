$OutputPath = "./LocalNugetFeed"
$version = Get-Date -Format "0.0.1-yyyyMMdd.HHmmss"

echo ""
echo "Generating packages with version $version"

echo ""
dotnet pack ./NGame.Engine/ -o $OutputPath --version $version /p:ContinuousIntegrationBuild=true
echo ""
dotnet pack ./NGame.Platform.Desktop/ -o $OutputPath --version $version /p:ContinuousIntegrationBuild=true
echo ""
dotnet pack ./NGame.Platform.Editor/ -o $OutputPath --version $version /p:ContinuousIntegrationBuild=true
