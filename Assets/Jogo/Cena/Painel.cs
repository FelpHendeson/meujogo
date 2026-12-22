using UnityEngine;
using UnityEngine.UI;

namespace Jogo
{
    public enum Botao { Nenhum, Golpe, Esquiva, Habilidade1, Habilidade2, Habilidade3, Habilidade4 }

    /// <summary>Vida, avisos e botões de toque. Medidas em pixels de uma tela de referência de 720 de altura.</summary>
    public sealed class Painel
    {
        readonly RectTransform _raiz;
        readonly Canvas _tela;
        readonly Font _fonte;
        readonly Image[] _coracoes = new Image[Regras.VidaHeroi / 2];
        readonly Text _onda, _titulo, _texto, _chefeNome, _faixaTexto;
        readonly Image _veu, _base, _alavanca, _pausa, _folego, _chefeFundo, _chefeVida, _chefePostura, _faixa;
        readonly Image[] _botoes = new Image[6];
        static readonly Vector2[] Lugares =
        {
            new Vector2(-115, 115), new Vector2(-265, 75), new Vector2(-250, 205),
            new Vector2(-135, 275), new Vector2(-385, 90), new Vector2(-375, 225)
        };
        static readonly float[] Raios = { 78, 58, 54, 54, 54, 54 };
        readonly string[] _nomes = { "Golpe", "Esquiva", "", "", "", "" };
        const float LarguraFolego = 226, LarguraChefe = 560;
        float _faixaAte;
        Rect _segura;

        float Escala => _tela.scaleFactor;
        public float RaioDirecional => 85 * Escala;

        public Painel(Transform pai)
        {
            var o = new GameObject("Painel", typeof(Canvas), typeof(CanvasScaler));
            o.transform.SetParent(pai, false);
            _tela = o.GetComponent<Canvas>();
            _tela.renderMode = RenderMode.ScreenSpaceOverlay;
            var e = o.GetComponent<CanvasScaler>();
            e.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            e.referenceResolution = new Vector2(1280, 720);
            e.matchWidthOrHeight = 1;
            _fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            _veu = Imagem("Véu", o.transform, null, new Color(.07f, .05f, .1f, .72f));
            Esticar(_veu.rectTransform);
            _raiz = new GameObject("Área segura", typeof(RectTransform)).GetComponent<RectTransform>();
            _raiz.SetParent(o.transform, false);
            Esticar(_raiz);

            for (int n = 0; n < _coracoes.Length; n++)
            {
                _coracoes[n] = Imagem("Coração", _raiz, Desenhos.CoracaoCheio, Color.white);
                Por(_coracoes[n].rectTransform, new Vector2(0, 1), new Vector2(40 + n * 46, -40), new Vector2(42, 42));
            }
            _onda = Escrever("Onda", _raiz, 30, new Vector2(.5f, 1), new Vector2(0, -36), new Vector2(500, 50));
            for (int n = 0; n < 4; n++) _nomes[n + 2] = Regras.Habilidades[n].Nome;
            for (int n = 0; n < _botoes.Length; n++)
            {
                _botoes[n] = Imagem(_nomes[n], _raiz, Desenhos.Disco, Color.white);
                Por(_botoes[n].rectTransform, new Vector2(1, 0), Lugares[n], Vector2.one * Raios[n] * 2);
                var t = Escrever(_nomes[n], _botoes[n].transform, 20, new Vector2(.5f, .5f), Vector2.zero, new Vector2(150, 40));
                t.text = _nomes[n];
            }
            var escuro = new Color(.07f, .05f, .1f, .8f);
            Barra("Fôlego fundo", _raiz, new Vector2(0, 1), new Vector2(19, -76), new Vector2(LarguraFolego + 6, 16), escuro);
            _folego = Barra("Fôlego", _raiz, new Vector2(0, 1), new Vector2(22, -76), new Vector2(LarguraFolego, 10), Desenhos.Cor("#79aee0"));
            _chefeFundo = Barra("Chefe fundo", _raiz, new Vector2(.5f, 1), new Vector2(-LarguraChefe / 2 - 4, -104), new Vector2(LarguraChefe + 8, 32), escuro);
            _chefeVida = Barra("Chefe vida", _raiz, new Vector2(.5f, 1), new Vector2(-LarguraChefe / 2, -99), new Vector2(LarguraChefe, 14), Desenhos.Cor("#b8343a"));
            _chefePostura = Barra("Chefe postura", _raiz, new Vector2(.5f, 1), new Vector2(-LarguraChefe / 2, -113), new Vector2(LarguraChefe, 6), Desenhos.Cor("#ffd85c"));
            _chefeNome = Escrever("Chefe nome", _raiz, 24, new Vector2(.5f, 1), new Vector2(0, -74), new Vector2(600, 34));
            _faixa = Imagem("Faixa do Sistema", _raiz, null, new Color(.1f, .2f, .4f, .85f));
            Por(_faixa.rectTransform, new Vector2(.5f, 1), new Vector2(0, -190), new Vector2(620, 66));
            _faixaTexto = Escrever("Texto da faixa", _faixa.transform, 28, new Vector2(.5f, .5f), Vector2.zero, new Vector2(600, 60));
            _base = Imagem("Direcional", o.transform, Desenhos.Disco, new Color(1, 1, 1, .18f));
            _alavanca = Imagem("Alavanca", o.transform, Desenhos.Disco, new Color(1, 1, 1, .45f));
            _base.rectTransform.sizeDelta = Vector2.one * 190;
            _alavanca.rectTransform.sizeDelta = Vector2.one * 84;
            _pausa = Imagem("Pausa", _raiz, Desenhos.Disco, new Color(1, 1, 1, .25f));
            Por(_pausa.rectTransform, new Vector2(1, 1), new Vector2(-50, -50), Vector2.one * 68);
            Escrever("II", _pausa.transform, 26, new Vector2(.5f, .5f), Vector2.zero, new Vector2(60, 40)).text = "II";
            _titulo = Escrever("Título", _raiz, 64, new Vector2(.5f, .5f), new Vector2(0, 90), new Vector2(1100, 100));
            _texto = Escrever("Texto", _raiz, 28, new Vector2(.5f, .5f), new Vector2(0, -50), new Vector2(1100, 220));
        }

