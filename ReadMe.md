# Strangler Pattern with .NET and YARP

## 📖 **Overview**

This project demonstrates how to implement the **Strangler Pattern** in .NET using **YARP** (Yet Another Reverse Proxy). The Strangler Pattern allows you to incrementally migrate a legacy system to a new one without needing a complete rewrite, reducing risk and enabling a gradual transition.

The system consists of three components:

- **Legacy API**: A basic .NET API simulating a legacy application (runs on port `5001`).
- **New API**: A modernized .NET API that replaces functionality from the Legacy API (runs on port `5002`).
- **Gateway (Proxy)**: Uses YARP to proxy requests either to the Legacy API or New API based on the route (runs on port `5000`).

YARP is configured in the Gateway to handle reverse proxying, routing `/legacy/*` paths to the Legacy API and `/new/*` paths to the New API.

---

## 🎯 **Purpose**

The purpose of this setup is to:

- Demonstrate the **Strangler Pattern** in action.
- Show how to **gradually migrate** functionality from a legacy system to a new system.
- **Route traffic** dynamically based on the path using **YARP** in .NET.
- Implement a **safe transition** strategy without disrupting users.

---

## 🏗️ **Project Structure**

```plaintext
StranglerPattern/
├── Gateway/
│   ├── Program.cs
│   ├── appsettings.json
│   └── Properties/
│       └── launchSettings.json
├── LegacyApi/
│   ├── Program.cs
│   ├── appsettings.json
│   └── Properties/
│       └── launchSettings.json
├── NewApi/
│   ├── Program.cs
│   ├── appsettings.json
│   └── Properties/
│       └── launchSettings.json
├── StranglerPatternTests/
│   ├── RouteTests.cs
│   ├── PlaywrightTests.cs
│   └── StranglerPatternTests.csproj
└── README.md
```

## 🔧 **Prerequisites**

- .NET 9.0 SDK installed on your machine.

## 🔧 **Installation & Setup**

To get started, follow the steps below:

### Step 1: Clone the Repository

Clone the repository to your local machine:

```bash
git clone <repository-url>
cd StranglerPattern
```

### Step 2: Restore Dependencies

Run this command in each of the projects (LegacyApi, NewApi, and Gateway):

```bash
dotnet restore
```

### Step 3: Run the Projects

In three separate terminals, run each project:

#### Terminal 1: Start Legacy API

```bash
cd LegacyApi
dotnet run
```

This will run the Legacy API on http://localhost:5001.

#### Terminal 2: Start New API

```bash
cd NewApi
dotnet run
```

This will run the New API on http://localhost:5002.

#### Terminal 3: Start Gateway

```bash
cd Gateway
dotnet run
```

This will run the Gateway on http://localhost:5000.

### 🌐 **Testing the Routes**

Once everything is running, you can test the system by visiting the following URLs:

#### 🔹 **Legacy API Endpoint**:

- **URL**: `http://localhost:5000/legacy/hello`
- **Response**: `"Hello from Legacy API!"`

#### 🔹 **New API Endpoint**:

- **URL**: `http://localhost:5000/new/hello`
- **Response**: `"Hello from New API!"`

---

### **How It Works:**

- **Legacy Routes**: Requests to `/legacy/*` will be routed to the **Legacy API**.
- **New Routes**: Requests to `/new/*` will be routed to the **New API**.

**Note**: The Gateway must be running for the tests to pass, as it proxies requests to the respective APIs.

---

### 🧩 **Gradual Migration Strategy**

To migrate the system gradually, follow these steps:

1. **Incremental Feature Migration**:Start by migrating a non-critical feature or route from the **Legacy API** to the **New API**.
2. **Testing**:Use feature flags or route-based testing to ensure both systems work correctly in parallel.
3. **Decommissioning Legacy Routes**:Once a route is fully migrated, remove the legacy functionality from the system.
4. **Complete Migration**:
   Over time, shift all traffic to the **New API** and decommission the **Legacy API**.

---

### 🧪 **Test Cases**

#### **Automated Testing**

The project includes automated tests using **xUnit** and **Playwright** to ensure that routing works as expected. The test suite is located in the `StranglerPatternTests` project.

1. **Run the Tests**
   Ensure the Gateway is running, then execute the tests:

```bash
cd StranglerPatternTests
dotnet test
```

The tests include:
- `RouteTests.cs`: Uses HttpClient to test API routes.
- `PlaywrightTests.cs`: Uses Playwright for API request testing, including additional endpoints like `/legacy/sample` and `/new/sample`.

### 🔄 **Next Steps**

1. **Monitoring & Logging**Add logging to track which routes are being hit and analyze any issues during the migration.
2. **Feature Flags**Use tools like **LaunchDarkly** or **Microsoft.FeatureManagement** to implement feature flags for routing decisions.
3. **Real-World Application**Expand the project to handle complex scenarios, such as:

   - Session handling
   - API authentication
4. **Data Migration**
   Implement strategies for ensuring **data consistency** between the **Legacy API** and **New API** during the transition.

---

### 📚 **Conclusion**

This example demonstrates a simplified approach to the **Strangler Pattern** using **.NET** and **YARP**. It shows how to gradually migrate functionality from a legacy system to a new one without requiring a complete rewrite.

By leveraging a reverse proxy, we can:

- Safely test and route traffic
- Gradually transition the legacy system to the new one

By incrementally removing the legacy API’s functionality and redirecting traffic to the new API, the transition process can be smooth and low-risk.

---
