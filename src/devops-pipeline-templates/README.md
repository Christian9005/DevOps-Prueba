# DevOps Pipeline Templates

Reusable Azure DevOps YAML templates for the DevOps microservice exercise.

## Templates

- `templates/dotnet-ci.yml`: restore, build, test, coverage, and static code formatting check.
- `templates/docker-build-push.yml`: build and push the API Docker image.
- `templates/terraform-k3s-deploy.yml`: read environment secrets from Azure Key Vault, prepare kubeconfig, and run Terraform against K3s.

## Expected Service Connections

- Azure Resource Manager service connection with read access to Key Vault.
- Docker registry service connection for the target container registry.

## Secret Convention

Create one Key Vault per environment or one shared vault with environment-prefixed secrets.

Recommended secret names:

- `dev-api-key`
- `dev-jwt-secret`
- `dev-kubeconfig-base64`
- `prod-api-key`
- `prod-jwt-secret`
- `prod-kubeconfig-base64`

The kubeconfig is stored as base64 to avoid multiline secret issues in pipeline variables.
