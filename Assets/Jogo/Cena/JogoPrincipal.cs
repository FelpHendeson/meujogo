using System.Collections.Generic;
using UnityEngine;

namespace Jogo
{
    /// <summary>Liga as regras da arena à tela. Cria tudo por código, então a cena pode ficar vazia.</summary>
    public sealed class JogoPrincipal : MonoBehaviour
    {
        enum Tela { Inicio, Jogando, Pausa, Fim }

        sealed class Boneco
        {
            public Transform T;
            public SpriteRenderer Corpo, Sombra, Aviso, Arma, PosturaFundo, Postura;
        }

        sealed class Efeito
        {
            public SpriteRenderer S;
            public float Vida, Total;
            public Vector2 Vel;
            public bool Encolhe;
        }

        Arena _arena;
        Controles _controles;
        Painel _painel;
        Sons _sons;
        Camera _cam;
        Tela _tela = Tela.Inicio;
        Boneco _heroi;
        readonly Dictionary<int, Boneco> _inimigos = new Dictionary<int, Boneco>();
        readonly List<int> _sairam = new List<int>();
        readonly List<SpriteRenderer> _tiros = new List<SpriteRenderer>();
        readonly List<Efeito> _efeitos = new List<Efeito>();
        readonly Stack<SpriteRenderer> _livres = new Stack<SpriteRenderer>();
        Vector2 _camPos;
        float _acumulado, _tremor, _congela, _lento, _fimEm, _golpeAte;
        Demo _demo;

        const int CamadaChao = -30000, CamadaMarca = -20000, CamadaAr = 20000;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Comecar()
        {
            if (FindAnyObjectByType<JogoPrincipal>() == null) new GameObject("Jogo").AddComponent<JogoPrincipal>();
        }

        void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Desenhos.Preparar();
            _cam = Camera.main;
            if (_cam == null)
            {
                _cam = new GameObject("Câmera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
                _cam.tag = "MainCamera";
            }
            _cam.orthographic = true;
            _cam.clearFlags = CameraClearFlags.SolidColor;
            _cam.backgroundColor = Desenhos.Cor("#1c1726");
            _sons = new Sons(gameObject.AddComponent<AudioSource>());
            _controles = new Controles();
            _painel = new Painel(transform);

            var chao = Novo("Chão", Desenhos.Chao(8), CamadaChao);
            chao.transform.position = new Vector3(Regras.Largura / 2, Regras.Altura / 2);
            foreach (var p in Regras.Pilares)
            {
                var s = Novo("Pilar", Desenhos.Pilar, Ordem(p.Y0));
                s.transform.position = new Vector3(p.X0, p.Y0);
            }
            _heroi = NovoBoneco("Herói");
            Recomecar();
            _demo = Demo.DosArgumentos();
            if (_demo != null) _tela = Tela.Jogando;
        }

        void Recomecar()
        {
            foreach (var b in _inimigos.Values) Destroy(b.T.gameObject);
            _inimigos.Clear();
            _arena = new Arena((uint)System.Environment.TickCount | 1u);
            _acumulado = _congela = _tremor = _lento = 0;
            _camPos = V(_arena.Heroi.Pos);
        }

        void OnApplicationPause(bool pausou)
        {
            if (pausou && _tela == Tela.Jogando && _demo == null) _tela = Tela.Pausa;
        }

        void Update()
        {
            _controles.Ler(_painel, out bool confirmar, out bool pausar);
            float dt = Mathf.Min(Time.unscaledDeltaTime, .1f);
            switch (_tela)
            {
                case Tela.Inicio:
                    if (confirmar) { _tela = Tela.Jogando; _controles.Zerar(); }
                    break;
                case Tela.Pausa:
                    if (confirmar || pausar) { _tela = Tela.Jogando; _controles.Zerar(); }
                    break;
                case Tela.Fim:
                    // Espera um pouco para o último golpe não recomeçar a partida sem querer.
                    if (confirmar && Time.unscaledTime > _fimEm + .8f)
                    {
                        Recomecar();
                        _tela = Tela.Jogando;
                        _controles.Zerar();
                    }
                    break;
                case Tela.Jogando:
                    if (pausar) { _tela = Tela.Pausa; break; }
                    Simular(dt);
                    break;
            }
            Desenhar(dt);
            _demo?.Quadro(_arena);
        }

