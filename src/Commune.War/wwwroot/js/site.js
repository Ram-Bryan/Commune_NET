"use strict";

/* ------------------------------------------------------------------ */
/* Autocomplete APJ                                                   */
/* ------------------------------------------------------------------ */
(function () {
    function initialiserAutocompletion() {
        document.querySelectorAll("input[data-ac-classe]").forEach(function (champ) {
            if (champ.dataset.acInitialise === "true") return;
            const conteneur = champ.parentElement;
            const valeurCachee = document.getElementById(champ.dataset.acHidden);
            if (!conteneur || !valeurCachee) return;
            champ.dataset.acInitialise = "true";

            conteneur.classList.add("autocomplete-apj");
            const resultats = document.createElement("div");
            resultats.className = "autocomplete-apj__resultats";
            resultats.hidden = true;
            conteneur.appendChild(resultats);

            let requeteCourante = 0;

            function fermer() {
                resultats.replaceChildren();
                resultats.hidden = true;
            }

            function choisir(option) {
                champ.value = option.valeur || "";
                valeurCachee.value = option.id || "";
                valeurCachee.dispatchEvent(new Event("change", { bubbles: true }));
                const champsCibles = (champ.dataset.champRetourMapping || "").split(";");
                const valeursRetour = (option.retour || "").split(";");
                champsCibles.forEach(function (nom, index) {
                    if (!nom || !valeursRetour[index]) return;
                    const cible = document.getElementById(nom);
                    if (cible) cible.value = valeursRetour[index];
                });
                fermer();
            }

            function afficher(options) {
                resultats.replaceChildren();
                options.forEach(function (option) {
                    const bouton = document.createElement("button");
                    bouton.type = "button";
                    bouton.className = "autocomplete-apj__option";
                    bouton.dataset.id = option.id || "";
                    bouton.textContent = option.valeur || option.id || "";
                    bouton.addEventListener("mousedown", function (event) { event.preventDefault(); });
                    bouton.addEventListener("click", function () { choisir(option); });
                    resultats.appendChild(bouton);
                });
                resultats.hidden = options.length === 0;
                resultats.dispatchEvent(new CustomEvent("autocomplete-apj:affiche", { bubbles: true }));
            }

            champ.addEventListener("input", function () {
                valeurCachee.value = "";
                valeurCachee.dispatchEvent(new Event("change", { bubbles: true }));
                const texte = champ.value.trim();
                if (!texte) {
                    fermer();
                    return;
                }

                const numero = ++requeteCourante;
                const params = new URLSearchParams({
                    libelle: texte,
                    nomTable: champ.dataset.acTable || "",
                    classe: champ.dataset.acClasse || "",
                    colFiltre: champ.dataset.acColfiltre || champ.dataset.acValeur || "",
                    valeur: champ.dataset.acValeur || "",
                    affiche: champ.dataset.acAffiche || champ.dataset.acValeur || "",
                    champRetour: champ.dataset.champRetour || "",
                    ac_Where: champ.dataset.acWhere || "",
                    useMotcle: champ.dataset.acUsemotcle || "false"
                });

                fetch("/autocomplete?" + params.toString(), { headers: { Accept: "application/json" } })
                    .then(function (response) {
                        if (!response.ok) throw new Error("Autocomplete indisponible");
                        return response.json();
                    })
                    .then(function (data) {
                        if (numero !== requeteCourante) return;
                        afficher(data.valeure || []);
                    })
                    .catch(function () { if (numero === requeteCourante) fermer(); });
            });

            champ.addEventListener("keydown", function (event) {
                if (event.key === "Escape") fermer();
            });
            champ.addEventListener("blur", function () {
                window.setTimeout(fermer, 120);
            });

            const boutonRecherche = document.getElementById(champ.dataset.acHidden + "searchBtn");
            if (boutonRecherche) boutonRecherche.addEventListener("click", function () { champ.focus(); });
        });
    }

    window.initialiserAutocompleteAPJ = initialiserAutocompletion;

    if (document.readyState === "loading")
        document.addEventListener("DOMContentLoaded", initialiserAutocompletion);
    else
        initialiserAutocompletion();
})();

