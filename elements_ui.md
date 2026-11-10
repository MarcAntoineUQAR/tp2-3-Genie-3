# Liste des éléments d'interface

## 1. Création et gestion du compte client

- [ ] Inscription: nom, adresse courriel unique par compte, mot de passe, numéro de téléphone, adresse de livraison principale, message d'erreur
- [ ] Page de profil: consultation et modification des informations du profil, Adresse(s) de livraison

## 2. Consultation des produits

- [x] Catalogue des produits: Produits (nom, description, prix, image, disponibilité), recherche, filtres
- [x] Page de détail: informations détaillées (au choix??), bouton ajouter produit avec quantité

## 3. Gestion du panier

- [x] Panier: Produit (quantité, prix unitaire, sous-total, bouton modifier la quantité bouton retirer un produit), sous-total du panier, taxes applicables, montant total avant les frais de livraison, bouton "Passer la commande"

## 4. Passage et paiement d'une commande

- [x] Formulaire de commande (contient plusieur sections): 
    - [x] Récapitulatif de la commande (produits, quantités, prix, adresse de livraison, mode de livraison, taxes, frais de livraison, montant total à payer)
    - [x] Adresse de livraison (choisir parmi les adresses enregistrées ou en saisir une nouvelle)
    - [x] Mode de livraison (standard : 8 $, 3 à 5 jours ouvrables ; express : 15 $, 1 à 2 jours ouvrables ; montant total mis à jour)
    - [x] Message de produits non disponibles (le client est informé et doit modifier son panier avant de poursuivre), 
    - [x] Paiement par carte de débit ou de crédit (si refusé : le client est informé et peut réessayer ou utiliser une autre carte)
    - [x] Confirmation de commande (numéro de commande unique, montant payé, informations de livraison ; également transmise par courriel)

## 5. Suivi des commandes

- [ ] Commandes en cours: Numéro, date, montant total, état (confirmée, en préparation, expédiée, livrée, annulée), Numéro de suivi (Quand commande expedié), date de livraison prévue  (Quand commande expedié)

## 6. Traitement d'un produit devenu indisponible

- [ ] Page traitement produit insdisponible Consultation des produits non fournis, Bouton accepter avec remboursement, Bouton annuler

## 7. Historique des commandes

- [ ] Historique des commandes Liste de listes déroulantes: Produits commandés, quantités, prix, montant payé, adresse de livraison, mode de livraison, état final, si remboursement : montant et état