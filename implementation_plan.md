# Architecture Communication Bidirectionnelle WPF ↔ WebView2 (HTML/JS)

L'objectif est de mettre en place une architecture robuste, asynchrone et découplée pour permettre une communication en temps réel entre l'application lourde C# (WPF) et la page web HTML (JS). Cela permettra de modifier la fonction de mouvement [f(t)](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Models/SimConfig.cs#5-11) depuis le XAML et de la voir s'appliquer immédiatement dans la simulation Web.

## L'Approche Technique (Message Passing)

Pour des raisons de performance et de sécurité, nous allons utiliser l'API officielle de *Message Passing* de WebView2 : [WebMessageReceived](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Services/WebViewInteropService.cs#22-42) côté C# et `window.chrome.webview.postMessage` côté JavaScript.

### 1. Protocole de Communication (JSON)
Pour que la communication soit structurée et extensible ("à la longue je prévoie de faire transmettre des informations..."), nous allons définir un protocole basé sur des objets JSON avec un concept de "Type" d'événement.

**Exemple de payload JSON :**
```json
{
  "type": "UpdateFunction",
  "data": {
    "objectId": "obj_1",
    "newFunction": "100 * cos(t)"
  }
}
```

### 2. Architecture C# (WPF)

Nous utiliserons un gestionnaire dédié ([WebViewInteropService.cs](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Services/WebViewInteropService.cs)) qui agira comme un **pont (Bridge)** entre le ViewModel et le contrôle UI WebView2.

