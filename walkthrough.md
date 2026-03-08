# Passage à WPF (C# / MVVM)

La version web de `SimKinema2D` a maintenant été portée vers une application lourde Windows WPF en C# (.NET 8). 

Ce portage a été réfléchi avec une architecture robuste, en utilisant les standards de l'industrie pour les applications C#.

## Architecture & Bonnes Pratiques

Le projet suit rigoureusement l'architecture **MVVM (Model-View-ViewModel)** et les principes **SOLID**.

1. **CommunityToolkit.Mvvm** : 
   La logique est totalement séparée de l'interface graphique. Les `ObservableObject` et `RelayCommand` gèrent le rafraîchissement UI instantané.
2. **Injection de Dépendances (DI)** : 
   Les services métier complexes (Mathématique, Persistance) sont isolés dans le dossier `Services/`. Ils sont résolus au démarrage ([App.xaml.cs](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/App.xaml.cs)) via `Microsoft.Extensions.DependencyInjection`.
3. **NCalcSync** : 
   L'évaluation des fonctions textuelles (ex: `50 * sin(t)`) est gérée par la librairie *NCalcSync*, permettant les mêmes capacités que la version Web (avec support de Pi, e, et toutes les fonctions trigo).
4. **OxyPlot** : 
   Comme demandé, le rendu en mode Simulation utilise la très puissante librairie scientifique [OxyPlot](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/ViewModels/MainViewModel.cs#101-107). Les objets sont convertis en `ShapeAnnotations` pour un rendu performant.

## Hiérarchie Mathématique (Parent-Enfant)

Le système de composition de chaînes cinématiques que nous avons inventé pour la version Web a été fidèlement traduit en C# dans le [KinematicTransformer](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Services/KinematicTransformer.cs#28-32). Chaque position X/Y est calculée récursivement jusqu'à la racine (parent) pour composer correctement les rotations et translations.

## Comment Lancer le projet

Le projet C# se trouve dans ce dossier :
`C:\Users\qadir\Documents\Projets devs\Simulation mouvment objet\SimKinema2D`

Vous pouvez :
1. L'ouvrir avec **Visual Studio 2022** (fichier `SimKinema2D.sln`) et cliquer sur `Démarrer`.
2. Ou bien utiliser le terminal via la commande suivante depuis le dossier principal :
   ```bash
   cd "SimKinema2D/SimKinema2D"
   bin/Debug/net8.0-windows/SimKinema2D.exe
   ```

## Améliorations futures
L'interface (XAML) contient déjà le support complet pour basculer facilement entre le `Canvas` natif WPF pour l'éditeur, et la vue paramétrique `OxyPlot` pour la simulation en temps réel. Le panneau latéral pourrait être étendu avec de vrais `Controls` pour changer dynamiquement les couleurs et le Rayon facilement.

---
> [!TIP]
> **Correctif Simulation (NCalc) :** Lors du premier lancement, les objets restaient immobiles car la librairie *NCalcSync* ne gérait pas correctement la casse des fonctions mathématiques standard (ex: `sin`, `cos`). Un Custom Evaluator (`EvaluateFunction`) a été rajouté pour re-mapper implicitement `t` et les formules mathématiques classiques afin de débloquer l'évaluation en direct pendant la boucle temporelle (60 fps). L'animation des diagrammes analytiques sous OxyPlot fonctionne maintenant parfaitement !

## Intégration WebView2 & Temps Réel (C# ↔ JavaScript)

Pour faciliter une transition hybride, le projet intègre désormais le moteur **Microsoft Edge WebView2**. 
Un bouton *"Web Simulation (HTML)"* a été ajouté pour ouvrir l'ancienne page `simulation.html` dynamiquement au sein d'une fenêtre native.

**Architecture Interop (Message Passing) :**
Afin que WPF puisse contrôler le Web en temps réel (par exemple changer la fonction mathématique depuis le panneau propriétaire WPF et la voir s'animer sur le canvas Web), une architecture événementielle asynchrone a été créée :
1. **WPF (`MainViewModel`)** : Écoute les changements de propriétés de l'objet sélectionné (`PropertyChanged`).
2. **`WebViewInteropService` (Bridge)** : Sérialise ces modifications dans un payload JSON standardisé (Ex: `{ "type": "UpdateFunction", "data": { ... } }`) et l'envoie via `PostWebMessageAsJson()`.
**Évolution de l'UI (Phase 4) :**
Plutôt que d'ouvrir la page Web dans une fenêtre détachée, le contrôle `WebView2` a été intégré **directement dans la grille principale** (`MainWindow.xaml`), en superposition avec le graphique `OxyPlot`. 
Un bouton *"Mode Web / Mode OxyPlot"* a été ajouté dans la barre d'outils pour permettre de basculer instantanément d'un moteur de rendu à l'autre sans perdre l'état de la simulation !

**Test de Performance et Génération (Phase 5) :**
Pour éprouver les performances du moteur HTML (`Konva.js`) face au WPF (`OxyPlot`), une nouvelle fonctionnalité de "Stress Test" a été implantée. 
Depuis l'interface (en Mode Édition), vous pouvez saisir un nombre d'objets (ex: 500) et cliquer sur "Générer Mode Stress".
L'application va alors vider la scène et générer instantanément:
* N objets de forme aléatoire (Cercles, Rectangles)
* Des dimensions, positions et couleurs (Hexa) variables
* Des équations cinématiques (`Function`) indépendantes et complexes pour chaque objet (ex: cascades sinusoïdales).

Grâce à notre architecture basée sur les `PropertyChanged` et le *Message Passing*, la création de ces centaines d'objets en WPF inonde proprement le pont JSON, et la scène Web se reconstruit en temps réel prête à être animée et testée !

**Synchronisation Complète (Phase 6) :**
Pour s'assurer que tous les objets (y compris ceux générés par le Stress Test ou créés manuellement) soient présents dans la WebView, un protocole d'initialisation de scène (`InitializeScene`) a été ajouté. 
Désormais, dès que vous basculez vers le mode "Web" ou que vous changez de mode (Édition → Simulation), la liste complète des objets WPF est projetée dans le moteur JavaScript. Cela garantit une cohérence parfaite et une simulation identique entre les deux moteurs de rendu.
