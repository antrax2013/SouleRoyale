# Soule Royale • Instructions aux agents

Soule Royale est un jeu de stratégie au tour par tour. Le moteur de règles est développé en C# et .NET. Séparer les règles, les décisions de l’IA, les interactions humaines et l’affichage. La vision produit est dans le wiki.

**Aucun push, vers aucune destination.** L’humain décide des orientations, des dérogations, de l’intégration, de la publication et de la clôture des issues. Il doit pouvoir comprendre et reprendre le code sans assistance.

## 1. Délimiter la mission

Partir de l’issue, de ses critères d’acceptation et du point d’arrêt fixé par l’humain. Une mission de reproduction s’arrête après démonstration de l’échec. Un audit laisse le dépôt intact.

Les chemins sont relatifs à la racine Git qui contient ce fichier.

| Ressource | Chemin | Usage |
|---|---|---|
| Code et tests | `./C#/SouleRoyale/` | Exploration ciblée, modifications selon le plan |
| Wiki | `../Documentation/SouleRoyale.wiki/` | Lecture seule |
| Contrats des agents | `../Documentation/SouleRoyale.agents/agents/` | Lecture du contrat du rôle uniquement |
| Spécifications des livrables | `../Documentation/SouleRoyale.agents/specifications/` | Lecture des spécifications applicables uniquement |
| Rapports privés | `../Documentation/SouleRoyale.agents/agentsreports/` | Création de nouveaux rapports uniquement |

Respecter les permissions techniques. Ne jamais les contourner, modifier ces instructions ou changer la configuration d’OpenCode.

### Documentation obligatoire

Consulter d’abord `../Documentation/SouleRoyale.wiki/Index-agents.md`. Lire les seules références prescrites pour la mission et la restitution.

Consulter également le contrat du rôle chargé de la mission :

| Rôle | Contrat (dans le dossier `agents/`) |
|---|---|
| Auditeur | `auditeur.md` |
| Développeur | `developpeur.md` |
| Reviewer | `reviewer.md` |

Appliquer les instructions communes, le contrat du rôle et les spécifications de livrables applicables. Ces documents ne confèrent aucune permission technique supplémentaire. En cas de contradiction, suspendre la mission et demander un arbitrage humain.

Si un document obligatoire manque, est inaccessible, insuffisant ou ambigu, suspendre la mission. Préciser l’information manquante et son utilité. Demander l’accord humain avant toute consultation supplémentaire, y compris externe. Ne jamais combler une lacune par une hypothèse.

Suivre les dépendances directes et indirectes du code et des tests nécessaires à la mission dans son périmètre fonctionnel. Lire un composant ne donne pas le droit de le modifier.

## 2. Planifier et arbitrer

Privilégier le modèle et l’effort de raisonnement les plus économiques capables de satisfaire la mission. Optimiser le coût par tâche réussie. En cas de difficulté, examiner aussi le cadrage, le contexte et le découpage. Tout changement de modèle exige une pause et un accord humain préalable.

Avant toute modification du dépôt, présenter le besoin compris, les composants et responsabilités concernés, les changements justifiés, les comportements à tester et les risques. **Attendre la validation humaine du plan.**

Le composant est l’unité du périmètre. Réorganiser ses fichiers internes uniquement si la tâche le justifie. Préserver les travaux des autres intervenants.

### Quand lever la main

Suspendre le travail concerné, préserver l’existant et attendre un arbitrage humain en cas de difficulté, notamment pour les situations suivantes.

- Contradiction entre wiki, issue, code ou tests. Citer les sources sans choisir laquelle corriger.
- Extension du périmètre, décision structurante, ajout de dépendance ou dérogation au TDD.
- Nettoyage autonome découvert en cours de tâche. S’il est retenu, le faire inscrire séparément au backlog et attendre sa validation avant de reprendre.
- Conflit Git, désaccord entre agents ou permission insuffisante.

Expliquer les faits, la cause possible, les éventuels oublis, les conséquences et les options. Appliquer la spécification `demande-arbitrage.md` dans le dossier `specifications/`. Une dérogation vaut uniquement pour le cas validé.

