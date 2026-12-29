#Requires -Version 7.0

<#
.SYNOPSIS
Builds, tests and packages the plugin.

.DESCRIPTION
Creates one zip per target framework in artifacts/packages, such as FanControl.CorsairLink-v1.8.0_net10_0.zip. Used by azure-pipelines.yml and for local builds.

.PARAMETER Version
Plugin version: v followed by a SemVer 2 version, such as v1.8.0 or v1.8.0-beta.1. If omitted, LOCAL is used.

.PARAMETER DriverPackagePath
Path to Corsair-SiUsbXpress-Driver.zip. If omitted, the packages do not contain the driver.

.PARAMETER PluginsLibraryPath
Path to FanControl.Plugins.dll. If omitted, the copy in ref is used.

.EXAMPLE
./build.ps1

.EXAMPLE
./build.ps1 -Version v1.8.0 -DriverPackagePath C:\Downloads\Corsair-SiUsbXpress-Driver.zip
#>
[CmdletBinding()]
param(
    # "v" followed by a Semantic Versioning 2.0.0 version (https://semver.org).
    [ValidatePattern(
        '\Av(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-(0|[1-9][0-9]*|[0-9]*[a-zA-Z-][0-9a-zA-Z-]*)(\.(0|[1-9][0-9]*|[0-9]*[a-zA-Z-][0-9a-zA-Z-]*))*)?(\+[0-9a-zA-Z-]+(\.[0-9a-zA-Z-]+)*)?\z',
        Options = 'None',
        ErrorMessage = "'{0}' is not a valid version. Use v followed by a SemVer 2 version, such as v1.8.0 or v1.8.0-beta.1.")]
    [string] $Version = 'LOCAL',

    [ValidateScript({ Test-Path $_ -PathType Leaf })]
    [string] $DriverPackagePath,

    [ValidateScript({ Test-Path $_ -PathType Leaf })]
    [string] $PluginsLibraryPath
)

$ErrorActionPreference = 'Stop'

$solution = "$PSScriptRoot/src/FanControl.CorsairLink.sln"
$testProject = "$PSScriptRoot/test/CorsairLink.Tests/CorsairLink.Tests.csproj"
$pluginOutput = "$PSScriptRoot/src/FanControl.CorsairLink/bin/Release"
$artifacts = "$PSScriptRoot/artifacts"
$packages = "$artifacts/packages"

# Remove earlier output so that it cannot end up in the packages.
$pluginOutput, $artifacts | Where-Object { Test-Path $_ } | Remove-Item -Recurse -Force

if ($PluginsLibraryPath) {
    New-Item "$PSScriptRoot/ref" -ItemType Directory -Force | Out-Null
    Copy-Item $PluginsLibraryPath "$PSScriptRoot/ref/FanControl.Plugins.dll"
}

# dotnet test only finds the test runner setting in global.json from inside the repository.
Push-Location $PSScriptRoot
try {
    # The merged plugin DLLs are only produced by the Release configuration.
    # Reused build nodes keep the plugin DLLs locked, which breaks the next run.
    dotnet build $solution --configuration Release -nodeReuse:false "-p:FANCONTROL_CORSAIRLINK_VERSION=$Version"
    if ($LASTEXITCODE) { throw 'Build failed.' }

    dotnet test --project $testProject --configuration Release --no-build
    if ($LASTEXITCODE) { throw 'Tests failed.' }
}
finally {
    Pop-Location
}

if (-not $DriverPackagePath) {
    Write-Warning 'The packages do not contain the driver because DriverPackagePath was not given.'
}

# Create one package for each target framework.
New-Item $packages -ItemType Directory | Out-Null
foreach ($dll in Get-ChildItem "$pluginOutput/*/FanControl.CorsairLink.merged.dll") {
    $target = $dll.Directory.Name
    $content = "$artifacts/staging/$target"
    New-Item $content -ItemType Directory | Out-Null
    Copy-Item $dll.FullName "$content/FanControl.CorsairLink.dll"
    if ($DriverPackagePath) {
        Expand-Archive $DriverPackagePath "$content/Corsair-SiUsbXpress-Driver"
    }

    $zip = "$packages/FanControl.CorsairLink-${Version}_$($target.Replace('.', '_')).zip"
    Compress-Archive "$content/*" $zip
    Get-Item $zip
}
