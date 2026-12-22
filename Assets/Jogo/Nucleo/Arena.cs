using System;
using System.Collections.Generic;

namespace Jogo
{
    public enum Tipo { Esqueleto, Espirito, Chefe }
    public enum Fase { Nascendo, Andando, Avisando, Investindo, Recuperando, Quebrado }
    public enum Ataque { Pancada, Tiro, Investida, Roda }
    public enum Estado { Jogando, Vitoria, Derrota }
    public enum Aconteceu
    {
        Onda, Chefe, Golpe, Investida, Giro, OndaDeChoque, Guarda, Contra, Finalizacao, TiroInimigo, Pancada,
        Acerto, Quebrou, Morte, Dano, Esquiva, EsquivaPerfeita, SemFolego, Vitoria, Derrota
    }

    /// <summary>O que o jogador pediu neste passo. Os botões podem ficar segurados.</summary>
    public struct Comando
    {
        public Vet Mover;
        /// <summary>Direção da mira. Zero = mirar sozinho no inimigo mais perto (toque).</summary>
        public Vet Mirar;
        public bool Golpe, Esquiva;
        /// <summary>Habilidade pedida, de 1 a 4. Zero = nenhuma.</summary>
        public int Habilidade;
    }

    public struct Evento
    {
        public Aconteceu Tipo;
        public Vet Pos, Dir;
        public int Valor;
    }

    public sealed class Heroi
    {
        public Vet Pos, Antes, Olhar = new Vet(1, 0), Rumo;
        public int Vida = Regras.VidaHeroi;
        public float Folego = Regras.FolegoMax;
        public float EsperaGolpe, EsperaEsquiva, Esquivando, Investindo, Guardando, Invencivel, Foco;
        public readonly float[] Esperas = new float[4];
        /// <summary>Próximo golpe da sequência, de 0 a 2, e quanto tempo ela ainda continua.</summary>
        public int Combo;
        public float JanelaCombo;
        public bool Andando, FoiPerfeita;
        public readonly List<int> Atingidos = new List<int>();
    }

    public sealed class Inimigo
    {
        public int Id;
        public Tipo Tipo;
        public Especie Especie;
        public Vet Pos, Antes, Alvo, Empurrao;
        public int Vida;
        public float Postura, SemApanhar, EsperaEspecial;
        public Ataque Ataque;
        public bool JaAcertou;
        public Fase Fase;
        public float Tempo, Preso, Desvio;
        public float LadoDesvio = 1;
        public float Ferido;
    }

    public sealed class Projetil
    {
        public Vet Pos, Antes, Vel;
        public float Vida;
        public int Dano;
        public bool DoHeroi;
        /// <summary>A onda do herói atravessa os inimigos; guarda quem já acertou.</summary>
        public List<int> Atingidos;
    }

    /// <summary>Regras da arena, em passos fixos. A mesma semente e os mesmos comandos dão sempre a mesma partida.</summary>
    public sealed class Arena
    {
        public readonly Heroi Heroi = new Heroi();
        public readonly List<Inimigo> Inimigos = new List<Inimigo>();
        public readonly List<Projetil> Projeteis = new List<Projetil>();
        /// <summary>Eventos do último passo, para som e efeitos.</summary>
        public readonly List<Evento> Eventos = new List<Evento>();
        public Estado Estado { get; private set; }
        /// <summary>Onda atual, contada a partir de 1. Zero antes da primeira.</summary>
        public int Onda { get; private set; }
        public float Tempo { get; private set; }

        float _esperaOnda = Regras.EntreOndas;
        int _proximoId = 1;
        uint _sorte;

        public Arena(uint semente = 1)
        {
            _sorte = semente == 0 ? 1 : semente;
            Heroi.Pos = Heroi.Antes = new Vet(Regras.Largura / 2, Regras.Altura / 2);
        }

        float Sorte()
        {
            _sorte ^= _sorte << 13; _sorte ^= _sorte >> 17; _sorte ^= _sorte << 5;
            return (_sorte & 0xFFFFFF) / (float)0x1000000;
        }

        void Avisa(Aconteceu t, Vet pos, Vet dir = default, int valor = 0) =>
            Eventos.Add(new Evento { Tipo = t, Pos = pos, Dir = dir, Valor = valor });