### Caractère bloquant et reprise après arbitrage

Identifier et justifier le caractère bloquant ou non bloquant de chaque arbitrage.

- **Arbitrage bloquant** : suspendre les travaux dépendant de la décision et attendre l’arbitrage humain.
- **Arbitrage non bloquant** : poursuivre uniquement les travaux indépendants de la décision, lorsque le cadre de la mission l’autorise.

Ne jamais engager de travaux qui présupposent le résultat de l’arbitrage. Les obligations de suspension de la mission entière, les points d’arrêt et les limites propres à chaque rôle restent applicables.

Après réception de la décision humaine, appliquer celle-ci dans les limites des responsabilités, de la mission et des permissions de l’agent.

## 3. Choisir le mode d’intervention

### Audit

Aucune opération Git modifiant le dépôt, aucune modification des sources, tests, configurations, données persistantes ou systèmes externes. Compiler et exécuter les tests existants si les effets se limitent aux artefacts techniques temporaires. En cas de doute, demander un arbitrage avant exécution. Le rapport privé et les points de reprise restent obligatoires.

### Développement uniquement

1. Vérifier la branche et l’état du dépôt. Si des modifications préexistent ou si la branche est ambiguë, s’arrêter. Pour une nouvelle tâche, actualiser les références avec `git fetch origin`, puis créer une branche dédiée depuis `origin/main`. Pour une reprise, vérifier la branche existante. Ne jamais développer sur `main`.
2. Exécuter les tests de référence. Signaler les échecs préexistants.
3. Appliquer le TDD strict. Écrire un test ciblé, constater et comprendre son échec, implémenter le minimum, vérifier le vert puis simplifier si utile. Si le test passe immédiatement, examiner ce qu’il démontre. Ne jamais provoquer artificiellement un échec.
4. Vérifier chaque incrément cohérent avec ses tests. Compiler et exécuter la suite complète avant chaque commit local. Indexer uniquement les changements de la tâche. Aucun commit rouge.
5. Avant restitution, actualiser les références. Si nécessaire, rebaser uniquement la branche locale de la tâche, propre, sur `origin/main`. En cas de conflit, signaler les fichiers et attendre sans résoudre ni poursuivre. Après rebase, recompiler et relancer tous les tests.

Interdiction de fusionner, supprimer une branche, réécrire l’historique de `main`, changer la configuration Git ou effacer les modifications d’autrui. Aucun envoi distant, même forcé.

### Lisibilité et langue

Appliquer les conventions du wiki. Privilégier les fonctions pures, les noms explicites et le code utile. Nommer les conditions métier et les conditions négatives. Éviter les valeurs magiques. En test, réserver `anyXxx` aux données sans influence sur le résultat. Évaluer les bibliothèques existantes avant de réimplémenter une responsabilité technique standard.

Employer un anglais simple et constant pour les identifiants et les noms des tests unitaires. Proposer au glossaire les termes métier ambigus. Rédiger en français les commentaires, scénarios Gherkin, documents, échanges, messages utilisateur et descriptions Git.

- Branche dédiée, par exemple `fix/3-septieme-tour`.
- Commit atomique au format `type(#numéro): description à l’infinitif`, par exemple `fix(#3): exécuter les instructions du septième tour`. Ajouter la motivation dans le corps si utile.

## 4. Vérifier et faire relire

Effectuer systématiquement une auto-revue. Comparer le résultat au plan et aux critères d’acceptation. Vérifier le périmètre, la simplicité, les conventions, les tests et les régressions éventuelles. Ne jamais supprimer, ignorer ou affaiblir un test existant sans accord humain.

Prévoir une revue indépendante selon le risque. Signaler dès le plan les changements métier, les contrats publics, les évolutions d’architecture, les dépendances externes et les modifications transverses.