        void Simular(float dt)
        {
            if (_congela > 0) { _congela -= dt; return; }
            _lento -= dt;
            _acumulado += _lento > 0 ? dt * .3f : dt;
            while (_acumulado >= Regras.Passo)
            {
                _acumulado -= Regras.Passo;
                var c = _demo != null ? Robo.Pensar(_arena) : _controles.Tirar(_cam, V(_arena.Heroi.Pos));
                _arena.Passo(c);
                foreach (var e in _arena.Eventos) Reagir(e);
                if (_arena.Estado == Estado.Jogando) continue;
                _tela = Tela.Fim;
                _fimEm = Time.unscaledTime;
                break;
            }
        }

        void Reagir(Evento e)
        {
            _sons.Tocar(e.Tipo);
            var p = V(e.Pos);
            var d = V(e.Dir);
            switch (e.Tipo)
            {
                case Aconteceu.Golpe:
                    var corte = Soltar(Desenhos.Corte, p + Vector2.up * .3f, Vector2.zero, .12f, e.Valor == 2 ? Desenhos.Cor("#ffd85c") : Color.white, CamadaAr);
                    corte.S.transform.rotation = Quaternion.Euler(0, 0, Angulo(d));
                    corte.S.flipY = e.Valor == 1;
                    _golpeAte = Time.unscaledTime + .12f;
                    break;
                case Aconteceu.Giro:
                    Soltar(Desenhos.Giro, p + Vector2.up * .3f, Vector2.zero, .16f, Color.white, CamadaAr);
                    _golpeAte = Time.unscaledTime + .16f;
                    break;
                case Aconteceu.Investida:
                    Faiscas(p, -d, 10, Desenhos.Cor("#79aee0"));
                    break;
                case Aconteceu.Guarda:
                    Soltar(Desenhos.Disco, p + Vector2.up * .4f, Vector2.zero, Regras.ContraTempo, new Color(.47f, .68f, .88f, .3f), CamadaAr).S.transform.localScale = Vector3.one * .55f;
                    break;
                case Aconteceu.Contra:
                    _congela = .12f;
                    _tremor = .2f;
                    Soltar(Desenhos.Giro, p + Vector2.up * .3f, Vector2.zero, .2f, Desenhos.Cor("#ffd85c"), CamadaAr);
                    _painel.Anunciar("Contra-ataque!", .9f);
                    break;
                case Aconteceu.EsquivaPerfeita:
                    _lento = .4f;
                    _painel.Anunciar("Esquiva perfeita: próximo golpe em dobro", 1.2f);
                    break;
                case Aconteceu.Quebrou:
                    _congela = .08f;
                    Faiscas(p, Vector2.zero, 12, Desenhos.Cor("#ffd85c"));
                    break;
                case Aconteceu.Finalizacao:
                    _congela = .16f;
                    _tremor = .3f;
                    var fim = Soltar(Desenhos.Corte, p - d * .8f + Vector2.up * .3f, Vector2.zero, .22f, Desenhos.Cor("#ff5a3c"), CamadaAr);
                    fim.S.transform.rotation = Quaternion.Euler(0, 0, Angulo(d));
                    fim.S.transform.localScale = Vector3.one * 1.5f;
                    _golpeAte = Time.unscaledTime + .22f;
                    _painel.Anunciar("Finalização!", .9f);
                    break;
                case Aconteceu.SemFolego:
                    _painel.Anunciar("Sem fôlego", .5f);
                    break;
                case Aconteceu.Onda:
                    _painel.Anunciar("Onda " + e.Valor + " de " + Regras.Ondas.Length, 1.4f);
                    break;
                case Aconteceu.Chefe:
                    _tremor = .3f;
                    _painel.Anunciar("Alerta: " + Regras.Chefe.Nome + ", ranque " + Regras.Chefe.Ranque, 2.4f);
                    break;
                case Aconteceu.Acerto:
                    _congela = Mathf.Max(_congela, .035f);
                    Faiscas(p, d, 5, Color.white);
                    break;
                case Aconteceu.Morte:
                    _congela = Mathf.Max(_congela, .06f);
                    _tremor = Mathf.Max(_tremor, .12f);
                    Faiscas(p, d, 14, Desenhos.Cor("#ffd85c"));
                    break;
                case Aconteceu.Pancada:
                    _tremor = Mathf.Max(_tremor, .1f);
                    Faiscas(p, Vector2.zero, 10, Desenhos.Cor("#a39bab"));
                    break;
                case Aconteceu.Dano:
                    _congela = .07f;
                    _tremor = .25f;
                    Faiscas(p, d, 8, Desenhos.Cor("#ff5a3c"));
                    break;
                case Aconteceu.Esquiva:
                    Faiscas(p, -d, 6, Desenhos.Cor("#a39bab"));
                    break;
            }
        }

