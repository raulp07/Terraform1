# =============================================================================
# VARIABLES.TF - El Diccionario de Configuración Multi-Cloud
# =============================================================================

# --- VARIABLES GENERALES ---
variable "environment" {
  description = "Ambiente de trabajo (dev, test, prod)."
  type        = string
  default     = "dev"
}

variable "project_name" {
  description = "Nombre base para identificar tus recursos."
  type        = string
  default     = "taskmanager"
}

# --- VARIABLES PARA AWS ---
variable "aws_region" {
  description = "Región de AWS (Ej: us-east-1)."
  type        = string
  default     = "us-east-1"
}

# --- VARIABLES PARA AZURE ---
variable "location" {
  description = "Región de Azure donde se desplegarán los recursos."
  type        = string
  default     = "East US"
}

variable "resource_group_name" {
  description = "Nombre del grupo de recursos en Azure."
  type        = string
}

variable "app_service_plan_sku" {
  description = "Tamaño del servidor en Azure (B1 es básico para contenedores)."
  type        = string
  default     = "B1"
}
