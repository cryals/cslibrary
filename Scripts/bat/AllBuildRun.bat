@echo off
setlocal

set "SCRIPT_DIR=%~dp0"
set "BUILD_SCRIPT=%SCRIPT_DIR%buildAll.bat"
set "RUN_SCRIPT=%SCRIPT_DIR%runAll.bat"

call "%BUILD_SCRIPT%"
if errorlevel 1 (
    exit /b 1
)

call "%RUN_SCRIPT%"
exit /b %ERRORLEVEL%
