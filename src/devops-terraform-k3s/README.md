# devops-terraform-k3s

Terraform modules used to deploy DevOps workloads to K3s.

## Modules

- `modules/k3s-app`: Deploys the DevOps microservice namespace, Kubernetes secret, deployment, service, ingress, and HPA.

Secrets are expected to come from the pipeline or Azure Key Vault. Do not commit `.tfvars`, kubeconfig files, Terraform state, or downloaded provider folders.
