async function chargerDistributeur() {
    try{
        const URL_SERVEUR = "http://localhost:8080/distri/1";
        const CLE_STOCKS = "distributeurStocks";
        let distributeur = null;

        // Verification de serveur si il répond 
        const reponse = await fetch(URL_SERVEUR);
        f (!reponse.ok) {
            throw new Error("Erreur lors de la connexion au serveur");
        }
        // Récuperation des données fichier JSON
        distributeur = await reponse.json();
        console.log("Distributeur charge :", distributeur);
        initialiserStocks();
        afficherProduits(distributeurs);
    } catch (erreur)
    {
        console.error("Erreur", erreur);
        alert("Imposible de charger le distrubuteur. Verifiez que le seurveur est lance.");
    }
}
// Initialiser les stockes dans localStorage
function initialiserStocks() {
    const stocksExistants = localStorage.getItem(CLE_STOCKS);

    if (stocksExistants == null) {
        const stocks = distributeur.emplacements.map(emplacements => ({
            emplacements: emplacements.code,
            quantite: emplacements.stock
        }));

        localStorage.setItem(CLE_STOCKS, JSON.stringify({
            stocksProduits: stocks,
            stockPieces: distributeur.stockPieces
        }));
    }
}

// Récupérer les stocks locaux
function recupererStocks() {
    return JSON.parse(localStorage.getItem(CLE_STOCKS));
}