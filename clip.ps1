$code = Get-Clipboard -Raw
if ([string]::IsNullOrWhiteSpace($code)) { Write-Host 'clipboard is empty'; exit 1 }
Write-Host '=== running from clipboard ===' -ForegroundColor Cyan
Write-Host curl.exe -X POST http://localhost:5080/api/v1/catalog/sync/ozon
Write-Host '==============================' -ForegroundColor Cyan
Invoke-Expression $code