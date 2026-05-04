from pathlib import Path
p = Path('src/AI.TaskProcessingPlatform.Infrastructure/bin/Debug/net10.0/AI.TaskProcessingPlatform.Infrastructure.dll')
print('MISSING' if not p.exists() else 'EXISTS')
data = p.read_bytes()
keys = [b'InitialMySql', b'AI.TaskProcessingPlatform.Infrastructure.Persistence.Migrations.InitialMySql', b'AppDbContextModelSnapshot', b'AI.TaskProcessingPlatform.Infrastructure.Persistence.Migrations.AppDbContextModelSnapshot']
print({k.decode(): k in data for k in keys})
