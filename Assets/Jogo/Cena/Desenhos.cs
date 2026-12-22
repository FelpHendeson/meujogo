using System.Collections.Generic;
using UnityEngine;

namespace Jogo
{
    /// <summary>Pixel art provisória, em grade de texto: uma letra por pixel, 16 pixels por unidade.</summary>
    public static class Desenhos
    {
        public const int PixelsPorUnidade = 16;

        static readonly Dictionary<char, string> Cores = new Dictionary<char, string>
        {
            { 'o', "#231b2e" }, { 'h', "#6b3a2e" }, { 'H', "#a0603c" }, { 's', "#d18e68" }, { 'S', "#f4c9a0" },
            { 'b', "#253366" }, { 'B', "#3e64b0" }, { 'L', "#79aee0" }, { 'l', "#c98a3a" }, { 'p', "#4a4458" },
            { 'e', "#ff5a3c" }, { 'w', "#f3ead2" },
            { 'm', "#2c5a66" }, { 'M', "#4f95a0" }, { 'N', "#9fe0dc" }, { 'k', "#17121f" }, { 'c', "#ffd85c" },
            { 'q', "#b8a98a" }, { 'z', "#7d6e5e" }, { 'x', "#3a4052" }, { 'X', "#667088" }, { 'W', "#a9b4c6" },
            { 'r', "#7b1f24" }, { 'R', "#b8343a" }
        };

        static readonly string[] HeroiCorpo =
        {
            ".....oooo.....",
            "...oohHHhoo...",
            "..ohhHHHhhho..",
            "..ohHHhhhhho..",
            "..ohhsshshho..",
            "..ohsSSSSsho..",
            "..ohsoSSosho..",
            "...osSSSSso...",
            "....oosSoo....",
            "...obLBBBbo...",
            "..obLBBBBbbo..",
            "..oBoBBBBobo..",
            "..osoBBBbobo..",
            "...oollclooso."
        };
        static readonly string[] HeroiParado = { "...obbBBbbo...", "....opoopo....", "....opoopo....", "....ohoohho..." };
        static readonly string[] HeroiPasso1 = { "...obbBBbbo...", "...oppoopo....", "...ohooopo....", "....oo.ohho..." };
        static readonly string[] HeroiPasso2 = { "...obbBBbbo...", "....opooppo...", "....opooohho..", "....ohho.oo..." };

        static readonly string[] EsqueletoCorpo =
        {
            "....oooooo....",
            "...owwwwwqo...",
            "..owwwwwwqqo..",
            "..owwwwwwqqo..",
            "..owkkwwkkqo..",
            "..owkewwkeqo..",
            "..oqwwkkwqzo..",
            "...owwwwqqo...",
            "...okwkwkqo...",
            "....ooqqoo....",
            "...owwqqwqo...",
            "..owoqwwqozo..",
            "..owowkkqozo..",
            "..owoqwwqozo..",
            "..oqo.qq.ozo.."
        };
        static readonly string[] EsqueletoParado =
        {
            "...ooqwwqoo...",
            "....oqoowo....",
            "....owo.qo....",
            "...oowo.qoo..."
        };
        static readonly string[] EsqueletoPasso1 =
        {
            "...ooqwwqoo...",
            "....oqoowo....",
            "...owo..qo....",
            "...ooo.oqoo..."
        };
        static readonly string[] EsqueletoPasso2 =
        {
            "...ooqwwqoo...",
            "....oqoowo....",
            "....owo..qo...",
            "...oowo.ooo..."
        };