        public void Mostrar(Arena a, Controles c, string titulo, string texto)
        {
            Encaixar();
            for (int n = 0; n < _coracoes.Length; n++)
            {
                int vida = a.Heroi.Vida - n * 2;
                _coracoes[n].sprite = vida > 0 ? Desenhos.CoracaoCheio : Desenhos.CoracaoSemVida;
                // Meio coração: o mesmo desenho, mais apagado.
                _coracoes[n].color = vida == 1 ? new Color(1, 1, 1, .55f) : Color.white;
            }
            _onda.text = a.Onda == 0 ? "" : "Onda " + a.Onda + " de " + Regras.Ondas.Length;
            bool aviso = titulo != null;
            _veu.enabled = aviso;
            _titulo.text = titulo ?? "";
            _texto.text = texto ?? "";
            bool toque = c.Toque && !aviso;
            for (int n = 0; n < _botoes.Length; n++)
            {
                _botoes[n].gameObject.SetActive(toque);
                bool pode = n < 2 || a.Heroi.Folego >= Regras.Habilidades[n - 2].Custo;
                float espera = n == 0 ? 0 : n == 1 ? a.Heroi.EsperaEsquiva / Regras.EsquivaEspera
                    : a.Heroi.Esperas[n - 2] / Regras.Habilidades[n - 2].Espera;
                var cor = pode ? new Color(.24f, .39f, .69f) : new Color(.35f, .33f, .4f);
                cor.a = Mathf.Lerp(.65f, .22f, espera);
                _botoes[n].color = cor;
            }
            _folego.rectTransform.sizeDelta = new Vector2(LarguraFolego * a.Heroi.Folego / Regras.FolegoMax, 10);
            _folego.color = Desenhos.Cor(a.Heroi.Foco > 0 ? "#ffd85c" : "#79aee0");
            Inimigo chefe = null;
            foreach (var i in a.Inimigos) if (i.Tipo == Tipo.Chefe) chefe = i;
            _chefeFundo.enabled = _chefeVida.enabled = _chefePostura.enabled = _chefeNome.enabled = chefe != null;
            if (chefe != null)
            {
                _chefeNome.text = chefe.Especie.Nome + "   Ranque " + chefe.Especie.Ranque;
                _chefeVida.rectTransform.sizeDelta = new Vector2(LarguraChefe * Mathf.Max(0, chefe.Vida) / chefe.Especie.Vida, 14);
                _chefePostura.rectTransform.sizeDelta = new Vector2(LarguraChefe * chefe.Postura / chefe.Especie.Postura, 6);
            }
            bool faixa = !aviso && Time.unscaledTime < _faixaAte;
            _faixa.gameObject.SetActive(faixa);
            _pausa.gameObject.SetActive(toque);
            _base.enabled = _alavanca.enabled = toque && c.DirecionalAtivo;
            _base.rectTransform.position = c.CentroDirecional;
            _alavanca.rectTransform.position = c.CentroDirecional + c.Direcional * RaioDirecional;
        }

