namespace Jogo
{
    /// <summary>Jogador automático, usado nos testes e na demonstração (-demo).</summary>
    public static class Robo
    {
        public static Comando Pensar(Arena a)
        {
            var h = a.Heroi;
            var c = new Comando();
            var fuga = Vet.Zero;
            foreach (var i in a.Inimigos)
            {
                if (i.Fase == Fase.Investindo)
                {
                    if (Vet.Distancia(i.Pos, h.Pos) < 2.2f) { fuga = fuga + i.Alvo.Lado; c.Esquiva = true; }
                    continue;
                }
                if (i.Fase != Fase.Avisando || i.Ataque != Ataque.Pancada) continue;
                var d = h.Pos - i.Alvo;
                float raio = i.Especie.RaioPancada + Regras.RaioHeroi;
                if (d.Tamanho > raio + 0.2f) continue;
                if (i.Tempo < 0.35f && h.Esperas[3] <= 0 && h.Folego >= Regras.Habilidades[3].Custo) c.Habilidade = 4;
                else if (h.Guardando <= 0)
                {
                    fuga = fuga + (d.Tamanho < 0.05f ? h.Pos - i.Pos : d).Normal;
                    if (i.Tempo < 0.12f) c.Esquiva = true;
                }
            }
            foreach (var p in a.Projeteis)
            {
                if (p.DoHeroi) continue;
                var d = h.Pos - p.Pos;
                if (d.Tamanho > 3f || Vet.Ponto(d, p.Vel) < 0) continue;
                float lado = Vet.Ponto(d, p.Vel.Normal.Lado) >= 0 ? 1 : -1;
                fuga = fuga + p.Vel.Normal.Lado * lado;
            }
            var alvo = a.MaisPerto(h.Pos, 100f);
            if (alvo == null) return c;
            var ate = alvo.Pos - h.Pos;
            float dist = ate.Tamanho - alvo.Especie.Raio;
            if (fuga.Tamanho > 0.1f) c.Mover = fuga.Normal;
            else if (dist > 1.4f)
            {
                // Contorna os pilares andando também de lado e trocando o lado a cada 2 s.
                float lado = (int)(a.Tempo / 2f) % 2 == 0 ? 0.8f : -0.8f;
                c.Mover = (ate.Normal + ate.Normal.Lado * lado).Normal;
            }
            c.Golpe = dist < Regras.GolpeAlcance;
            if (c.Habilidade > 0) return c;
            int perto = 0;
            foreach (var i in a.Inimigos) if (Vet.Distancia(i.Pos, h.Pos) < Regras.GiroRaio) perto++;
            if (perto >= 2 && h.Folego > 45) c.Habilidade = 2;
            else if (dist > 2.5f && dist < 5f && h.Folego > 35) c.Habilidade = h.Esperas[2] <= 0 ? 3 : 1;
            return c;
        }
    }
}
