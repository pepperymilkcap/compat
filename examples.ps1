# Windows Compatibility Tool - PowerShell Examples
# This script demonstrates advanced usage of the compatibility tool
# Compatible with Windows XP SP3 and later

Write-Host "Windows Compatibility Tool - PowerShell Examples" -ForegroundColor Green
Write-Host "=================================================" -ForegroundColor Green
Write-Host "Compatible with Windows XP SP3 and later" -ForegroundColor Yellow
Write-Host ""

# Function to create a desktop shortcut
function Create-CompatShortcut {
    param(
        [string]$Name,
        [string]$ExecutablePath,
        [string]$WindowsVersion,
        [string]$CompatToolPath = ".\compat.exe"
    )
    
    $WshShell = New-Object -comObject WScript.Shell
    $Shortcut = $WshShell.CreateShortcut("$env:USERPROFILE\Desktop\$Name.lnk")
    $Shortcut.TargetPath = $CompatToolPath
    $Shortcut.Arguments = "/e `"$ExecutablePath`" /v $WindowsVersion"
    $Shortcut.WorkingDirectory = Split-Path $CompatToolPath
    $Shortcut.IconLocation = $ExecutablePath
    $Shortcut.Description = "Run $Name with Windows $WindowsVersion compatibility"
    $Shortcut.Save()
    
    Write-Host "Created shortcut: $Name.lnk" -ForegroundColor Yellow
}

# Example usage
Write-Host "Creating example shortcuts..." -ForegroundColor Cyan
Write-Host ""

# Example shortcuts (uncomment to create)
# Create-CompatShortcut -Name "Chrome (Win11)" -ExecutablePath "C:\Program Files\Google\Chrome\Application\chrome.exe" -WindowsVersion "11"
# Create-CompatShortcut -Name "Notepad (Win10)" -ExecutablePath "C:\Windows\System32\notepad.exe" -WindowsVersion "10"
# Create-CompatShortcut -Name "LegacyApp (Win7)" -ExecutablePath "C:\Program Files\LegacyApp\app.exe" -WindowsVersion "7"
# Create-CompatShortcut -Name "OldApp (Vista)" -ExecutablePath "C:\Program Files\OldApp\app.exe" -WindowsVersion "vista"

Write-Host "Example commands:" -ForegroundColor Cyan
Write-Host ""

# Example 1: Direct execution with different Windows versions
Write-Host "1. Direct execution with different Windows versions:" -ForegroundColor White
Write-Host "   .\compat.exe /e `"C:\Program Files\Test\test.exe`" /v 11    # Windows 11" -ForegroundColor Gray
Write-Host "   .\compat.exe /e `"C:\Program Files\App\app.exe`" /v 10      # Windows 10" -ForegroundColor Gray
Write-Host "   .\compat.exe /e `"C:\Program Files\Legacy\app.exe`" /v 8    # Windows 8" -ForegroundColor Gray
Write-Host "   .\compat.exe /e `"C:\Program Files\Old\app.exe`" /v 7       # Windows 7" -ForegroundColor Gray
Write-Host "   .\compat.exe /e `"C:\Program Files\VeryOld\app.exe`" /v vista # Windows Vista" -ForegroundColor Gray
Write-Host ""

# Example 2: PowerShell execution with error handling
Write-Host "2. PowerShell with error handling:" -ForegroundColor White
Write-Host @"
   try {
       Start-Process -FilePath ".\compat.exe" -ArgumentList '/e "C:\Program Files\Test\test.exe" /v 11' -Wait
   }
   catch {
       Write-Error "Failed to start compatibility tool: `$(`$_.Exception.Message)"
   }
"@ -ForegroundColor Gray
Write-Host ""

# Example 3: Batch processing multiple applications with different Windows versions
Write-Host "3. Batch processing multiple applications with different Windows versions:" -ForegroundColor White
Write-Host @"
   `$applications = @(
       @{Path="C:\Program Files\ModernApp\app.exe"; Version="11"},
       @{Path="C:\Program Files\StandardApp\app.exe"; Version="10"},
       @{Path="C:\Program Files\Win8App\app.exe"; Version="8"},
       @{Path="C:\Program Files\LegacyApp\app.exe"; Version="7"},
       @{Path="C:\Program Files\VintageApp\app.exe"; Version="vista"}
   )
   
   foreach (`$app in `$applications) {
       Write-Host "Starting `$(`$app.Path) with Windows `$(`$app.Version) compatibility..."
       Start-Process -FilePath ".\compat.exe" -ArgumentList "/e `"`$(`$app.Path)`" /v `$(`$app.Version)"
   }
"@ -ForegroundColor Gray
Write-Host ""

Write-Host "Note: This tool is compatible with Windows XP SP3 and later systems." -ForegroundColor Green
Write-Host "Requires .NET Framework 4.0 or later." -ForegroundColor Green
Write-Host ""
Write-Host "To create shortcuts, uncomment the Create-CompatShortcut lines above and run this script." -ForegroundColor Yellow
Write-Host "Press any key to continue..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")