        /// <summary>Mensagem curta do Sistema, no alto da tela.</summary>
        public void Anunciar(string texto, float segundos)
        {
            _faixaTexto.text = texto;
            _faixaAte = Time.unscaledTime + segundos;
        }

        public Botao BotaoEm(Vector2 p)
        {
            // Os botões ficam próximos: vale o que estiver mais perto do dedo, em relação ao tamanho dele.
            int melhor = -1;
            float menor = 1.15f;
            for (int n = 0; n < _botoes.Length; n++)
            {
                float d = Vector2.Distance(p, _botoes[n].rectTransform.position) / (Raios[n] * Escala);
                if (d < menor) { menor = d; melhor = n; }
            }
            return (Botao)(melhor + 1);
        }

        public bool NaPausa(Vector2 p) =>
            _pausa.gameObject.activeSelf && Vector2.Distance(p, _pausa.rectTransform.position) < 50 * Escala;

        /// <summary>Tira os botões de baixo do recorte da câmera e dos cantos do celular.</summary>
        void Encaixar()
        {
            var s = Screen.safeArea;
            if (s == _segura) return;
            _segura = s;
            _raiz.anchorMin = new Vector2(s.xMin / Screen.width, s.yMin / Screen.height);
            _raiz.anchorMax = new Vector2(s.xMax / Screen.width, s.yMax / Screen.height);
        }

        static void Esticar(RectTransform r)
        {
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        static void Por(RectTransform r, Vector2 ancora, Vector2 pos, Vector2 tam)
        {
            r.anchorMin = r.anchorMax = ancora;
            r.anchoredPosition = pos;
            r.sizeDelta = tam;
        }

        /// <summary>Barra que cresce da esquerda para a direita.</summary>
        static Image Barra(string nome, Transform pai, Vector2 ancora, Vector2 pos, Vector2 tam, Color cor)
        {
            var i = Imagem(nome, pai, null, cor);
            i.rectTransform.pivot = new Vector2(0, .5f);
            Por(i.rectTransform, ancora, pos, tam);
            return i;
        }

        static Image Imagem(string nome, Transform pai, Sprite s, Color cor)
        {
            var i = new GameObject(nome, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            i.transform.SetParent(pai, false);
            i.sprite = s; i.color = cor; i.raycastTarget = false;
            return i;
        }

        Text Escrever(string nome, Transform pai, int tamanho, Vector2 ancora, Vector2 pos, Vector2 tam)
        {
            var t = new GameObject(nome, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            t.transform.SetParent(pai, false);
            t.font = _fonte; t.fontSize = tamanho; t.color = Desenhos.Cor("#f3ead2");
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            Por(t.rectTransform, ancora, pos, tam);
            return t;
        }
    }
}
