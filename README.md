# Dynamic Websites Generator

This project enables a single MVC-based host application to dynamically serve **distinct websites** for multiple “builders” (tenants). Depending on the incoming request (host name or builder identifier), the app loads builder-specific content from a common database and renders a fully customised website for each builder — while maintaining a single code-base and deployment.

---

## 🧠 Overview

- A **single ASP.NET MVC** application acts as the host for multiple websites.  
- Each builder (tenant) has an **exclusive DNS or host-name** configured.  
- The content (pages, menu, branding, layout) is **database-driven**, enabling each builder’s site to differ in look, feel and content while sharing the same application.  
- The system resolves the builder by host header or tenant key, loads builder-specific data, and renders the website accordingly.

---

## 🧩 Key Features

- Multi-tenant architecture on one code-base.  
- Host-name/DNS-based routing for builder isolation.  
- Database-driven content management (builders can customise their content).  
- Modular design—add new builder sites without code duplication.  
- Easily scalable: one deployment to serve many custom builder microsites.

---

## ⚙️ Getting Started

1. Clone the repository:  
   ```bash
   git clone https://github.com/amolchoudhari12/VilaniMart-Dynamic-Websites.git
   cd VilaniMart-Dynamic-Websites
   ```  
2. Configure your database connection in `web.config` (or `appsettings.json`) and run the provided scripts to create tenant and content tables.  
3. Configure host-names/DNS entries (or local `hosts` file) to map each builder’s domain to your local/host environment.  
4. Run the MVC application.  
5. Access each builder’s website via its unique host-name — the application will detect the builder context and load the correct content.

---

## 📂 Project Structure

```
VilaniMart-Dynamic-Websites/
│
├── Controllers/       # MVC Controllers 
├── Views/             # Shared and tenant-specific views
├── Models/            # Data models including Tenant, Content, etc.
├── Data/              # Database scripts, migrations
├── Services/          # Tenant resolution logic, content loader
├── App_Start/         # Host-name routing and multi-tenant setup
└── web.config (or appsettings)   # Connection strings, tenant defaults
```

---

## 🎯 Why It Matters

This pattern eliminates the need to spin up multiple web-apps for each builder. It supports rapid onboarding of new builders, centralises maintenance and deployments, and gives each builder a custom-branded site with dynamic content — all while sharing one scalable infrastructure.

## 🏁 License

This project is open for **learning and internal reference**.  
For commercial or enterprise reuse, please provide author attribution.

---

## 👨‍💻 Author

Developed by **Amol** & **Pramod** — showcasing a practical implementation of multi-tenant MVC architecture with dynamic host-name routing and content-driven websites.
