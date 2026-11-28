exit

dotnet @(
    "run"
    "--project"
    ".\ContentPackageBuilder\ContentPackageBuilder.csproj"
    "--platforms"
    "Windows"
    "--targets"
    "All"
    "--configuration"
    "Release"
    "--include-bin"
    "--yes"
)
