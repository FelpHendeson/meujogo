using System;
using System.Collections.Generic;
using System.Linq;
using Jogo;

// Testes das regras, sem Unity: dotnet run --project Testes
static class Programa
{
    static int _falhas;
    static readonly Comando Parado = new Comando();

    static void Confere(bool ok, string nome)
    {
        Console.WriteLine((ok ? "ok     " : "FALHOU ") + nome);
        if (!ok) _falhas++;
    }

    /// <summary>Joga e devolve tudo que aconteceu.</summary>
    static List<Evento> Rodar(Arena a, float segundos, Func<Arena, Comando> quem)
    {
        var tudo = new List<Evento>();
        for (int n = 0; n < segundos * 60 && a.Estado == Estado.Jogando; n++) { a.Passo(quem(a)); tudo.AddRange(a.Eventos); }
        return tudo;
    }

    /// <summary>Arena com um único inimigo já acordado, na posição pedida em relação ao herói.</summary>
    static Arena Contra(Especie e, Tipo t, float dx)
    {
        var a = new Arena();
        a.Inimigos.Add(new Inimigo
        {
            Id = 999, Tipo = t, Especie = e, Vida = e.Vida, Postura = e.Postura, Fase = Fase.Andando,
            Pos = a.Heroi.Pos + new Vet(dx, 0), EsperaEspecial = 99
        });
        return a;
    }

    static bool Teve(List<Evento> l, Aconteceu t) => l.Any(e => e.Tipo == t);

    static int Main()
    {
        Movimento();
        Guerreiro();
        Inimigos();
        Partidas();
        Console.WriteLine(_falhas == 0 ? "Tudo certo." : _falhas + " falha(s).");
        return _falhas == 0 ? 0 : 1;
    }

    static void Movimento()
    {
        var a = new Arena();
        Rodar(a, 1, _ => new Comando { Mover = new Vet(1, 1) });
        Confere(Math.Abs(Vet.Distancia(a.Heroi.Pos, new Vet(15, 10)) - Regras.VelHeroi) < 0.1f, "diagonal não é mais rápida");

        a = new Arena();
        var antes = a.Heroi.Pos;
        a.Passo(new Comando { Mover = new Vet(1, 0), Esquiva = true });
        Rodar(a, 0.3f, _ => Parado);
        Confere(Vet.Distancia(antes, a.Heroi.Pos) > 2.6f, "esquiva anda mais de 2,6 unidades");
    }

