using System;
using System.Text;
using BackEnd.main;
using BackEnd.structures;
using BackEnd.menu;
namespace BackEnd.procedures;

/*---------------------------------

Fichier dedier que a des procedures

----------------------------------*/

public class DistriConf
{
    public static void ajouterDistributeur(List<Dist> list, Dist dist)
    {
        list.Add(dist);
    }
    public static void ajouterConfig(ref Dist distributeur)
    {
        distributeur.configuration.Add("nombreLignes" , 4);
        distributeur.configuration.Add("nombreColonnes" , 4);
        distributeur.configuration.Add("temperatureBoissons" , 6);
        distributeur.configuration.Add("temperaturePlats" , 4);
    }
    public static void ajouterProduit(ref Dist distributeur, Produit produit)
    {
        distributeur.produits.Add(produit);
    }
    public static void ajouterEmplacement(ref Dist distributeur, Emplacement emplacement)
    {
        distributeur.emplacements.Add(emplacement);
    }
    public static void ajouterPiece(ref Dist distributeur, Piece piece)
    {
        distributeur.stockPieces.Add(piece);
    }
    public static void modifDistributeur(ref Dist distributeur, string i, string? org, string? loc, bool? ac, int? md)
    {
        distributeur.id = i;
        distributeur.nomOrganisation = org;
        distributeur.localisation = loc;
        distributeur.actif = ac;
        distributeur.modePaiment = md;
    }
}
