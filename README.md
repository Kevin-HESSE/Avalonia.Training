# Entrainement Avalonia

Ce dépôt contient des exemples et des exercices issus principalement du site officiel [Avalonia](https://avaloniaui.net/).

## Installation

1. Installer le [SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) ou à l'aide de l'utilitaire [dotnetup](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnetup/)

2. Cloner le dépôt puis restaurer les dépendances :

   ```bash
   dotnet restore
   ```

   La restauration installe aussi les outils locaux (XamlStyler, Husky.Net) et active le hook de pré-commit qui formate les fichiers `.axaml`.


## Projets

### Tutorial — Convertisseur de température

📁 `src/Avalonia.Training.Tutorial`

L'application convertit les degrés Celsius en degrés Fahrenheit au fur et à mesure de la saisie.

![](./docs/images/tutorial.png "Image de l'application tutoriel")

**Stack**

- Cible : Desktop
- Framework : .NET 10, Avalonia 12
- Thème : Fluent2
- Police : Inter
- Pattern : MVVM avec le [CommunityToolkit.Mvvm](https://learn.microsoft.com/fr-fr/dotnet/communitytoolkit/mvvm/)

**Notions abordées**

- Mise en page avec `StackPanel`, `Grid` et `Border`.
- Liaison de données (`Binding`) entre la vue et le ViewModel.
- Une propriété calculée (`Fahrenheit`) qui se met à jour quand `Celsius` change, grâce à `[NotifyPropertyChangedFor]`.
- Un `DataContext` de design (`Design.DataContext`) pour avoir un aperçu dans l'éditeur.

> ℹ️ La saisie utilise la culture invariante : il faut écrire les décimales avec un point (`21.5`), pas avec une virgule.

**Lancer le projet**

```bash
dotnet run --project src/Avalonia.Training.Tutorial
```

### Basic ToDo — Liste de tâches

📁 `src/Avalonia.Training.ToDo`

L'application gère une liste de tâches : on peut en ajouter, les cocher quand elles sont terminées et les supprimer.

![](./docs/images/base_todo.png)

**Stack**

- Cible : Desktop
- Framework : .NET 10, Avalonia 12
- Thème : Fluent2
- Police : Inter
- Pattern : MVVM avec le [CommunityToolkit.Mvvm](https://learn.microsoft.com/fr-fr/dotnet/communitytoolkit/mvvm/)

**Fonctionnalités**

- Ajout d'une tâche avec le bouton *Create* ou la touche `Entrée`. Le bouton est désactivé tant que le champ est vide.
- Une case à cocher pour marquer une tâche comme terminée.
- La suppression d'une tâche avec l'icône corbeille.
- La sauvegarde automatique à la fermeture et le rechargement au démarrage.

**Notions abordées**

- Les commandes avec `[RelayCommand]` et la condition d'exécution `CanExecute`.
- `ObservableCollection` affichée avec un `ItemsControl` et un `DataTemplate`.
- Le binding vers le ViewModel parent depuis un template (`#ToDoViewer.((vm:MainViewModel)DataContext)`).
- Les raccourcis clavier avec `KeyBinding`.
- Des styles réutilisables (classes `h1` et `todoItem`, sélecteurs `:pointerover` et `/template/`).
- Des icônes vectorielles (`StreamGeometry` et `PathIcon`) déclarées en ressources.
- La persistance JSON (`System.Text.Json`) via `ToDoListFileService`, branchée sur le cycle de vie de l'application (`ShutdownRequested`).

**Données**

Les tâches sont enregistrées dans `<ApplicationData>/Avalonia.BaseToDo/data.json` :

| OS            | Emplacement                             |
|---------------|-----------------------------------------|
| Windows       | `%APPDATA%\Avalonia.BaseToDo\data.json` |
| macOS / Linux | `~/.config/Avalonia.BaseToDo/data.json` |

**Lancer le projet**

```bash
dotnet run --project src/Avalonia.Training.ToDo
```
