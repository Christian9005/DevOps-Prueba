variable "kube_config_path" {
  description = "Path to the kubeconfig file used by the Kubernetes provider."
  type        = string
  sensitive   = true
}

variable "environment" {
  description = "Deployment environment name."
  type        = string
}

variable "namespace" {
  description = "Kubernetes namespace where the application is deployed."
  type        = string
}

variable "image" {
  description = "Container image to deploy."
  type        = string
}

variable "container_registry_server" {
  description = "Container registry server used to pull the application image."
  type        = string
}

variable "container_registry_username" {
  description = "Username used by Kubernetes to pull the application image."
  type        = string
  sensitive   = true
}

variable "container_registry_password" {
  description = "Password used by Kubernetes to pull the application image."
  type        = string
  sensitive   = true
}

variable "host_name" {
  description = "Public hostname routed to the application ingress."
  type        = string
}

variable "api_key" {
  description = "API key required by the DevOps endpoint."
  type        = string
  sensitive   = true
}

variable "jwt_secret" {
  description = "Secret used to validate JWT signatures."
  type        = string
  sensitive   = true
}

variable "replicas" {
  description = "Initial number of application replicas."
  type        = number
  default     = 2
}

variable "min_replicas" {
  description = "Minimum replicas used by the horizontal pod autoscaler."
  type        = number
  default     = 2
}

variable "max_replicas" {
  description = "Maximum replicas used by the horizontal pod autoscaler."
  type        = number
  default     = 5
}