        static readonly string[] ChefeCorpo =
        {
            ".........oooooo.........",
            "........oWXXXXxo........",
            ".......oWWXXXXXxo.......",
            ".......oWXXXXXXxo.......",
            ".......oXkkkkkkxo.......",
            ".......oXkekkekxo.......",
            ".......oXkkkkkkxo.......",
            "....ooooxXXkkXxxoooo....",
            "...oWWXxoxXXXxxoWXXxo...",
            "..oWWXXXxooooooWXXXXxo..",
            "..oWXXXxoWXXXXxoXXXXxo..",
            "..oXXXxooWXXXXxooXXxxo..",
            "..ooxxooWXXeeXXxooxxoo..",
            ".oWXooooWXXeeXXxoooXxo..",
            ".oWXxo.oxXXXXXXxo.oXxxo.",
            ".oXXxo.orRRRRRRro.oXxxo.",
            ".oxxo..oxxXllXxxo..oxxo.",
            "..oo...orRRooRRro...oo..",
            ".......orRRooRRro......."
        };
        static readonly string[] ChefeParado =
        {
            ".......oXXxooXXxo.......",
            ".......oXXxooXXxo.......",
            ".......oXXxooXXxo.......",
            "......oXXXxooXXXxo......"
        };
        static readonly string[] ChefePasso1 =
        {
            ".......oXXxooXXxo.......",
            ".......oXXxooXXxo.......",
            "......oXXXxooxxo........",
            "......oooooooooo........"
        };
        static readonly string[] ChefePasso2 =
        {
            ".......oXXxooXXxo.......",
            ".......oXXxooXXxo.......",
            "........oxxooXXXxo......",
            "........oooooooooo......"
        };

        static readonly string[] EspadaGrade =
        {
            "..o..",
            ".oWo.",
            ".oWo.",
            ".oWo.",
            ".oWo.",
            ".oWo.",
            ".oWo.",
            ".oWo.",
            ".oWo.",
            "olllo",
            ".oho.",
            ".oho.",
            "..o.."
        };

        static readonly string[] EspiritoCorpo =
        {
            "......oo......",
            ".....oNMo.....",
            "....oNMMmo....",
            "...oNMMMMmo...",
            "...oNMkkMmo...",
            "..oNMkkkkmmo..",
            "..oMMckkcmmo..",
            "..oMMkkkkmmo..",
            "...oMMkkmmo...",
            "...oNMMMmmo...",
            "..oNMMMMMmmo..",
            ".oNMoMMMmomo..",
            ".oMMoMMMmomo..",
            "..oo.oMMmooo..",
            "...oNMMMMmo...",
            "...oNMMMMmmo.."
        };
        static readonly string[] EspiritoParado = { "..oNMMMMMmmo..", "..oMoMMomomo..", "...o.oMo.o.o.." };
        static readonly string[] EspiritoPasso1 = { "..oNMMMMMmmo..", "..oMMoMmoMmo..", "..oo.oMo.oo..." };
        static readonly string[] EspiritoPasso2 = { "..oNMMMMMmmo..", "..oMoMMomomo..", "...o.oMo.o.o.." };

        static readonly string[] Coracao =
        {
            ".oo.oo.", "oweoeeo", "oeeeeeo", "oeeeeeo", ".oeeeo.", "..oeo..", "...o..."
        };
        static readonly string[] CoracaoVazio =
        {
            ".oo.oo.", "opppppo", "opppppo", "opppppo", ".opppo.", "..opo..", "...o..."
        };

        public static Sprite[] Heroi, Esqueleto, Espirito, Chefe;
        public static Sprite CoracaoCheio, CoracaoSemVida, Sombra, Circulo, CirculoGrande, Faixa, Corte, Giro, Onda, Alma, Espada, Ponto, Pilar, Disco;