/* ------------------------------------------------------------------ */
/* Carte : socle commun                                                */
/* ------------------------------------------------------------------ */
(function () {
    const CENTRE = [-18.9137, 47.5361];
    const ZOOM = 12;
    const ATTRIBUTION = '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors';

    const styleCommune = { color: "#1f5f8b", weight: 2, fillColor: "#4f9cc9", fillOpacity: 0.16 };
    const styleCommuneSurvol = { color: "#14405e", weight: 3, fillColor: "#4f9cc9", fillOpacity: 0.32 };
    const styleCommuneFond = { color: "#1f5f8b", weight: 1.2, fillColor: "#4f9cc9", fillOpacity: 0.06 };
    const styleFokontany = { color: "#2f7d5c", weight: 1.5, fillColor: "#67b98e", fillOpacity: 0.14 };
    const styleFokontanySurvol = { color: "#1c523b", weight: 2.5, fillColor: "#67b98e", fillOpacity: 0.34 };
    const styleCible = { color: "#b8860b", weight: 3, fillColor: "#e0b64a", fillOpacity: 0.3 };
    const styleDessin = { color: "#b8860b", weight: 2.5, fillColor: "#e0b64a", fillOpacity: 0.22 };
    const styleTrace = { color: "#b8860b", weight: 2, fill: false, dashArray: "6 6" };
    const styleFermeture = { color: "#b8860b", weight: 2, fill: false, dashArray: "3 5", opacity: 0.75 };
    const styleSommet = { radius: 5, color: "#7a5a07", weight: 2, fillColor: "#fffdf5", fillOpacity: 1, bubblingMouseEvents: false };
    const stylePremierSommet = { radius: 7, color: "#1c523b", weight: 2, fillColor: "#67b98e", fillOpacity: 1, bubblingMouseEvents: false };

    function creerCarte(selecteur, centre, zoom) {
        const element = document.querySelector(selecteur);
        if (!element || typeof L === "undefined") return null;
        const carte = L.map(element, { scrollWheelZoom: true }).setView(centre || CENTRE, zoom || ZOOM);
        L.tileLayer("https://tile.openstreetmap.org/{z}/{x}/{y}.png", {
            maxZoom: 19,
            attribution: ATTRIBUTION
        }).addTo(carte);
        return carte;
    }

    function ajuster(carte, couche) {
        if (!carte || !couche) return;
        if (typeof couche.getBounds === "function") {
            const bounds = couche.getBounds();
            if (bounds && bounds.isValid()) {
                carte.fitBounds(bounds, { padding: [24, 24], maxZoom: 15 });
                return;
            }
        }
        if (typeof couche.getLatLng === "function") {
            carte.setView(couche.getLatLng(), 15);
        }
    }

    function lireJson(valeur) {
        if (!valeur || !valeur.trim()) return null;
        try {
            return JSON.parse(valeur);
        } catch (erreur) {
            return null;
        }
    }

    function dessinerGeojson(carte, geojson, options) {
        const couche = L.geoJSON(geojson, options || {}).addTo(carte);
        ajuster(carte, couche);
        return couche;
    }

    function charger(url) {
        return fetch(url, { headers: { "Accept": "application/json" } }).then(function (reponse) {
            if (!reponse.ok) throw new Error("Chargement impossible (" + reponse.status + ")");
            return reponse.json();
        });
    }

    function extraireAnneau(geojson) {
        if (!geojson) return null;
        if (geojson.type === "Feature") return extraireAnneau(geojson.geometry);
        if (geojson.type === "Polygon" && Array.isArray(geojson.coordinates) && Array.isArray(geojson.coordinates[0]))
            return geojson.coordinates[0];
        if (geojson.type === "MultiPolygon" && Array.isArray(geojson.coordinates) && geojson.coordinates.length
            && Array.isArray(geojson.coordinates[0]) && Array.isArray(geojson.coordinates[0][0]))
            return geojson.coordinates[0][0];
        return null;
    }

    /* Éditeur de polygone : clic = sommet, premier sommet = fermeture de la boucle */
    function creerEditeurPolygone(carte, options) {
        options = options || {};
        const zone = options.zone ? document.querySelector(options.zone) : null;
        const style = options.style || styleDessin;
        const groupe = L.featureGroup().addTo(carte);
        const points = [];
        let ferme = false;

        function arrondir(valeur) { return Math.round(valeur * 1e6) / 1e6; }

        function geometrie() {
            if (points.length < 3) return null;
            const anneau = points.map(function (point) {
                return [arrondir(point.lng), arrondir(point.lat)];
            });
            anneau.push(anneau[0].slice());
            return { type: "Polygon", coordinates: [anneau] };
        }

        function ecrire() {
            if (!zone) return;
            const geojson = geometrie();
            zone.value = geojson ? JSON.stringify(geojson) : "";
        }

        function cadrer() {
            if (points.length === 0) return;
            carte.fitBounds(L.latLngBounds(points), { padding: [24, 24], maxZoom: 16 });
        }

        function redessiner(modifie) {
            groupe.clearLayers();
            points.forEach(function (point, index) {
                const sommet = L.circleMarker(point, index === 0 ? stylePremierSommet : styleSommet);
                if (index === 0) {
                    sommet.bindTooltip("Premier point — cliquez pour fermer la boucle");
                    sommet.on("click", function (evenement) {
                        if (evenement.originalEvent) L.DomEvent.stopPropagation(evenement.originalEvent);
                        fermer();
                    });
                }
                sommet.addTo(groupe);
            });

            if (points.length >= 3 && ferme) {
                L.polygon(points, style).addTo(groupe);
            } else if (points.length >= 2) {
                L.polyline(points, styleTrace).addTo(groupe);
                if (points.length >= 3) {
                    L.polyline([points[points.length - 1], points[0]], styleFermeture).addTo(groupe);
                }
            }

            if (modifie !== false) ecrire();
        }

        function fermer() {
            if (points.length < 3) {
                window.alert("Placez au moins trois points sur la carte avant de fermer la boucle.");
                return false;
            }
            ferme = true;
            redessiner(true);
            cadrer();
            return true;
        }

        function ajouterPoint(latlng) {
            points.push(latlng);
            ferme = false;
            redessiner(true);
        }

        function annuler() {
            if (points.length === 0) return;
            points.pop();
            if (points.length < 3) ferme = false;
            redessiner(true);
        }

        function effacer() {
            points.length = 0;
            ferme = false;
            redessiner(true);
        }

        function charger(valeur) {
            const geojson = lireJson(valeur);
            const anneau = extraireAnneau(geojson);
            if (!anneau || anneau.length < 3) {
                points.length = 0;
                ferme = false;
                redessiner(false);
                return false;
            }
            points.length = 0;
            anneau.forEach(function (coordonnees) {
                if (!Array.isArray(coordonnees) || coordonnees.length < 2) return;
                const longitude = Number(coordonnees[0]);
                const latitude = Number(coordonnees[1]);
                if (!isFinite(longitude) || !isFinite(latitude)) return;
                points.push(L.latLng(latitude, longitude));
            });
            if (points.length > 3 && points[0].equals(points[points.length - 1])) points.pop();
            if (points.length < 3) {
                points.length = 0;
                redessiner(false);
                return false;
            }
            ferme = true;
            redessiner(false);
            cadrer();
            return true;
        }

        carte.on("click", function (evenement) { ajouterPoint(evenement.latlng); });

        return {
            fermer: fermer,
            ajouterPoint: ajouterPoint,
            annuler: annuler,
            effacer: effacer,
            charger: charger,
            cadrer: cadrer,
            premierPlan: function () { groupe.bringToFront(); },
            aGeometrie: function () { return points.length > 0; },
            points: points
        };
    }

    function brancherBoutons(editeur, options) {
        if (!editeur || !options) return;
        const lier = function (selecteur, action) {
            if (!selecteur) return;
            const bouton = document.querySelector(selecteur);
            if (bouton) bouton.addEventListener("click", action);
        };
        lier(options.boutonFermer, function () { editeur.fermer(); });
        lier(options.boutonAnnuler, function () { editeur.annuler(); });
        lier(options.boutonEffacer, function () { editeur.effacer(); });
    }

    /* Aperçu du GeoJSON saisi (commune / fokontany) */
    window.communePreview = function (selecteurCarte, selecteurTexte) {
        const carte = creerCarte(selecteurCarte);
        const zone = document.querySelector(selecteurTexte);
        if (!carte || !zone) return;
        let couche = null;

        function rafraichir() {
            if (couche) {
                carte.removeLayer(couche);
                couche = null;
            }
            const geojson = lireJson(zone.value);
            if (!geojson) return;
            try {
                couche = L.geoJSON(geojson, { style: styleCommune }).addTo(carte);
                ajuster(carte, couche);
            } catch (erreur) {
                /* aperçu silencieux : la validation serveur affichera le message */
            }
        }

        zone.addEventListener("change", rafraichir);
        zone.addEventListener("blur", rafraichir);
        rafraichir();
    };

    /* Aperçu d'un logement à partir de la longitude / latitude */
    window.apercuLogement = function (selecteurCarte, selecteurLon, selecteurLat) {
        const carte = creerCarte(selecteurCarte);
        const lon = document.querySelector(selecteurLon);
        const lat = document.querySelector(selecteurLat);
        if (!carte || !lon || !lat) return;
        let marqueur = null;

        function rafraichir() {
            if (marqueur) {
                carte.removeLayer(marqueur);
                marqueur = null;
            }
            const x = parseFloat(lon.value);
            const y = parseFloat(lat.value);
            if (!isFinite(x) || !isFinite(y)) return;
            marqueur = L.marker([y, x]).addTo(carte);
            carte.setView([y, x], 16);
        }

        lon.addEventListener("input", rafraichir);
        lat.addEventListener("input", rafraichir);
        rafraichir();
    };

    /* Saisie d'une commune : dessin du contour sur la carte */
    window.saisieCommune = function (selecteurCarte, selecteurGeojson, options) {
        const carte = creerCarte(selecteurCarte);
        if (!carte) return null;
        const editeur = creerEditeurPolygone(carte, { zone: selecteurGeojson, style: styleDessin });
        brancherBoutons(editeur, options);
        const zone = document.querySelector(selecteurGeojson);
        if (zone) editeur.charger(zone.value);

        charger("/geo/communes").then(function (collection) {
            (collection.features || []).forEach(function (feature) {
                L.geoJSON(feature, { style: styleCommuneFond, interactive: false }).addTo(carte);
            });
            editeur.premierPlan();
        }).catch(function () { /* repli silencieux */ });

        return editeur;
    };

    /* Saisie d'un fokontany : dessin + commune sélectionnée mise en avant */
    window.saisieFokontany = function (selecteurCarte, selecteurGeojson, selecteurCommune, options) {
        const carte = creerCarte(selecteurCarte);
        if (!carte) return null;
        const editeur = creerEditeurPolygone(carte, { zone: selecteurGeojson, style: styleDessin });
        brancherBoutons(editeur, options);
        const zone = document.querySelector(selecteurGeojson);
        const aGeometrie = zone ? editeur.charger(zone.value) : false;

        const champCommune = selecteurCommune ? document.querySelector(selecteurCommune) : null;
        const coucheCommunes = L.layerGroup().addTo(carte);
        const couchesCommunes = new Map();

        function surligner(idCommune, ajusterZoom) {
            couchesCommunes.forEach(function (couche, id) {
                couche.setStyle(id === idCommune ? styleCible : styleCommuneFond);
                if (id === idCommune) couche.bringToFront();
            });
            if (ajusterZoom && idCommune && couchesCommunes.has(idCommune)) {
                ajuster(carte, couchesCommunes.get(idCommune));
            }
            editeur.premierPlan();
        }

        charger("/geo/communes").then(function (collection) {
            (collection.features || []).forEach(function (feature) {
                const id = feature.properties && feature.properties.id;
                const couche = L.geoJSON(feature, { style: styleCommuneFond, interactive: false }).addTo(coucheCommunes);
                if (id) couchesCommunes.set(id, couche);
            });
            surligner(champCommune ? champCommune.value.trim() : "", !aGeometrie);
        }).catch(function () { /* repli silencieux */ });

        if (champCommune) {
            champCommune.addEventListener("change", function () {
                surligner(champCommune.value.trim(), true);
            });
        }

        return editeur;
    };

    /* Saisie d'un logement : fokontany mis en avant et point cliquable */
    window.saisieLogement = function (selecteurCarte, selecteurFokontany, selecteurLon, selecteurLat) {
        const carte = creerCarte(selecteurCarte);
        if (!carte) return;
        const champFokontany = document.querySelector(selecteurFokontany);
        const lon = document.querySelector(selecteurLon);
        const lat = document.querySelector(selecteurLat);
        let marqueur = null;
        let coucheFokontany = null;
        let requeteFokontany = 0;

        function cadrer() {
            const groupe = L.featureGroup();
            if (coucheFokontany) groupe.addLayer(coucheFokontany);
            if (marqueur) groupe.addLayer(marqueur);
            if (groupe.getLayers().length > 0) ajuster(carte, groupe);
        }

        function majMarqueur(longitude, latitude, centrer) {
            if (!isFinite(longitude) || !isFinite(latitude)) {
                if (marqueur) {
                    carte.removeLayer(marqueur);
                    marqueur = null;
                }
                return;
            }
            const position = [latitude, longitude];
            if (!marqueur) marqueur = L.marker(position).addTo(carte);
            else marqueur.setLatLng(position);
            if (centrer) carte.setView(position, Math.max(carte.getZoom(), 15));
        }

        function surlignerFokontany() {
            const numero = ++requeteFokontany;
            if (coucheFokontany) {
                carte.removeLayer(coucheFokontany);
                coucheFokontany = null;
            }
            const id = champFokontany ? champFokontany.value.trim() : "";
            if (!id) {
                cadrer();
                return;
            }
            charger("/geo/fokontany?id=" + encodeURIComponent(id)).then(function (collection) {
                if (numero !== requeteFokontany) return;
                const feature = (collection.features || [])[0];
                if (!feature) return;
                if (coucheFokontany) carte.removeLayer(coucheFokontany);
                coucheFokontany = L.geoJSON(feature, {
                    style: styleCible,
                    interactive: false
                }).addTo(carte);
                cadrer();
            }).catch(function () { /* repli silencieux */ });
        }

        function placer(position) {
            if (lon) lon.value = position.lng.toFixed(6);
            if (lat) lat.value = position.lat.toFixed(6);
            if (lon) lon.dispatchEvent(new Event("input", { bubbles: true }));
            if (lat) lat.dispatchEvent(new Event("input", { bubbles: true }));
            majMarqueur(position.lng, position.lat, true);
        }

        carte.on("click", function (evenement) { placer(evenement.latlng); });

        if (lon) lon.addEventListener("input", function () {
            majMarqueur(parseFloat(lon.value), parseFloat(lat ? lat.value : "NaN"), false);
        });
        if (lat) lat.addEventListener("input", function () {
            majMarqueur(parseFloat(lon ? lon.value : "NaN"), parseFloat(lat.value), false);
        });

        if (champFokontany) champFokontany.addEventListener("change", surlignerFokontany);

        function rafraichir() {
            const longitude = lon ? parseFloat(lon.value) : NaN;
            const latitude = lat ? parseFloat(lat.value) : NaN;
            majMarqueur(longitude, latitude, false);
            surlignerFokontany();
        }

        if (lon && lat) {
            const longitude = parseFloat(lon.value);
            const latitude = parseFloat(lat.value);
            if (isFinite(longitude) && isFinite(latitude)) {
                majMarqueur(longitude, latitude, false);
                carte.setView([latitude, longitude], 16);
            }
        }
        surlignerFokontany();

        return { rafraichir: rafraichir };
    };

    /* Fiche commune : commune et fokontany */
    window.ficheCommune = function (selecteurCarte, idCommune) {
        const carte = creerCarte(selecteurCarte);
        if (!carte) return;
        Promise.all([
            charger("/geo/communes"),
            charger("/geo/fokontany?idCommune=" + encodeURIComponent(idCommune))
        ]).then(function (resultats) {
            const commune = (resultats[0].features || []).find(function (f) {
                return f.properties && f.properties.id === idCommune;
            });
            const groupe = L.featureGroup();
            if (commune) {
                L.geoJSON(commune, {
                    style: styleCible,
                    onEachFeature: function (f, layer) { layer.bindPopup(f.properties.nom); }
                }).addTo(groupe);
            }
            (resultats[1].features || []).forEach(function (feature) {
                L.geoJSON(feature, {
                    style: styleFokontany,
                    onEachFeature: function (f, layer) { layer.bindPopup(f.properties.nom); }
                }).addTo(groupe);
            });
            if (groupe.getLayers().length > 0) {
                groupe.addTo(carte);
                ajuster(carte, groupe);
            }
        }).catch(function () { /* repli silencieux */ });
    };

    /* Fiche fokontany : commune en fond, fokontany ciblé, logements */
    window.ficheFokontany = function (selecteurCarte, idCommune, idFokontany) {
        const carte = creerCarte(selecteurCarte);
        if (!carte) return;
        Promise.all([
            charger("/geo/communes"),
            charger("/geo/fokontany?idCommune=" + encodeURIComponent(idCommune)),
            charger("/geo/logements?idFokontany=" + encodeURIComponent(idFokontany))
        ]).then(function (resultats) {
            const communes = resultats[0];
            const fokontanys = resultats[1];
            const logements = resultats[2];

            (communes.features || []).forEach(function (feature) {
                if (!feature.properties || feature.properties.id !== idCommune) return;
                L.geoJSON(feature, { style: styleCommune, interactive: false }).addTo(carte);
            });

            let cible = null;
            (fokontanys.features || []).forEach(function (feature) {
                const estCible = feature.properties && feature.properties.id === idFokontany;
                const couche = L.geoJSON(feature, {
                    style: estCible ? styleCible : styleFokontany,
                    onEachFeature: function (f, layer) {
                        layer.bindPopup(f.properties.nom);
                    }
                }).addTo(carte);
                if (estCible) cible = couche;
            });

            (logements.features || []).forEach(function (feature) {
                if (!feature.geometry || feature.geometry.type !== "Point") return;
                const coordonnees = feature.geometry.coordinates;
                if (!Array.isArray(coordonnees) || coordonnees.length < 2) return;
                L.marker([coordonnees[1], coordonnees[0]])
                    .addTo(carte)
                    .bindPopup(feature.properties.nom || feature.properties.id);
            });

            if (cible) ajuster(carte, cible);
        }).catch(function () { /* repli silencieux */ });
    };

    /* Fiche logement : fokontany surligné + marqueur */
    window.ficheLogement = function (selecteurCarte, idCommune, idFokontany, longitude, latitude) {
        const carte = creerCarte(selecteurCarte);
        if (!carte) return;

        let marqueur = null;
        if (typeof longitude === "number" && typeof latitude === "number") {
            marqueur = L.marker([latitude, longitude]).addTo(carte);
        }

        Promise.all([
            charger("/geo/fokontany?idCommune=" + encodeURIComponent(idCommune)),
            charger("/geo/logements?idFokontany=" + encodeURIComponent(idFokontany))
        ]).then(function (resultats) {
            const fokontanys = resultats[0];
            const logements = resultats[1];

            let cible = null;
            (fokontanys.features || []).forEach(function (feature) {
                if (!feature.properties || feature.properties.id !== idFokontany) return;
                cible = L.geoJSON(feature, {
                    style: styleCible,
                    onEachFeature: function (f, layer) { layer.bindPopup(f.properties.nom); }
                }).addTo(carte);
            });

            if (!marqueur) {
                (logements.features || []).forEach(function (feature) {
                    if (marqueur || !feature.geometry || feature.geometry.type !== "Point") return;
                    const coordonnees = feature.geometry.coordinates;
                    if (!Array.isArray(coordonnees) || coordonnees.length < 2) return;
                    if (feature.properties.nom) marqueur = L.marker([coordonnees[1], coordonnees[0]]).addTo(carte);
                });
            }

            if (cible) ajuster(carte, cible);
            else if (marqueur) carte.setView(marqueur.getLatLng(), 16);
        }).catch(function () { /* repli silencieux */ });
    };

    /* Fiche personne : fokontany surligné + marqueur du logement */
    window.fichePersonne = function (selecteurCarte, idCommune, idFokontany, longitude, latitude) {
        window.ficheLogement(selecteurCarte, idCommune, idFokontany, longitude, latitude);
    };

    /* Page carte : communes, puis fokontany, puis logements */
    window.cartePage = function (selecteurCarte) {
        const carte = creerCarte(selecteurCarte);
        if (!carte) return;

        const coucheCommunes = L.layerGroup().addTo(carte);
        const coucheFokontany = L.layerGroup().addTo(carte);
        const coucheLogements = L.layerGroup().addTo(carte);

        function stylerSurvol(layer, base, survol) {
            layer.on("mouseover", function () { layer.setStyle(survol); });
            layer.on("mouseout", function () { layer.setStyle(base); });
        }

        charger("/geo/communes").then(function (collection) {
            let premier = null;
            (collection.features || []).forEach(function (feature) {
                const couche = L.geoJSON(feature, {
                    style: styleCommune,
                    onEachFeature: function (f, layer) {
                        stylerSurvol(layer, styleCommune, styleCommuneSurvol);
                        layer.bindPopup("<strong>" + (f.properties.nom || f.properties.id) + "</strong>");
                        layer.on("click", function () {
                            coucheLogements.clearLayers();
                            charger("/geo/fokontany?idCommune=" + encodeURIComponent(f.properties.id))
                                .then(function (fokontanys) { afficherFokontanys(fokontanys); })
                                .catch(function () { });
                        });
                    }
                }).addTo(coucheCommunes);
                if (!premier) premier = couche;
            });
            if (premier) ajuster(carte, premier);
        }).catch(function () { });

        function afficherFokontanys(collection) {
            coucheFokontany.clearLayers();
            let premier = null;
            (collection.features || []).forEach(function (feature) {
                const couche = L.geoJSON(feature, {
                    style: styleFokontany,
                    onEachFeature: function (f, layer) {
                        stylerSurvol(layer, styleFokontany, styleFokontanySurvol);
                        layer.bindPopup("<strong>" + (f.properties.nom || f.properties.id) + "</strong>");
                        layer.on("click", function () {
                            coucheLogements.clearLayers();
                            charger("/geo/logements?idFokontany=" + encodeURIComponent(f.properties.id))
                                .then(function (logements) { afficherLogements(logements); })
                                .catch(function () { });
                        });
                    }
                }).addTo(coucheFokontany);
                if (!premier) premier = couche;
            });
            if (premier) ajuster(carte, premier);
        }

        function afficherLogements(collection) {
            (collection.features || []).forEach(function (feature) {
                if (!feature.geometry || feature.geometry.type !== "Point") return;
                const coordonnees = feature.geometry.coordinates;
                if (!Array.isArray(coordonnees) || coordonnees.length < 2) return;
                L.marker([coordonnees[1], coordonnees[0]])
                    .addTo(coucheLogements)
                    .bindPopup("Logement : " + (feature.properties.nom || feature.properties.id));
            });
        }
    };
})();

