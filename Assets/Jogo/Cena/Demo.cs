using System.IO;
using UnityEngine;

namespace Jogo
{
    /// <summary>
    /// Verificação do executável: MeuJogo.exe -demo C:\pasta joga sozinho, salva imagens e o resultado na pasta e fecha.
    /// </summary>
    public sealed class Demo
    {
        readonly string _pasta;
        readonly float _inicio;
        float _proxima = 1;
        int _fotos, _quadros;
        float _fim;

        Demo(string pasta)
        {
            _pasta = pasta;
            _inicio = Time.realtimeSinceStartup;
            Directory.CreateDirectory(pasta);
        }

        public static Demo DosArgumentos()
        {
            var a = System.Environment.GetCommandLineArgs();
            int n = System.Array.IndexOf(a, "-demo");
            return n >= 0 && n + 1 < a.Length ? new Demo(a[n + 1]) : null;
        }

        public void Quadro(Arena arena)
        {
            _quadros++;
            float t = Time.realtimeSinceStartup - _inicio;
            if (t >= _proxima && _fotos < 12)
            {
                ScreenCapture.CaptureScreenshot(Path.Combine(_pasta, "tela-" + _fotos++.ToString("00") + ".png"));
                _proxima += 4;
            }
            if (_fim == 0 && (arena.Estado != Estado.Jogando || t > 180))
            {
                _fim = t + 1.5f;
                ScreenCapture.CaptureScreenshot(Path.Combine(_pasta, "fim.png"));
            }
            if (_fim == 0 || t < _fim) return;
            File.WriteAllText(Path.Combine(_pasta, "resultado.txt"),
                "estado=" + arena.Estado + "\nonda=" + arena.Onda + "\nvida=" + arena.Heroi.Vida + "\nsegundos=" + t.ToString("0") +
                "\nfps=" + (_quadros / t).ToString("0") + "\ntela=" + Screen.width + "x" + Screen.height + "\n");
            Application.Quit(arena.Estado == Estado.Jogando ? 1 : 0);
        }
    }
}