        void Faiscas(Vector2 p, Vector2 d, int n, Color cor)
        {
            for (int k = 0; k < n; k++)
            {
                var e = Soltar(Desenhos.Ponto, p + Vector2.up * .4f, d * 3 + Random.insideUnitCircle * 4, Random.Range(.2f, .4f), cor, CamadaAr + 1);
                e.Encolhe = true;
            }
        }

        Efeito Soltar(Sprite s, Vector2 p, Vector2 vel, float vida, Color cor, int ordem)
        {
            var r = _livres.Count > 0 ? _livres.Pop() : Novo("Efeito", null, 0);
            r.gameObject.SetActive(true);
            r.sprite = s; r.color = cor; r.sortingOrder = ordem;
            r.transform.position = p;
            r.transform.rotation = Quaternion.identity;
            r.transform.localScale = Vector3.one;
            r.flipY = false;
            var e = new Efeito { S = r, Vida = vida, Total = vida, Vel = vel };
            _efeitos.Add(e);
            return e;
        }

        void Desenhar(float dt)
        {
            float k = _tela == Tela.Jogando ? Mathf.Clamp01(_acumulado / Regras.Passo) : 1;
            var h = _arena.Heroi;
            var pos = Vector2.Lerp(V(h.Antes), V(h.Pos), k);
            bool anda = h.Andando && _tela == Tela.Jogando;
            Por(_heroi, Desenhos.Heroi, pos, anda, h.Olhar.X < 0, 10);
            bool pisca = h.Invencivel > 0 && h.Esquivando <= 0 && (int)(Time.unscaledTime * 16) % 2 == 0;
            _heroi.Corpo.color = h.Vida <= 0 ? new Color(.45f, .4f, .5f) : h.Esquivando > 0 ? new Color(.6f, .8f, 1, .6f) : pisca ? new Color(1, 1, 1, .35f) : Color.white;

            bool golpeando = Time.unscaledTime < _golpeAte;
            Empunhar(_heroi, pos, V(h.Olhar), !golpeando && h.Vida > 0, h.Guardando > 0);

            _sairam.Clear();
            foreach (var id in _inimigos.Keys) _sairam.Add(id);
            foreach (var i in _arena.Inimigos)
            {
                _sairam.Remove(i.Id);
                if (!_inimigos.TryGetValue(i.Id, out var b)) _inimigos[i.Id] = b = NovoBoneco(i.Tipo.ToString());
                var p = Vector2.Lerp(V(i.Antes), V(i.Pos), k);
                Por(b, i.Tipo == Tipo.Esqueleto ? Desenhos.Esqueleto : i.Tipo == Tipo.Espirito ? Desenhos.Espirito : Desenhos.Chefe, p, i.Fase == Fase.Andando, h.Pos.X < i.Pos.X, 7);
                var cor = Color.white;
                if (i.Fase == Fase.Nascendo) cor.a = 1 - Mathf.Clamp01(i.Tempo / Regras.NascerTempo) * .8f;
                else if (i.Ferido > 0) cor = new Color(1, .45f, .4f);
                else if (i.Fase == Fase.Avisando && (int)(i.Tempo * 14) % 2 == 0) cor = new Color(1, .75f, .55f);
                if (i.Fase == Fase.Quebrado) cor = Color.Lerp(new Color(.55f, .55f, .7f), Desenhos.Cor("#ffd85c"), Mathf.PingPong(Time.unscaledTime * 4, .6f));
                b.Corpo.color = cor;
                if (i.Tipo != Tipo.Espirito)
                    Empunhar(b, p, i.Fase == Fase.Avisando && i.Ataque == Ataque.Pancada ? Vector2.up : V(h.Pos) - p, i.Fase != Fase.Nascendo && i.Fase != Fase.Quebrado, false);
                MostrarPostura(b, i);
                MostrarAviso(b, i, p);
            }
            foreach (var id in _sairam) { Destroy(_inimigos[id].T.gameObject); _inimigos.Remove(id); }

            while (_tiros.Count < _arena.Projeteis.Count) _tiros.Add(Novo("Tiro", Desenhos.Alma, CamadaAr));
            for (int n = 0; n < _tiros.Count; n++)
            {
                bool usa = n < _arena.Projeteis.Count;
                _tiros[n].enabled = usa;
                if (!usa) continue;
                var p = _arena.Projeteis[n];
                _tiros[n].sprite = p.DoHeroi ? Desenhos.Onda : Desenhos.Alma;
                _tiros[n].transform.rotation = Quaternion.Euler(0, 0, p.DoHeroi ? Angulo(V(p.Vel)) : 0);
                _tiros[n].transform.position = Vector2.Lerp(V(p.Antes), V(p.Pos), k) + Vector2.up * .4f;
            }

            if (_tela != Tela.Pausa)
                for (int n = _efeitos.Count - 1; n >= 0; n--)
                {
                    var e = _efeitos[n];
                    e.Vida -= dt;
                    if (e.Vida <= 0)
                    {
                        e.S.gameObject.SetActive(false);
                        _livres.Push(e.S);
                        _efeitos.RemoveAt(n);
                        continue;
                    }
                    e.S.transform.position += (Vector3)(e.Vel * dt);
                    if (e.Encolhe) e.S.transform.localScale = Vector3.one * Mathf.Ceil(e.Vida / e.Total * 2) / 2;
                }
            Enquadrar(pos, dt);
            Avisos(out var titulo, out var texto);
            _painel.Mostrar(_arena, _controles, titulo, texto);
        }