    static void Guerreiro()
    {
        // Sequência de três golpes: 2, 2 e 4 de dano.
        var a = Contra(Regras.Chefe, Tipo.Chefe, 1.5f);
        a.Inimigos[0].Fase = Fase.Recuperando; a.Inimigos[0].Tempo = 99;
        var ev = Rodar(a, 0.9f, _ => new Comando { Golpe = true });
        var danos = ev.Where(e => e.Tipo == Aconteceu.Acerto).Select(e => e.Valor).Take(3).ToArray();
        Confere(danos.SequenceEqual(Regras.ComboDano), "sequência causa " + string.Join(", ", danos));

        a = Contra(Regras.Chefe, Tipo.Chefe, 1.5f);
        a.Inimigos[0].Fase = Fase.Recuperando; a.Inimigos[0].Tempo = 99;
        a.Passo(new Comando { Golpe = true });
        Rodar(a, 1.2f, _ => Parado);
        Confere(a.Heroi.Combo == 0, "a sequência recomeça depois de uma pausa");

        // Quebrar a postura e finalizar.
        a = Contra(Regras.Chefe, Tipo.Chefe, 1.5f);
        a.Inimigos[0].Fase = Fase.Recuperando; a.Inimigos[0].Tempo = 99; a.Inimigos[0].Postura = 1;
        a.Passo(new Comando { Golpe = true });
        Confere(a.Inimigos[0].Fase == Fase.Quebrado && Teve(a.Eventos, Aconteceu.Quebrou), "postura zerada quebra o inimigo");
        int vida = a.Inimigos[0].Vida;
        ev = Rodar(a, 0.4f, _ => new Comando { Golpe = true });
        Confere(Teve(ev, Aconteceu.Finalizacao) && a.Inimigos[0].Vida == vida - Regras.FinalizacaoDano, "golpe em inimigo quebrado finaliza");
        Confere(a.Inimigos[0].Fase != Fase.Quebrado, "a finalização acontece uma vez por quebra");

        // Contra-ataque.
        a = Contra(Regras.Esqueleto, Tipo.Esqueleto, 1.2f);
        ev = Rodar(a, 2, x => new Comando { Habilidade = x.Inimigos.Any(i => i.Fase == Fase.Avisando && i.Tempo < 0.2f) ? 4 : 0 });
        Confere(Teve(ev, Aconteceu.Contra) && !Teve(ev, Aconteceu.Dano), "contra-ataque anula a pancada");
        Confere(Teve(ev, Aconteceu.Quebrou), "contra-ataque quebra o esqueleto");

        // Esquiva perfeita.
        a = Contra(Regras.Esqueleto, Tipo.Esqueleto, 1.2f);
        ev = Rodar(a, 0.75f, x => new Comando { Esquiva = x.Inimigos[0].Fase == Fase.Avisando && x.Inimigos[0].Tempo < 0.05f });
        Confere(ev.Count(e => e.Tipo == Aconteceu.EsquivaPerfeita) == 1 && a.Heroi.Foco > 0, "esquivar na hora certa é perfeito, uma vez só");
        a.Inimigos[0].Vida = 99; a.Inimigos[0].Pos = a.Heroi.Pos + new Vet(1, 0);
        ev = Rodar(a, 0.6f, _ => new Comando { Golpe = true });
        var primeiro = ev.First(e => e.Tipo == Aconteceu.Acerto).Valor;
        Confere(primeiro == Regras.ComboDano[0] * 2 && a.Heroi.Foco <= 0, "a esquiva perfeita dobra só o próximo golpe");

        // Habilidades: alcance, custo e espera.
        a = Contra(Regras.Esqueleto, Tipo.Esqueleto, 3f);
        ev = Rodar(a, 0.3f, x => new Comando { Mirar = new Vet(1, 0), Habilidade = 1 });
        Confere(ev.Count(e => e.Tipo == Aconteceu.Acerto) == 1, "investida acerta cada inimigo uma vez");
        a = Contra(Regras.Esqueleto, Tipo.Esqueleto, 5f);
        ev = Rodar(a, 0.6f, x => new Comando { Mirar = new Vet(1, 0), Habilidade = 3 });
        Confere(ev.Count(e => e.Tipo == Aconteceu.Acerto) == 1, "onda alcança de longe, uma vez por inimigo");
        a = Contra(Regras.Esqueleto, Tipo.Esqueleto, -1.5f);
        a.Passo(new Comando { Mirar = new Vet(1, 0), Habilidade = 2 });
        Confere(Teve(a.Eventos, Aconteceu.Acerto), "giro acerta quem está atrás");
        a = new Arena();
        a.Heroi.Folego = 5;
        a.Passo(new Comando { Habilidade = 2 });
        Confere(Teve(a.Eventos, Aconteceu.SemFolego) && !Teve(a.Eventos, Aconteceu.Giro), "sem fôlego não há habilidade");
        a = new Arena();
        ev = Rodar(a, 1f, _ => new Comando { Habilidade = 2 });
        Confere(ev.Count(e => e.Tipo == Aconteceu.Giro) == 1, "habilidade respeita o tempo de espera");
    }