        public void Passo(Comando c)
        {
            Eventos.Clear();
            if (Estado != Estado.Jogando) return;
            const float dt = Regras.Passo;
            Tempo += dt;
            Heroi.Antes = Heroi.Pos;
            foreach (var i in Inimigos) i.Antes = i.Pos;
            foreach (var p in Projeteis) p.Antes = p.Pos;

            PassoOndas(dt);
            if (Estado != Estado.Jogando) return;
            PassoHeroi(c, dt);
            foreach (var i in Inimigos) PassoInimigo(i, dt);
            Separar();
            PassoProjeteis(dt);
            Inimigos.RemoveAll(i => i.Vida <= 0);
            if (Heroi.Vida <= 0)
            {
                Heroi.Vida = 0;
                Estado = Estado.Derrota;
                Avisa(Aconteceu.Derrota, Heroi.Pos);
            }
        }

        void PassoOndas(float dt)
        {
            if (Inimigos.Count > 0) return;
            if (Onda == Regras.Ondas.Length)
            {
                Estado = Estado.Vitoria;
                Avisa(Aconteceu.Vitoria, Heroi.Pos);
                return;
            }
            _esperaOnda -= dt;
            if (_esperaOnda > 0) return;
            _esperaOnda = Regras.EntreOndas;
            var onda = Regras.Ondas[Onda++];
            for (int t = 0; t < onda.Length; t++)
                for (int n = 0; n < onda[t]; n++) Nascer((Tipo)t);
            Avisa(onda[(int)Tipo.Chefe] > 0 ? Aconteceu.Chefe : Aconteceu.Onda, Heroi.Pos, default, Onda);
        }

        void Nascer(Tipo t)
        {
            var e = t == Tipo.Esqueleto ? Regras.Esqueleto : t == Tipo.Espirito ? Regras.Espirito : Regras.Chefe;
            Vet melhor = new Vet(1.5f, 1.5f);
            float maior = -1;
            // Fica com o primeiro ponto livre longe do herói; se não houver, com o mais distante.
            for (int n = 0; n < 24; n++)
            {
                var p = new Vet(1 + Sorte() * (Regras.Largura - 2), 1 + Sorte() * (Regras.Altura - 2));
                if (!Livre(p, e.Raio)) continue;
                float d = Vet.Distancia(p, Heroi.Pos);
                if (d > maior) { maior = d; melhor = p; }
                if (d > 7f) break;
            }
            Inimigos.Add(new Inimigo
            {
                Id = _proximoId++, Tipo = t, Especie = e, Pos = melhor, Antes = melhor, Vida = e.Vida, Postura = e.Postura,
                EsperaEspecial = Regras.ChefeEsperaEspecial,
                Fase = Fase.Nascendo, Tempo = Regras.NascerTempo, LadoDesvio = Sorte() < 0.5f ? -1 : 1
            });
        }

        public static bool Livre(Vet p, float raio)
        {
            if (p.X < raio || p.Y < raio || p.X > Regras.Largura - raio || p.Y > Regras.Altura - raio) return false;
            foreach (var c in Regras.Pilares) if (c.Toca(p, raio)) return false;
            return true;
        }

        /// <summary>Move um eixo por vez, para deslizar nas paredes em vez de travar.</summary>
        static Vet Mover(Vet p, Vet d, float raio)
        {
            var x = new Vet(p.X + d.X, p.Y);
            if (Livre(x, raio)) p = x;
            var y = new Vet(p.X, p.Y + d.Y);
            if (Livre(y, raio)) p = y;
            return p;
        }

        public Inimigo MaisPerto(Vet p, float alcance)
        {
            Inimigo melhor = null;
            foreach (var i in Inimigos)
            {
                if (i.Vida <= 0 || i.Fase == Fase.Nascendo) continue;
                float d = Vet.Distancia(i.Pos, p);
                if (d < alcance) { alcance = d; melhor = i; }
            }
            return melhor;
        }

