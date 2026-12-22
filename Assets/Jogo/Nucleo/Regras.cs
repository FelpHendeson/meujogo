namespace Jogo
{
    /// <summary>Todos os números de equilíbrio da luta. 1 unidade = 16 pixels; tempos em segundos.</summary>
    public static class Regras
    {
        public const float Passo = 1f / 60f;
        public const float Largura = 30f, Altura = 20f;

        public const int VidaHeroi = 12;
        public const float RaioHeroi = 0.38f, VelHeroi = 5f, InvencivelAposDano = 0.7f;
        public const float FolegoMax = 100f, FolegoPorSegundo = 10f, FolegoPorAcerto = 5f;

        // Esquiva. Se um golpe fosse acertar durante ela, a esquiva é perfeita.
        public const float EsquivaVel = 14f, EsquivaTempo = 0.22f, EsquivaEspera = 0.75f;
        public const float FolegoPerfeita = 30f, FocoTempo = 2f;
        public const int FocoMultiplica = 2;

        // Golpe básico: três golpes encadeados; o terceiro é mais forte.
        public static readonly int[] ComboDano = { 2, 2, 4 };
        public static readonly int[] ComboPostura = { 2, 2, 5 };
        public static readonly float[] ComboEspera = { 0.28f, 0.28f, 0.5f };
        public static readonly float[] ComboEmpurrao = { 4f, 4f, 9f };
        public const float ComboJanela = 0.55f, GolpeAlcance = 1.9f, GolpeCosseno = 0.35f;

        // Finalização: o golpe básico num inimigo de postura quebrada.
        public const int FinalizacaoDano = 12;
        public const float QuebradoTempo = 2.4f, FolegoFinalizacao = 25f;

        public static readonly Habilidade[] Habilidades =
        {
            new Habilidade { Nome = "Investida", Custo = 20, Espera = 3f, Dano = 3, Postura = 4 },
            new Habilidade { Nome = "Giro", Custo = 30, Espera = 5f, Dano = 3, Postura = 4 },
            new Habilidade { Nome = "Onda", Custo = 20, Espera = 4f, Dano = 3, Postura = 2 },
            new Habilidade { Nome = "Contra", Custo = 10, Espera = 3f, Dano = 5, Postura = 99 }
        };
        public const float InvestidaVel = 17f, InvestidaTempo = 0.24f;
        public const float GiroRaio = 2.4f, GiroEmpurrao = 10f;
        public const float OndaVel = 12f, OndaVida = 0.65f, OndaRaio = 0.55f;
        public const float ContraTempo = 0.5f, ContraRaio = 2.2f;

        public const float RaioTiro = 0.2f, MiraAutomatica = 9f;
        public const float EntreOndas = 1.6f, NascerTempo = 0.8f;

        /// <summary>Cada onda: {esqueletos, espíritos, chefes}.</summary>
        public static readonly int[][] Ondas = { new[] { 3, 0, 0 }, new[] { 3, 2, 0 }, new[] { 0, 0, 1 } };

        public static readonly Especie Esqueleto = new Especie
        {
            Nome = "Esqueleto", Ranque = "F", Vida = 8, Postura = 8, Raio = 0.42f, Vel = 2.6f, Dano = 2,
            Aviso = 0.55f, Recupera = 0.7f, Alcance = 1.5f, RaioPancada = 1f
        };
        public static readonly Especie Espirito = new Especie
        {
            Nome = "Espírito", Ranque = "F", Vida = 5, Postura = 5, Raio = 0.38f, Vel = 2.2f, Dano = 1,
            Aviso = 0.6f, Recupera = 1.3f, Alcance = 7f, DistMin = 4f
        };
        public static readonly Especie Chefe = new Especie
        {
            Nome = "Cavaleiro Caído", Ranque = "E", Vida = 70, Postura = 34, Raio = 0.7f, Vel = 2.3f, Dano = 3,
            Aviso = 0.75f, Recupera = 0.8f, Alcance = 2.2f, RaioPancada = 1.7f
        };
        public const float TiroVel = 6.5f, TiroVida = 2f;
        public const float ChefeInvestidaAviso = 0.7f, ChefeInvestidaVel = 12f, ChefeInvestidaTempo = 0.6f;
        public const float ChefeRodaAviso = 0.9f, ChefeEsperaEspecial = 4f;
        public const int ChefeRodaTiros = 10;
        /// <summary>Quanto da postura volta por segundo depois de um tempo sem apanhar.</summary>
        public const float PosturaVolta = 2f, PosturaEspera = 2.5f;

        public static readonly Caixa[] Pilares =
        {
            new Caixa(7, 5, 9, 7), new Caixa(21, 5, 23, 7),
            new Caixa(7, 13, 9, 15), new Caixa(21, 13, 23, 15)
        };
    }

    public sealed class Habilidade
    {
        public string Nome;
        public float Custo, Espera;
        public int Dano, Postura;
    }

    public sealed class Especie
    {
        public string Nome, Ranque;
        public int Vida, Dano, Postura;
        public float Raio, Vel, Aviso, Recupera, Alcance, DistMin, RaioPancada;
    }
}
