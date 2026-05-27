# Evidencias

Esta carpeta contiene capturas de soporte para la revision del challenge.

## Capturas incluidas

| Archivo | Evidencia |
| --- | --- |
| `01-cloudflare-tunnel-routes.png` | Cloudflare Tunnel `k3s-linuxmint` con rutas publicas `dev-api` y `api` apuntando a `http://localhost:80`. |
| `02-pipeline-master-prod-success.png` | Pipeline ejecutado desde `master`, con CI, build/push de imagen y deploy prod exitoso. |
| `03-terraform-plan-prod.png` | `Terraform plan` en prod usando state remoto y mostrando recursos a crear/actualizar. |
| `04-sonarcloud-quality-coverage.png` | Analisis de calidad en SonarCloud, con quality gate aprobado y cobertura reportada. |
| `05-acr-image-tags.png` | Imagen publicada en Azure Container Registry con tag de build y `latest`. |
| `06-terraform-apply-prod.png` | `Terraform apply` exitoso en prod creando recursos Kubernetes. |
| `07-k3s-dev-prod-resources.png` | Recursos en K3s para `devops-dev` y `devops-prod`: pods, services, ingress y HPA. |
| `08-keyvault-secret-list.png` | Secretos configurados en Azure Key Vault para dev y prod, sin mostrar valores. |


## Comandos usados para validar K3s

```powershell
kubectl get pods,svc,ingress,hpa -n devops-dev
kubectl get pods,svc,ingress,hpa -n devops-prod
```
