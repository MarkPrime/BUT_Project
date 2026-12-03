using System;
using System.Text;
using BackEnd.main;
using System.Text.Json;
using System.Text.Encodings.Web;
using BackEnd.structures;
using BackEnd.procedures;
namespace BackEnd.menu;

/*--------------------------------------------

Menu fonctions et procedures

---------------------------------------------*/

public class MenuFunctions
{
    public static bool menuPrincipale()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        // Les configurations pour Json Serializer
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
            IncludeFields = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping 
        };

        /*Declarations variables*/ 
        string saisie;
        int saisieNum;
        bool exit = false;
        List<Dist> lesDist;
        lesDist = new List<Dist>();
        
        /*Premiere affichage*/
        MenuProcedures.afficherMenuInit();
        if (!File.Exists("config.json"))
        {
            Console.WriteLine("X\t[WARNING]\nX\tLe fichier \"config.json\" n'a pas été détecté.");
            Console.WriteLine("X\tPour créer un, taper [1].\nX");
            Console.WriteLine("X\tTaper [x] pour quiter.\nX");
            Console.Write("X-----> ");
            saisie = Console.ReadLine() ?? "";
            switch (saisie)
            {
                case "1":
                    //Creation de Distributeur
                    while (!exit)
                    {
                        exit = MenuFunctions.creationDist(lesDist, options);
                    }
                    break;
                case "x":
                    Console.WriteLine("X\tSortie...");
                    Thread.Sleep(1000);
                    Console.Clear();
                    return true;
                default:
                    Console.WriteLine("X\tLe saisie n'est pas correct...");
                    Thread.Sleep(2000);
                    break;
            }
        }
        else
        {
            // les valeur de Json list
            string json = File.ReadAllText("config.json");
            lesDist = JsonSerializer.Deserialize<List<Dist>>(json, options) ?? new List<Dist>();
            while (!exit)
            {
                MenuProcedures.afficherMenuInit();
                MenuProcedures.afficherMenuPrincipale();
                Console.Write("X-----> ");
                saisie = Console.ReadLine() ?? "";
                switch (saisie)
                {
                    case "1":
                        MenuProcedures.afficherMenuInit();
                        MenuProcedures.afficherMenuLesDist();
                        MenuProcedures.afficherLesDists(lesDist);
                        Console.Write("X-----> ");
                        saisie = Console.ReadLine() ?? "";
                        switch (saisie)
                        {
                            case "1":
                                while (!exit)
                                {
                                    exit = MenuFunctions.creationDist(lesDist, options);
                                }
                                break;
                            case "2":
                                while (!exit)
                                {
                                    MenuProcedures.afficherMenuInit();
                                    MenuProcedures.afficherMenuModif();
                                    MenuProcedures.afficherLesDists(lesDist);
                                    Console.Write("X-----> ");
                                    if (int.TryParse(Console.ReadLine(), out saisieNum) && saisieNum > 0 && saisieNum <= lesDist.Count)
                                    {
                                        while (!exit)
                                        {
                                            exit = MenuFunctions.modifDist(saisieNum);
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("X\tLe saisie n'est pas correct...");
                                        Thread.Sleep(2000);
                                        exit = true;
                                    }
                                }
                                break;
                            case "x":
                                Console.WriteLine("X\tSortie...");
                                Thread.Sleep(200);
                                Console.Clear();
                                break;   
                            default:
                                Console.WriteLine("X\tLe saisie n'est pas correct...");
                                Thread.Sleep(2000);
                            break;
                        }
                        break;
                    case "2":
                        Console.WriteLine("X\tSuppresion...");
                        Thread.Sleep(1000);
                        File.Delete("config.json");
                        return false;
                    case "x":
                        Console.WriteLine("X\tSortie...");
                        Thread.Sleep(1000);
                        Console.Clear();
                        Console.ResetColor();
                        return true;
                    default:
                            Console.WriteLine("X\tLe saisie n'est pas correct...");
                            Thread.Sleep(2000);
                        break;
                }
            }
        }
        return false;
    }
    public static bool modifDist(int choix)
    {
        bool confirmer = false;
        while (!confirmer)
        {
            MenuProcedures.afficherMenuInit();
            Console.WriteLine(choix);
            Thread.Sleep(5000);
        }
        return true;
    }

    public static bool creationDist(List<Dist> lst, JsonSerializerOptions opt)
    {
        Dist dist;
        dist = new Dist();

        string objectsDistributeurs;
        bool confirmer = false;
        string? saisie;
        string? id_dist;
        string? nomOrgan;
        string? loc;
        bool? act;
        int? md;

        /*Creation de fichier*/
        File.WriteAllText("config.json", "{}");
        while (!confirmer)
        {
            /*Definition des variables*/
            id_dist = null;
            nomOrgan = null;
            loc = null;
            act = null;
            md = null;


            /*Entrer le id de distribureur*/
            MenuProcedures.afficherMenuInit();
            Console.WriteLine("X\tEntrer id de votre distributeur.\nX");
            Console.Write("X-----> ");
            id_dist = Console.ReadLine();
            if (id_dist == null || id_dist == "")
            {
                Console.WriteLine("X\tLa valeur ne peut pas étre null");
                Thread.Sleep(2000);
                return false;
            }
            else
            {
                DistriConf.modifDistributeur(ref dist,id_dist,nomOrgan,loc,act,md);
            }

            /*Entrer l'organisation*/
            MenuProcedures.afficherMenuInit();
            MenuProcedures.afficherMenuDistGeneral(dist);
            Console.WriteLine("X\tEntrer nom de organisation.\nX");
            Console.Write("X-----> ");
            nomOrgan = Console.ReadLine();
            DistriConf.modifDistributeur(ref dist,id_dist,nomOrgan,loc,act,md);
            
            /*Entrer localisation*/
            MenuProcedures.afficherMenuInit();
            MenuProcedures.afficherMenuDistGeneral(dist);
            Console.WriteLine("X\tEntrer localisation de distributeur.\nX");
            Console.Write("X-----> ");
            loc = Console.ReadLine();
            DistriConf.modifDistributeur(ref dist,id_dist,nomOrgan,loc,act,md);

            /*Entrer is_actif*/
            while (!confirmer)
            {
                MenuProcedures.afficherMenuInit();
                MenuProcedures.afficherMenuDistGeneral(dist);
                Console.WriteLine("X\tEntrer état de votre distributeur.\nX\t[Y] - en servise,\nX\t[X] - hors servise\nX");
                Console.Write("X-----> ");
                saisie = Console.ReadLine() ?? "";
                switch (saisie)
                {
                    case "Y":
                        act = true;
                        confirmer = true;
                        break;
                    case "X":
                        act = false;
                        confirmer = true;
                        break;
                    default:
                        Console.WriteLine("X\tLe saisie n'est pas correct...");
                        Thread.Sleep(2000);
                        break;
                }
                DistriConf.modifDistributeur(ref dist,id_dist,nomOrgan,loc,act,md);
            }
            confirmer = false;

            /*Entrer modePaiment*/
            while (!confirmer)
            {
                MenuProcedures.afficherMenuInit();
                MenuProcedures.afficherMenuDistGeneral(dist);
                MenuProcedures.afficherMenuModePaiment();
                Console.Write("X-----> ");
                saisie = Console.ReadLine();
                switch (saisie)
                {
                    case "1":
                        md = 1;
                        confirmer = true;
                        break;
                    case "2":
                        md = 2;
                        confirmer = true;
                        break;
                    case "3":
                        md = 3;
                        confirmer = true;
                        break;
                    case "4":
                        md = 4;
                        confirmer = true;
                        break;
                    case "5":
                        md = 5;
                        confirmer = true;
                        break;
                    case "6":
                        md = 6;
                        confirmer = true;
                        break;
                    case "7":
                        md = 7;
                        confirmer = true;
                        break;
                    default:
                        Console.WriteLine("X\tLe saisie n'est pas correct...");
                        Thread.Sleep(2000);
                        break;
                }
                DistriConf.modifDistributeur(ref dist,id_dist,nomOrgan,loc,act,md);
            }
            confirmer = false;

            /*Confirmation*/
            while (!confirmer)
            {
                MenuProcedures.afficherMenuInit();
                MenuProcedures.afficherMenuDistGeneral(dist);
                Console.WriteLine("X\tVoulez-vous confirmer?\nX\t[Y] - OUI\nX\t [X] - NON\nX");
                Console.Write("X-----> ");
                saisie = Console.ReadLine();
                switch (saisie)
                {
                    case "Y":
                        Console.WriteLine("X\tEcriture information dans fichier...");
                        // Ajout de distributeur dans la liste
                        lst.Add(dist);
                        // Serialisation dans le Objet Json les Structures
                        objectsDistributeurs = JsonSerializer.Serialize(lst, opt);
                        // Ecrire Objet choisi dans le Fichier Json
                        File.WriteAllText("config.json", objectsDistributeurs);
                        Thread.Sleep(1000);
                        return true;
                    case "X":
                        return false;
                    default:
                        Console.WriteLine("X\tLe saisie n'est pas correct...");
                        Thread.Sleep(2000);
                        break;
                }
            }
        }
        return false;
    }
}

