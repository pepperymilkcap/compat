@echo off
REM Windows Compatibility Tool - Example Shortcuts
REM This batch file demonstrates how to create shortcuts for common applications
REM Compatible with Windows XP SP3 and later

echo Creating example shortcuts for Windows Compatibility Tool...
echo.

REM Example 1: Chrome with Windows 11 compatibility
echo Example 1: Chrome with Windows 11 compatibility
echo compat.exe /e "C:\Program Files\Google\Chrome\Application\chrome.exe" /v 11
echo.

REM Example 2: Notepad with Windows 10 compatibility  
echo Example 2: Notepad with Windows 10 compatibility
echo compat.exe /e "C:\Windows\System32\notepad.exe" /v 10
echo.

REM Example 3: Legacy application with Windows 7 compatibility
echo Example 3: Legacy application with Windows 7 compatibility
echo compat.exe /e "C:\Program Files\LegacyApp\app.exe" /v 7
echo.

REM Example 4: Old application with Windows Vista compatibility
echo Example 4: Old application with Windows Vista compatibility
echo compat.exe /e "C:\Program Files\OldApp\oldapp.exe" /v vista
echo.

REM Example 5: Application with Windows 8 compatibility
echo Example 5: Application with Windows 8 compatibility
echo compat.exe /e "C:\Program Files\Win8App\app.exe" /v 8
echo.

echo To create shortcuts:
echo 1. Right-click on desktop and select "New" -> "Shortcut"
echo 2. Enter the full path to compat.exe with parameters as the target
echo 3. Name your shortcut appropriately
echo.

echo Example shortcut targets:
echo "C:\path\to\compat.exe" /e "C:\Program Files\Test\test.exe" /v 11
echo "C:\path\to\compat.exe" /e "C:\Program Files\OldApp\app.exe" /v 7
echo "C:\path\to\compat.exe" /e "C:\Windows\System32\notepad.exe" /v vista
echo.

echo This tool is compatible with Windows XP SP3 and later systems.
echo Requires .NET Framework 4.0 or later.
echo.

pause