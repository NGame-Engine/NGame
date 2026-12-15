dotnet new uninstall NGame.Templates
Remove-Item bin/**/*.nupkg

$version = Get-Date -Format "0.0.1-yyyyMMdd.HHmmss"
dotnet pack --version $version

$latestNupkgFile = Get-ChildItem -Path .\bin\Release -Recurse -Filter "*.nupkg" |
                   Where-Object { -not $_.PSIsContainer } |
                   Sort-Object LastWriteTime -Descending |
                   Select-Object -First 1

if ($latestNupkgFile) {
  $latestNupkgPath = $latestNupkgFile.FullName
  dotnet new install $latestNupkgPath
}
