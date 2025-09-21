# LibraryApi

📌 **Présentation**  
LibraryApi est une API REST simple pour gérer une bibliothèque.  
Elle permet de créer, lire, mettre à jour et supprimer des livres dans une base MySQL.

---

🚀 **Fonctionnalités principales**

👤 **Livre**

- Ajouter un livre (POST /api/books)
- Consulter un livre par ID (GET /api/books/{id})
- Modifier un livre (PUT /api/books/{id})
- Supprimer un livre (DELETE /api/books/{id})
- Lister tous les livres (GET /api/books)

👤 **Utilisateur / Auth**

- Inscription (POST /api/auth/register)
- Connexion (POST /api/auth/login)
- JWT pour sécuriser les endpoints

---

🧱 **Technologies utilisées**

🔧 **Backend**

- C# / .NET 7
- ASP.NET Core Web API
- Entity Framework Core
- MySQL

🔧 **Test & API**

- Postman
- Swagger (auto-généré par ASP.NET Core)

---

📊 **Cahier de charges**

**Objectifs**

- Gérer facilement une bibliothèque de livres
- Démontrer les compétences CRUD avec API REST
- Authentification sécurisée avec JWT

**Utilisateurs**

- Développeur / recruteur : pour tester et évaluer les fonctionnalités de l’API

**Contraintes**

- Gestion correcte des IDs (auto-incrément MySQL)
- Respect des bonnes pratiques REST
- Tests via Postman ou Swagger

---

⚙️ **Installation & Lancement**

**Cloner le projet**

```bash
git clone https://github.com/ton-utilisateur/LibraryApi.git
cd LibraryApi
```

**Installer les packages nécessaires**

```bash
Copier le code
dotnet restore
dotnet tool install --global dotnet-ef
dotnet add package Pomelo.EntityFrameworkCore.MySql
dotnet add package Microsoft.EntityFrameworkCore.Design
```

Configurer MySQL dans Program.cs

```bash
var connectionString = "server=localhost;database=librarydb;user=root;password=ton_mdp";
```

**Créer la base de données**

```bash
CREATE DATABASE librarydb;
```

**Créer et appliquer la migration**

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**Lancer l’API**

```bash

dotnet run
```

**Tester les endpoints**

GET /api/books

POST /api/books

PUT /api/books/{id}

DELETE /api/books/{id}

Swagger est disponible à : http://localhost:5022/swagger

📄 **Exemple de JSON pour POST et PUT**

```bash
{
    "title": "C# pour débutants",
    "author": "Zeineb Ben Jeddou",
    "year": 2025
}
```

👩‍💻** Auteure**
Zeineb Ben Jeddou – Étudiante en Génie Logiciel
📧 Contact : zeinebbenjeddou01@gmail.com