        public static void Preparar()
        {
            if (Heroi != null) return;
            Heroi = Ciclo("heroi", HeroiCorpo, HeroiParado, HeroiPasso1, HeroiPasso2);
            Esqueleto = Ciclo("esqueleto", EsqueletoCorpo, EsqueletoParado, EsqueletoPasso1, EsqueletoPasso2);
            Espirito = Ciclo("espirito", EspiritoCorpo, EspiritoParado, EspiritoPasso1, EspiritoPasso2);
            Chefe = Ciclo("chefe", ChefeCorpo, ChefeParado, ChefePasso1, ChefePasso2);
            Espada = DaGrade("espada", EspadaGrade, new Vector2(.5f, .15f));
            CoracaoCheio = DaGrade("coracao", Coracao, new Vector2(.5f, .5f));
            CoracaoSemVida = DaGrade("coracao-vazio", CoracaoVazio, new Vector2(.5f, .5f));
            Sombra = Pintar("sombra", 14, 6, (x, y) => Elipse(x, y, 14, 6) < 1 ? new Color(0, 0, 0, .35f) : Color.clear);
            Ponto = Pintar("ponto", 2, 2, (x, y) => Color.white);
            Disco = Pintar("disco", 48, 48, (x, y) => Elipse(x, y, 48, 48) < 1 ? Color.white : Color.clear);
            Circulo = Aviso("aviso", Regras.Esqueleto.RaioPancada);
            CirculoGrande = Aviso("aviso-grande", Regras.Chefe.RaioPancada);
            Faixa = Pintar("faixa", 16, 22, (x, y) => new Color(1, .3f, .2f, y < 2 || y > 19 ? .9f : .28f), new Vector2(0, .5f));
            int g = Mathf.RoundToInt(Regras.GolpeAlcance * 2 * PixelsPorUnidade);
            Corte = Pintar("corte", g, g, (x, y) =>
            {
                float px = x + .5f - g / 2f, py = y + .5f - g / 2f, r = Mathf.Sqrt(px * px + py * py) / (g / 2f);
                float abre = r < .01f ? 0 : px / (r * g / 2f);
                if (abre < Regras.GolpeCosseno || r > 1) return Color.clear;
                float dentro = Mathf.Lerp(.95f, .62f, Mathf.InverseLerp(Regras.GolpeCosseno, 1, abre));
                return r < dentro ? Color.clear : r > .86f ? Color.white : Cor("#79aee0");
            });
            int v = Mathf.RoundToInt(Regras.GiroRaio * 2 * PixelsPorUnidade);
            Giro = Pintar("giro", v, v, (x, y) =>
            {
                float e = Elipse(x, y, v, v);
                return e > 1 || e < .55f ? Color.clear : e > .8f ? Color.white : Cor("#79aee0");
            });
            Onda = Pintar("onda", 10, 20, (x, y) =>
            {
                float fora = Elipse(x - 5, y, 10, 20), dentro = Elipse(x, y, 10, 20);
                return x < 4 || dentro > 1 ? Color.clear : fora < .5f && x < 6 ? Color.clear : x > 7 ? Color.white : Cor("#79aee0");
            });
            Alma = Orbe("alma", "#ffffff", "#4fd0b8");
            Pilar = Pintar("pilar", 32, 44, (x, y) =>
            {
                bool borda = x == 0 || x == 31 || y == 0 || y == 43;
                if (borda) return Cor("#231b2e");
                if (y < 12)
                {
                    bool junta = y == 6 || (x + (y > 6 ? 8 : 0)) % 16 == 0;
                    return Cor(junta ? "#2f2a3d" : "#4a4458");
                }
                if (y == 12) return Cor("#2f2a3d");
                if (x < 3 || y > 40) return Cor("#a39bab");
                return Cor((x * 7 + y * 13) % 29 == 0 ? "#6a6276" : "#857c90");
            }, new Vector2(0, 0));
        }

        static Sprite Aviso(string nome, float raio)
        {
            int d = Mathf.RoundToInt(raio * 2 * PixelsPorUnidade);
            return Pintar(nome, d, d, (x, y) =>
            {
                float e = Elipse(x, y, d, d);
                return e >= 1 ? Color.clear : new Color(1, .3f, .2f, e > .78f ? .9f : .28f);
            });
        }

        static Sprite Orbe(string nome, string centro, string borda) => Pintar(nome, 7, 7, (x, y) =>
        {
            float e = Elipse(x, y, 7, 7);
            return e >= 1.05f ? Color.clear : Cor(e < .4f ? centro : borda);
        });