/* ------------------------------------------------------------------ */
/* Saisie d'acte : champs dépendants du type                           */
/* ------------------------------------------------------------------ */
window.acteSaisie = function () {
    const formulaire = document.getElementById("formulaire-acte");
    if (!formulaire) return;
    const type = document.getElementById("idtypeacte");
    const montant = document.getElementById("montant");
    if (!type) return;

    const aide = document.getElementById("aide-personnes");

    const aides = {
        NAISSANCE: "Une seule personne : le nouveau-né.",
        DECES: "Une seule personne : le défunt.",
        RESIDENCE: "Une seule personne : le titulaire.",
        CERTIFICATION: "Une seule personne : celle qui présente le document.",
        LEGALISATION: "Une seule personne : le signataire.",
        CIN: "Une seule personne : le titulaire.",
        MARIAGE: "Deux personnes : les deux époux.",
        DIVORCE: "Deux personnes : les deux époux.",
        DEMENAGEMENT: "Une ou plusieurs personnes : les personnes qui déménagent."
    };

    function visible(element, valeur) {
        if (!element || !element.dataset || !element.dataset.types) return true;
        return element.dataset.types.split(/\s+/).indexOf(valeur) !== -1;
    }

    function appliquer() {
        const valeur = type.value;
        formulaire.querySelectorAll("[data-types]").forEach(function (element) {
            let affiche = true;
            let courant = element;
            while (courant && courant !== document.body) {
                if (courant.dataset && courant.dataset.types && !visible(courant, valeur)) {
                    affiche = false;
                    break;
                }
                courant = courant.parentElement;
            }
            element.hidden = !affiche;
        });
        if (aide) aide.textContent = aides[valeur] || "Sélectionnez une ou plusieurs personnes selon le type d'acte.";

        const option = type.options[type.selectedIndex];
        if (montant && option && option.dataset.prix !== undefined) {
            const prix = option.dataset.prix;
            if (montant.value === "" || montant.dataset.auto === "1") {
                montant.value = prix;
                montant.dataset.auto = "1";
            } else {
                montant.dataset.auto = "0";
            }
        }
    }

    type.addEventListener("change", function () {
        if (montant) montant.dataset.auto = "1";
        appliquer();
    });
    if (montant) {
        montant.addEventListener("input", function () { montant.dataset.auto = "0"; });
    }

    formulaire.querySelectorAll(".lien-famille").forEach(function (lien) {
        lien.addEventListener("click", function (evenement) {
            evenement.preventDefault();
            const cibles = (lien.dataset.cibles || "").split(",").filter(Boolean);
            cibles.forEach(function (id) {
                const casee = formulaire.querySelector('input[name="PersonneIds"][value="' + id + '"]');
                if (casee) casee.checked = true;
            });
        });
    });

    appliquer();
};