*   **[IWebViewInteropService](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Services/IWebViewInteropService.cs#5-22)** : Une interface pour l'injection de dépendances, définissant les méthodes d'envoi et les événements de réception.
*   **Envoi (C# -> JS)** : Utilisation de `WebView2.CoreWebView2.PostWebMessageAsJson(jsonString)`. Le ViewModel appellera le service interop lorsqu'une propriété (comme [Function](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Services/IFunctionEvaluator.cs#3-7)) change.
*   **Réception (JS -> C#)** : Abonnement à l'événement `CoreWebView2.WebMessageReceived`. Le service désérialisera le JSON et déclenchera des événements C# purs que le ViewModel pourra écouter (ex: si l'utilisateur drag&drop un objet dans le HTML).

### 3. Architecture JavaScript (HTML)

Nous ajouterons des listeners globaux pour intercepter et router les messages C#.

*   **Réception (C# -> JS)** :
    ```javascript
    window.chrome.webview.addEventListener('message', event => {
        const payload = event.data;
        if (payload.type === 'UpdateFunction') {
            // Logique pour mettre à jour la fonction de l'objet dans la simulation
            updateObjectFunction(payload.data.objectId, payload.data.newFunction);
        }
    });
    ```
*   **Envoi (JS -> C#)** :
    ```javascript
    window.chrome.webview.postMessage({
        type: "ObjectSelected",
        data: { objectId: "obj_2" }
    });
    ```

## Plan d'Implémentation

### Phase 1 : Côté C# (WPF) [TERMINÉ]
1.  **Créer [InteropMessage](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Models/InteropMessage.cs#6-14) classes** : Créer un modèle de base (DTO) pour structurer nos données JSON (Type, Data).
2.  **Créer [IWebViewInteropService](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Services/IWebViewInteropService.cs#5-22)** : Gérer la liaison asynchrone.
3.  **Mettre à jour [MainViewModel](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/ViewModels/MainViewModel.cs#17-311)** : Écoute les changements sur l'objet sélectionné ([PropertyChanged](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/ViewModels/MainViewModel.cs#125-136) sur [Function](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Services/IFunctionEvaluator.cs#3-7)) et demande au service Interop d'envoyer la nouvelle fonction au HTML.

### Phase 2 : Côté HTML / JS ([simulation.html](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/simulation.html)) [TERMINÉ]
1.  **Intercepter les WebMessages** : Ajouter l'event listener sur `window.chrome.webview`.
2.  **Appliquer la modification en direct** : Lorsque [UpdateFunction](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Services/WebViewInteropService.cs#43-61) est reçu, chercher l'objet par son ID dans le tableau JS (`objects`) et mettre à jour sa propriété fonctionnelle.

### Phase 3 : Retour JS vers C# [TERMINÉ]
1. **JS ([simulation.html](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/simulation.html))** : Listener sur le champ texte `prop-fn`. À chaque modification, utiliser `window.chrome.webview.postMessage(JSON.stringify({...}))`.
2. **C# ([WebViewInteropService.cs](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Services/WebViewInteropService.cs))** : Dans l'évènement parse le JSON entrant en utilisant `.WebMessageAsJson` et déclenche [MessageReceived](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Services/WebViewInteropService.cs#22-42).
3. **C# ([MainViewModel.cs](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/ViewModels/MainViewModel.cs))** : Met à jour `SelectedObject.Function` et empêche les boucles infinies.

### Phase 4 : Remplacement de OxyPlot par WebView2 (Nouveau)

Pour intégrer la vue Web directement dans la fenêtre principale à la place de [OxyPlot](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/ViewModels/MainViewModel.cs#94-100) pendant la simulation :

1. **[MainViewModel.cs](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/ViewModels/MainViewModel.cs)** :
   - Ajouter une propriété booléenne [UseWebSimulation](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/ViewModels/MainViewModel.cs#71-76) (true pour Web, false pour OxyPlot).
   - Mettre à jour la logique de démarrage/arrêt pour n'initialiser OxyPlot que si ce mode est actif.
2. **[MainWindow.xaml](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/MainWindow.xaml)** :
   - Ajouter l'espace de noms `xmlns:wv2="clr-namespace:Microsoft.Web.WebView2.Wpf;assembly=Microsoft.Web.WebView2.Wpf"`.
   - Placer le contrôle `<wv2:WebView2 x:Name="SimWebView" ... />` dans la même Grid que `<oxy:PlotView>`.
   - Lier la visibilité de `oxy:PlotView` et `wv2:WebView2` à [IsEditMode](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/ViewModels/MainViewModel.cs#30-35) ET [UseWebSimulation](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/ViewModels/MainViewModel.cs#71-76) (via Converter ou MultiBinding).
   - Ajouter un bouton de bascule ("Toggle") "Web / OxyPlot" dans la barre d'outils, visible uniquement pendant la simulation ou globalement.
3. **[MainWindow.xaml.cs](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/MainWindow.xaml.cs)** :
   - Gérer l'événement [CoreWebView2InitializationCompleted](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/MainWindow.xaml.cs#53-60) pour passer le [CoreWebView2](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/MainWindow.xaml.cs#53-60) au [WebViewInteropService](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/Services/WebViewInteropService.cs#8-62) (actuellement fait dans [WebSimulationWindow](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/WebSimulationWindow.xaml.cs#12-18)).
   - S'assurer que la page HTML [simulation.html](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/simulation.html) se charge avec un `Source="file:///..."` correct.
4. **Nettoyage** :
   - Supprimer l'ancienne fenêtre [WebSimulationWindow](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/WebSimulationWindow.xaml.cs#12-18).

### Phase 5 : Test de Performance (Génération en Masse)
L'utilisateur souhaite tester la fluidité du moteur WebView2 face au canvas WPF natif ([OxyPlot](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/ViewModels/MainViewModel.cs#94-100)) en générant dynamiquement plusieurs objets.

1. **[MainViewModel.cs](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/ViewModels/MainViewModel.cs)** :
   - Ajouter une propriété `StressTestCount` (ex: 100 par défaut).
   - Ajouter une commande `GenerateStressTestObjectsCommand`.
   - Logique : Vider le canvas actuel. Boucler de 0 à `StressTestCount`. Créer des objets de type aléatoire (Rectangle/Cercle), de position aléatoire, avec des couleurs aléatoires, et générer des fonctions trigonométriques variées (ex: `amplitude * sin(t + déphasage)`).
   - Les objets seront ajoutés à `CanvasVm.Objects`. Le PropertyChanged s'occupera automatiquement de synchroniser ces centaines d'objets avec la WebView par le pont C#. On peut optimiser en envoyant la collection entière si cela devient trop lent à initier.

2. **[MainWindow.xaml](file:///c:/Users/qadir/Documents/Projets%20devs/Simulation%20mouvment%20objet/SimKinema2D/SimKinema2D/MainWindow.xaml)** :
   - Ajouter une TextBox (pour modifier `StressTestCount`) et un Bouton "Générer Test" dans la barre d'outils suppérieur ou dans le panneau latéral.

## User Review Required
Êtes-vous d'accord avec cette approche pour la génération massive (Phase 5) ? Cela permettra de remplir la scène Web de centaines d'objets et de comparer sa framerate directement avec OxyPlot.
