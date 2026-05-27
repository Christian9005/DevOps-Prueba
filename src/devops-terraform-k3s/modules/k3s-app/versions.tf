terraform {
  required_version = ">= 1.6.0"

  backend "azurerm" {}

  required_providers {
    kubernetes = {
      source  = "hashicorp/kubernetes"
      version = "~> 2.30"
    }
  }
}

provider "kubernetes" {
  config_path = var.kube_config_path
}
