# 🌱 Agri-Energy Connect

Agri-Energy Connect is a web application that connects farmers and employees in the sustainable agriculture and green energy sectors. It offers role-based access with tailored functionalities for Farmers and Employees.

---

## 🛠 Development Environment Setup

**Prerequisites:**
- 💻 .NET 7.0 SDK (Running on .NET 9.0)
- 🖥️ Visual Studio 2022 or later with ASP.NET workload
- 🗄️ SQL Server or compatible database
- 🌐 Node.js and npm (optional)

**Steps:**
1. 📂 Clone the repo:  
   git clone <repo-url>
2. 🖥️ Open the solution in Visual Studio
3. 📦 Restore NuGet packages: dotnet restore
4. 🔧 Update connection string in appsettings.json
5. 🗄️ Run database migrations: dotnet ef database update

---------------------------------------------------------------------

## 🚀 Build and Run

1. 🔨 Build: dotnet build
2. ▶️ Run: dotnet run
3. 🌐 Open on your local device.

---------------------------------------------------------------------

## ⚙️ System Functionalities

- 📝 User registration and login with email confirmation
- 👩‍🌾 Default role "Farmer" assigned on registration
- 🔑 Role-based access control (Farmer, Employee)
- 👔 Employees can manage farmers: view list and promote farmers
- 🌾 Farmers can view products listed and their details but are unable to edit, add or delete products
- 📱 Responsive UI with Bootstrap and CSS styling
- 🧭 Navigation menu adjusts based on user roles, additional feature for Employees

---------------------------------------------------------------------

## 👥 User Roles and Permissions

| Role     | Description                  | Permissions                                         |
|----------|------------------------------|-----------------------------------------------------|
| 👩‍🌾 Farmer   | Default role at registration | Manage own profile, farmer products                 |
| 👔 Employee | Elevated management role     | Manage farmers (view, promote), employee dashboard  |

---------------------------------------------------------------------

## 💻 Important Code Notes

- Role assignment in `Register.cshtml.cs`:  
  `await _userManager.AddToRoleAsync(user, "Farmer");`
- 👔 Employee view lists all farmers and allows promoting them
- 🧭 Layout navbar shows "Manage Farmers" only for Employees

---------------------------------------------------------------------

## 🌟 Future Improvements

- 👤 Detailed user profiles
- 🛒 Product management features
- 🔒 Enhanced validation and security
- 📜 Audit logging for role changes
- 🔑 Expansion on Farmer Authentication and Account Management

---------------------------------------------------------------------
