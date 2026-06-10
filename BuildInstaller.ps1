param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root "SoftRestaurant607.App\SoftRestaurant607.App.csproj"
$artifactsDir = Join-Path $root "artifacts"
$buildOutputDir = Join-Path $root "SoftRestaurant607.App\bin\$Configuration\net48"
$publishDir = Join-Path $artifactsDir "publish"
$packageRoot = Join-Path $env:TEMP "SoftRestaurant607Installer"
$stageDir = Join-Path $packageRoot "stage"
$packageOutputDir = Join-Path $packageRoot "output"
$outputDir = Join-Path $artifactsDir "installer"
$sedPath = Join-Path $packageRoot "SoftRestaurant607.sed"
$packageInstallerExe = Join-Path $packageOutputDir "SoftRestaurant607-Setup.exe"
$installerExe = Join-Path $outputDir "SoftRestaurant607-Setup.exe"

if (Test-Path $publishDir) { Remove-Item -Path $publishDir -Recurse -Force }
if (Test-Path $packageRoot) { Remove-Item -Path $packageRoot -Recurse -Force }
if (Test-Path $stageDir) { Remove-Item -Path $stageDir -Recurse -Force }
New-Item -ItemType Directory -Force -Path $publishDir | Out-Null
New-Item -ItemType Directory -Force -Path $packageRoot | Out-Null
New-Item -ItemType Directory -Force -Path $stageDir | Out-Null
New-Item -ItemType Directory -Force -Path $packageOutputDir | Out-Null
New-Item -ItemType Directory -Force -Path $outputDir | Out-Null

dotnet build $project -c $Configuration
if ($LASTEXITCODE -ne 0) {
    throw "dotnet build fallo con codigo $LASTEXITCODE."
}

Copy-Item -Path (Join-Path $buildOutputDir "*") -Destination $publishDir -Recurse -Force

Copy-Item -Path (Join-Path $root "Installer\install.cmd") -Destination $stageDir -Force
Copy-Item -Path (Join-Path $root "Installer\install.ps1") -Destination $stageDir -Force
Copy-Item -Path (Join-Path $root "Installer\Assets\itsoluclick-logo.png") -Destination $stageDir -Force
Copy-Item -Path (Join-Path $publishDir "*") -Destination $stageDir -Force

$stageFiles = Get-ChildItem -Path $stageDir -File | Sort-Object Name
$sourceFilesBlock = @("[SourceFiles]", "SourceFiles0=$stageDir", "", "[SourceFiles0]")
$stringBlock = @("[Strings]")

for ($index = 0; $index -lt $stageFiles.Count; $index++) {
    $sourceFilesBlock += "%FILE$index%="
    $stringBlock += "FILE$index=$($stageFiles[$index].Name)"
}

$sedContent = @(
    "[Version]",
    "Class=IEXPRESS",
    "SEDVersion=3",
    "",
    "[Options]",
    "PackagePurpose=InstallApp",
    "ShowInstallProgramWindow=1",
    "HideExtractAnimation=0",
    "UseLongFileName=1",
    "InsideCompressed=0",
    "CAB_FixedSize=0",
    "CAB_ResvCodeSigning=0",
    "RebootMode=N",
    "InstallPrompt=",
    "DisplayLicense=",
    "FinishMessage=La instalacion de Soft Restaurant 607 se completo.",
    "TargetName=$packageInstallerExe",
    "FriendlyName=Soft Restaurant 607",
    "AppLaunched=install.cmd",
    "PostInstallCmd=<None>",
    "AdminQuietInstCmd=install.cmd",
    "UserQuietInstCmd=install.cmd",
    "SourceFiles=SourceFiles"
) + $sourceFilesBlock + @("") + $stringBlock

[System.IO.File]::WriteAllLines($sedPath, $sedContent)

& "$env:WINDIR\System32\iexpress.exe" /Q /N $sedPath | Out-Null
if ($LASTEXITCODE -ne 0) {
    throw "IExpress fallo con codigo $LASTEXITCODE."
}

Copy-Item -Path $packageInstallerExe -Destination $installerExe -Force

Write-Host "Publicacion generada en: $publishDir"
Write-Host "Instalador generado en: $installerExe"
