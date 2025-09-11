# Proyecto Productos & Categorías

Este proyecto es un **ABM de Productos con Categorías**.  
Está dividido en dos partes:

- **Backend**: .NET 8 con Entity Framework Core  
- **Frontend**: Angular 17 con Bootstrap

---

## Backend (.NET 8)

### Tecnologías usadas
- .NET 8  
- Entity Framework Core  
- SQL Server  

### Configuración
1. Crear la base de datos en SQL Server.  
2. Ejecutar las migraciones (`dotnet ef database update`).  
3. Revisar `appsettings.json` y cambiar la conexión a tu SQL Server.  
4. Correr el proyecto API (`dotnet run`).  

### Endpoints principales
- `GET /api/products` → lista productos  
- `GET /api/products/{id}` → trae un producto  
- `POST /api/products` → crea un producto  
- `PUT /api/products/{id}` → actualiza un producto  
- `DELETE /api/products/{id}` → borra un producto  
- `GET /api/categories` → lista categorias

---

## Frontend (Angular 17)

### Tecnologías usadas
- Angular 17  
- Bootstrap  
- HttpClient para consumir la API  

### Configuración
1. Instalar dependencias:  
   ```bash
   npm install
   ```
2. Levantar el proyecto:  
   ```bash
   ng serve -o
   ```

### Funcionalidades
- Listar productos  
- Crear/editar productos  
- Subir imágenes (se guarda la URL en la BD)  
- Asociar productos con categorías  

---

## Notas
- Acordarse de habilitar **CORS** en el backend para que el frontend pueda acceder.  
- El proyecto usa inyección de dependencias para servicios y repositorios.  
- Si al actualizar productos salta un error con categorías duplicadas, revisar que no se agreguen IDs repetidos en la lista.  
