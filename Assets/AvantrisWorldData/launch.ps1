<#
.SYNOPSIS
    Legends of Avantris: Information Hub & Web Explorer Launcher
.DESCRIPTION
    Launches a local HTTP server and opens the website in the default browser.
    Leverages Python if available, or native PowerShell .NET HttpListener as a zero-dependency fallback.
#>

param(
    [int]$Port = 8000
)

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptDir

Write-Host "========================================================" -ForegroundColor Cyan
Write-Host "       LEGENDS OF AVANTRIS: INFORMATION HUB LAUNCHER    " -ForegroundColor Yellow
Write-Host "========================================================" -ForegroundColor Cyan
Write-Host ""

# 1. Try Python if available
$pythonCmd = Get-Command python -ErrorAction SilentlyContinue
if ($pythonCmd) {
    Write-Host "Python detected. Starting local HTTP server on port $Port..." -ForegroundColor Green
    Start-Process -FilePath "python" -ArgumentList "-m http.server $Port" -WindowStyle Hidden
    Start-Sleep -Milliseconds 800
    Write-Host "Launching http://localhost:$Port/index.html in default browser..." -ForegroundColor Cyan
    Start-Process "http://localhost:$Port/index.html"
    Write-Host "Done! Enjoy exploring Avantris." -ForegroundColor Green
    Start-Sleep -Seconds 2
    exit 0
}

# 2. Try Node / npx if available
$npxCmd = Get-Command npx -ErrorAction SilentlyContinue
if ($npxCmd) {
    Write-Host "Node.js / npx detected. Starting server on port $Port..." -ForegroundColor Green
    Start-Process -FilePath "npx" -ArgumentList "-y serve -p $Port" -WindowStyle Hidden
    Start-Sleep -Milliseconds 1200
    Start-Process "http://localhost:$Port/index.html"
    Start-Sleep -Seconds 2
    exit 0
}

# 3. Native PowerShell .NET HttpListener Fallback (Zero external tools required)
Write-Host "No Python/Node detected. Starting native PowerShell HTTP server on port $Port..." -ForegroundColor Yellow
$listener = New-Object System.Net.HttpListener
$listener.Prefixes.Add("http://localhost:$Port/")

try {
    $listener.Start()
} catch {
    Write-Host "Could not bind to port $Port. Launching index.html directly..." -ForegroundColor Red
    Start-Process "index.html"
    exit 0
}

Write-Host "Server running at http://localhost:$Port/" -ForegroundColor Green
Write-Host "Launching web browser..." -ForegroundColor Cyan
Start-Process "http://localhost:$Port/index.html"
Write-Host "Serving files. Press Ctrl+C in this console to stop the server." -ForegroundColor Gray

$mimeTypes = @{
    ".html" = "text/html"
    ".css"  = "text/css"
    ".js"   = "application/javascript"
    ".json" = "application/json"
    ".png"  = "image/png"
    ".jpg"  = "image/jpeg"
    ".webp" = "image/webp"
    ".ico"  = "image/x-icon"
}

while ($listener.IsListening) {
    try {
        $context = $listener.GetContext()
        $request = $context.Request
        $response = $context.Response

        $urlPath = $request.Url.LocalPath.TrimStart('/')
        if ([string]::IsNullOrWhiteSpace($urlPath)) { $urlPath = "index.html" }

        $filePath = Join-Path $scriptDir $urlPath

        if (Test-Path $filePath -PathType Leaf) {
            $ext = [System.IO.Path]::GetExtension($filePath).ToLower()
            $contentType = if ($mimeTypes.ContainsKey($ext)) { $mimeTypes[$ext] } else { "application/octet-stream" }
            $response.ContentType = $contentType

            $bytes = [System.IO.File]::ReadAllBytes($filePath)
            $response.ContentLength64 = $bytes.Length
            $response.OutputStream.Write($bytes, 0, $bytes.Length)
        } else {
            $response.StatusCode = 404
            $msg = [System.Text.Encoding]::UTF8.GetBytes("404 Not Found")
            $response.OutputStream.Write($msg, 0, $msg.Length)
        }
        $response.Close()
    } catch {
        # Handle termination or aborted requests gracefully
        break
    }
}
