# 📌 Proyecto DGII ITBIS

Prueba técnica de un sistema para consultar contribuyentes, sus comprobantes fiscales y el ITBIS total.  
Arquitectura en **capas** con `.NET 8` + **Entity Framework Core (SQL Server)** y **frontend en React (Vite + Tailwind)**.

---

## 🚀 Requisitos

### Backend
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local)

### Frontend
- [Node.js 18+](https://nodejs.org/)
- [Yarn](https://yarnpkg.com/)

---

## ⚙️ Backend (.NET + EF Core + SQL Server)

1. Ir a la carpeta **API**:
   ```powershell
   cd DgiiItbis.Api
   ```

2. Revisar cadena de conexión en `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=DgiiItbisDb;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```
   ⚠️ Ajustar `Server=...` según tu instancia SQL Server.

3. Crear la base de datos y aplicar migraciones:
   ```powershell
   dotnet ef database update --project ../Dgiiltbis.Infrastructure --startup-project .
   ```

   (Esto crea las tablas y agrega **datos iniciales** con algunos contribuyentes activos/inactivos y comprobantes.)

4. Ejecutar la API:
   ```powershell
   dotnet run
   ```

5. Abrir en el navegador:
   - Swagger UI → [https://localhost:7159/swagger](https://localhost:7159/swagger)

---

## 💻 Frontend (React + Vite + Tailwind)

1. Ir a la carpeta del frontend:
   ```powershell
   cd frontend-dgii
   ```

2. Instalar dependencias:
   ```powershell
   yarn install
   ```

3. Ejecutar en modo desarrollo:
   ```powershell
   yarn dev
   ```

4. Abrir en el navegador:
   - [http://localhost:5173](http://localhost:5173)

---

## 🔗 Flujo de la App

- **Listado de contribuyentes** con badge de estatus (**Activo / Inactivo**).  
- **Filtro por estatus** (Todos, Activos, Inactivos).  
- Opción de **ver comprobantes** de un contribuyente → muestra:
  - RNC/Cédula
  - Total ITBIS calculado
  - Tabla con NCF, Monto e ITBIS.
