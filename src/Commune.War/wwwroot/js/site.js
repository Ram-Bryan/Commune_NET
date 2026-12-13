"use strict";

/* ------------------------------------------------------------------ */
/* Carte : socle commun                                                */
/* ------------------------------------------------------------------ */
(function () {
    const CENTRE = [-18.9137, 47.5361];
    const ZOOM = 12;
    const ATTRIBUTION = '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors';

    const styleCommune = { color: "#1f5f8b", weight: 2, fillColor: "#4f9cc9", fillOpacity: 0.16 };
    const styleCommuneSurvol = { color: "#14405e", weight: 3, fillColor: "#4f9cc9", fillOpacity: 0.32 };
    const styleFokontany = { color: "#2f7d5c", weight: 1.5, fillColor: "#67b98e", fillOpacity: 0.14 };
    const styleFokontanySurvol = { color: "#1c523b", weight: 2.5, fillColor: "#67b98e", fillOpacity: 0.34 };
    const styleCible = { color: "#b8860b", weight: 3, fillColor: "#e0b64a", fillOpacity: 0.3 };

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

    /* Fiche commune : polygone de la commune */
    window.ficheCommune = function (selecteurCarte, idCommune) {
        const carte = creerCarte(selecteurCarte);
        if (!carte) return;
        charger("/geo/communes").then(function (collection) {
            const feature = (collection.features || []).find(function (f) {
                return f.properties && f.properties.id === idCommune;
            });
            if (!feature) return;
            const couche = L.geoJSON(feature, {
                style: styleCible,
                onEachFeature: function (f, layer) {
                    layer.bindPopup(f.properties.nom);
                }
            }).addTo(carte);
            ajuster(carte, couche);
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