    static void Inimigos()
    {
        // Quem sai do círculo durante o aviso não leva a pancada.
        var a = Contra(Regras.Esqueleto, Tipo.Esqueleto, 1.2f);
        var ev = Rodar(a, 0.6f, _ => new Comando { Mover = new Vet(-1, 0) });
        Confere(Teve(ev, Aconteceu.Pancada) && !Teve(ev, Aconteceu.Dano), "andar para fora do aviso evita a pancada");

        a = Contra(Regras.Chefe, Tipo.Chefe, 5f);
        a.Inimigos[0].EsperaEspecial = 0;
        ev = Rodar(a, 1.4f, _ => Parado);
        Confere(ev.Count(e => e.Tipo == Aconteceu.Dano) == 1 && a.Heroi.Vida == Regras.VidaHeroi - Regras.Chefe.Dano, "investida do chefe acerta uma vez");

        a = Contra(Regras.Chefe, Tipo.Chefe, 5f);
        a.Inimigos[0].EsperaEspecial = 0; a.Inimigos[0].Vida = 10;
        ev = Rodar(a, 1f, _ => Parado);
        Confere(ev.Count(e => e.Tipo == Aconteceu.TiroInimigo) == Regras.ChefeRodaTiros, "chefe com pouca vida solta a roda de almas");

        int naoChegou = 0;
        for (uint s = 1; s <= 50; s++)
        {
            a = new Arena(s);
            a.Heroi.Pos = new Vet(6.5f, 6f);
            Rodar(a, 60, _ => Parado);
            if (a.Estado != Estado.Derrota) naoChegou++;
        }
        Confere(naoChegou == 0, "inimigos contornam os pilares (" + naoChegou + " de 50 falharam)");
    }

    static void Partidas()
    {
        int vitorias = 0, semFim = 0, perfeitas = 0, finalizacoes = 0, contras = 0;
        var tempos = new List<float>();
        var vidas = new List<int>();
        bool livre = true;
        for (uint s = 1; s <= 200; s++)
        {
            var a = new Arena(s);
            for (int n = 0; n < 240 * 60 && a.Estado == Estado.Jogando; n++)
            {
                a.Passo(Robo.Pensar(a));
                livre &= Arena.Livre(a.Heroi.Pos, Regras.RaioHeroi) && a.Inimigos.All(i => Arena.Livre(i.Pos, i.Especie.Raio));
                foreach (var e in a.Eventos)
                {
                    if (e.Tipo == Aconteceu.EsquivaPerfeita) perfeitas++;
                    if (e.Tipo == Aconteceu.Finalizacao) finalizacoes++;
                    if (e.Tipo == Aconteceu.Contra) contras++;
                }
            }
            if (a.Estado == Estado.Jogando) semFim++;
            if (a.Estado == Estado.Vitoria) { vitorias++; tempos.Add(a.Tempo); vidas.Add(a.Heroi.Vida); }
        }
        Console.WriteLine($"       robô: {vitorias}/200 vitórias, {semFim} sem fim, {tempos.DefaultIfEmpty().Min():0} a {tempos.DefaultIfEmpty().Max():0} s, vida final média {vidas.DefaultIfEmpty().Average():0.0}");
        Console.WriteLine($"       por partida: {perfeitas / 200f:0.0} esquivas perfeitas, {contras / 200f:0.0} contra-ataques, {finalizacoes / 200f:0.0} finalizações");
        Confere(livre, "ninguém atravessa parede em 200 partidas");
        Confere(semFim == 0, "toda partida termina em até 4 minutos");
        Confere(vitorias > 100, "o robô vence a maioria");

        // Só apertar o golpe, sem esquivar nem usar habilidade, não pode bastar.
        int preguica = 0;
        for (uint s = 1; s <= 200; s++)
        {
            var a = new Arena(s);
            Rodar(a, 240, x =>
            {
                var alvo = x.MaisPerto(x.Heroi.Pos, 100);
                return alvo == null ? Parado : new Comando { Golpe = true, Mover = alvo.Pos - x.Heroi.Pos };
            });
            if (a.Estado == Estado.Vitoria) preguica++;
        }
        Confere(preguica < 40, "só apertar golpe vence pouco (" + preguica + " de 200)");

        var p = new Arena(7); var q = new Arena(7);
        Rodar(p, 120, Robo.Pensar); Rodar(q, 120, Robo.Pensar);
        Confere(p.Tempo == q.Tempo && p.Heroi.Pos.X == q.Heroi.Pos.X && p.Heroi.Vida == q.Heroi.Vida, "mesma semente, mesma partida");
    }
}