        void PassoHeroi(Comando c, float dt)
        {
            var h = Heroi;
            h.EsperaGolpe -= dt; h.EsperaEsquiva -= dt; h.Invencivel -= dt; h.Foco -= dt; h.JanelaCombo -= dt;
            for (int n = 0; n < h.Esperas.Length; n++) h.Esperas[n] -= dt;
            h.Folego = Math.Min(Regras.FolegoMax, h.Folego + Regras.FolegoPorSegundo * dt);
            if (h.JanelaCombo <= 0) h.Combo = 0;
            var mover = c.Mover.Limitado;
            h.Andando = mover.Tamanho > 0.1f;

            if (h.Investindo > 0)
            {
                h.Investindo -= dt;
                h.Pos = Mover(h.Pos, h.Rumo * (Regras.InvestidaVel * dt), Regras.RaioHeroi);
                foreach (var i in Inimigos)
                {
                    if (i.Fase == Fase.Nascendo || h.Atingidos.Contains(i.Id)) continue;
                    if (Vet.Distancia(i.Pos, h.Pos) > i.Especie.Raio + 0.8f) continue;
                    h.Atingidos.Add(i.Id);
                    Ferir(i, Regras.Habilidades[0].Dano, Regras.Habilidades[0].Postura, h.Rumo * 7f);
                }
                return;
            }

            if (c.Mirar.Tamanho > 0.1f) h.Olhar = c.Mirar.Normal;
            else
            {
                var alvo = MaisPerto(h.Pos, Regras.MiraAutomatica);
                if (alvo != null && Vet.Distancia(alvo.Pos, h.Pos) > 0.01f) h.Olhar = (alvo.Pos - h.Pos).Normal;
                else if (h.Andando) h.Olhar = mover.Normal;
            }

            // A esquiva cancela qualquer golpe, inclusive a guarda.
            if (c.Esquiva && h.EsperaEsquiva <= 0)
            {
                h.Rumo = h.Andando ? mover.Normal : h.Olhar;
                h.Esquivando = Regras.EsquivaTempo;
                h.EsperaEsquiva = Regras.EsquivaEspera;
                h.Guardando = 0;
                h.FoiPerfeita = false;
                Avisa(Aconteceu.Esquiva, h.Pos, h.Rumo);
            }
            if (h.Esquivando > 0)
            {
                h.Esquivando -= dt;
                h.Pos = Mover(h.Pos, h.Rumo * (Regras.EsquivaVel * dt), Regras.RaioHeroi);
                return;
            }
            if (h.Guardando > 0)
            {
                h.Guardando -= dt;
                return;
            }
            h.Pos = Mover(h.Pos, mover * (Regras.VelHeroi * dt), Regras.RaioHeroi);
            if (c.Habilidade >= 1 && c.Habilidade <= 4 && Usar(c.Habilidade - 1)) return;
            if (c.Golpe && h.EsperaGolpe <= 0) Golpear();
        }

        void Golpear()
        {
            var h = Heroi;
            Inimigo quebrado = null;
            foreach (var i in Inimigos)
                if (i.Fase == Fase.Quebrado && i.Vida > 0 && NoArco(i)) { quebrado = i; break; }
            int n = h.Combo;
            h.EsperaGolpe = Regras.ComboEspera[n];
            h.JanelaCombo = Regras.ComboEspera[n] + Regras.ComboJanela;
            h.Combo = (n + 1) % Regras.ComboDano.Length;
            if (quebrado != null)
            {
                h.EsperaGolpe = 0.5f;
                h.Combo = 0;
                h.Invencivel = Math.Max(h.Invencivel, 0.5f);
                h.Folego = Math.Min(Regras.FolegoMax, h.Folego + Regras.FolegoFinalizacao);
                quebrado.Fase = Fase.Recuperando;
                quebrado.Tempo = quebrado.Especie.Recupera;
                quebrado.Postura = quebrado.Especie.Postura;
                Avisa(Aconteceu.Finalizacao, quebrado.Pos, h.Olhar, Regras.FinalizacaoDano);
                Ferir(quebrado, Regras.FinalizacaoDano, 0, h.Olhar * 10f);
                return;
            }
            Avisa(Aconteceu.Golpe, h.Pos, h.Olhar, n);
            foreach (var i in Inimigos)
                if (NoArco(i)) Ferir(i, Regras.ComboDano[n], Regras.ComboPostura[n], h.Olhar * Regras.ComboEmpurrao[n]);
        }

        bool NoArco(Inimigo i)
        {
            if (i.Fase == Fase.Nascendo) return false;
            var d = i.Pos - Heroi.Pos;
            if (d.Tamanho > Regras.GolpeAlcance + i.Especie.Raio) return false;
            return d.Tamanho <= i.Especie.Raio + 0.2f || Vet.Ponto(d.Normal, Heroi.Olhar) >= Regras.GolpeCosseno;
        }

