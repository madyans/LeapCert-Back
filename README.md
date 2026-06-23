# LeapCert-Back

## Ambiente local

Suba SQL Server e MinIO:

```bash
docker compose -f docker-compose.local.yml up -d
```

URLs e credenciais locais:

- SQL Server: `localhost,1433`
- Database: `leapcert_db`
- Usuario: `sa`
- Senha: `LeapCert@2026!`
- MinIO API: `http://localhost:9000`
- MinIO Console: `http://localhost:9001`
- MinIO usuario: `admin`
- MinIO senha: `Admin@123`
- Bucket: `leapcert`

Aplique as migrations:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update
```

Rode a API:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run
```
 
