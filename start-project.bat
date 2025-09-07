@echo off
echo Starting DoConnect Q&A Platform...
echo.

echo Starting Backend API...
start "DoConnect Backend" cmd /k "cd DoConnect\DoConnect && dotnet run"

echo Waiting for backend to start...
timeout /t 5 /nobreak > nul

echo Starting Frontend...
start "DoConnect Frontend" cmd /k "cd FrontendDoConnect && npm start"

echo.
echo Both services are starting...
echo Backend will be available at: https://localhost:5122
echo Frontend will be available at: http://localhost:4200
echo.
echo Press any key to exit...
pause > nul
