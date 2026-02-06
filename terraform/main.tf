# =============================================================================
# MAIN.TF - Plano de Construcción Multi-Cloud (AWS + Azure)
# =============================================================================

# -----------------------------------------------------------------------------
# SECCIÓN 1: RECURSOS COMUNES
# -----------------------------------------------------------------------------
resource "random_string" "unique_id" {
  length  = 6
  special = false
  upper   = false
}

# -----------------------------------------------------------------------------
# SECCIÓN 2: INFRAESTRUCTURA AWS (ECR + App Runner)
# -----------------------------------------------------------------------------
resource "aws_ecr_repository" "api_repo" {
  name                 = "${var.project_name}-repo"
  image_tag_mutability = "MUTABLE"
  image_scanning_configuration {
    scan_on_push = true
  }
}

resource "aws_iam_role" "apprunner_service_role" {
  name = "AppRunnerECRAccessRole-${random_string.unique_id.result}"
  assume_role_policy = jsonencode({
    Version = "2012-10-17"
    Statement = [
      {
        Action    = "sts:AssumeRole"
        Effect    = "Allow"
        Principal = { Service = "build.apprunner.amazonaws.com" }
      },
      {
        Action    = "sts:AssumeRole"
        Effect    = "Allow"
        Principal = { Service = "tasks.apprunner.amazonaws.com" }
      }
    ]
  })
}

resource "aws_iam_role_policy_attachment" "ecr_readonly" {
  role       = aws_iam_role.apprunner_service_role.name
  policy_arn = "arn:aws:iam::aws:policy/AmazonEC2ContainerRegistryReadOnly"
}

resource "aws_apprunner_service" "aws_app" {
  service_name = "app-${var.project_name}-${var.environment}-${random_string.unique_id.result}"
  source_configuration {
    image_repository {
      image_identifier      = "${aws_ecr_repository.api_repo.repository_url}:latest"
      image_repository_type = "ECR"
      image_configuration { port = "8080" }
    }
    authentication_configuration {
      access_role_arn = aws_iam_role.apprunner_service_role.arn
    }
  }
}

# -----------------------------------------------------------------------------
# SECCIÓN 3: INFRAESTRUCTURA AZURE (ACR + Web App for Containers)
# -----------------------------------------------------------------------------

# 1. Grupo de Recursos (Contenedor lógico en Azure)
resource "azurerm_resource_group" "rg" {
  name     = var.resource_group_name
  location = var.location
}

# 2. Azure Container Registry (El "ECR" de Azure)
resource "azurerm_container_registry" "acr" {
  name                = "acrtaskmanager2026rp"
  resource_group_name = azurerm_resource_group.rg.name
  location            = azurerm_resource_group.rg.location
  sku                 = "Basic"
  admin_enabled       = true # Activamos usuario admin para login fácil con Docker
}

# 3. Service Plan (El cerebro/servidor que corre la web)
resource "azurerm_service_plan" "plan" {
  name                = "plan-${var.project_name}-${var.environment}"
  resource_group_name = azurerm_resource_group.rg.name
  location            = azurerm_resource_group.rg.location
  os_type             = "Linux"
  sku_name            = var.app_service_plan_sku
}

# 4. Web App for Containers
resource "azurerm_linux_web_app" "azure_app" {
  name                = "app-${var.project_name}-${var.environment}-${random_string.unique_id.result}"
  resource_group_name = azurerm_resource_group.rg.name
  location            = azurerm_service_plan.plan.location
  service_plan_id     = azurerm_service_plan.plan.id

  site_config {
    application_stack {
      docker_image     = "${azurerm_container_registry.acr.login_server}/taskmanager-repo"
      docker_image_tag = "latest"
    }
  }

  app_settings = {
    "WEBSITES_PORT"                   = "8080" # Indicamos a Azure que nuestra app escucha en el 8080
    "DOCKER_REGISTRY_SERVER_URL"      = "https://${azurerm_container_registry.acr.login_server}"
    "DOCKER_REGISTRY_SERVER_USERNAME" = azurerm_container_registry.acr.admin_username
    "DOCKER_REGISTRY_SERVER_PASSWORD" = azurerm_container_registry.acr.admin_password
  }
}
