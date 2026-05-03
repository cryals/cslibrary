@echo off
setlocal

set "SCRIPT_DIR=%~dp0"
set "PROJECT_DIR=%SCRIPT_DIR%..\.."
set "PROJECT_FILE=%PROJECT_DIR%\LibraryManager.csproj"

pushd "%PROJECT_DIR%"

dotnet run --project "%PROJECT_FILE%"
set "EXIT_CODE=%ERRORLEVEL%"

popd
endlocal & exit /b %EXIT_CODE%
