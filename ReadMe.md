# Strangler Pattern with .NET and YARP

## 📖 **Overview**

This project demonstrates how to implement the **Strangler Pattern** in .NET using **YARP** (Yet Another Reverse Proxy). The Strangler Pattern allows you to incrementally migrate a legacy system to a new one without needing a complete rewrite, reducing risk and enabling a gradual transition.

The system consists of three components:
- **Legacy API**: A basic .NET API simulating a legacy application (runs on port `5001`).
- **New API**: A modernized .NET API that replaces functionality from the Legacy API (runs on port `5002`).
- **Gateway (Proxy)**: Uses YARP to proxy requests either to the Legacy API or New API based on the route (runs on port `5000`).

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
StranglerPatternDemo/
├── Gateway/
│   └── Program.cs
│   └── appsettings.json
├── LegacyApi/
│   └── Program.cs
├── NewApi/
│   └── Program.cs
└── README.md
```

## 🔧 **Installation & Setup**

To get started, follow the steps below:

### Step 1: Clone the Repository

Clone the repository to your local machine:

```bash
git clone <repository-url>
cd StranglerPatternDemo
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

This will run the Legacy API on http://localhost:5110.

#### Terminal 2: Start New API

```bash
cd NewApi
dotnet run
```

This will run the New API on http://localhost:5070.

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

---

### 🧩 **Gradual Migration Strategy**

To migrate the system gradually, follow these steps:

1. **Incremental Feature Migration**:  
   Start by migrating a non-critical feature or route from the **Legacy API** to the **New API**.

2. **Testing**:  
   Use feature flags or route-based testing to ensure both systems work correctly in parallel.

3. **Decommissioning Legacy Routes**:  
   Once a route is fully migrated, remove the legacy functionality from the system.

4. **Complete Migration**:  
   Over time, shift all traffic to the **New API** and decommission the **Legacy API**.

---

### 🧪 **Test Cases**

#### **Automated Testing**

You can write tests for the **Gateway**, **Legacy API**, and **New API** to ensure that routing works as expected. Below is a simple test suite for the **Gateway API** that checks the routes.

#### Example with **xUnit**:

1. **Create a New Test Project:**

```bash
dotnet new xunit -n StranglerPatternTests
cd StranglerPatternTests
dotnet add reference ../Gateway/Gateway.csproj
```
2. **Add a Test for Route Matching**

Create a file `StranglerPatternTests/RouteTests.cs` with the following content:

```csharp
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

public class RouteTests
{
    private readonly HttpClient _client;

    public RouteTests()
    {
        _client = new HttpClient { BaseAddress = new System.Uri("http://localhost:5000") };
    }

    [Fact]
    public async Task Test_Legacy_Route()
    {
        var response = await _client.GetStringAsync("/legacy/hello");
        Assert.Equal("Hello from Legacy API!", response);
    }

    [Fact]
    public async Task Test_New_Route()
    {
        var response = await _client.GetStringAsync("/new/hello");
        Assert.Equal("Hello from New API!", response);
    }
}
```

3. **Run the Tests**
Run the tests to verify that the routing works as expected:

```bash
dotnet test
```

### 🔄 **Next Steps**

1. **Monitoring & Logging**  
   Add logging to track which routes are being hit and analyze any issues during the migration.

2. **Feature Flags**  
   Use tools like **LaunchDarkly** or **Microsoft.FeatureManagement** to implement feature flags for routing decisions.

3. **Real-World Application**  
   Expand the project to handle complex scenarios, such as:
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