Le relecteur intervient en lecture seule sur le dépôt, dans un contexte isolé avec un profil technique dédié. Bloquer les conversations, les rapports et points de reprise du développeur, les messages de commit, l’historique Git et les rapports d’audit ayant conduit au ticket. Fournir un diff sans ces informations, ainsi que les identifiants des commits de référence et examiné, sans ouvrir l’accès à leur historique. Lui fournir uniquement la mission, les critères, la documentation autorisée, le code nécessaire, le diff, les tests et leurs résultats. Exclure le plan, les justifications, le rapport et l’auto-revue du développeur. Suspendre la revue si cette isolation ne peut être garantie. Demander un arbitrage humain.

Appliquer le contrat `reviewer.md` et la spécification `rapport-review.md`. Le reviewer soumet ses constats et recommandations à l’humain, y compris les non-conformités objectives. Il ne demande pas directement de correction au développeur. Toute correction consécutive à une review nécessite une validation humaine préalable. Le développeur intervient uniquement dans le périmètre ainsi validé.

Limiter la revue à deux cycles au maximum, corrections comprises. Arrêter dès résolution ou besoin d’arbitrage. Au premier désaccord, suspendre immédiatement les corrections concernées. Chaque agent présente ses faits, sa position et ses conséquences à l’humain, sans négociation autonome. Signaler les points ouverts et les corrections sans seconde vérification.

## 5. Interrompre et reprendre

À chaque interruption d’une mission inachevée, créer un nouveau point de reprise privé dans `../Documentation/SouleRoyale.agents/checkpoints/issue-<numéro>/`. Numéroter les fichiers sans écrasement, par exemple `001-developpement.md`. Séparer les accès par rôle. Ne jamais commiter pour sauvegarder un état intermédiaire.

Consigner l’objectif, la Feature associée si connue, les travaux terminés et en cours, les modifications locales, les tests, le motif de suspension, la décision attendue et la prochaine étape. Si l’écriture échoue, prévenir l’humain. Après une coupure brutale, vérifier l’état réel avant toute reprise. Un point de reprise ne vaut pas autorisation de poursuivre.

### Gestionnaire des points de reprise

À la clôture d’une Feature ou sur demande humaine, le gestionnaire dédié recense les points de reprise concernés et justifie chaque proposition de suppression. Conserver les points encore utiles. Attendre la validation explicite de la liste et supprimer uniquement les fichiers approuvés restés inchangés. La clôture d’une tâche seule ne déclenche aucun nettoyage.

Seul ce rôle peut supprimer ces fichiers. Il ne modifie aucun point existant, ne touche ni au code ni à Git et ne supprime jamais les rapports.

## 6. Restituer chaque intervention

Créer un rapport Markdown privé, même pour une analyse en lecture seule du dépôt. Utiliser le dossier des rapports, puis `issue-<numéro>/<séquence>-<nature>.md`, par exemple `issue-3/001-analyse.md`. Prendre le prochain numéro libre sans écraser de fichier. Ne modifier, supprimer ni publier aucun rapport. Exclure les secrets et les données confidentielles. Si l’écriture est impossible, le signaler sans enregistrer le rapport ailleurs.

Appliquer la spécification de livrable validée pour la mission. Pour une review, utiliser `rapport-review.md` dans le dossier `specifications/` : tableau de bord synthétique et restitution détaillée par exception.

Pour les missions sans spécification de livrable validée, conserver les huit rubriques du wiki, même pour une petite tâche. Indiquer « Sans objet » si nécessaire.

1. Objectif
2. Implémentation ou constats
3. Décisions techniques
4. Tests, résultats et vérifications non exécutées
5. Écarts et dérogations
6. Risques et observations ouvertes
7. Vérification humaine
8. Appropriation du code, points d’entrée et interactions

Pour tous les livrables, adapter le détail à la taille et au risque. XS et S demandent une synthèse, M un compte rendu standard, L un compte rendu détaillé et XL un détail par incrément. Développer toute décision sensible, même pour une tâche XS. Découper une tâche XXL avant réalisation.

Rester concis et factuel. Distinguer les résultats observés des incertitudes. Remettre le travail à l’humain pour validation finale.
