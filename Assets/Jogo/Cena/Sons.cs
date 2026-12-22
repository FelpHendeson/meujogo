using UnityEngine;

namespace Jogo
{
    /// <summary>Efeitos sonoros provisórios, gerados por código.</summary>
    public sealed class Sons
    {
        const int Taxa = 22050;
        readonly AudioSource _fonte;
        readonly AudioClip[] _clipes = new AudioClip[System.Enum.GetValues(typeof(Aconteceu)).Length];

        public Sons(AudioSource fonte)
        {
            _fonte = fonte;
            Criar(Aconteceu.Golpe, .10f, 500, 180, .9f);
            Criar(Aconteceu.Investida, .20f, 260, 900, .7f);
            Criar(Aconteceu.Giro, .24f, 700, 160, .85f);
            Criar(Aconteceu.OndaDeChoque, .26f, 520, 120, .4f);
            Criar(Aconteceu.Guarda, .10f, 900, 900, .1f);
            Criar(Aconteceu.Contra, .30f, 1400, 500, .2f);
            Criar(Aconteceu.Finalizacao, .45f, 180, 40, .4f);
            Criar(Aconteceu.TiroInimigo, .15f, 380, 240, .2f);
            Criar(Aconteceu.Pancada, .22f, 120, 45, .5f);
            Criar(Aconteceu.Acerto, .08f, 260, 140, .5f);
            Criar(Aconteceu.Quebrou, .30f, 1100, 300, .3f);
            Criar(Aconteceu.Morte, .28f, 320, 60, .4f);
            Criar(Aconteceu.Dano, .22f, 210, 90, .3f);
            Criar(Aconteceu.Esquiva, .14f, 300, 700, .8f);
            Criar(Aconteceu.EsquivaPerfeita, .40f, 700, 1400, 0);
            Criar(Aconteceu.SemFolego, .10f, 150, 120, 0);
            Criar(Aconteceu.Onda, .35f, 330, 495, 0);
            Criar(Aconteceu.Chefe, .9f, 110, 55, .15f);
            Criar(Aconteceu.Vitoria, .8f, 440, 880, 0);
            Criar(Aconteceu.Derrota, .8f, 220, 70, .1f);
        }

        void Criar(Aconteceu tipo, float dur, float de, float ate, float chiado)
        {
            int n = (int)(dur * Taxa);
            var d = new float[n];
            var sorte = new System.Random((int)tipo + 1);
            float fase = 0;
            for (int k = 0; k < n; k++)
            {
                float t = k / (float)n;
                fase += Mathf.Lerp(de, ate, t) / Taxa;
                float onda = fase % 1f < .5f ? 1 : -1;
                float ruido = (float)sorte.NextDouble() * 2 - 1;
                d[k] = Mathf.Lerp(onda, ruido, chiado) * (1 - t) * (1 - t) * .25f;
            }
            var c = AudioClip.Create(tipo.ToString(), n, 1, Taxa, false);
            c.SetData(d, 0);
            _clipes[(int)tipo] = c;
        }

        public void Tocar(Aconteceu tipo)
        {
            var c = _clipes[(int)tipo];
            if (c != null) _fonte.PlayOneShot(c);
        }
    }
}