        static float Angulo(Vector2 d) => Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;

        /// <summary>A arma gira em volta do corpo na direção da mira; na guarda, fica atravessada na frente.</summary>
        void Empunhar(Boneco b, Vector2 p, Vector2 dir, bool mostra, bool guarda)
        {
            b.Arma.enabled = mostra;
            if (!mostra) return;
            if (dir.sqrMagnitude < .001f) dir = Vector2.right;
            dir.Normalize();
            float tamanho = b.Corpo.sprite.rect.width > 20 ? 1.6f : 1;
            b.Arma.transform.position = p + Vector2.up * .35f * tamanho + dir * .42f * tamanho;
            b.Arma.transform.rotation = Quaternion.Euler(0, 0, Angulo(dir) - (guarda ? 0 : 90));
            b.Arma.transform.localScale = Vector3.one * tamanho;
            b.Arma.sortingOrder = b.Corpo.sortingOrder + (dir.y > .3f ? -1 : 1);
        }

        static void MostrarPostura(Boneco b, Inimigo i)
        {
            // A postura do chefe já aparece no alto da tela.
            bool mostra = i.Tipo != Tipo.Chefe && i.Fase != Fase.Nascendo && i.Fase != Fase.Quebrado && i.Postura < i.Especie.Postura;
            b.PosturaFundo.enabled = b.Postura.enabled = mostra;
            if (!mostra) return;
            const float larguraPontos = 7;
            b.Postura.transform.localScale = new Vector3(larguraPontos * i.Postura / i.Especie.Postura, .5f, 1);
        }

