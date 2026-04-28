@echo off
setlocal
set "ROOT=%~dp0.."
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
set "MSBUILD="
set "PUBLISH_DIR=%ROOT%\artifacts\publish\x64"

if exist "%VSWHERE%" (
  for /f "usebackq tokens=*" %%i in (`"%VSWHERE%" -latest -products * -requires Microsoft.Component.MSBuild -find MSBuild\Current\Bin\amd64\MSBuild.exe`) do set "MSBUILD=%%i"
)

if "%MSBUILD%"=="" set "MSBUILD=C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe"

if not exist "%MSBUILD%" (
  echo MSBuild was not found:
  echo %MSBUILD%
  exit /b 1
)

pushd "%ROOT%"
"%MSBUILD%" WinClick.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:RuntimeIdentifier=win-x64 /p:PublishDir="%PUBLISH_DIR%\\" /v:minimal
set "EXITCODE=%ERRORLEVEL%"
popd
exit /b %EXITCODE%
