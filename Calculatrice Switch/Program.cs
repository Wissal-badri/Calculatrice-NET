//Importation de l'espace de noms System pour utiliser les fonctionnalités de base du langage C#
using System;
// Déclaration de la classe Program
class Program
{
    // Point d'entrée de l'application
    static void Main()
    {
        // Déclaration des variables pour stocker les résultats
        double resultat1 = 0;
        double resultat2 = 0;

        // Label pour répéter la première opération en cas d'erreur
        DebutOperation1:
        // Bloc try pour capturer les erreurs possibles
        try
        {
            // ========== PREMIÈRE OPÉRATION ==========
            // Déclaration des variables 
            double num1;
            double num2;
            // Déclaration de la variable pour le choix de l'opération
            int choix;
            // Afficher le titre de la première opération
            Console.WriteLine("===== PREMIÈRE OPÉRATION =====\n");
            // Afficher le message demandant le premier nombre
            Console.Write("Entrez le premier nombre : ");
            // Lire et convertir l'entrée en nombre décimal et le stocker dans num1
            num1 = double.Parse(Console.ReadLine());
            // Afficher le message demandant le deuxième nombre
            Console.Write("Entrez le deuxième nombre : ");
            // Lire et convertir l'entrée en nombre décimal et le stocker dans num2
            num2 = double.Parse(Console.ReadLine());
            Console.WriteLine("\nChoisissez une opération :");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Soustraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.Write("Votre choix : ");
            // Lire et convertir l'entrée en nombre entier et le stocker dans choix
            choix = int.Parse(Console.ReadLine());
            // Initialiser resultat1 à 0
            resultat1 = 0;
            // Début de la structure switch pour vérifier la valeur de choix
            switch (choix)
            {
                // Si le choix est 1
                case 1:
                    resultat1 = num1 + num2;
                    Console.WriteLine("Résultat 1 : " + resultat1);
                    break;
                // Si le choix est 2
                case 2:
                    resultat1 = num1 - num2;
                    Console.WriteLine("Résultat 1 : " + resultat1);
                    break;
                // Si le choix est 3
                case 3:
                    resultat1 = num1 * num2;
                    Console.WriteLine("Résultat 1 : " + resultat1);
                    break;
                // Si le choix est 4
                case 4:
                    resultat1 = num1 / num2;
                    Console.WriteLine("Résultat 1 : " + resultat1);
                    break;
                // Si le choix n'est ni 1, ni 2, ni 3, ni 4
                default:
                    // Afficher un message d'erreur
                    Console.WriteLine("Choix invalide ! Veuillez réessayer.\n");
                    // Continuer la boucle pour recommencer
                    goto DebutOperation1;
            }
        }
        // Bloc catch pour capturer les erreurs de format (lettres au lieu de nombres)
        catch (FormatException)
        {
            // Afficher un message d'erreur si l'utilisateur entre une lettre au lieu d'un nombre
            Console.WriteLine("\n ERREUR : Vous devez entrer un nombre valide, pas une lettre !");
            Console.WriteLine("Veuillez réessayer.\n");
            goto DebutOperation1;
        }
        // Bloc catch pour capturer toutes les autres erreurs possibles
        catch (Exception ex)
        {
            // Afficher un message d'erreur générique avec les détails de l'erreur
            Console.WriteLine("\n ERREUR : Une erreur s'est produite : " + ex.Message);
            Console.WriteLine("Veuillez réessayer.\n");
            goto DebutOperation1;
        }
        // Réinitialiser la variable pour la deuxième opération
        // Label pour répéter la deuxième opération en cas d'erreur
        DebutOperation2:
        // Bloc try pour capturer les erreurs possibles
        try
        {
            // ========== DEUXIÈME OPÉRATION ==========
            // Déclaration des variables 
            double num3;
            double num4;
            // Déclaration de la variable pour le choix de la deuxième opération
            int choix2;
            // Afficher le titre de la deuxième opération
            Console.WriteLine("\n===== DEUXIÈME OPÉRATION =====\n");
            // Afficher le message demandant le troisième nombre
            Console.Write("Entrez le troisième nombre : ");
            // Lire et convertir l'entrée en nombre décimal et le stocker dans num3
            num3 = double.Parse(Console.ReadLine());
            // Afficher le message demandant le quatrième nombre
            Console.Write("Entrez le quatrième nombre : ");
            // Lire et convertir l'entrée en nombre décimal et le stocker dans num4
            num4 = double.Parse(Console.ReadLine());
            Console.WriteLine("\nChoisissez une opération :");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Soustraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.Write("Votre choix : ");
            // Lire et convertir l'entrée en nombre entier et le stocker dans choix2
            choix2 = int.Parse(Console.ReadLine());
            // Initialiser resultat2 à 0
            resultat2 = 0;
            // Début de la structure switch pour vérifier la valeur de choix2
            switch (choix2)
            {
                // Si le choix est 1
                case 1:
                    resultat2 = num3 + num4;
                    Console.WriteLine("Résultat 2 : " + resultat2);
                    break;
                // Si le choix est 2
                case 2:
                    resultat2 = num3 - num4;
                    Console.WriteLine("Résultat 2 : " + resultat2);
                    break;
                // Si le choix est 3
                case 3:
                    resultat2 = num3 * num4;
                    Console.WriteLine("Résultat 2 : " + resultat2);
                    break;
                // Si le choix est 4
                case 4:
                    resultat2 = num3 / num4;
                    Console.WriteLine("Résultat 2 : " + resultat2);
                    break;
                // Si le choix n'est ni 1, ni 2, ni 3, ni 4
                default:
                    // Afficher un message d'erreur
                    Console.WriteLine("Choix invalide ! Veuillez réessayer.\n");
                    // Continuer la boucle pour recommencer
                    goto DebutOperation2;
            }
        }
        // Bloc catch pour capturer les erreurs de format (lettres au lieu de nombres)
        catch (FormatException)
        {
            // Afficher un message d'erreur si l'utilisateur entre une lettre au lieu d'un nombre
            Console.WriteLine("\n ERREUR : Vous devez entrer un nombre valide, pas une lettre !");
            Console.WriteLine("Veuillez réessayer.\n");
            goto DebutOperation2;
        }
        // Bloc catch pour capturer toutes les autres erreurs possibles
        catch (Exception ex)
        {
            // Afficher un message d'erreur générique avec les détails de l'erreur
            Console.WriteLine("\n ERREUR : Une erreur s'est produite : " + ex.Message);
            Console.WriteLine("Veuillez réessayer.\n");
            goto DebutOperation2;
        }
        // Réinitialiser la variable pour le calcul final
        // Label pour répéter le calcul final en cas d'erreur
        DebutCalculFinal:
        // Bloc try pour capturer les erreurs possibles
        try
        {
            // ========== CALCUL FINAL ENTRE LES DEUX RÉSULTATS ==========
            // Déclaration de la variable pour le choix de l'opération finale
            int choixFinal;
            // Déclaration de la variable pour stocker le résultat final
            double resultatFinal;
            // Afficher le titre du calcul final
            Console.WriteLine("\n===== CALCUL FINAL =====\n");
            Console.WriteLine("Résultat 1 = " + resultat1);
            Console.WriteLine("Résultat 2 = " + resultat2);
            Console.WriteLine("\nChoisissez une opération pour calculer Résultat1 et Résultat2 :");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Soustraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.WriteLine("Votre choix : ");
            // Lire et convertir l'entrée en nombre entier et le stocker dans choixFinal
            choixFinal = int.Parse(Console.ReadLine());
            // Initialiser resultatFinal à 0
            resultatFinal = 0;
            // Début de la structure switch pour vérifier la valeur de choixFinal
            switch (choixFinal)
            {
                // Si le choix est 1
                case 1:
                    resultatFinal = resultat1 + resultat2;
                    Console.WriteLine("\nRésultat Final : " + resultat1 + " + " + resultat2 + " = " + resultatFinal);
                    break;
                // Si le choix est 2
                case 2:
                    resultatFinal = resultat1 - resultat2;
                    Console.WriteLine("\nRésultat Final : " + resultat1 + " - " + resultat2 + " = " + resultatFinal);
                    break;
                // Si le choix est 3
                case 3:
                    resultatFinal = resultat1 * resultat2;
                    Console.WriteLine("\nRésultat Final : " + resultat1 + " * " + resultat2 + " = " + resultatFinal);
                    break;
                // Si le choix est 4
                case 4:
                    resultatFinal = resultat1 / resultat2;
                    Console.WriteLine("\nRésultat Final : " + resultat1 + " / " + resultat2 + " = " + resultatFinal);
                    break;
                // Si le choix n'est ni 1, ni 2, ni 3, ni 4
                default:
                    // Afficher un message d'erreur
                    Console.WriteLine("Choix invalide ! Veuillez réessayer.\n");
                    // Continuer la boucle pour recommencer
                    goto DebutCalculFinal;
            }
        }
        // Bloc catch pour capturer les erreurs de format (lettres au lieu de nombres)
        catch (FormatException)
        {
            // Afficher un message d'erreur si l'utilisateur entre une lettre au lieu d'un nombre
            Console.WriteLine("\n ERREUR : Vous devez entrer un nombre valide, pas une lettre !");
            Console.WriteLine("Veuillez réessayer.\n");
            goto DebutCalculFinal;
        }
        // Bloc catch pour capturer toutes les autres erreurs possibles
        catch (Exception ex)
        {
            // Afficher un message d'erreur générique avec les détails de l'erreur
            Console.WriteLine("\n ERREUR : Une erreur s'est produite : " + ex.Message);
            Console.WriteLine("Veuillez réessayer.\n");
            goto DebutCalculFinal;
        }
        // Attendre que l'utilisateur appuie sur une touche avant de fermer
        Console.WriteLine("\nAppuyez sur une touche pour quitter...");
        Console.ReadKey();
    }
}