using Domain.Contracts.infraestructure;
using Domain.Entities;

namespace Infraestructure.services;

public sealed class DefenseStrategyService : IDefenseStrategyService
{
    //  la estrategia que planteo hacer es 0/1 knapsack problem, donde el peso es el tiempo de disparo y el valor es el nivel de amenaza, y la capacidad es el tiempo total disponible para disparar.
    public OptimalStrategyResult Compute(IReadOnlyList<ZombieEntity> zombies,int bullets, int secondsAvailable, CancellationToken ct)
    {
        //verifico la cantidad de zombies n
        int n = zombies.Count;

        // verificar si no hay zombies, o no hay balas o no hay tiempo disponible, en ese caso el resultado es 0

        if (n == 0 || bullets <= 0 || secondsAvailable <= 0)
        {
            return new OptimalStrategyResult(0, 0, 0, []);
        }

        //maximo puntaje usando los primeros i zombies con t segundos y b balas disponibles

        var dp = new int[n + 1][,];

        //recorremos los zombies
        for (int i = 0; i <= n; i++)
        {
            dp[i] = new int[secondsAvailable + 1, bullets + 1];
        }

        for (int i = 1; i < n; i++)
        {
            var z = zombies[i - 1];

            for (int t = 0; t <= secondsAvailable; t++)
            {
                for (int b = 0; b <= bullets; b++)
                {
                    // tendremos dos opciones
                    // Opcion NO eliminar al zombie i, entonces el puntaje es el mismo que con los primeros i-1 zombies, con b balas y t segundos disponibles
                    dp[i][t, b] = dp[i - 1][t, b];

                    // opcion dos eliminar al zombie si hay recursos suficientes
                    if (t >= z.TiempoDisparo && b >= z.BalasNecesarias)
                    {
                        int scoreIfTaken = dp[i - 1][t - z.TiempoDisparo, b - z.BalasNecesarias] + z.NivelAmenaza;
                        if (scoreIfTaken > dp[i][t,b])
                        {
                            dp[i][t, b] = scoreIfTaken;
                        }
                    }
                }
            }
        }

        var selected = new List<ZombieEntity>();
        int remT = secondsAvailable;
        int remB = bullets;

        for (int i = n; i >= 1; i--)
        {
            // si la capa i difiere de capa i-1 en zombie fue tomado
            if (dp[i][remT, remB] != dp[i - 1][remT, remB])
            {
                var z = zombies[i - 1];
                selected.Add(z);
                remT -= z.TiempoDisparo;
                remB -= z.BalasNecesarias;
            }
        }

        int totalScore = dp[n][secondsAvailable, bullets];
        int userdSeconds = secondsAvailable - remT;
        int usedBullets = bullets - remB;

        //ordenamos de mayor a menor por nivel de amenaza

        var sortedSelected = selected.OrderByDescending(z => z.NivelAmenaza).ToList();

        return new OptimalStrategyResult(totalScore, usedBullets, userdSeconds, sortedSelected);
    }
}
