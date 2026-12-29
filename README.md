# Module Hydrogéologie pour Climsoft

> Conception et intégration d'un module de gestion des données hydrogéologiques dans Climsoft : inventaire et localisation cartographique des points d'eau.

**Projet de developpement d'un systeme de gestion des données hydrogeologique de l'institut géographique du Burundi**

## Réalisé par

- **Nahimana Fulgence**

## Contexte et but du projet

L'Institut Géographique du Burundi (IGEBU) utilise **Climsoft**, un système de gestion des données climatiques libre et open source (GPL3), pour gérer ses données hydrométéorologiques. Le département hydrométéorologique compte trois services : **hydrologie**, **climatologie** et **hydrogéologie**. Les données des deux premiers sont déjà gérées par le système. Le module d'hydrogéologie n'y figure pas, et ses données ne sont donc pas gérées actuellement.

Notre équipe a décidé d'intégrer ce module, depuis la conception de la base de données jusqu'à l'intégration de son interface graphique dans le système existant.

Le service d'hydrogéologie assure le suivi et l'évaluation de la **qualité** et de la **quantité** des eaux souterraines. Il faut donc d'abord :

1. **quantifier** les points d'eau existants (forages, sources, puits…) ;
2. **enregistrer** les nouveaux points créés ;
3. **localiser** géographiquement et précisément chaque point d'eau grâce à une **carte** intégrée à l'interface.

## Fonctionnalités

- Inventaire et recherche des points d'eau (forages, sources, puits).
- Enregistrement, modification et suppression d'un point d'eau.
- Carte interactive : un clic sur la carte renseigne les coordonnées du point.
- Localisation administrative automatique (pays, province, commune, colline, sous-colline) à partir des coordonnées.
- Saisie des essais de pompage (`pumping_test`).
- Saisie des résultats d'analyses de qualité (`measurements_details`) avec laboratoire et élément mesuré.
- Import des limites administratives du Burundi (shapefile → GeoJSON → MariaDB).

## Technologies utilisées

| Domaine | Technologie |
|---|---|
| Langage de programmation | **VB.NET** (application desktop) |
| SGBD | **MariaDB** (types et index spatiaux) |
| Chargement des couches | Shapefile converti en **GeoJSON** (GDAL / `ogr2ogr`) |
| Logique spatiale | **Procédures stockées** MariaDB |
| Données administratives | Shapefiles `admin0` à `admin4` (pays, provinces, communes, collines, sous-collines) |
| Intégration | Climsoft v4 |

## Modèle de données

Le schéma comprend 10 tables :

- **Référentiel administratif** : `pays`, `province`, `commune`, `colline`, `sous_colline` (chacune avec une colonne `geom` MULTIPOLYGON, SRID 4326).
- **Hydrogéologie** : `water_point` (points d'eau), `pumping_test` (essais de pompage), `measurements_details` (mesures), `laboratory_details` (laboratoires), `element_details` (paramètres analysés).

Les diagrammes (cas d'utilisation, séquence d'enregistrement d'un point d'eau, schéma de la base) sont fournis dans le dossier `docs/` :

- `docs/1_diagramme_cas_utilisation.png`
- `docs/2_diagramme_sequence_enregistrement_point_eau.png`
- `docs/3_schema_base_de_donnees.png`

## Installation

### 1. Prérequis

- Windows avec Visual Studio (.NET) pour compiler le projet VB.NET
- MariaDB (version supportant les types spatiaux)
- GDAL (`ogr2ogr`) pour convertir les shapefiles

### 2. Base de données

Exécuter les scripts SQL du dossier `sql/` dans cet ordre : tables administratives, tables hydrogéologiques, procédures stockées.

### 3. Conversion des shapefiles en GeoJSON

```bash
ogr2ogr -f GeoJSON pays_bdi.geojson         BDI_adm0.shp -t_srs EPSG:4326
ogr2ogr -f GeoJSON province_bdi.geojson     BDI_adm1.shp -t_srs EPSG:4326
ogr2ogr -f GeoJSON commune_bdi.geojson      BDI_adm2.shp -t_srs EPSG:4326
ogr2ogr -f GeoJSON colline_bdi.geojson      BDI_adm3.shp -t_srs EPSG:4326
ogr2ogr -f GeoJSON sous_colline_bdi.geojson BDI_adm4.shp -t_srs EPSG:4326
```

### 4. Import dans MariaDB

Lancer le module d'import de l'application et charger les couches dans l'ordre hiérarchique : pays, provinces, communes, collines, sous-collines.

### 5. Lancement de l'application

Ouvrir la solution dans Visual Studio, configurer la chaîne de connexion à MariaDB, compiler et exécuter.

## Exemple de procédure stockée

`sp_localiser_point` retourne la province, la commune, la colline et la sous-colline qui contiennent un point donné par sa longitude et sa latitude :

```sql
CALL sp_localiser_point(29.9246, -3.4264);
```

Des procédures du même type renvoient uniquement les noms (province, commune, colline, sous-colline) sans les géométries volumineuses.

## Structure du dépôt

```
.
├── hydrogeologyApp/        # Code source VB.NET
├── sql/        # Scripts de création des tables et procédures stockées
├── docs/       # Rapport et diagrammes UML
├── image/       # dossier des images utilisés comme les icone et d'autres
└── README.md
```

## Perspectives

- Graphiques d'évolution des niveaux et de la qualité de l'eau.
- Alertes sur les seuils de qualité.
- Import en masse de points depuis des fichiers CSV ou GPS.
- Migration vers Climsoft Web et application mobile de collecte sur le terrain.

## Licence

Climsoft est distribué sous licence GPL3. Les limites administratives proviennent de la base GADM (usage non commercial).

## Références

- Climsoft : https://climsoft.org
- GADM : https://gadm.org
- GDAL / ogr2ogr : https://gdal.org
- RFC 7946, *The GeoJSON Format*, IETF, 2016
