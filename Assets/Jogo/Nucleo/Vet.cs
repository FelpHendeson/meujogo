using System;

namespace Jogo
{
    /// <summary>Vetor 2D do núcleo. O núcleo não depende da Unity para poder ser testado fora dela.</summary>
    public struct Vet
    {
        public float X, Y;
        public Vet(float x, float y) { X = x; Y = y; }
        public static readonly Vet Zero = new Vet(0, 0);
        public float Tamanho => (float)Math.Sqrt(X * X + Y * Y);
        public Vet Normal
        {
            get { float t = Tamanho; return t < 1e-5f ? Zero : new Vet(X / t, Y / t); }
        }
        /// <summary>Limita o comprimento a 1, sem aumentar vetores curtos (direcional analógico).</summary>
        public Vet Limitado => Tamanho > 1f ? Normal : this;
        public Vet Lado => new Vet(-Y, X);
        public static Vet operator +(Vet a, Vet b) => new Vet(a.X + b.X, a.Y + b.Y);
        public static Vet operator -(Vet a, Vet b) => new Vet(a.X - b.X, a.Y - b.Y);
        public static Vet operator *(Vet a, float k) => new Vet(a.X * k, a.Y * k);
        public static float Ponto(Vet a, Vet b) => a.X * b.X + a.Y * b.Y;
        public static float Distancia(Vet a, Vet b) => (a - b).Tamanho;
    }

    public struct Caixa
    {
        public float X0, Y0, X1, Y1;
        public Caixa(float x0, float y0, float x1, float y1) { X0 = x0; Y0 = y0; X1 = x1; Y1 = y1; }
        public bool Toca(Vet c, float raio)
        {
            float px = Math.Max(X0, Math.Min(c.X, X1)), py = Math.Max(Y0, Math.Min(c.Y, Y1));
            float dx = c.X - px, dy = c.Y - py;
            return dx * dx + dy * dy < raio * raio;
        }
    }
}