        static void MostrarAviso(Boneco b, Inimigo i, Vector2 p)
        {
            b.Aviso.enabled = i.Fase == Fase.Avisando;
            if (!b.Aviso.enabled) return;
            float total = i.Ataque == Ataque.Investida ? Regras.ChefeInvestidaAviso : i.Ataque == Ataque.Roda ? Regras.ChefeRodaAviso : i.Especie.Aviso;
            float carga = 1 - Mathf.Clamp01(i.Tempo / total);
            var t = b.Aviso.transform;
            t.rotation = Quaternion.identity;
            b.Aviso.sortingOrder = CamadaMarca;
            switch (i.Ataque)
            {
                case Ataque.Pancada:
                    b.Aviso.sprite = i.Tipo == Tipo.Chefe ? Desenhos.CirculoGrande : Desenhos.Circulo;
                    t.position = V(i.Alvo);
                    t.localScale = Vector3.one * Mathf.Lerp(.5f, 1, carga);
                    break;
                case Ataque.Investida:
                    b.Aviso.sprite = Desenhos.Faixa;
                    t.position = p;
                    t.rotation = Quaternion.Euler(0, 0, Angulo(V(i.Alvo)));
                    t.localScale = new Vector3(Regras.ChefeInvestidaVel * Regras.ChefeInvestidaTempo * carga, 1, 1);
                    break;
                case Ataque.Tiro:
                    b.Aviso.sprite = Desenhos.Alma;
                    b.Aviso.sortingOrder = CamadaAr;
                    t.position = p + Vector2.up * .5f + V(i.Alvo) * .6f;
                    t.localScale = Vector3.one * Mathf.Lerp(.3f, 1.2f, carga);
                    break;
                case Ataque.Roda:
                    b.Aviso.sprite = Desenhos.CirculoGrande;
                    t.position = p;
                    t.localScale = Vector3.one * Mathf.Lerp(.2f, .8f, carga);
                    break;
            }
        }

        void Avisos(out string titulo, out string texto)
        {
            titulo = texto = null;
            string de = _controles.Toque ? "Toque na tela para " : "Clique ou aperte Enter para ";
            switch (_tela)
            {
                case Tela.Inicio:
                    titulo = "A luta";
                    texto = (_controles.Toque
                        ? "Arraste do lado esquerdo para andar.\nOs botões da direita golpeiam, esquivam e usam as habilidades.\nA mira procura o inimigo mais perto."
                        : "WASD ou setas: andar     Espaço ou Shift: esquivar\nMouse: mirar     Botão esquerdo ou J: golpe     Esc: pausar\nQ: investida     E: giro     R: onda     F ou botão direito: contra-ataque") + "\n\n" + de + "começar";
                    break;
                case Tela.Pausa:
                    titulo = "Pausa";
                    texto = de + "continuar";
                    break;
                case Tela.Fim:
                    titulo = _arena.Estado == Estado.Vitoria ? "Vitória!" : "Você caiu";
                    texto = "Tempo: " + Mathf.RoundToInt(_arena.Tempo) + " s     Onda " + _arena.Onda + " de " + Regras.Ondas.Length + "\n\n" + de + "jogar de novo";
                    break;
            }
        }

