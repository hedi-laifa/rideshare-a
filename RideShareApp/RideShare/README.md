# 🚗 RideShare - ASP.NET Core MVC Application

Application de covoiturage développée avec ASP.NET Core 8.0, suivant une architecture MVC traditionnelle.

## 📁 Structure du Projet

```
RideShare/
├── Controllers/          # Contrôleurs MVC (API + Vues)
├── Data/                # DbContext Entity Framework
├── Mappings/            # Profils AutoMapper
├── Migrations/          # Migrations EF Core
├── Models/              # Entités + ViewModels
├── Repositories/        # Pattern Repository
│   └── Interfaces/
├── Services/            # Logique métier
│   └── Interfaces/
├── Views/               # Vues Razor
│   ├── Shared/
│   ├── Home/
│   ├── Account/
│   ├── Rides/
│   └── Bookings/
├── wwwroot/             # Fichiers statiques (CSS, JS, images)
├── Program.cs
└── appsettings.json
```

## 🎯 Fonctionnalités

- ✅ Authentification (ASP.NET Identity)
- ✅ Gestion des rôles (Admin, Chauffeur, Passager)
- ✅ CRUD Trajets
- ✅ CRUD Réservations
- ✅ Avis et notes
- ✅ Notifications
- ✅ Profils utilisateurs

## 🚀 Installation

```bash
# Restaurer les packages
dotnet restore

# Créer la base de données
dotnet ef database update

# Lancer l'application
dotnet run
```

## 🔧 Technologies

- ASP.NET Core 8.0 MVC
- Entity Framework Core 8.0
- SQL Server LocalDB
- ASP.NET Core Identity
- AutoMapper
- Bootstrap 5
- jQuery

## 📝 License

MIT
