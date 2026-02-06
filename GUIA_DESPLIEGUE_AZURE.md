# 📒 Guía de Despliegue: C# + Docker + AZURE (ACR + Web App)

Esta guía detalla los comandos necesarios para desplegar tu aplicación en **Azure** usando una arquitectura de contenedores.

---

## 🛠️ Requisitos Previos
1. **Azure CLI instalado**: Ejecuta `az --version` para comprobarlo.
2. **Docker Desktop abierto**.
3. **Terraform instalado**.

---

## � Paso 0: Autenticación en Azure

### Login con MFA (Autenticación Multi-Factor)
Si tu cuenta tiene MFA habilitado, usa el método de código de dispositivo:
```powershell
az login --use-device-code
```
Esto te dará un código y un enlace. Abre el enlace en tu navegador, ingresa el código, y completa la autenticación.

### Verificar suscripción activa
```powershell
az account show
```

### Seleccionar suscripción (si tienes varias)
```powershell
az account set --subscription "ca8743d3-c391-48f0-bcfe-38500f026a3e"
```

---

## 📦 Paso 1: Registrar Proveedores de Recursos

Azure requiere que actives ciertos servicios antes de usarlos. Ejecuta estos comandos:

```powershell
# Activar servicio de Container Registry
az provider register --namespace Microsoft.ContainerRegistry

# Activar servicio de Web Apps
az provider register --namespace Microsoft.Web

# Verificar estado (debe decir "Registered")
az provider show --namespace Microsoft.ContainerRegistry --query "registrationState"
az provider show --namespace Microsoft.Web --query "registrationState"
```

> ⚠️ **Nota:** Si estos comandos fallan por problemas de conexión, puedes activar los proveedores desde el Portal de Azure:
> 1. Ve a tu Suscripción → Proveedores de recursos
> 2. Busca `Microsoft.ContainerRegistry` y `Microsoft.Web`
> 3. Haz clic en "Registrar"

---

## 🚀 Paso 2: Crear la Infraestructura con Terraform

### Inicializar Terraform
```powershell
cd terraform
terraform init
```

### Crear recursos (Resource Group + ACR)
```powershell
terraform apply -target="azurerm_resource_group.rg" -target="azurerm_container_registry.acr"
```
*Escribe `yes` cuando te lo pida.*

---

## � Paso 2.1: Importar Recursos Creados Manualmente (Si Aplica)

Si creaste recursos desde el Portal de Azure debido a errores de conexión, impórtalos a Terraform:

### Importar Container Registry
```powershell
terraform import azurerm_container_registry.acr /subscriptions/ca8743d3-c391-48f0-bcfe-38500f026a3e/resourceGroups/mi-proyecto-csharp-produccion/providers/Microsoft.ContainerRegistry/registries/acrtaskmanager2026rp
```

### Importar App Service Plan
```powershell
terraform import azurerm_service_plan.plan /subscriptions/ca8743d3-c391-48f0-bcfe-38500f026a3e/resourceGroups/mi-proyecto-csharp-produccion/providers/Microsoft.Web/serverFarms/ASP-miproyectocsharpproduccion-8d67
```

### Importar Web App
```powershell
terraform import azurerm_linux_web_app.azure_app /subscriptions/ca8743d3-c391-48f0-bcfe-38500f026a3e/resourceGroups/mi-proyecto-csharp-produccion/providers/Microsoft.Web/sites/plan-taskmanager-produccion2026
```

---

## 🐳 Paso 3: Subir la Imagen Docker a Azure Container Registry (ACR)

### Obtener credenciales de ACR
```powershell
terraform output azure_acr_login_server
terraform output azure_acr_username
terraform output azure_acr_password
```

### Login en ACR con Docker
```powershell
docker login <TU_ACR_LOGIN_SERVER> -u <USUARIO> -p <PASSWORD>
```

Ejemplo con valores reales:
```powershell
docker login acrtaskmanager2026rp.azurecr.io -u acrtaskmanager2026rp -p <TU_PASSWORD>
```

### Construir la imagen Docker
```powershell
cd ..
docker build -t taskmanager-api:latest -f src/TaskManager.API/Dockerfile .
```

### Etiquetar la imagen para Azure
```powershell
docker tag taskmanager-api:latest acrtaskmanager2026rp.azurecr.io/taskmanager-api:latest
```

### Subir la imagen a ACR
```powershell
docker push acrtaskmanager2026rp.azurecr.io/taskmanager-api:latest
```

---

## 🛰️ Paso 4: Despliegue Final

### Aplicar toda la configuración de Terraform
```powershell
cd terraform
terraform apply
```

### Ver la URL de tu aplicación
```powershell
terraform output azure_url
```

Abre la URL en tu navegador y verás tu API de Swagger funcionando en Azure.

---

## 🔧 Solución de Problemas Comunes

### Error: "Connection reset" o "context deadline exceeded"
Este error indica problemas de red entre tu PC y Azure. Soluciones:
1. Desactiva temporalmente tu antivirus/firewall
2. Desconecta cualquier VPN
3. Usa el Azure Cloud Shell en [shell.azure.com](https://shell.azure.com)
4. Crea los recursos desde el Portal de Azure y luego impórtalos

### Error: "MissingSubscriptionRegistration"
El servicio no está activado en tu suscripción:
```powershell
az provider register --namespace <NOMBRE_DEL_SERVICIO>
```

### Error: "Quota exceeded"
Tu suscripción no tiene cuota suficiente. Prueba:
1. Cambiar a otra región (ej: `West US`, `Central US`)
2. Usar un SKU diferente (ej: F1 en lugar de B1)
3. Solicitar aumento de cuota en el Portal de Azure

---

## 📊 Recursos Creados

| Recurso | Nombre | Tipo |
|---------|--------|------|
| Resource Group | `mi-proyecto-csharp-produccion` | Contenedor de recursos |
| Container Registry | `acrtaskmanager2026rp` | Almacén de imágenes Docker |
| App Service Plan | `ASP-miproyectocsharpproduccion-8d67` | Plan de hosting |
| Web App | `plan-taskmanager-produccion2026` | Aplicación web |

---

## 💡 Diferencias Clave con AWS
- **AWS** usa `App Runner` (Serverless).
- **Azure** usa `Web App for Containers` (App Service).
- En Azure, configuramos `WEBSITES_PORT = 8080` para detectar tu API de .NET.

---

## 🗑️ Limpiar Recursos (Evitar Cargos)

Para eliminar todos los recursos y no generar costos:
```powershell
terraform destroy
```

> [!TIP]
> También puedes eliminar el Resource Group completo desde el Portal de Azure, lo cual borra todos los recursos dentro de él.
