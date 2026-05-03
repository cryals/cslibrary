@echo off
setlocal

set "SCRIPT_DIR=%~dp0"
set "PROJECT_DIR=%SCRIPT_DIR%..\.."
set "PROJECT_FILE=%PROJECT_DIR%\LibraryManager.csproj"

pushd "%PROJECT_DIR%"

echo Restoring dependencies...
dotnet restore "%PROJECT_FILE%"
if errorlevel 1 (
    popd
    exit /b 1
)

echo Building project...
dotnet build "%PROJECT_FILE%"
if errorlevel 1 (
    popd
    exit /b 1
)

popd
echo Build completed successfully.
endlocal
