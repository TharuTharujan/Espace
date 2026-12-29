# E-Space Management System

A desktop-based **E-Space Management System** developed using C# Windows Forms (WinForms) and Microsoft SQL Server. The application provides a graphical user interface for managing the system's operations, with SQL Server handling persistent data storage.

This repository contains the application source code and SQL database script, allowing other developers to set up, configure, and run the project on their own Windows computers using Visual Studio.

---

## Table of Contents

- [Project Overview](#project-overview)
- [Technologies Used](#technologies-used)
- [Prerequisites](#prerequisites)
- [Installation and Setup](#installation-and-setup)
- [Database Configuration](#database-configuration)
- [Application Configuration](#application-configuration)
- [Running the Application](#running-the-application)
- [Troubleshooting](#troubleshooting)
- [Important Notes](#important-notes)

---

## Project Overview

E-Space Management System is a Windows desktop application built with C# and Windows Forms.

The application follows a database-connected architecture where the frontend is developed using Windows Forms, while Microsoft SQL Server manages the application's data.

The project is designed to run locally on a Windows computer with a properly configured SQL Server database.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| Windows Forms (WinForms) | Desktop user interface |
| Visual Studio | Development environment |
| Microsoft SQL Server | Relational database management |
| SQL | Database queries and operations |

## Prerequisites

Before installing the application, ensure that the following software is installed on your computer.

### 1. Operating System

- Windows 10 or Windows 11.

### 2. Visual Studio

Install Visual Studio with the required .NET desktop development workload.

Download: https://visualstudio.microsoft.com/

During installation, select:

- **.NET desktop development**

Make sure the .NET version or targeting pack required by the project is installed.

### 3. Microsoft SQL Server

Install one of the supported SQL Server editions:

- SQL Server Express
- SQL Server Developer

Download: https://www.microsoft.com/en-us/sql-server/sql-server-downloads

### 4. SQL Server Management Studio (SSMS)

SSMS is used to connect to SQL Server, execute SQL scripts, and manage the database.

Download: https://learn.microsoft.com/en-us/ssms/install/install

---

## Installation and Setup

Follow these steps to configure and run the application on your local computer.

### Step 1: Clone the Repository

Open Command Prompt, PowerShell, or the Visual Studio terminal.

Run:

```bash
git clone https://github.com/TharuTharujan/Espace.git
```

Navigate into the downloaded project:

```bash
cd Espace
```

Alternatively, download the repository as a ZIP file from GitHub and extract it.

### Step 2: Open the Project in Visual Studio

1. Open Visual Studio.
2. Select **Open a project or solution**.
3. Navigate to the downloaded project folder.
4. Locate the `.sln` solution file.
5. Open it.

If there is no `.sln` file, open the `.csproj` project file instead.

Wait until Visual Studio finishes loading the project and restoring the required dependencies.

### Step 3: Set Up SQL Server

1. Open SQL Server Management Studio (SSMS).
2. Connect to your local SQL Server instance.
3. Open the `Database/Database.sql` script from the downloaded repository.
4. Review the script to confirm that it creates the required database and objects.
5. Execute the script using the **Execute** button or press `F5`.

The SQL script should create the database, tables, relationships, and included sample records, depending on what was exported.

Verify that the database appears under the Databases section in SSMS.

**Important:** If the script does not create the database itself, create the database manually using the name expected by the application before executing the remaining SQL statements.

---

## Database Configuration

The application must connect to the SQL Server instance installed on your computer.

Because SQL Server instance names differ between computers, you must configure the connection string according to your local environment.

### Step 1: Find Your SQL Server Instance Name

Open SSMS and check the server name displayed in the Connect to Server window.

Common examples:

| SQL Server Installation | Example Server Name |
|---|---|
| Default SQL Server instance | `localhost` |
| SQL Server Express | `.\SQLEXPRESS` |
| LocalDB | `(localdb)\MSSQLLocalDB` |

Use the instance that actually exists on your computer.

### Step 2: Configure the Connection String

Find the connection string in the application configuration file or the relevant C# source file.

For example, if the application uses Windows Authentication:

```csharp
string connectionString =
    @"Data Source=.\SQLEXPRESS;
      Initial Catalog=YOUR_DATABASE_NAME;
      Integrated Security=True;
      TrustServerCertificate=True;";
```

Replace:

- `.\SQLEXPRESS` with your actual SQL Server instance name.
- `YOUR_DATABASE_NAME` with the database name created by the SQL script.

If your application uses SQL Server Authentication, configure the username and password accordingly. Never commit real database credentials to GitHub.

**Note:** Use the connection string format compatible with the existing database connectivity code. Do not replace the application's existing connection logic without checking how it is implemented.

---

## Running the Application

Once the database and connection string are configured:

1. Open the project in Visual Studio.
2. Ensure that the correct project is selected as the startup project.
3. Build the solution using:

   `Build → Build Solution`

4. Resolve any missing dependency or build errors.
5. Run the application by pressing:

   `F5`

   Or select **Start** from the Visual Studio toolbar.

The E-Space Management System login window should appear.

You can now interact with the application using the configured local database.

---

## Troubleshooting

### 1. Cannot Connect to SQL Server

**Possible causes:**
- SQL Server service is not running.
- Incorrect server or instance name.
- SQL Server authentication configuration is incorrect.

**Solutions:**
- Open SQL Server Configuration Manager or Windows Services.
- Ensure that the SQL Server service is running.
- Verify the server name in SSMS.
- Check the application's connection string.

### 2. Database Does Not Exist

**Possible causes:**
- The SQL script has not been executed.
- The database name in the connection string does not match the created database.

**Solutions:**
- Open SSMS.
- Execute the provided `Database.sql` script.
- Verify the database name.
- Update the connection string if necessary.

### 3. Build Errors in Visual Studio

**Possible causes:**
- Required .NET framework or SDK is missing.
- NuGet packages are not restored.
- Project dependencies are unavailable.

**Solutions:**
- Install the required .NET development components.
- Right-click the solution and select Restore NuGet Packages.
- Rebuild the solution.

### 4. Login Is Not Working

**Possible causes:**
- Incorrect login credentials.
- Sample records were not imported.
- Application database connection is incorrect.

**Solutions:**
- Verify the database records in SSMS.
- Check whether the login-related tables contain the required data.
- Ensure that the application is connected to the correct database.

---

## Important Notes

- This project is intended to run locally on a Windows computer.
- Each developer must install and configure their own SQL Server instance.
- The database script is provided to recreate the database structure and any included sample data.
- Database files such as `.mdf` and `.ldf` are not required if the SQL script successfully recreates the database.
- Do not upload passwords, private credentials, or sensitive production data to GitHub.
- The application may require additional configuration depending on the local development environment.


**Developed with C# Windows Forms and Microsoft SQL Server.**

