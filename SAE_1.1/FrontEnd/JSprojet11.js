async function chargerDistributeur() {
    try{
        const URL_SERVEUR = "http://localhost:8080/distri/1";
        const CLE_STOCKS = "distributeurStocks";
        let distributeur = null;


        const reponse = await fetch(URL_SERVEUR);
        f (!reponse.ok) {
            throw new Error("Erreur lors de la connexion au serveur");
        }
    }
}