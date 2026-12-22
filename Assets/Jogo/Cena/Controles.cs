using UnityEngine;
using UnityEngine.InputSystem;

namespace Jogo
{
    /// <summary>Junta teclado e mouse, controle e toque num único comando por passo.</summary>
    public sealed class Controles
    {
        public bool Toque { get; private set; } = Application.isMobilePlatform;
        /// <summary>Onde o direcional apareceu e quanto está puxado (−1 a 1), para o painel desenhar.</summary>
        public Vector2 CentroDirecional { get; private set; }
        public Vector2 Direcional { get; private set; }
        public bool DirecionalAtivo => _dedo >= 0;
        public bool Golpe { get; private set; }
        public bool Esquiva { get; private set; }
        /// <summary>Habilidade pressionada, de 1 a 4. Zero = nenhuma.</summary>
        public int Habilidade { get; private set; }

        int _dedo = -1;
        bool _golpeGuardado, _esquivaGuardada, _mouseMira;
        int _habilidadeGuardada;

        /// <summary>Lê os aparelhos. Chamar uma vez por quadro. Devolve se o jogador pediu para confirmar ou pausar.</summary>
        public void Ler(Painel painel, out bool confirmar, out bool pausar)
        {
            confirmar = pausar = false;
            Golpe = Esquiva = false;
            Habilidade = 0;
            var t = Keyboard.current;
            var m = Mouse.current;
            var g = Gamepad.current;
            if (t != null)
            {
                if (t.anyKey.wasPressedThisFrame) Toque = false;
                Golpe |= t.jKey.isPressed;
                Esquiva |= t.spaceKey.isPressed || t.leftShiftKey.isPressed;
                if (t.jKey.isPressed) _mouseMira = false;
                if (t.qKey.isPressed || t.digit1Key.isPressed) Habilidade = 1;
                else if (t.eKey.isPressed || t.digit2Key.isPressed) Habilidade = 2;
                else if (t.rKey.isPressed || t.digit3Key.isPressed) Habilidade = 3;
                else if (t.fKey.isPressed || t.digit4Key.isPressed) Habilidade = 4;
                confirmar |= t.enterKey.wasPressedThisFrame || t.spaceKey.wasPressedThisFrame;
                pausar |= t.escapeKey.wasPressedThisFrame || t.pKey.wasPressedThisFrame;
            }
            if (m != null && !Toque)
            {
                if (m.delta.ReadValue().sqrMagnitude > 1 || m.leftButton.isPressed || m.rightButton.isPressed) _mouseMira = true;
                Golpe |= m.leftButton.isPressed;
                // O contra-ataque precisa de resposta rápida, então também fica no botão direito.
                if (m.rightButton.isPressed) Habilidade = 4;
                confirmar |= m.leftButton.wasPressedThisFrame;
            }
            if (g != null)
            {
                Golpe |= g.buttonWest.isPressed;
                Esquiva |= g.buttonSouth.isPressed;
                if (g.buttonNorth.isPressed) Habilidade = 1;
                else if (g.buttonEast.isPressed) Habilidade = 2;
                else if (g.rightShoulder.isPressed) Habilidade = 3;
                else if (g.leftShoulder.isPressed) Habilidade = 4;
                confirmar |= g.buttonSouth.wasPressedThisFrame;
                pausar |= g.startButton.wasPressedThisFrame;
                if (g.leftStick.ReadValue().sqrMagnitude > .1f || g.rightStick.ReadValue().sqrMagnitude > .1f) _mouseMira = false;
            }
            LerToque(painel, ref confirmar, ref pausar);
            // Toques curtos entre dois passos não podem se perder.
            _golpeGuardado |= Golpe; _esquivaGuardada |= Esquiva;
            if (Habilidade > 0) _habilidadeGuardada = Habilidade;
        }

        void LerToque(Painel painel, ref bool confirmar, ref bool pausar)
        {
            var tela = Touchscreen.current;
            if (tela == null) { _dedo = -1; Direcional = Vector2.zero; return; }
            bool achou = false;
            foreach (var d in tela.touches)
            {
                bool comecou = d.press.wasPressedThisFrame;
                if (!d.press.isPressed && !comecou) continue;
                Toque = true;
                int id = d.touchId.ReadValue();
                var p = d.position.ReadValue();
                if (comecou)
                {
                    confirmar = true;
                    if (painel.NaPausa(p)) { pausar = true; confirmar = false; continue; }
                }
                if (id == _dedo) { achou = true; Puxar(p, painel); continue; }
                var botao = painel.BotaoEm(p);
                if (botao == Botao.Golpe) { Golpe = true; continue; }
                if (botao == Botao.Esquiva) { Esquiva = true; continue; }
                if (botao != Botao.Nenhum) { Habilidade = botao - Botao.Habilidade1 + 1; continue; }
                if (comecou && _dedo < 0 && p.x < Screen.width * .5f)
                {
                    _dedo = id; achou = true;
                    CentroDirecional = p;
                    Direcional = Vector2.zero;
                }
            }
            if (!achou) { _dedo = -1; Direcional = Vector2.zero; }
        }

        void Puxar(Vector2 p, Painel painel)
        {
            float raio = painel.RaioDirecional;
            var v = p - CentroDirecional;
            // O centro acompanha o dedo que passou do limite, para a volta responder na hora.
            if (v.magnitude > raio) CentroDirecional = p - v.normalized * raio;
            v = Vector2.ClampMagnitude(v / raio, 1);
            Direcional = v.magnitude < .15f ? Vector2.zero : v;
        }

        public Comando Tirar(Camera cam, Vector2 heroi)
        {
            var mover = Direcional;
            var mirar = Vector2.zero;
            var t = Keyboard.current;
            if (t != null)
            {
                if (t.wKey.isPressed || t.upArrowKey.isPressed) mover.y += 1;
                if (t.sKey.isPressed || t.downArrowKey.isPressed) mover.y -= 1;
                if (t.dKey.isPressed || t.rightArrowKey.isPressed) mover.x += 1;
                if (t.aKey.isPressed || t.leftArrowKey.isPressed) mover.x -= 1;
            }
            var g = Gamepad.current;
            if (g != null) { mover += g.leftStick.ReadValue(); mirar = g.rightStick.ReadValue(); }
            if (!Toque && _mouseMira && Mouse.current != null)
                mirar = (Vector2)cam.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - heroi;
            var c = new Comando
            {
                Mover = new Vet(mover.x, mover.y), Mirar = new Vet(mirar.x, mirar.y),
                Golpe = _golpeGuardado, Esquiva = _esquivaGuardada, Habilidade = _habilidadeGuardada
            };
            Limpar();
            return c;
        }

        /// <summary>Depois de cada passo, só continua valendo o que ainda está pressionado.</summary>
        public void Limpar()
        {
            _golpeGuardado = Golpe; _esquivaGuardada = Esquiva; _habilidadeGuardada = Habilidade;
        }

        public void Zerar()
        {
            Golpe = Esquiva = false;
            Habilidade = 0;
            Limpar();
        }
    }
}
