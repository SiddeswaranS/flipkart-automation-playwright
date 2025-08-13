# PowerShell script to install Playwright drivers for .NET

Write-Host "Installing Playwright drivers..." -ForegroundColor Green

# Build the project first to ensure Playwright binaries are copied
dotnet build

# Navigate to the output directory
$outputPath = ".\bin\Debug\net9.0"
if (Test-Path $outputPath) {
    Set-Location $outputPath
    
    # Run the playwright install command
    if (Test-Path ".\playwright.ps1") {
        Write-Host "Running playwright install..." -ForegroundColor Yellow
        .\playwright.ps1 install
        Write-Host "Playwright installation completed!" -ForegroundColor Green
    } else {
        Write-Host "playwright.ps1 not found. Trying alternative method..." -ForegroundColor Yellow
        # Try running with pwsh
        pwsh playwright.ps1 install
    }
} else {
    Write-Host "Output directory not found. Please build the project first." -ForegroundColor Red
    exit 1
}