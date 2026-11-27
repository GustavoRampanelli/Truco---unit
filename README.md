# Truco de Boteco (`Truco---unit`)

Jogo de **Truco Argentino / Gaudério** com progressão **Roguelike** desenvolvido em **Unity (6000.6.11f1)**, combinando cartas do baralho espanhol de 40 cartas, sistema de Curingas/Modificadores, bebidas do balcão e atmosfera de boteco iluminada por luminária pendente.

---

## Principais Recursos

- **Regras Completas de Truco Gaudério:**
  - **Truco:** `2 pontos` | **¡Retruco!:** `3 pontos` | **¡Vale Cuatro!:** `4 pontos` (com opção de aceitar, recusar ou aumentar).
  - **Envido:** `2 pontos` | **Real Envido (aumento):** `5 pontos`.
  - **Flor:** `3 pontos` (3 cartas do mesmo naipe; **Contraflor:** `6 pontos`).
  - **3 Vazas por Mão** com desempate por *Parda* e alternância de *Mano*.
- **Progressão Roguelike:**
  - Avance por 3 rodadas/bares temáticos (*San Telmo*, *Abasto* e *La Cueva del Patrón*).
  - **Loja do Boteco:** compre e venda até 5 **Curingas**, adicione cartas especiais ao baralho, tome bebidas com buffs temporários e remova cartas indesejadas.
- **IA com Humor Dinâmico:**
  - Enfrente **Osvaldo "El Gaucho" Fierro**, cuja personalidade e expressões reagem ao placar e às apostas da partida.
- **Direção de Arte & Game Feel:**
  - Mesa em perspectiva com feltro desgastado, marcas de copo, fichas empilhadas, bloco de notas com anotações de tento e cartas em leque com *drop shadow* e animação de hover/idle.
  - Iluminação radial suave da luminária, shader CRT sutil, *screen shake* e *callouts* nos gritos de Truco/Envido/Flor.
  - Painéis integrados de **Tutorial** e **Hierarquia & Regras**.

---

## Estrutura do Projeto

```text
Assets/
├── Scenes/
│   └── BotecoGame.unity          # Cena principal do jogo
├── Prefabs/
│   └── CardPrefab.prefab         # Prefab das cartas com sombra e efeitos
├── Scripts/
│   ├── Core/                     # Regras puras de Truco, Envido, Baralho e IA
│   │   ├── Card.cs
│   │   ├── Deck.cs
│   │   ├── EnvidoEngine.cs
│   │   ├── OpponentAI.cs
│   │   └── TrucoEngine.cs
│   ├── Roguelike/                # Run, Loja, Curingas e Humor do Oponente
│   │   ├── JokerSystem.cs
│   │   ├── OpponentMoodSystem.cs
│   │   ├── RunManager.cs
│   │   └── ShopSystem.cs
│   ├── Presentation/             # Controladores de UI, Mesa, Loja, Áudio e Efeitos
│   │   ├── CardParticleBurst.cs
│   │   ├── CardSpriteDatabase.cs
│   │   ├── CardView.cs
│   │   ├── GameFlowController.cs
│   │   ├── ShopController.cs
│   │   ├── SoundManager.cs
│   │   ├── TableController.cs
│   │   └── ToastSystem.cs
│   └── Editor/                   # Geradores procedurais de cena, sprites e tema
│       ├── DeckSpriteSlicer.cs
│       ├── SceneBuilder.cs
│       └── UIThemeGenerator.cs
└── Shaders/                      # Efeitos CRT, brilho e iluminação aditiva
```

---

## Como Executar

1. Abra o projeto na **Unity 6000.6.11f1** (pasta `My project`).
2. Abra a cena [Assets/Scenes/BotecoGame.unity](Assets/Scenes/BotecoGame.unity).
3. Pressione **Play** no Editor.
4. *(Opcional)* Para reconstruir a cena ou regerar os assets visuais de UI, utilize os utilitários em `Assets/Scripts/Editor/` (`UIThemeGenerator.GenerateAll()` e `SceneBuilder.BuildScene()`).
