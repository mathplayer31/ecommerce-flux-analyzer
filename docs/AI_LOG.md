# AI Usage Log

This file tracks how AI tools were used during the project, step by step.
It is the basis of the final experience report (tools, delegated tasks, prompts, corrections, personal review).

## Tools used

| Tool | Model / version | Used for |
|---|---|---|
| Claude (claude.ai, Claude Code) | Claude Opus 5.5 | Architecture, scaffolding, code review |
| _to complete_ | | |

---

## Step log

### Step 1 – Repository and base architecture (2026-12-10)

**Goal:** set up the GitHub repository and a clean layered architecture before writing any business logic.

**Prompt (original, in French, verbatim):**

> Salut, je démarre une application console en C# (.NET 8) pour gérer et analyser des flux e-commerce multi-entrepôts (commandes, produits, entrepôts, transporteurs), et je veux que tout le code, les commentaires, les noms de dossiers/fichiers et les documentations soient en anglais.
>
> Avant d'attaquer la logique, je veux monter proprement mon repo GitHub et l'architecture de base en couches avec un dossier Models pour les entités (Order, Product, Warehouse, Carrier et les modèles de vue), un dossier Exceptions pour les erreurs réseau et métier personnalisées, un dossier Data pour simuler les appels distants avec délais et pannes, un dossier Services pour la récupération asynchrone en parallèle, la gestion de timeout ou d'annulation et les analyses en LINQ, ainsi qu'un dossier UI pour l'affichage et le menu interactif en console.
>
> Je veux aussi inclure dès maintenant les fichiers liés au suivi de mon utilisation de l'IA dans le repo (par exemple un fichier AI_LOG.md ou un dossier docs/ avec le retour d'expérience) en y pré-remplissant déjà cette première étape d'architecture avec le prompt que je viens de t'envoyer, les outils utilisés et la structure préparée pour la suite (tâches déléguées, erreurs corrigées et bilan personnel).
>
> Pour cette première étape, je veux juste poser des fondations propres en me donnant les commandes terminal pour créer le projet C#, les dossiers, le .gitignore et initialiser Git, l'arborescence des fichiers recommandée dans chaque dossier, ainsi que le code des modèles, des exceptions, des interfaces, un README.md simple et le fichier de suivi IA déjà amorcé.
>
> Reste sur quelque chose de simple, lisible et idiomatique en C# moderne, sans coder la logique métier pour le moment.

**What the AI produced:**

- Terminal commands (project creation, folders, `.gitignore`, Git init)
- Folder tree and recommended files per folder
- Models (`Order`, `Product`, `Warehouse`, `Carrier`, `ShippingQuote`) and view models
- Custom exceptions: network (`DataSourceException` and subclasses) and business (`BusinessException` and subclasses)
- Interfaces for data sources (`Data/`) and services (`Services/`)
- `README.md` and this log

**Follow-up prompts (in French, verbatim):**

> peux-tu faire tout ça dans le dossier F:\Projets et l'ajouter en environnement de ce projet claude.

> fait le repo github aussi

I asked the AI (Claude Code, running on my PC) to apply the whole step itself: it created the .NET 8 project in a folder on my PC (`F:\Projets\ecommerce-flux-analyzer`), copied the generated files, ran `dotnet build` (0 errors, 0 warnings, no fix needed), initialized Git with a first commit, then created the GitHub repository (private) and pushed `main`.

**What I checked / changed myself:**

- I reviewed the whole architecture (folders, models, exceptions, interfaces) and it matches what I wanted.
- I reviewed the `README.md` and this AI log and they match what I wanted.
- The AI went a bit too far: it used C# features we have not covered in class yet and that I did not know (`record` types, `init` accessors, `sealed`, `IReadOnlyList` / `IReadOnlyDictionary`, collection expressions `[]`, a tuple list). I rewrote these parts myself with what I know: plain classes with `{ get; set; }` properties, `List<T>` and `Dictionary<TKey, TValue>` (rejected orders are now a `Dictionary<string, string>` of order id to reason). The AI then reviewed my changes: the project still builds with 0 errors and 0 warnings.

---

### Step 2 – _title_ (_date_)

**Goal:**

**Prompt:**

> _paste prompt_

**What the AI produced:**

**What I checked / changed myself:**

---

## Delegated tasks

Tasks given to the AI, with the prompt used (keep the 3 to 5 most representative for the report).

| # | Task | Prompt (short) | Result kept as is / modified / rejected |
|---|---|---|---|
| 1 | Base architecture and scaffolding | See Step 1 | Modified: records and advanced types rewritten as plain classes |
| 2 | | | |
| 3 | | | |

## Errors found and fixed

AI suggestions that were wrong or risky, and how they were corrected.
Topics to watch: deferred vs immediate LINQ execution, `Task` usage (no `.Result` / `.Wait()`), cancellation, exception handling (no empty `catch`).

| # | Problem in AI output | Why it was wrong | Fix applied |
|---|---|---|---|
| 1 | Step 1 models used `record`, `init`, `sealed`, read-only collections and `[]` | Not covered in class yet, I could not explain or maintain this code | Rewrote them as plain classes with `get; set;`, `List<T>` and `Dictionary<TKey, TValue>` |

## Personal review

_To write at the end of the project (what the AI helped with, where it was misleading, what I learned, how I would use it next time)._
