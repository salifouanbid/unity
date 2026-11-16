# Données NASA utilisées par ASTRA

Cette première base utilise des données et constats scientifiques publics. Les valeurs de mission (énergie, oxygène, budget, score et coûts d’action) sont des valeurs pédagogiques paramétrables et ne sont pas présentées comme des spécifications de matériel spatial réel.

## 1. Terrain du scénario Gamma

Le scénario Gamma est fondé sur la mosaïque **South Pole LOLA DEM Mosaic** publiée par le Planetary Geology, Geophysics and Geochemistry Laboratory de la NASA/GSFC : couverture 87–90° sud, GeoTIFF de hauteur de surface à 5 m/pixel, coordonnées polaires stéréographiques et référence MOON_ME/DE421. La page indique aussi une erreur RMS typique de 30 à 55 cm pour la mosaïque.

Source : https://pgda.gsfc.nasa.gov/products/81

Dans le dépôt, ces faits sont représentés dans `data/scenarios/scenarios.json` par le profil `south_pole_shadowed_craters` et par les contraintes pédagogiques du scénario. Le fichier de 3,3 Go n’est pas copié dans Git pour ne pas rendre le dépôt inutilement lourd ; l’adaptateur moteur devra télécharger ou convertir un sous-ensemble validé du GeoTIFF avant de produire le niveau 3D.

## 2. Référence topographique complémentaire

La fiche NASA du **SLDEM2015** décrit un modèle numérique de terrain fusionnant les mesures altimétriques LOLA de la mission LRO avec les données de caméra terrain SELENE. Elle indique une couverture globale entre 60° sud et 60° nord, une résolution publiée jusqu’à 512 pixels par degré et une précision verticale typique de 3 à 4 m pour le produit combiné.

Source : https://pgda.gsfc.nasa.gov/products/54

Cette source est conservée comme base potentielle pour Alpha et Beta, tandis que Gamma utilise la mosaïque polaire LOLA dédiée.

## 3. Contexte scientifique de la glace lunaire

NASA décrit des indices de glace d’eau dans des régions polaires ombragées et rappelle que les résultats sont des observations scientifiques, pas une garantie que chaque zone contient de la glace. Le scénario Gamma suit cette précaution : le point `possible_ice_site` est une cible d’observation et non une récompense garantie.

Source : https://science.nasa.gov/moon/moon-water-and-ices/

## 4. Visualisation et noms de reliefs

La visualisation NASA du terrain du pôle Sud de la Lune précise que ses couleurs encodent l’altitude et qu’elle s’appuie sur des DEM LRO/LOLA et SLDEM2015. Elle est utilisée comme référence de présentation et de vocabulaire, pas comme texture copiée dans le dépôt.

Source : https://svs.gsfc.nasa.gov/5127

## 5. Règle de traçabilité

Toute future texture, hauteur, coordonnée ou zone scientifique importée dans le jeu devra ajouter son URL source, sa date de téléchargement, son format, sa licence ou ses conditions d’utilisation, ainsi que la transformation appliquée. Les données scientifiques et les simplifications de gameplay resteront séparées dans les fichiers de configuration.

## 6. Sources des quatre nouveaux profils

Le profil Mars utilise les informations NASA sur la gravité approximative, l’atmosphère fine riche en CO2, les températures, la poussière et les capacités documentées du rover Perseverance : https://science.nasa.gov/mars/facts/, https://science.nasa.gov/mission/mars-2020-perseverance/rover-components/ et https://www.jpl.nasa.gov/news/nasas-perseverance-drives-on-mars-terrain-for-first-time/.

Le profil d’astéroïde est explicitement celui de 101955 Bennu, étudié par OSIRIS-REx. Les données NASA décrivent une surface de type « rubble pile », des blocs, un régolithe très faiblement cohésif, une rotation d’environ 4,3 heures et l’absence d’atmosphère : https://science.nasa.gov/solar-system/asteroids/101955-bennu/facts/, https://science.nasa.gov/mission/osiris-rex/ et https://www.nasa.gov/missions/surprise-again-asteroid-bennu-reveals-its-surface-is-like-a-plastic-ball-pit/.

Le profil Europe utilise les informations NASA sur la gravité de surface, la glace, les fractures, le très faible environnement atmosphérique et l’exposition aux radiations : https://science.nasa.gov/jupiter/jupiter-moons/europa/europa-facts/ et https://science.nasa.gov/mission/europa-clipper/mission-science/. Les profondeurs, coefficients de friction, vitesses et limites de franchissement restent des paramètres de jeu.

Le profil Titan utilise les données NASA sur l’atmosphère dense d’azote et de méthane, la pression de surface, le froid, les dunes, les canaux, les lacs et les mers d’hydrocarbures : https://science.nasa.gov/saturn/moons/titan/facts/, https://science.nasa.gov/saturn/moons/titan/exploration/ et https://science.nasa.gov/mission/dragonfly/. La gravité précise n’est pas renseignée dans le sous-ensemble de pages vérifiées pour cette base et reste donc `null` dans le profil scientifique, au lieu d’être inventée.
