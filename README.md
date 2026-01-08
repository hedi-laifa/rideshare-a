# RideShare - Plateforme de Covoiturage

Application de covoiturage développée avec **ASP.NET Core MVC (.NET 8)** et **Entity Framework Core (SQLite)**.

## 🚗 Fonctionnalités

### Utilisateurs
- ✅ Inscription et connexion sécurisées
- ✅ Gestion de profil
- ✅ 3 rôles : Admin, Chauffeur, Passager

### Trajets
- ✅ Publier un trajet
- ✅ Rechercher des trajets (par origine, destination, date)
- ✅ Filtres avancés (prix, places disponibles)
- ✅ Réservation instantanée ou avec validation
- ✅ Gestion des trajets publiés

### Réservations
- ✅ Demander une réservation
- ✅ Accepter/Refuser les demandes (chauffeur)
- ✅ Annuler une réservation (passager)
- ✅ Suivi de l'état des réservations

### Notifications 🔔
- ✅ Bell icon avec badge de notifications non lues
- ✅ Dropdown avec les 10 dernières notifications
- ✅ Notifications en temps réel pour :
  - Nouvelles demandes de réservation
  - Réservations acceptées/refusées
  - Annulations de trajets ou réservations
- ✅ Marquer comme lu (simple ou toutes)
- ✅ Page dédiée pour toutes les notifications

### Administration
- ✅ Gestion des utilisateurs
- ✅ Gestion des trajets
- ✅ Statistiques

## 🛠️ Technologies

- **Backend**: ASP.NET Core 8.0 MVC
- **ORM**: Entity Framework Core 8.0.11
- **Database**: SQLite
- **Authentication**: ASP.NET Core Identity
- **Frontend**: Bootstrap 5 + Bootstrap Icons
- **Mapping**: AutoMapper 12.0.1

## 📦 Installation

### Prérequis
- .NET 8.0 SDK
- Visual Studio 2022 ou VS Code

### Étapes

1. **Cloner le repository**
```bash
git clone https://github.com/hedi-laifa/rideshare-a.git
cd rideshare-a
```

2. **Restaurer les packages NuGet**
```bash
cd RideShareApp/RideShare
dotnet restore
```

3. **Appliquer les migrations** (base de données déjà incluse)
```bash
dotnet ef database update
```

4. **Lancer l'application**
```bash
dotnet run
```

5. **Ouvrir dans le navigateur**
```
http://localhost:5198
```

## 👤 Comptes par défaut

L'application initialise automatiquement 3 rôles :
- **Admin**
- **Chauffeur**
- **Passager**

Créez vos propres comptes via la page d'inscription.

## 📁 Structure du projet

```
RideShareApp/
└── RideShare/
    ├── Controllers/       # Contrôleurs MVC
    ├── Models/           # Modèles de domaine
    ├── Services/         # Logique métier
    ├── Data/             # DbContext et migrations
    ├── Views/            # Vues Razor
    ├── wwwroot/          # Ressources statiques
    └── Program.cs        # Point d'entrée
```

## 🗂️ Modèles de données

- **User** : Utilisateurs (hérite de IdentityUser)
- **Ride** : Trajets publiés
- **Booking** : Réservations
- **Review** : Avis/évaluations
- **Notification** : Notifications utilisateur
- **Car** : Véhicules des chauffeurs

## 🔄 Workflow typique

1. **Chauffeur** : Publier un trajet
2. **Passager** : Rechercher et réserver un trajet
3. **Chauffeur** : Recevoir une notification, accepter/refuser
4. **Passager** : Recevoir une notification de confirmation
5. Après le trajet : Laisser un avis

## 📸 Captures d'écran

_(À ajouter)_

## 🤝 Contribution

Les contributions sont les bienvenues ! N'hésitez pas à ouvrir une issue ou un pull request.

## 📄 Licence

Ce projet est sous licence MIT.

## 👨‍💻 Auteur

**Hedi Laifa**
- GitHub: [@hedi-laifa](https://github.com/hedi-laifa)

---

Développé avec ❤️ et .NET Core
