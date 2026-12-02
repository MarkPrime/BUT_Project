using System;
using System.Text;
using System.Text.Json;
using System.Text.Encodings.Web;
using BackEnd.structures;
using BackEnd.procedures;
using BackEnd.menu;
namespace BackEnd.main;

/*--------------------------------------------

Application de configuratoin des distributeurs

---------------------------------------------*/

public class Programme
{
    public static void Main()
    {
        /*Declarations structures*/ 
        Produit produit1;
        Emplacement emp1;
        Piece piece1;

        bool exit = false;

        while (!exit)
        {
            exit = MenuFunctions.menuPrincipale();
        }

        // Creation des Structures
        produit1 = new Produit("BOI001", "Eau minérale", "Boutelle d'eau minérale 50cl", "Boisson", 1.00m);
        emp1 = new Emplacement("A1", "BOI001", 8, 10);
        piece1 = new Piece(0.20m, 20);
    }
}