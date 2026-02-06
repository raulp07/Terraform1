# =============================================================================
# OUTPUTS.TF - Enlaces de Acceso Multi-Cloud
# =============================================================================

# --- URL DE AWS ---
output "aws_url" {
  description = "URL de la aplicación en AWS App Runner."
  value       = "https://${aws_apprunner_service.aws_app.service_url}"
}

# --- URL DE AZURE ---
output "azure_url" {
  description = "URL de la aplicación en Azure Web App."
  value       = "https://${azurerm_linux_web_app.azure_app.default_hostname}"
}

# --- DATOS DE LOGIN PARA AZURE ACR ---
output "azure_acr_login_server" {
  value = azurerm_container_registry.acr.login_server
}

output "azure_acr_username" {
  value = azurerm_container_registry.acr.admin_username
}

output "azure_acr_password" {
  value     = azurerm_container_registry.acr.admin_password
  sensitive = true
}
