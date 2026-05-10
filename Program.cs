namespace ANALYSEDESVENTES;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Combien de ventes voulez-vous saisir ? ");
        int n = int.Parse(Console.ReadLine());

        // ─── Étape 2 : Créer le tableau ───
        double[] ventes = new double[n];

        // ─── Étape 3 : Saisir les ventes ───
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Vente {i + 1} : ");
            ventes[i] = double.Parse(Console.ReadLine());
        }

        // ─── Étape 4 : Calculer total, min et max ───
        double total = 0;
        double min   = ventes[0];  // on prend la 1ère vente comme point de départ
        double max   = ventes[0];  // pareil pour le max

        for (int i = 0; i < n; i++)
        {
            // Additionner toutes les ventes
            total = total + ventes[i];

            // Vérifier si c'est la vente la plus haute
            if (ventes[i] > max)
                max = ventes[i];

            // Vérifier si c'est la vente la plus basse
            if (ventes[i] < min)
                min = ventes[i];
        }
        Console.WriteLine($"  Total des ventes  : {total} $");
        Console.WriteLine($"  Vente la plus haute : {max} $");
        Console.WriteLine($"  Vente la plus basse  : {min} $");
    }
}
