#! pwsh

param (
    [Switch]$BuildNuGet
)

$Projects = @(
    'Exiled.Loader',
    'Exiled.API',
    'Exiled.Permissions',
    'Exiled.Events',
    'Exiled.CreditTags',
    'Exiled.Example',
    'Exiled.CustomItems',
    'Exiled.CustomRoles'
)

function Execute {
    param (
        [string]$Cmd
    )

    foreach ($Project in $Projects) {
        Invoke-Expression ([string]::Join(' ', $Cmd, $Project, $args))
        CheckLastOperationStatus
    }
}

function CheckLastOperationStatus {
    if ($? -eq $false) {
        Exit 1
    }
}

function GetSolutionVersion {
    [XML]$PropsFile = Get-Content Exiled.props
    $Version = $PropsFile.Project.PropertyGroup[2].Version
    $Version = $Version.'#text'.Trim()
    return $Version
}

# Restore projects
Execute 'dotnet restore'
# Build projects
Execute 'dotnet build' '-c release'
# Build a NuGet package if needed
if ($BuildNuGet) {
    $Version = GetSolutionVersion
    $Year = [System.DateTime]::Now.ToString('yyyy')

    $LicenseDirectory = Join-Path $PSScriptRoot 'obj/nuget'
    New-Item -ItemType Directory -Path $LicenseDirectory -Force -ErrorAction Stop | Out-Null
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot '../LICENSE') -Destination (Join-Path $LicenseDirectory 'LICENSE.txt') -Force -ErrorAction Stop

    Write-Host "Generating NuGet package for version $Version"

    nuget pack Exiled/Exiled.nuspec -Version $Version -Properties Year=$Year
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}
