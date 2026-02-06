# =============================================================================
# PROVIDERS.TF - Configuración de Nubes (Multi-Cloud)
# =============================================================================

terraform {
  required_version = ">= 1.0.0"

  required_providers {
    # Proveedor de AWS (Activo)
    aws = {
      source  = "hashicorp/aws"
      version = "~> 5.0"
    }

    # Proveedor de Azure (¡Activado de nuevo!)
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 3.0"
    }

    random = {
      source  = "hashicorp/random"
      version = "~> 3.0"
    }
  }
}

# Configuración del proveedor de AWS
provider "aws" {
  region = var.aws_region
}

# Configuración del proveedor de Azure
provider "azurerm" {
  features {} # Requerido por Azure para activar funciones básicas
  skip_provider_registration = true
}
