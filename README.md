# TP1 - Installation et CRUD (FTELMarket)

API REST développée en C# / .NET avec Entity Framework Core et PostgreSQL pour la gestion du catalogue de jeux vidéo d'occasion **FTELMarket**.

## Fonctionnalités implémentées
- **Catégories** : Récupération de la liste des catégories (`GET /api/categories`)
- **Produits (CRUD complet)** :
  - Lister les produits (`GET /api/products`)
  - Ajouter un produit (`POST /api/products`)
  - Modifier un produit (`PUT /api/products/{id}`)
  - Supprimer un produit (`DELETE /api/products/{id}`)
- **Persistance** : Base de données PostgreSQL via Docker et migrations Entity Framework Core (`Code First`).