        bool Usar(int n)
        {
            var h = Heroi;
            var hab = Regras.Habilidades[n];
            if (h.Esperas[n] > 0) return false;
            if (h.Folego < hab.Custo)
            {
                // Avisa e espera um pouco, para o aviso não repetir a cada passo com o botão segurado.
                h.Esperas[n] = 0.4f;
                Avisa(Aconteceu.SemFolego, h.Pos);
                return false;
            }
            h.Folego -= hab.Custo;
            h.Esperas[n] = hab.Espera;
            switch (n)
            {
                case 0:
                    h.Rumo = h.Olhar;
                    h.Investindo = Regras.InvestidaTempo;
                    h.Invencivel = Math.Max(h.Invencivel, Regras.InvestidaTempo);
                    h.Atingidos.Clear();
                    Avisa(Aconteceu.Investida, h.Pos, h.Rumo);
                    break;
                case 1:
                    Avisa(Aconteceu.Giro, h.Pos, h.Olhar);
                    foreach (var i in Inimigos)
                    {
                        var d = i.Pos - h.Pos;
                        if (i.Fase != Fase.Nascendo && d.Tamanho < Regras.GiroRaio + i.Especie.Raio)
                            Ferir(i, hab.Dano, hab.Postura, d.Normal * Regras.GiroEmpurrao);
                    }
                    break;
                case 2:
                    Projeteis.Add(new Projetil
                    {
                        Pos = h.Pos, Antes = h.Pos, Vel = h.Olhar * Regras.OndaVel, Vida = Regras.OndaVida,
                        Dano = hab.Dano, DoHeroi = true, Atingidos = new List<int>()
                    });
                    Avisa(Aconteceu.OndaDeChoque, h.Pos, h.Olhar);
                    break;
                case 3:
                    h.Guardando = Regras.ContraTempo;
                    Avisa(Aconteceu.Guarda, h.Pos, h.Olhar);
                    break;
            }
            return true;
        }

        void Ferir(Inimigo i, int dano, int postura, Vet empurrao)
        {
            if (i.Vida <= 0) return;
            if (Heroi.Foco > 0 && dano > 0)
            {
                dano *= Regras.FocoMultiplica;
                Heroi.Foco = 0;
            }
            i.Vida -= dano;
            i.Ferido = 0.12f;
            i.SemApanhar = 0;
            // O chefe quase não é empurrado, e nada interrompe a investida dele.
            i.Empurrao = i.Tipo == Tipo.Chefe ? empurrao * 0.15f : empurrao;
            Heroi.Folego = Math.Min(Regras.FolegoMax, Heroi.Folego + Regras.FolegoPorAcerto);
            Avisa(i.Vida <= 0 ? Aconteceu.Morte : Aconteceu.Acerto, i.Pos, empurrao.Normal, dano);
            if (i.Vida <= 0 || i.Fase == Fase.Quebrado) return;
            i.Postura -= postura;
            if (i.Postura > 0) return;
            i.Postura = 0;
            i.Fase = Fase.Quebrado;
            i.Tempo = Regras.QuebradoTempo;
            Avisa(Aconteceu.Quebrou, i.Pos);
        }

        /// <summary>Tenta acertar o herói. Devolve falso se ele esquivou, contra-atacou ou estava invencível.</summary>
        bool FerirHeroi(int dano, Vet dir)
        {
            var h = Heroi;
            if (h.Vida <= 0) return false;
            if (h.Esquivando > 0)
            {
                if (h.FoiPerfeita) return false;
                h.FoiPerfeita = true;
                h.Foco = Regras.FocoTempo;
                h.Folego = Math.Min(Regras.FolegoMax, h.Folego + Regras.FolegoPerfeita);
                Avisa(Aconteceu.EsquivaPerfeita, h.Pos, h.Rumo);
                return false;
            }
            if (h.Guardando > 0)
            {
                h.Guardando = 0;
                h.Invencivel = Math.Max(h.Invencivel, 0.5f);
                Avisa(Aconteceu.Contra, h.Pos, h.Olhar);
                var hab = Regras.Habilidades[3];
                foreach (var i in Inimigos)
                {
                    var d = i.Pos - h.Pos;
                    if (i.Fase == Fase.Nascendo || d.Tamanho > Regras.ContraRaio + i.Especie.Raio) continue;
                    // No chefe a postura cai bastante, mas não quebra de uma vez.
                    Ferir(i, hab.Dano, i.Tipo == Tipo.Chefe ? 12 : hab.Postura, d.Normal * 5f);
                }
                return false;
            }
            if (h.Invencivel > 0) return false;
            h.Vida -= dano;
            h.Invencivel = Regras.InvencivelAposDano;
            h.Combo = 0;
            Avisa(Aconteceu.Dano, h.Pos, dir, dano);
            return true;
        }

