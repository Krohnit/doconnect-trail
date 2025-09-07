#!/bin/bash

echo "Starting DoConnect Q&A Platform..."
echo

echo "Starting Backend API..."
cd DoConnect/DoConnect
dotnet run &
BACKEND_PID=$!

echo "Waiting for backend to start..."
sleep 5

echo "Starting Frontend..."
cd ../../FrontendDoConnect
npm start &
FRONTEND_PID=$!

echo
echo "Both services are starting..."
echo "Backend will be available at: https://localhost:5122"
echo "Frontend will be available at: http://localhost:4200"
echo
echo "Press Ctrl+C to stop both services"

# Function to cleanup processes on exit
cleanup() {
    echo "Stopping services..."
    kill $BACKEND_PID 2>/dev/null
    kill $FRONTEND_PID 2>/dev/null
    exit
}

# Set trap to cleanup on script exit
trap cleanup SIGINT SIGTERM

# Wait for user to stop
wait
