@echo off
setlocal
set "ROOT=%~dp0.."
set "PUBLISH_DIR=%ROOT%\artifacts\publish\x64"
set "ZIP_PATH=%ROOT%\artifacts\WinClick-x64.zip"

call "%~dp0publish-release.cmd"
if errorlevel 1 exit /b %ERRORLEVEL%

powershell -NoProfile -ExecutionPolicy Bypass -Command "if (Test-Path '%ZIP_PATH%') { Remove-Item -LiteralPath '%ZIP_PATH%' -Force }; Compress-Archive -Path '%PUBLISH_DIR%\*' -DestinationPath '%ZIP_PATH%' -Force"
exit /b %ERRORLEVEL%
