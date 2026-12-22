# Versão 1: a luta

Uma arena, o Guerreiro, dois inimigos e um chefe pequeno. As decisões do jogo ficam no Notion; os números de equilíbrio, em `Assets/Jogo/Nucleo/Regras.cs`.

## Controles

| | PC | Celular |
| --- | --- | --- |
| Andar | WASD ou setas | arrastar do lado esquerdo |
| Mirar | mouse | automático, no inimigo mais perto |
| Golpe (sequência de três) | botão esquerdo ou J | Golpe |
| Esquiva | Espaço ou Shift | Esquiva |
| Investida, Giro, Onda | Q, E, R | botões com o nome |
| Contra-ataque | F ou botão direito | Contra |
| Pausa | Esc | II |

## Regras

- **Fôlego:** as habilidades gastam; ele volta com o tempo e a cada acerto.
- **Esquiva perfeita:** esquivar no instante do golpe devolve fôlego, deixa a luta lenta por um momento e dobra o próximo golpe.
- **Contra-ataque:** se o golpe chegar durante a guarda, ele é anulado e quebra a postura de quem está perto.
- **Postura e finalização:** apanhar reduz a postura. Quando ela acaba, o inimigo fica parado e o próximo golpe básico é a finalização.
- **Inimigos:** Esqueleto (pancada avisada no chão), Espírito (atira de longe) e Cavaleiro Caído (pancada, investida e, abaixo de metade da vida, roda de almas).

## Organização

- `Assets/Jogo/Nucleo`: regras em C# puro, sem Unity.
- `Assets/Jogo/Cena`: desenho, som, controles e painel, criados por código.
- `Assets/Jogo/Editor`: menu Jogo, com a preparação do projeto e a geração para Windows e Android.
- `Testes`: testes das regras, com `dotnet run --project Testes`.

## Gerar pela linha de comando

```
Unity.exe -batchmode -quit -projectPath . -executeMethod Jogo.Construir.Preparar -logFile -
Unity.exe -batchmode -quit -projectPath . -buildTarget Win64 -executeMethod Jogo.Construir.Windows -logFile -
Unity.exe -batchmode -quit -projectPath . -buildTarget Android -executeMethod Jogo.Construir.Android -logFile -
Builds\Windows\MeuJogo.exe -demo C:\pasta
```

O último comando joga sozinho, salva imagens e um `resultado.txt` na pasta e fecha.