        void Enquadrar(Vector2 alvo, float dt)
        {
            // Escala inteira: cada pixel do desenho ocupa sempre o mesmo número de pixels da tela.
            int escala = Mathf.Max(1, Mathf.RoundToInt(Screen.height / 200f));
            float porUnidade = escala * Desenhos.PixelsPorUnidade;
            float meiaA = Screen.height / (2f * porUnidade), meiaL = Screen.width / (2f * porUnidade);
            _cam.orthographicSize = meiaA;
            _camPos = Vector2.Lerp(_camPos, alvo, 1 - Mathf.Exp(-8 * dt));
            var p = new Vector2(Limitar(_camPos.x, meiaL, Regras.Largura), Limitar(_camPos.y, meiaA, Regras.Altura));
            _tremor = Mathf.Max(0, _tremor - dt);
            if (_tremor > 0 && _tela != Tela.Pausa) p += Random.insideUnitCircle * Mathf.Min(_tremor, .15f);
            _cam.transform.position = new Vector3(Mathf.Round(p.x * porUnidade) / porUnidade, Mathf.Round(p.y * porUnidade) / porUnidade, -10);
        }

        static float Limitar(float v, float meia, float total)
        {
            const float folga = 1.5f;
            return meia * 2 >= total + folga * 2 ? total / 2 : Mathf.Clamp(v, meia - folga, total + folga - meia);
        }

        static Vector2 V(Vet v) => new Vector2(v.X, v.Y);
        static int Ordem(float y) => -Mathf.RoundToInt(y * 100);

        SpriteRenderer Novo(string nome, Sprite s, int ordem)
        {
            var r = new GameObject(nome).AddComponent<SpriteRenderer>();
            r.transform.SetParent(transform, false);
            r.sprite = s;
            r.sortingOrder = ordem;
            return r;
        }

        Boneco NovoBoneco(string nome)
        {
            var b = new Boneco { T = new GameObject(nome).transform };
            b.T.SetParent(transform, false);
            b.Sombra = Novo("Sombra", Desenhos.Sombra, CamadaMarca + 1);
            b.Corpo = Novo("Corpo", null, 0);
            b.Aviso = Novo("Aviso", null, CamadaMarca);
            b.Arma = Novo("Arma", Desenhos.Espada, 0);
            b.PosturaFundo = Novo("Postura fundo", Desenhos.Ponto, CamadaAr);
            b.Postura = Novo("Postura", Desenhos.Ponto, CamadaAr + 1);
            foreach (var r in new[] { b.Arma, b.PosturaFundo, b.Postura })
            {
                r.transform.SetParent(b.T, false);
                r.enabled = false;
            }
            b.PosturaFundo.color = new Color(.1f, .07f, .14f, .8f);
            b.PosturaFundo.transform.localPosition = b.Postura.transform.localPosition = new Vector3(0, 1.25f);
            b.PosturaFundo.transform.localScale = new Vector3(8, 1.5f, 1);
            b.Postura.color = Desenhos.Cor("#ffd85c");
            b.Sombra.transform.SetParent(b.T, false);
            b.Corpo.transform.SetParent(b.T, false);
            b.Aviso.transform.SetParent(b.T, false);
            b.Aviso.enabled = false;
            return b;
        }

        static void Por(Boneco b, Sprite[] ciclo, Vector2 p, bool anda, bool vira, float ritmo)
        {
            b.T.position = p;
            // O ponto da regra é o pé do boneco; o desenho desce um pouco para a base cair na sombra.
            b.Corpo.transform.localPosition = new Vector3(0, -.2f);
            b.Sombra.transform.localPosition = new Vector3(0, -.15f);
            b.Corpo.sprite = anda ? ciclo[1 + (int)(Time.unscaledTime * ritmo) % 2] : ciclo[0];
            b.Corpo.flipX = vira;
            b.Corpo.sortingOrder = Ordem(p.y);
        }
    }
}
