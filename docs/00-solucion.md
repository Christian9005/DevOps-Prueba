# Como resolvi la prueba

Este documento resume la solucion de forma directa. La idea fue cubrir el endpoint pedido, pero tambien dejar una base DevOps mantenible: pipeline, contenedores, Terraform, K3s, secretos y dos ambientes.

## Diagrama de infraestructura

```mermaid
flowchart LR
    User[Cliente / Evaluador] --> CF[Cloudflare DNS + Tunnel]
    CF --> VM[VM Linux Mint 192.168.68.60]
    VM --> Traefik[Traefik Ingress K3s]
    Traefik --> DevIngress[Ingress dev-api]
    Traefik --> ProdIngress[Ingress api]
    DevIngress --> DevSvc[Service devops-dev]
    ProdIngress --> ProdSvc[Service devops-prod]
    DevSvc --> DevPods[2 Pods dev]
    ProdSvc --> ProdPods[2 Pods prod]

    ADO[Azure DevOps Pipeline] --> ACR[Azure Container Registry]
    ADO --> TF[Terraform]
    TF --> K3s[K3s Cluster]
    TF --> State[Azure Storage tfstate]
    ADO --> KV[Azure Key Vault]
    K3s --> ACR
```

## Flujo del pipeline

```mermaid
flowchart TD
    Commit[Commit / Merge] --> CI[CI: restore, build, tests, coverage, static analysis]
    CI --> Docker[Build and push Docker image]
    Docker --> ACR[ACR: tag BuildId + latest]
    ACR --> Decision{Ambiente}
    Decision -->|Manual deployEnvironment=dev| Dev[Terraform deploy dev]
    Decision -->|Merge a master| Prod[Terraform deploy prod]
    Dev --> K3sDev[K3s namespace devops-dev]
    Prod --> K3sProd[K3s namespace devops-prod]
```

## Lo que se implemento

### Microservicio

- Endpoint `/DevOps`.
- Solo acepta `POST`.
- Responde `Hello {to} your message will be sent`.
- Otros metodos devuelven `ERROR`.
- API Key por header `X-Parse-REST-API-Key`.
- JWT por header `X-JWT-KWY`.
- JWT firmado con HS256.
- Validacion de `exp` y `jti`.
- Proteccion anti-replay para que el JWT sea unico por transaccion.

### Pipeline

- Restore de dependencias.
- Build.
- Tests automatizados.
- Cobertura.
- Analisis estatico con `dotnet format`.
- Analisis de calidad con SonarCloud.
- Build y push de imagen Docker a ACR.
- Deploy con Terraform.
- Deploy manual a `dev`.
- Deploy automatico a `prod` desde `master`.
- Soporte para desplegar una version especifica con `releaseTag`.

### Infraestructura

- Dockerfile para containerizar el microservicio.
- Azure Container Registry para almacenar imagenes.
- Terraform versionado en repo separado.
- Templates de Azure DevOps versionados en repo separado.
- K3s como cluster Kubernetes.
- Traefik como Ingress Controller.
- Cloudflare Tunnel para exponer el servicio sin abrir puertos publicos en el router.
- Azure Key Vault para secretos.
- Azure Storage para estado remoto de Terraform.

### Kubernetes

- Namespace separado por ambiente.
- Deployment con 2 replicas.
- Service interno.
- Ingress por hostname.
- Secret de aplicacion.
- Secret para pull desde ACR.
- HPA para escalabilidad dinamica.
- Readiness probe.
- Liveness probe.

## Ambientes

| Ambiente | URL | Namespace |
| --- | --- | --- |
| dev | `dev-api.codemeshdynamics.me` | `devops-dev` |
| prod | `api.codemeshdynamics.me` | `devops-prod` |

## Observabilidad actual

La parte de observabilidad quedo basica pero funcional:

- `/healthz` para validar disponibilidad.
- Probes de Kubernetes.
- Logs con `kubectl logs`.
- Eventos con `kubectl get events`.
- Logs del pipeline.
- Estado del tunnel en Cloudflare.
- Evidencias de ejecucion en `docs/evidence`.

Como siguiente mejora agregaria Prometheus + Grafana para metricas y Loki + Promtail para logs centralizados.
