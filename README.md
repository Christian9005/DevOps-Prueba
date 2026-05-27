# DevOps Challenge

En este repositorio dejo la solucion del challenge DevOps. La idea fue construir algo funcional de punta a punta, pero tambien mostrar como lo organizaria para que sea mantenible: codigo separado, templates reutilizables, infraestructura versionada, secretos fuera del repo y despliegue automatizado para `dev` y `prod`.

## Resumen rapido

La solucion incluye:

- Microservicio REST en .NET con endpoint `/DevOps`.
- Seguridad con API Key y JWT unico por transaccion.
- Tests automatizados, cobertura y analisis estatico.
- Imagen Docker publicada en Azure Container Registry.
- Pipeline CI/CD en Azure DevOps.
- Despliegue en K3s usando Terraform.
- Ambientes `dev` y `prod`.
- Cloudflare Tunnel para exponer los endpoints publicos.
- Evidencias del pipeline, despliegue, ACR, Key Vault, K3s y Cloudflare.

## Estructura

```text
src/
  DevOps.Microservice/          Codigo del microservicio, Dockerfile, tests y pipeline principal
  devops-pipeline-templates/    Templates reutilizables de Azure DevOps
  devops-terraform-k3s/         Modulo Terraform para desplegar en K3s

postman/
  DevOps Challenge.postman_collection.json

docs/
  00-solucion.md
  evidence/
```

## Endpoints

Dev:

```text
https://dev-api.codemeshdynamics.me/healthz
https://dev-api.codemeshdynamics.me/DevOps
```

Prod:

```text
https://api.codemeshdynamics.me/healthz
https://api.codemeshdynamics.me/DevOps
```

## Como probar

El endpoint esperado por la prueba es:

```text
POST /DevOps
```

Con los headers:

```text
X-Parse-REST-API-Key
X-JWT-KWY
Content-Type: application/json
```

Ejemplo con cURL:

```powershell
$env:API_KEY = "2f5ae96c-b558-4c7b-a590-a501ae1c3f6c"
$env:JWT = "<jwt-unico-por-transaccion>"

curl.exe -X POST "https://dev-api.codemeshdynamics.me/DevOps" `
  -H "X-Parse-REST-API-Key: $env:API_KEY" `
  -H "X-JWT-KWY: $env:JWT" `
  -H "Content-Type: application/json" `
  -d '{ "message": "This is a test", "to": "Juan Perez", "from": "Rita Asturia", "timeToLifeSec": 45 }'
```

Respuesta esperada:

```json
{"message":"Hello Juan Perez your message will be sent"}
```

## JWT

El JWT se entrega aparte por seguridad. No lo subi al repositorio porque el repo es publico.

El token es unico por transaccion. Si se intenta reutilizar un JWT que ya fue aceptado, la API puede responder:

```text
409 JWT already used
```

## Documentacion y evidencias

El resumen de la solucion esta en:

```text
docs/00-solucion.md
```

Las capturas de soporte estan en:

```text
docs/evidence/
```

Incluyen evidencias del pipeline, deploy a prod, Terraform, SonarCloud, ACR, K3s, Cloudflare Tunnel y Key Vault.
