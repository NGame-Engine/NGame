$OutputPath = "./LocalNugetFeed"
$version = Get-Date -Format "0.0.1-yyyyMMdd.HHmmss"

echo ""
echo "Generating packages with version $version"

echo ""
dotnet pack ./Engine/NGame.Engine/ -o $OutputPath --version $version /p:ContinuousIntegrationBuild=true
echo ""
dotnet pack ./Platform.Desktop/NGame.Platform.Desktop/ -o $OutputPath --version $version /p:ContinuousIntegrationBuild=true
