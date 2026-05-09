# Starts SchoolAPI first, then SchoolWebAppClient
Write-Host "Starting SchoolAPI on http://localhost:5164 ..." -ForegroundColor Cyan
Start-Process -FilePath "dotnet" -ArgumentList "run","--project","SchoolAPI/SchoolAPI.csproj","--launch-profile","http" -WorkingDirectory $PSScriptRoot

Write-Host "Waiting 4 seconds for the API to initialize..." -ForegroundColor Yellow
Start-Sleep -Seconds 4

Write-Host "Starting SchoolWebAppClient on http://localhost:5162 ..." -ForegroundColor Cyan
Start-Process -FilePath "dotnet" -ArgumentList "run","--project","SchoolWebAppClient/SchoolWebAppClient.csproj","--launch-profile","http" -WorkingDirectory $PSScriptRoot

Write-Host "Waiting 4 seconds for the MVC app to initialize..." -ForegroundColor Yellow
Start-Sleep -Seconds 4

Write-Host "Opening browser..." -ForegroundColor Green
Start-Process "http://localhost:5162"