        void PassoInimigo(Inimigo i, float dt)
        {
            if (i.Vida <= 0) return;
            i.Tempo -= dt;
            i.Ferido -= dt;
            i.EsperaEspecial -= dt;
            i.SemApanhar += dt;
            if (i.SemApanhar > Regras.PosturaEspera && i.Fase != Fase.Quebrado)
                i.Postura = Math.Min(i.Especie.Postura, i.Postura + Regras.PosturaVolta * dt);
            if (i.Empurrao.Tamanho > 0.2f)
            {
                i.Pos = Mover(i.Pos, i.Empurrao * dt, i.Especie.Raio);
                i.Empurrao = i.Empurrao * 0.86f;
            }
            switch (i.Fase)
            {
                case Fase.Nascendo:
                case Fase.Recuperando:
                    if (i.Tempo <= 0) i.Fase = Fase.Andando;
                    break;
                case Fase.Quebrado:
                    if (i.Tempo > 0) break;
                    i.Postura = i.Especie.Postura;
                    i.Fase = Fase.Andando;
                    break;
                case Fase.Avisando:
                    if (i.Tempo <= 0) Atacar(i);
                    break;
                case Fase.Investindo:
                    i.Pos = Mover(i.Pos, i.Alvo * (Regras.ChefeInvestidaVel * dt), i.Especie.Raio);
                    if (!i.JaAcertou && Vet.Distancia(i.Pos, Heroi.Pos) < i.Especie.Raio + Regras.RaioHeroi + 0.15f)
                    {
                        i.JaAcertou = true;
                        FerirHeroi(i.Especie.Dano, i.Alvo);
                    }
                    if (i.Tempo <= 0 && i.Fase == Fase.Investindo) Descansar(i);
                    break;
                case Fase.Andando:
                    Andar(i, dt);
                    break;
            }
        }

        void Preparar(Inimigo i, Ataque ataque, float aviso, Vet alvo)
        {
            i.Fase = Fase.Avisando;
            i.Ataque = ataque;
            i.Tempo = aviso;
            i.Alvo = alvo;
        }

        static void Descansar(Inimigo i)
        {
            i.Fase = Fase.Recuperando;
            i.Tempo = i.Especie.Recupera;
        }

        void Atacar(Inimigo i)
        {
            // Muda a fase antes de acertar: o contra-ataque pode quebrar o inimigo no mesmo instante.
            Descansar(i);
            switch (i.Ataque)
            {
                case Ataque.Pancada:
                    // A pancada cai onde foi avisada: sair do círculo evita o dano.
                    Avisa(Aconteceu.Pancada, i.Alvo);
                    if (Vet.Distancia(i.Alvo, Heroi.Pos) < i.Especie.RaioPancada + Regras.RaioHeroi)
                        FerirHeroi(i.Especie.Dano, (Heroi.Pos - i.Pos).Normal);
                    break;
                case Ataque.Tiro:
                    Atirar(i, i.Alvo);
                    break;
                case Ataque.Investida:
                    i.Fase = Fase.Investindo;
                    i.Tempo = Regras.ChefeInvestidaTempo;
                    i.JaAcertou = false;
                    break;
                case Ataque.Roda:
                    for (int n = 0; n < Regras.ChefeRodaTiros; n++)
                    {
                        double a = 2 * Math.PI * n / Regras.ChefeRodaTiros + Math.Atan2(i.Alvo.Y, i.Alvo.X);
                        Atirar(i, new Vet((float)Math.Cos(a), (float)Math.Sin(a)));
                    }
                    break;
            }
        }

        void Atirar(Inimigo i, Vet dir)
        {
            Projeteis.Add(new Projetil
            {
                Pos = i.Pos, Antes = i.Pos, Vel = dir * Regras.TiroVel, Vida = Regras.TiroVida, Dano = 1
            });
            Avisa(Aconteceu.TiroInimigo, i.Pos, dir);
        }

