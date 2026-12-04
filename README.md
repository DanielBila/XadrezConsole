# ♟️ Xadrez Console

Jogo de xadrez completo para dois jogadores, jogado direto no terminal, desenvolvido em **C# / .NET 10** com foco em **Programação Orientada a Objetos**.

O projeto implementa todas as regras oficiais do xadrez — incluindo as jogadas especiais — e destaca no tabuleiro os movimentos possíveis de cada peça.

```
8 R N B Q K B N R
7 P P P P - P P P
6 - - - - - - - -
5 - - - - P - - -
4 - - - - P - - -
3 - - - - - N - -
2 P P P P - P P P
1 R N B Q K B - R
  a b c d e f g h

Peças capturadas:
Brancas: []
Pretas:  []

Turno: 4
Aguardando jogada: Pretas
```

## ✨ Funcionalidades

- Tabuleiro 8x8 renderizado no console, com peças pretas destacadas em cor
- Destaque visual das casas para onde a peça selecionada pode se mover
- Movimentação de todas as peças: Rei, Dama, Torre, Bispo, Cavalo e Peão
- Controle de turnos e do jogador da vez
- Lista de peças capturadas de cada lado
- **Xeque** — o jogador não pode fazer uma jogada que deixe o próprio rei em xeque
- **Xeque-mate** — fim de partida com anúncio do vencedor
- **Afogamento (stalemate)** — fim de partida empatada
- Jogadas especiais:
  - **Roque** pequeno e grande (bloqueado se o rei estiver em xeque ou passar por casa atacada)
  - **En passant**
  - **Promoção** do peão ao chegar na última linha
- Validação de entradas com mensagens de erro amigáveis

## 🚀 Como executar

Pré-requisito: [.NET SDK 10](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/DanielBila/XadrezCosole.git
cd XadrezCosole
dotnet run --project XadrezConsole
```

## 🎮 Como jogar

1. Digite a **posição de origem** da peça que deseja mover, usando a notação do xadrez (coluna + linha), por exemplo `e2`.
2. O tabuleiro será exibido com os **movimentos possíveis destacados**.
3. Digite a **posição de destino**, por exemplo `e4`.
4. A vez passa para o adversário. As brancas começam.

| Letra | Peça   |
|:-----:|--------|
| `K`   | Rei    |
| `Q`   | Dama   |
| `R`   | Torre  |
| `B`   | Bispo  |
| `N`   | Cavalo |
| `P`   | Peão   |

Peças brancas aparecem na cor padrão do terminal e peças pretas em **amarelo**.

## 🏗️ Arquitetura

O projeto é dividido em duas camadas:

```
XadrezConsole/
├── chess_board/            # Camada do tabuleiro (genérica)
│   ├── ChessBoard.cs       # Matriz de peças, validação de posições
│   ├── Piace.cs            # Classe abstrata base de todas as peças
│   ├── Position.cs         # Posição na matriz (linha, coluna)
│   ├── Enum/Color.cs       # Cores das peças
│   └── Exception/          # Exceção personalizada do domínio
│
├── Chass/                  # Camada do xadrez (regras do jogo)
│   ├── ChessMatch.cs       # Partida: turnos, xeque, xeque-mate, jogadas especiais
│   ├── ChessPosition.cs    # Conversão da notação do xadrez (ex: "e2")
│   └── King, Queen, Rook, Bishop, Knight, Pawn
│
├── Screen.cs               # Renderização no console e leitura das jogadas
└── Program.cs              # Loop principal do jogo
```

### Conceitos aplicados

- **Herança e polimorfismo** — cada peça herda de `Piace` e implementa seu próprio `PossibleMovement()`
- **Classes abstratas** e **encapsulamento**
- **Exceções personalizadas** para regras violadas e entradas inválidas
- **Separação de responsabilidades** entre tabuleiro, regras da partida e interface
- **Simulação e desfazer jogadas** para detectar xeque, xeque-mate e afogamento

## 🛠️ Tecnologias

- C# 
- .NET 10
- Aplicação de console

## 👤 Autor

**Daniel Bila** — [GitHub](https://github.com/DanielBila)