        /// <summary>Chão e paredes numa textura só, do tamanho da arena mais uma borda.</summary>
        public static Sprite Chao(int borda)
        {
            int l = ((int)Regras.Largura + borda * 2) * 16, a = ((int)Regras.Altura + borda * 2) * 16, b = borda * 16;
            return Pintar("chao", l, a, (x, y) =>
            {
                int ax = x - b, ay = y - b, w = l - b * 2, h = a - b * 2;
                if (ax < 0 || ay < 0 || ax >= w || ay >= h)
                {
                    // Só a parede de cima mostra a face de pedra; as outras mostram o topo.
                    if (ay >= h && ay < h + 20 && ax >= 0 && ax < w)
                    {
                        int fila = (ay - h) / 7;
                        bool junta = (ay - h) % 7 == 0 || (ax + fila * 9) % 18 == 0;
                        return Cor(junta ? "#2f2a3d" : fila == 2 ? "#6a6276" : "#4a4458");
                    }
                    bool beira = ax >= -2 && ax < w + 2 && ay >= -2 && ay < h + 22;
                    return Cor(beira ? "#857c90" : "#1c1726");
                }
                int tx = ax / 16, ty = ay / 16, mx = ax % 16, my = ay % 16;
                int sorte = Embaralhar(tx, ty);
                if (mx == 0 || my == 0) return Cor("#3b4a3f");
                if (sorte % 11 == 0 && Embaralhar(ax / 2, ay / 2) % 5 == 0) return Cor("#5d7a4d");
                if (mx == 15 || my == 15) return Cor("#566a58");
                if (Embaralhar(ax, ay) % 47 == 0) return Cor("#42523f");
                return Cor(sorte % 3 == 0 ? "#4d6150" : "#4a5c4c");
            });
        }

        static int Embaralhar(int x, int y)
        {
            unchecked
            {
                uint n = (uint)(x * 374761393 + y * 668265263);
                n = (n ^ (n >> 13)) * 1274126177u;
                return (int)((n ^ (n >> 16)) & 0xFFFF);
            }
        }

        static float Elipse(int x, int y, float l, float a)
        {
            float dx = (x + .5f - l / 2) / (l / 2), dy = (y + .5f - a / 2) / (a / 2);
            return dx * dx + dy * dy;
        }

        public static Color Cor(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            return c;
        }

        static Sprite[] Ciclo(string nome, string[] corpo, params string[][] pernas)
        {
            var s = new Sprite[pernas.Length];
            for (int n = 0; n < s.Length; n++)
            {
                var g = new string[corpo.Length + pernas[n].Length];
                corpo.CopyTo(g, 0);
                pernas[n].CopyTo(g, corpo.Length);
                s[n] = DaGrade(nome + n, g, new Vector2(.5f, 0));
            }
            return s;
        }

        static Sprite DaGrade(string nome, string[] g, Vector2 pivo)
        {
            int a = g.Length, l = g[0].Length;
            var paleta = new Dictionary<char, Color>();
            foreach (var par in Cores) paleta[par.Key] = Cor(par.Value);
            return Pintar(nome, l, a, (x, y) => paleta.TryGetValue(g[a - 1 - y][x], out var c) ? c : Color.clear, pivo);
        }

        static Sprite Pintar(string nome, int l, int a, System.Func<int, int, Color> cor) =>
            Pintar(nome, l, a, cor, new Vector2(.5f, .5f));

        static Sprite Pintar(string nome, int l, int a, System.Func<int, int, Color> cor, Vector2 pivo)
        {
            var t = new Texture2D(l, a, TextureFormat.RGBA32, false)
            { name = nome, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[l * a];
            for (int y = 0; y < a; y++) for (int x = 0; x < l; x++) px[y * l + x] = cor(x, y);
            t.SetPixels32(px);
            t.Apply(false, true);
            var s = Sprite.Create(t, new Rect(0, 0, l, a), pivo, PixelsPorUnidade, 0, SpriteMeshType.FullRect);
            s.name = nome;
            return s;
        }
    }
}