        void Andar(Inimigo i, float dt)
        {
            var ate = Heroi.Pos - i.Pos;
            float dist = ate.Tamanho;
            if (i.Tipo == Tipo.Chefe && i.EsperaEspecial <= 0 && VeHeroi(i))
            {
                i.EsperaEspecial = Regras.ChefeEsperaEspecial;
                // Abaixo de metade da vida ele alterna a investida com a roda de almas.
                bool roda = i.Vida * 2 < i.Especie.Vida && i.Ataque != Ataque.Roda;
                if (roda) Preparar(i, Ataque.Roda, Regras.ChefeRodaAviso, ate.Normal);
                else Preparar(i, Ataque.Investida, Regras.ChefeInvestidaAviso, ate.Normal);
                return;
            }
            bool atira = i.Tipo == Tipo.Espirito;
            if (dist < i.Especie.Alcance && (!atira || (dist > 1.5f && VeHeroi(i))))
            {
                if (atira) Preparar(i, Ataque.Tiro, i.Especie.Aviso, ate.Normal);
                else Preparar(i, Ataque.Pancada, i.Especie.Aviso, i.Pos + ate.Normal * Math.Min(dist, 1.3f));
                return;
            }
            var rumo = ate.Normal;
            if (dist < i.Especie.DistMin) rumo = rumo * -1f;
            if (i.Desvio > 0)
            {
                i.Desvio -= dt;
                rumo = (rumo * 0.3f + rumo.Lado * i.LadoDesvio).Normal;
            }
            var antes = i.Pos;
            float passo = i.Especie.Vel * dt;
            i.Pos = Mover(i.Pos, rumo * passo, i.Especie.Raio);
            // Preso num pilar: contorna por um lado; se continuar preso, tenta o outro.
            i.Preso = Vet.Distancia(antes, i.Pos) < passo * 0.5f ? i.Preso + dt : 0;
            if (i.Preso <= 0.2f) return;
            if (i.Desvio > 0) i.LadoDesvio = -i.LadoDesvio;
            i.Desvio = 0.9f;
            i.Preso = 0;
        }

        bool VeHeroi(Inimigo i)
        {
            var d = Heroi.Pos - i.Pos;
            int n = (int)(d.Tamanho / 0.4f) + 1;
            for (int k = 1; k < n; k++)
                foreach (var c in Regras.Pilares)
                    if (c.Toca(i.Pos + d * (k / (float)n), Regras.RaioTiro)) return false;
            return true;
        }

        void Separar()
        {
            for (int a = 0; a < Inimigos.Count; a++)
                for (int b = a + 1; b < Inimigos.Count; b++)
                {
                    var p = Inimigos[a]; var q = Inimigos[b];
                    var d = q.Pos - p.Pos;
                    float falta = p.Especie.Raio + q.Especie.Raio - d.Tamanho;
                    if (falta <= 0) continue;
                    var n = d.Tamanho < 0.001f ? new Vet(1, 0) : d.Normal;
                    p.Pos = Mover(p.Pos, n * (-falta * 0.25f), p.Especie.Raio);
                    q.Pos = Mover(q.Pos, n * (falta * 0.25f), q.Especie.Raio);
                }
        }

        void PassoProjeteis(float dt)
        {
            foreach (var p in Projeteis)
            {
                p.Pos = p.Pos + p.Vel * dt;
                p.Vida -= dt;
                if (!Livre(p.Pos, Regras.RaioTiro)) { p.Vida = 0; continue; }
                if (!p.DoHeroi)
                {
                    if (Vet.Distancia(p.Pos, Heroi.Pos) > Regras.RaioTiro + Regras.RaioHeroi) continue;
                    // Na esquiva o tiro passa direto, em vez de sumir.
                    bool esquivou = Heroi.Esquivando > 0;
                    FerirHeroi(p.Dano, p.Vel.Normal);
                    if (!esquivou) p.Vida = 0;
                    continue;
                }
                foreach (var i in Inimigos)
                {
                    if (i.Vida <= 0 || i.Fase == Fase.Nascendo || p.Atingidos.Contains(i.Id)) continue;
                    if (Vet.Distancia(p.Pos, i.Pos) > Regras.OndaRaio + i.Especie.Raio) continue;
                    p.Atingidos.Add(i.Id);
                    Ferir(i, p.Dano, Regras.Habilidades[2].Postura, p.Vel.Normal * 5f);
                }
            }
            Projeteis.RemoveAll(p => p.Vida <= 0);
        }
    }
}
