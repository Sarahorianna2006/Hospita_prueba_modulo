# Hospital Management System – Prueba14

This project is an **ASP.NET Core MVC** application developed with **Entity Framework Core**, designed to manage patients, doctors and medical appointments in a hospital.  
The system allows you to register, edit, list and validate information, in addition to sending appointment confirmation emails using **SendGrid**.
---

## System Overview

The system is divided into three main modules:

### Patient Management
- Patient registration with personal data (name, document, age, telephone, email).
- Editing and validation of duplicates per document.
- Complete list of registered patients.

### Gestión de Médicos
- Registro de médicos con sus datos básicos (nombre, documento, especialidad, teléfono, correo).
- Edición y validación de duplicados.
- Filtro por especialidad en el listado.

### Medical Management
- Scheduling medical appointments assigning patient, doctor, date and time.
- Validations:
- A doctor cannot have two appointments at the same time.
- A patient cannot have two appointments at the same time.
- Change appointment status to **Attended** or **Cancelled**.
- Sending confirmation email to the patient (via SendGrid).
- History of email sending status (“sent” / “not sent”).

---

## Prerequisites

Before running the project, make sure you have the following installed:

### Software
- **.NET 8.0 SDK or higher**
- **MySQL Server or MariaDB**
- **JetBrains Rider** or **Visual Studio 2022 / VS Code**
- **SendGrid account** (for sending emails)

---

## Database Configuration

1. Create a MySQL database called `hospital`.
2. Open the `appsettings.json` file and check the connection:

```
"ConnectionStrings": {
  "db_conexion": "server=localhost; database=hospital; user=root; password=password;"
}
```
3. Run the migrations
```
dotnet ef database update
```

---

## Email Sending Configuration (SendGrid)

1. Create an account on SendGrid
2. Generate an API Key with “Full Access” permissions
3. In the appsettings.json file, configure the values:
```
"SendGrid": {
  "ApiKey": "TU_API_KEY_AQUI",
  "FromEmail": "tucorreo@ejemplo.com",
  "FromName": "Hospital Central"
}
```
**If the submission fails with an Unauthorized error, make sure your key is active and correctly copied without spaces.**
---

## Project Execution

1. Go to the project folder:
```
cd Prueba14
```
2. Restores dependencies:
```
dotnet restore
```
3. Run the application:
```
dotnet run
```
4. Open your browser and go to:
```
http://localhost:5080
```

---

## Project Structure
```
Prueba14/
│
├── Controllers/
│   ├── CitaController.cs
│   ├── PacienteController.cs
│   ├── MedicoController.cs
│
├── Models/
│   ├── Paciente.cs
│   ├── Medico.cs
│   ├── Cita.cs
│
├── Services/
│   └── EmailService.cs
│
├── Infrastructure/
│   └── AppDbContext.cs
│
├── Views/
│   ├── Cita/
│   ├── Paciente/
│   ├── Medico/
│
├── appsettings.json
├── Program.cs
└── README.md
```

---

## Technologies Used
- C# / ASP.NET Core MVC
- Entity Framework Core
- MySQL
- SendGrid API
- Razor Views
- LINQ
- Dependency Injection

---

## Diagrams

**Use case diagram**
![Diagrama Caso de Uso](./Prueba14/img/diagrama_uso.png)

**Class diagram**
![Diagrama Caso de Uso](./Prueba14/img/diagrama_clase.png)

---

**Screenshots or examples of views.**

![IMG example](./Prueba14/img/img_1.png)
![IMG example](./Prueba14/img/img_2.png)
![IMG example](./Prueba14/img/img_3.png)
![IMG example](./Prueba14/img/img_4.png)
![IMG example](./Prueba14/img/img_5.png)

---

## Coder Data
**Name**: Sarah Orianna Pérez Hernández
**Clan**: Hopper
**Email**: soperez@gmail.com
**Document**: PPT 2.901.129