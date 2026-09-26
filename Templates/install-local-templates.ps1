dotnet new uninstall NGame.Templates
Remove-Item bin/**/*.nupkg

dotnet pack

$latestNupkgFile = Get-ChildItem -Path .\bin\Release -Recurse -Filter "*.nupkg" |
                   Where-Object { -not $_.PSIsContainer } |
                   Sort-Object LastWriteTime -Descending |
                   Select-Object -First 1

if ($latestNupkgFile) {
  $latestNupkgPath = $latestNupkgFile.FullName
  dotnet new install $latestNupkgPath
}
