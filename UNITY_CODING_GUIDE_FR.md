# Guide Unity et manette pour ASTRA

## 1. Installer Unity

Installe Unity Hub, puis une version Unity LTS, idéalement **2022.3 LTS**, avec le module de compilation correspondant à ton PC : Windows Build Support, Linux Build Support ou macOS Build Support.

Dans Unity Hub :

1. `Add > Add project from disk`.
2. Sélectionne le dossier du dépôt `unity`.
3. Ouvre `Assets/Scenes/AstraPrototype.unity`.
4. Clique sur le bouton **Play** en haut de l’éditeur.

## 2. Brancher la manette

Branche une manette Xbox, PlayStation ou USB avant de lancer le jeu. Le prototype utilise les axes Unity classiques : `Horizontal` et `Vertical`.

Commandes actuelles :

| Action | Clavier | Manette |
|---|---|---|
| Déplacement | `WASD` | Stick gauche |
| Sauvegarder | `F5` | Bouton A / bouton principal |
| Astre suivant | `2` à `5` | Bouton B |
| Astre précédent | — | Bouton X |
| Français/anglais | `F1` | Start/Menu |

Sur PlayStation, les noms A/B/X peuvent varier selon le pilote ; il faut utiliser le bouton principal, le bouton secondaire, puis le troisième bouton. Si la manette ne répond pas, ouvre `Edit > Project Settings > Player`, cherche **Active Input Handling** et sélectionne **Both**, puis redémarre Unity.

## 3. Comprendre comment coder dans Unity

Unity fonctionne avec des **GameObjects**, des **Components** et des **Scripts** :

- Un **GameObject** est un objet de la scène : joueur, caméra, lumière ou bouton.
- Un **Component** donne un comportement : `Transform`, `Camera`, `Rigidbody`, `Collider` ou script C#.
- Un **Script C#** est un composant que tu attaches à un GameObject.
- `Start()` est exécuté au démarrage de l’objet.
- `Update()` est exécuté à chaque image et sert aux entrées et aux actions continues.
- `Time.deltaTime` rend le déplacement indépendant de la fréquence d’affichage.

Dans ASTRA, `AstraGame.cs` crée le monde, le joueur, la caméra et l’interface. Le déplacement principal est cette logique :

```csharp
Vector3 input = new Vector3(
    Input.GetAxisRaw("Horizontal"),
    0,
    Input.GetAxisRaw("Vertical")
);
player.transform.position += input * speed * Time.deltaTime;
```

`Horizontal` et `Vertical` reçoivent les touches `WASD` ainsi que le stick gauche grâce aux axes Unity.

## 4. Modifier le jeu sans casser le dépôt NASA

Travaille uniquement dans le dossier local du dépôt Unity :

```text
unity/
├── Assets/Scripts/AstraGame.cs
├── Assets/Scripts/AstraData.cs
├── Assets/Scenes/AstraPrototype.unity
└── Assets/StreamingAssets/Data/
```

Pour modifier le déplacement :

1. Ouvre `Assets/Scripts/AstraGame.cs` dans Visual Studio, VS Code ou Rider.
2. Modifie `speed` ou la logique de `input`.
3. Enregistre le fichier.
4. Retourne dans Unity et attends la compilation.
5. Clique sur **Play** pour tester.

Pour ajouter une action de manette, utilise par exemple :

```csharp
if (Input.GetKeyDown(KeyCode.JoystickButton0))
{
    SaveState();
}
```

Les boutons standards sont généralement `JoystickButton0` pour le bouton principal, `JoystickButton1` pour le bouton secondaire et `JoystickButton7` pour Start/Menu. Les numéros peuvent varier selon le fabricant ; teste avec le HUD ou le panneau Input de Unity.

## 5. Méthode de travail conseillée

Fais une seule modification à la fois : mouvement, caméra, interface, mission, puis sauvegarde. Teste immédiatement dans Play Mode. Quand une modification fonctionne, crée un commit dans le dépôt `unity`, jamais dans le dépôt de soumission NASA.

Le prototype actuel utilise des primitives Unity pour permettre un premier test rapide. Les terrains réels, véhicules détaillés, animations et missions complètes seront ajoutés ensuite dans ce dépôt Unity séparé.
