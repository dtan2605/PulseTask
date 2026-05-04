$folder = 'src/AI.TaskProcessingPlatform.Infrastructure/bin/Debug/net10.0'
$infrastructureDll = Join-Path $folder 'AI.TaskProcessingPlatform.Infrastructure.dll'
$efDll = Join-Path $folder 'Microsoft.EntityFrameworkCore.dll'
[System.Reflection.Assembly]::LoadFrom($efDll) | Out-Null
$asm = [System.Reflection.Assembly]::LoadFrom($infrastructureDll)
$migType = [Microsoft.EntityFrameworkCore.Migrations.Migration]
$types = $asm.GetTypes() | Where-Object { $_.IsSubclassOf($migType) }
if ($types.Count -eq 0) { Write-Output 'NO_MIGRATIONS' } else { $types | ForEach-Object { $_.FullName } }
