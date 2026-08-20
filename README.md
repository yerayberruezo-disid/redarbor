# Redarbor

## Local

1. Revisar la cadena de conexión en `src\Redarbor.Api\appsettings.Development.json`.
2. Ejecutar:

```powershell
dotnet restore
dotnet build
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run --project src\Redarbor.Api
```

Swagger:
`http://localhost:5192/swagger`

## Docker

1. Revisar `.env`.
2. Ejecutar:

```powershell
docker compose --env-file .env up --build -d
```

Swagger:
`http://localhost:8080/swagger`

## Probar la API

1. `POST /api/auth/token`
2. Body:

```json
{
  "username": "test",
  "password": "test"
}
```

3. Copiar `accessToken`.
4. En Swagger, pulsar `Authorize` y pegar solo el token, sin `Bearer`.
5. Probar:
   - `GET /api/redarbor`
   - `GET /api/redarbor/{id}`
   - `POST /api/redarbor`
   - `PUT /api/redarbor/{id}`
   - `DELETE /api/redarbor/{id}`