public class MenuProcedures
{
    public static void afficherMenuInit()
    {
        Console.Clear();
        Console.WriteLine("X-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-Y-X\nX");
        Console.WriteLine("X\tGestion des distributeurs\nX");
        Console.WriteLine("X==============================================================\nX");
    }
    public static void afficherMenuPrincipale()
    {
        Console.WriteLine("X\t[1] - Voir les distributeurs.");
        Console.WriteLine("X\t[2] - Supprimer la configuration.");
        Console.WriteLine("X\t[x] - Sortir de Application.\nX");
    }
    public static void afficherMenuDistGeneral(Dist distributeur)
    {
        Console.WriteLine($"X\tId de Distributeur : {distributeur.id}");
        Console.WriteLine($"X\tNom d'organisation : {distributeur.nomOrganisation}");
        Console.WriteLine($"X\tLocalisation : {distributeur.localisation}");
        Console.WriteLine($"X\tEn service : {distributeur.actif}");
        Console.WriteLine($"X\tModes de paiment : {distributeur.modePaiment}\nX");
    }
    public static void afficherMenuModePaiment()
    {
        Console.WriteLine("X\t[1] - En liquide uniquement.");
        Console.WriteLine("X\t[2] - Par CB uniquement.");
        Console.WriteLine("X\t[3] - En liquide + CB.");
        Console.WriteLine("X\t[4] - Sans contact uniquement.");
        Console.WriteLine("X\t[5] - En liquide + sans contact.");
        Console.WriteLine("X\t[6] - Par CB + sans contact.");
        Console.WriteLine("X\t[7] - Tout les modes de paiment.\nX");
    }
    public static void afficherMenuLesDist()
    {
        Console.WriteLine("X\t[1] - Creé un nouveau distributeur.");
        Console.WriteLine("X\t[2] - Configurer Distributeur.");
        Console.WriteLine("X\t[3] - Supprimer Distributeur.");
        Console.WriteLine("X\t[x] - Revenir.\nX");
    }
    public static void afficherLesDists(List<Dist> lesDists)
    {
        Console.WriteLine($"X\tTotale des distributeurs : {lesDists.Count}\nX");
        foreach (Dist dist in lesDists)
        {
            Console.WriteLine("X\t" + (lesDists.IndexOf(dist) + 1) + ")Distributeur :" + dist.id);
            Console.WriteLine("X\t  Organisation :" + dist.nomOrganisation);
            Console.WriteLine("X\t  Localisation :" + dist.localisation);
            Console.WriteLine("X\t  Status :" + dist.actif);
            if (dist.configuration == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("X\t [WARNING]\nX\t  Manque de Configuration.");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("X");
            }
            else
            {
                Console.WriteLine("X");
            }
        }
    }
    public static void afficherMenuModif()
    {
        Console.WriteLine("X\tChoisisez le distributeur :\nX");
    }
}