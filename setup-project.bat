@echo off
echo Setting up DoConnect Q&A Platform...
echo.

echo Installing Backend Dependencies...
cd DoConnect\DoConnect
dotnet restore
if %errorlevel% neq 0 (
    echo Backend dependency installation failed!
    pause
    exit /b 1
)

echo.
echo Updating Database...
dotnet ef database update
if %errorlevel% neq 0 (
    echo Database update failed!
    pause
    exit /b 1
)

echo.
echo Installing Frontend Dependencies...
cd ..\..\FrontendDoConnect
npm install
if %errorlevel% neq 0 (
    echo Frontend dependency installation failed!
    pause
    exit /b 1
)

echo.
echo Installing SignalR package...
npm install @microsoft/signalr
if %errorlevel% neq 0 (
    echo SignalR package installation failed!
    pause
    exit /b 1
)

echo.
echo Setup completed successfully!
echo You can now run the project using start-project.bat
echo.
pause
