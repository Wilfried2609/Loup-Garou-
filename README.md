# 🐺 Wolf Master Engine (V3 - Mobile Edition)

**Wolf Master Engine** est un outil de gestion pour Maître du Jeu (MJ) conçu pour simplifier l'arbitrage du jeu "Loup-Garou". Fini les erreurs de mémoire et les oublis de rôles : l'application gère la logique complexe à votre place.

---

## 🚀 Concept Global

L'application transforme le rôle du MJ en un véritable **chef d'orchestre digital**. Elle ne se contente pas d'afficher des noms ; elle possède un moteur de résolution qui calcule les impacts réels de chaque action nocturne.

### 💎 Points Forts
* **Zéro Installation** : Fonctionne dans n'importe quel navigateur (PC/iPhone/Android).
* **Logique de Nuit Automatisée** : L'ordre des appels est prédéfini pour ne jamais oublier un personnage.
* **Système d'Impact Réel** : Les protections (Salvateur) et les attaques (Loups) sont calculées mathématiquement lors de la phase "Matin".
* **Interface Immersive** : Design sombre "Gaming" pour ne pas casser l'ambiance et ne pas trahir les secrets du MJ par la luminosité.

---

## 🛠️ Fonctionnalités Clés

### 1. Gestion des Joueurs
* **Ajout Rapide** : Saisie des noms en un clic.
* **Distribution 🎲** : Mélange aléatoire des rôles (Loup, Voyante, Salvateur, Villageois) selon le nombre de participants.

### 2. Le Cycle Lunaire (Le "Moteur")
* **Mode Appel** : En cliquant sur "Suivant", l'application met en surbrillance (orange) uniquement les joueurs concernés par le rôle actuel.
* **Boutons Contextuels** : Les actions (🛡️, 🐺) n'apparaissent que pour les joueurs actifs et vivants.
* **Le Grimoire 👁️** : Un bouton permet de vérifier secrètement le rôle et le pouvoir d'un joueur en cas de doute.

### 3. Résolution du Matin
Lorsqu'on clique sur "Matin", l'algorithme vérifie :
1.  **Qui a été ciblé ?**
2.  **Qui a été protégé ?**
3.  **Résultat** : Elle annonce les morts et met à jour visuellement les cartes des joueurs éliminés (opacité réduite + badge 💀).

---

## 📱 Utilisation sur Téléphone

Puisque le projet est une **Web App**, voici comment l'utiliser sans prendre de place :

1.  Hébergez le code sur un service gratuit comme **CodePen** ou **JSBin**.
2.  Ouvrez l'URL sur votre iPhone/Android.
3.  **Astuce MJ** : "Ajoutez à l'écran d'accueil" via les options du navigateur pour l'utiliser comme une application native.

---

## 📂 Structure du Code (Technique)

| Fichier | Rôle |
| :--- | :--- |
| **HTML** | Structure de la grille et des contrôles. |
| **CSS** | Design "Dark Mode" et animations de mort. |
| **JavaScript** | Moteur de jeu (Distribution, Calcul des morts, Logique de tour). |

---

## 📝 Script du MJ (Exemple)

L'application suit cet ordre optimisé :
1.  **Cupidon** (Lien initial)
2.  **Salvateur** (Défense stratégique)
3.  **Voyante** (Espionnage)
4.  **Loups** (Attaque coordonnée)
5.  **Sorcière** (Arbitrage final)

---

> *Créé avec passion pour des soirées mémorables. Que les villageois survivent... ou que la meute triomphe.*
