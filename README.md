# Azure Storage Management MVC

An **ASP.NET Core MVC** application demonstrating the integration of **Microsoft Azure Storage services** using the **Azure SDK for .NET**.

The project is being developed step by step to implement different Azure Storage services. Currently, the **Azure Blob Storage Container management** functionality has been implemented.

## Current Progress

| Azure Storage Service          | Status      |
| ------------------------------ | ----------- |
| Blob Storage - Container       | ✅ Completed |
| Blob Storage - File Operations | 🔄 Planned  |
| Queue Storage                  | 🔄 Planned  |
| Table Storage                  | 🔄 Planned  |
| Azure File Share               | 🔄 Planned  |

## Implemented Features

### Azure Blob Storage - Container

Currently, the project supports Blob Container management.

* Create Blob Container
* List Blob Containers
* Delete Blob Container
* Connect ASP.NET Core MVC application with Azure Storage Account
* Use Azure Blob Storage SDK

More Blob Storage functionality will be added in future development.

## Tech Stack

* **C#**
* **ASP.NET Core MVC**
* **.NET**
* **Azure Blob Storage**
* **Azure Storage SDK for .NET**
* **Razor Views**
* **Dependency Injection**

## Project Structure

```text
AzureIntegrationApp/
│
├── Controllers/
│   └── BlobController.cs
│
├── Models/
│   └── ...
│
├── Views/
│   └── Blob/
│       └── ...
│
├── wwwroot/
│
├── Program.cs
├── appsettings.json
└── AzureIntegrationApp.csproj
```

## Azure Blob Storage

Azure Blob Storage is Microsoft's object storage solution for the cloud. It is designed to store large amounts of unstructured data such as:

* Documents
* Images
* Videos
* Backups
* Logs
* Application files

This project currently focuses on **Blob Container management**.

### Container Workflow

```text
ASP.NET Core MVC Application
            │
            ▼
     BlobController
            │
            ▼
     Azure BlobServiceClient
            │
            ▼
      Azure Storage Account
            │
            ▼
       Blob Container
```

## Prerequisites

Before running the project, make sure you have:

* Visual Studio 2022 or later
* .NET SDK
* An Azure account
* An Azure Storage Account
* Azure Storage connection string
* Basic knowledge of ASP.NET Core MVC

## Azure Storage Account Setup

1. Sign in to the **Azure Portal**.
2. Create an **Azure Storage Account**.
3. Open the Storage Account.
4. Navigate to **Access Keys**.
5. Copy the connection string.
6. Configure the connection string in the application.

Example:

```json
{
  "ConnectionStrings": {
    "AzureStorage": "YOUR_AZURE_STORAGE_CONNECTION_STRING"
  }
}
```

### Security

**Do not commit your actual Azure Storage connection string to GitHub.**

For development, consider using:

* User Secrets
* Environment Variables
* Azure Key Vault

Never commit:

```text
Connection Strings
Access Keys
Passwords
API Keys
Client Secrets
```

## NuGet Packages

The project uses the Azure Blob Storage SDK:

```bash
dotnet add package Azure.Storage.Blobs
```

If Azure Identity is used in the project:

```bash
dotnet add package Azure.Identity
```

## Getting Started

### Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/azure-storage-management-mvc.git
```

### Navigate to the Project

```bash
cd azure-storage-management-mvc
```

### Restore Dependencies

```bash
dotnet restore
```

### Build the Project

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

The application will be available at the URL displayed in the terminal.

## Current Blob Container Operations

The current implementation follows this workflow:

```text
Create Container
       │
       ▼
 List Containers
       │
       ▼
 Delete Container
```

## Roadmap

The project will be expanded to cover additional Azure Storage services.

### Blob Storage

* [x] Create Container
* [x] List Containers
* [x] Delete Container
* [ ] Upload Blob
* [ ] List Blobs
* [ ] Download Blob
* [ ] Delete Blob

### Queue Storage

* [ ] Create Queue
* [ ] Send Message
* [ ] Receive Message
* [ ] Delete Message

### Table Storage

* [ ] Create Table
* [ ] Insert Entity
* [ ] Retrieve Entity
* [ ] Update Entity
* [ ] Delete Entity

### Azure File Share

* [ ] Create File Share
* [ ] Create Directory
* [ ] Upload File
* [ ] List Files
* [ ] Download File
* [ ] Delete File

## Learning Objectives

This project is being developed to gain practical experience with:

* Azure Storage Accounts
* Azure Blob Storage
* Azure Storage SDK for .NET
* ASP.NET Core MVC
* Dependency Injection
* Cloud storage integration
* Azure resource management
* CRUD operations
* Azure cloud development

## Future Improvements

* Add Blob file upload and download
* Implement Queue Storage
* Implement Table Storage
* Implement Azure File Share
* Improve exception handling
* Add logging
* Add authentication and authorization
* Implement Azure Managed Identity
* Add Azure Key Vault
* Deploy the application to Azure App Service

## Screenshots

Screenshots will be added as new Azure Storage features are implemented.

## Author

**Aaditya Kolhapure**

## License

This project is created for **learning and demonstration purposes**.
