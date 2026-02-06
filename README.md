# 📋 Task Manager - Guía del Proyecto

Este proyecto es una demostración de una API REST profesional en **C# (.NET 8/10)** utilizando **Clean Architecture** e infraestructura automatizada con **Terraform**.

## 🏗️ Estructura del Código

Cada línea de código ha sido comentada para facilitar su comprensión.

### 1. Backend (Carpeta `src/`)
- **TaskManager.Domain**: Contiene las entidades, enums e interfaces centrales. Es el corazón del negocio y no tiene dependencias externas.
- **TaskManager.Application**: Contiene la lógica de negocio (Servicios) y los objetos de transferencia de datos (DTOs).
- **TaskManager.Infrastructure**: Implementación del acceso a datos (actualmente en memoria para facilitar pruebas).
- **TaskManager.API**: Punto de entrada de la aplicación, controladores REST y configuración del sistema.

### 2. Infraestructura (Carpeta `terraform/`)
- `main.tf`: Define los recursos en Azure (App Service, Plan, etc).
- `variables.tf`: Parámetros configurables.
- `providers.tf`: Configuración del conector con Azure.

---

## 🚀 Cómo Ejecutar la API Localmente

1. Navega a la carpeta de la API:
   ```powershell
   cd src/TaskManager.API
   ```
2. Ejecuta la aplicación:
   ```powershell
   dotnet run
   ```
3. Abre tu navegador en: `http://localhost:5000/swagger` (o el puerto que te indique la consola) para ver la documentación interactiva.

---

## ☁️ Cómo Desplegar en Azure con Terraform

1. Asegúrate de tener **Azure CLI** instalado y haber iniciado sesión:
   ```powershell
   az login
   ```
2. Navega a la carpeta de terraform:
   ```powershell
   cd terraform
   ```
3. Inicializa Terraform:
   ```powershell
   terraform init
   ```
4. Revisa qué se va a crear:
   ```powershell
   terraform plan
   ```
5. Aplica los cambios:
   ```powershell
   terraform apply
   ```

---

## 📝 Ejemplo de Uso de la API

### Crear una Tarea (POST)
- **URL**: `/api/tasks`
- **Body**:
```json
{
  "title": "Aprender Terraform",
  "description": "Estudiar la sintaxis de HCL y módulos",
  "dueDate": "2024-12-31T23:59:59Z",
  "isHighPriority": true
}
```

### Listar Tareas (GET)
- **URL**: `/api/tasks`
