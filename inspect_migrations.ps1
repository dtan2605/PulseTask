$path = 'src/AI.TaskProcessingPlatform.Infrastructure/bin/Debug/net10.0/AI.TaskProcessingPlatform.Infrastructure.dll'
$asm = [Reflection.Assembly]::LoadFrom($path)
$migrationType = [Microsoft.EntityFrameworkCore.Migrations.Migration]
$types = $asm.GetTypes() | Where-Object { $_.IsSubclassOf($migrationType) }
if ($types.Count -eq 0) {
    Write-Output 'NO_MIGRATIONS'
} else {
    $types | ForEach-Object { $_.FullName }
}
