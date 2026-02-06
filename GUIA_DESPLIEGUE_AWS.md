# 📒 Guía de Despliegue: C# + Docker + AWS ECR + Terraform

Esta guía detalla los comandos necesarios para subir tu aplicación a AWS utilizando la **Opción 2: Imágenes Docker**.

---

## 🛠️ Requisitos Previos
1. **AWS CLI instalado**: Para hablar con AWS desde tu consola.
2. **Docker Desktop abierto**: Necesario para construir la imagen.
3. **Terraform instalado**: Para crear la infraestructura.
4. **AWS configure**: Haber ejecutado este comando con tus Access Keys.

---

## 🚀 Paso 1: Crear el Almacén (Infraestructura Inicial)
Para poder subir una imagen, primero necesitamos que el almacén (ECR) exista en AWS.

1. Entra a la carpeta de terraform:
   ```powershell
   cd terraform
   ```
2. Inicializa terraform:
   ```powershell
   terraform init
   ```
3. Crea el repositorio en AWS:
   ```powershell
   terraform apply -target="aws_ecr_repository.api_repo"
   ```
   *¿Para qué sirve?*: El comando `-target` le dice a Terraform que **solo** cree el almacén de Docker y espere para lo demás.

---

## 🐳 Paso 2: Construir y Subir la Imagen Docker
Ahora que el almacén existe, vamos a enviarle nuestro código.

1. **Login en AWS ECR**:
   (Este comando te da permiso para subir imágenes)
   ```powershell
   docker login -u AWS -p $(aws ecr get-login-password --region us-east-1) 943881661686.dkr.ecr.us-east-1.amazonaws.com
   ```

2. **Construir la imagen**:
   (Ejecutar desde la raíz `Terraform1`)
   ```powershell
   docker build -t task-manager-repo .
   ```
   *¿Para qué sirve?*: Lee tu `Dockerfile` y empaqueta la app C#.

3. **Etiquetar la imagen**:
   ```powershell
   # Nota: Usamos 'taskmanager-repo' (sin guion medio) para que coincida con Terraform
   docker tag task-manager-repo:latest 943881661686.dkr.ecr.us-east-1.amazonaws.com/taskmanager-repo:latest
   ```
   *¿Para qué sirve?*: Le pone una "etiqueta de envío" para que Docker sepa a qué almacén exacto de AWS debe ir.

4. **Subir a la nube (Push)**:
   ```powershell
   docker push 943881661686.dkr.ecr.us-east-1.amazonaws.com/taskmanager-repo:latest
   ```
   *¿Para qué sirve?*: Sube los archivos de tu aplicación a los servidores de AWS.

---

## 🛰️ Paso 3: Despliegue Final con Terraform
Ahora que la imagen ya vive en AWS, terminamos de crear el servidor que la ejecutará.

1. Regresa a la carpeta terraform e instala todo:
   ```powershell
   cd terraform
   terraform apply
   ```
   *¿Para qué sirve?*: Terraform verá que la imagen ya está en ECR y creará el **App Runner** y los **Roles de Seguridad** necesarios.

---

## 🔍 Comandos de Verificación
- `terraform output`: Te mostrará la URL final de tu API en AWS.
- `docker images`: Lista las imágenes que tienes en tu PC.
- `aws ecr describe-repositories`: Lista los almacenes que tienes en la nube.

---
> [!TIP]
> **Tu ID de cuenta AWS**: 943881661686
> **Tu Región configurada**: us-east-1
