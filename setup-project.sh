#!/bin/bash

echo "Setting up DoConnect Q&A Platform..."
echo

echo "Installing Backend Dependencies..."
cd DoConnect/DoConnect
dotnet restore
if [ $? -ne 0 ]; then
    echo "Backend dependency installation failed!"
    exit 1
fi

echo
echo "Updating Database..."
dotnet ef database update
if [ $? -ne 0 ]; then
    echo "Database update failed!"
    exit 1
fi

echo
echo "Installing Frontend Dependencies..."
cd ../../FrontendDoConnect
npm install
if [ $? -ne 0 ]; then
    echo "Frontend dependency installation failed!"
    exit 1
fi

echo
echo "Installing SignalR package..."
npm install @microsoft/signalr
if [ $? -ne 0 ]; then
    echo "SignalR package installation failed!"
    exit 1
fi

echo
echo "Setup completed successfully!"
echo "You can now run the project using ./start-project.sh"
echo
