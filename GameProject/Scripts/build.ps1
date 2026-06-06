# Build script for AI-GameDev DLLs
# Usage: Right-click → Run with PowerShell, or run in terminal: .\build.ps1

$ErrorActionPreference = "Stop"

$projectRoot = Split-Path -Parent $PSScriptRoot
$unityPluginsPath = Join-Path $projectRoot "Assets\Plugins"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  AI-GameDev DLL Build Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Build GameUnity
Write-Host "[1/4] Building GameUnity..." -ForegroundColor Yellow
$gameUnityPath = Join-Path $projectRoot "GameUnity\Scripts"
Push-Location $gameUnityPath
try {
    dotnet build -c Debug
    if ($LASTEXITCODE -ne 0) { throw "GameUnity build failed!" }
} finally {
    Pop-Location
}
Write-Host "[1/4] GameUnity build completed." -ForegroundColor Green
Write-Host ""

# Step 2: Build GameProject
Write-Host "[2/4] Building GameProject..." -ForegroundColor Yellow
$gameProjectPath = Join-Path $projectRoot "GameProject\Scripts"
Push-Location $gameProjectPath
try {
    dotnet build -c Debug
    if ($LASTEXITCODE -ne 0) { throw "GameProject build failed!" }
} finally {
    Pop-Location
}
Write-Host "[2/4] GameProject build completed." -ForegroundColor Green
Write-Host ""

# Step 3: Copy DLLs to Assets/Plugins
Write-Host "[3/4] Copying DLLs to Assets/Plugins..." -ForegroundColor Yellow

$sourceGameUnity = Join-Path $gameUnityPath "bin\Debug\netstandard2.1\GameUnity.dll"
$sourceGameProject = Join-Path $gameProjectPath "bin\Debug\netstandard2.1\GameProject.dll"

Copy-Item -Path $sourceGameUnity -Destination $unityPluginsPath -Force
Copy-Item -Path $sourceGameProject -Destination $unityPluginsPath -Force

Write-Host "[3/4] DLLs copied:" -ForegroundColor Green
Write-Host "      - $unityPluginsPath\GameUnity.dll" -ForegroundColor Gray
Write-Host "      - $unityPluginsPath\GameProject.dll" -ForegroundColor Gray
Write-Host ""

# Step 4: Verify
Write-Host "[4/4] Verifying..." -ForegroundColor Yellow
$unityDll = Join-Path $unityPluginsPath "GameUnity.dll"
$projectDll = Join-Path $unityPluginsPath "GameProject.dll"

if ((Test-Path $unityDll) -and (Test-Path $projectDll)) {
    $unitySize = (Get-Item $unityDll).Length
    $projectSize = (Get-Item $projectDll).Length
    Write-Host "[4/4] Verification passed!" -ForegroundColor Green
    Write-Host "      - GameUnity.dll: $([math]::Round($unitySize/1KB, 2)) KB" -ForegroundColor Gray
    Write-Host "      - GameProject.dll: $([math]::Round($projectSize/1KB, 2)) KB" -ForegroundColor Gray
} else {
    Write-Error "[4/4] Verification failed! DLLs not found in Assets/Plugins/"
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Build Complete! Switch to Unity." -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
