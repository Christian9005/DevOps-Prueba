output "namespace" {
  description = "Namespace where the application was deployed."
  value       = kubernetes_namespace_v1.app.metadata[0].name
}

output "service_name" {
  description = "Kubernetes service name."
  value       = kubernetes_service_v1.app.metadata[0].name
}

output "ingress_name" {
  description = "Kubernetes ingress name."
  value       = kubernetes_ingress_v1.app.metadata[0].name
}

output "ingress_host" {
  description = "Hostname exposed by the Kubernetes ingress."
  value       = var.host_name
}
