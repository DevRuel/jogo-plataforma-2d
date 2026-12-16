<h1 align="center">🚀 Jogo de Plataforma 2D</h1>

<p align="center">
  Um astronauta, três fases e muitos pulos. 🌟<br>
  Projeto da disciplina de <b>Game Development</b> · UniFECAF
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.7_LTS-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Unity">
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/Plataforma-Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white" alt="Windows">
  <img src="https://img.shields.io/badge/Arte-CC0-lightgrey?style=for-the-badge" alt="Arte CC0">
</p>

<p align="center">
  <a href="../../releases/latest">
    <img src="https://img.shields.io/badge/BAIXAR_O_JOGO-v1.0-2ea44f?style=for-the-badge" alt="Baixar o jogo">
  </a>
</p>

<p align="center">
  <img src="Screenshots/fase1.png" width="32%" alt="Fase 1">
  <img src="Screenshots/fase2.png" width="32%" alt="Fase 2">
  <img src="Screenshots/fase3.png" width="32%" alt="Fase 3">
</p>

---

## 📖 Sobre o jogo

Você controla um astronauta que precisa atravessar **3 fases** cheias de perigos. É preciso pular buracos, desviar de obstáculos e inimigos, subir escadas, coletar moedas 🪙 e corações ❤️ e chegar até a chave 🔑 que abre o caminho para a próxima fase.

👨‍💻 **Autor:** Henrique Ruel de Souza · **RA:** 60332

---

## 🎮 Como jogar

1. 📥 Abra a página de [**Releases**](../../releases) deste repositório.
2. 📦 Baixe o arquivo `JogoPlataforma_Build.zip`.
3. 📂 Extraia **todo** o conteúdo do `.zip` em uma pasta.
4. ▶️ Dê dois cliques em `My project.exe`.

> ⚠️ **Requisito:** Windows 64 bits.
> Se aparecer o aviso "O Windows protegeu o computador", clique em **Mais informações** e depois em **Executar assim mesmo**. O jogo não é assinado digitalmente.

---

## ⌨️ Controles

| Ação | Tecla |
| --- | --- |
| 🏃 Andar | <kbd>A</kbd> <kbd>D</kbd> ou as setas |
| 💨 Correr | <kbd>Shift</kbd> |
| 🦘 Pular | <kbd>Espaço</kbd> |
| 🪜 Subir e descer escadas | <kbd>W</kbd> <kbd>S</kbd> |

---

## ✨ Mecânicas

- 🏃 **Movimento:** andar, correr, pular e escalar, com animações de parado, correndo e pulando.
- ❤️ **Vidas:** você começa com 3 vidas, e o máximo é 5.
- 🪙 **Moedas:** cada uma vale 10 pontos.
- 💖 **Corações:** devolvem uma vida.
- ☠️ **Perigos:** obstáculos, cogumelos, inimigos e buracos tiram uma vida e levam você de volta ao início da fase.
- 👾 **Inimigos:** patrulham o chão e viram ao encontrar uma parede ou a beirada.
- 🔑 **Chave:** leva à próxima fase. Na última, aparece a tela de vitória 🏆.
- 📊 **HUD:** vidas e pontos sempre visíveis na tela.
- 🎵 **Áudio:** música de fundo e efeitos de pulo, moeda e dano.

---

## 🗺️ Fases

| Fase | Objetivo de design | Desafios |
| --- | --- | --- |
| 🌱 **1** | Apresentar os controles | Poucos buracos, um obstáculo e um inimigo |
| 🔥 **2** | Combinar habilidades | Buracos maiores, mais inimigos e uma escada |
| 💀 **3** | Exigir precisão | Cogumelos, plataformas altas e a escada como passagem |

---

## 📸 Prints

<table align="center">
  <tr>
    <td align="center" width="33%"><img src="Screenshots/fase1.png" alt="Fase 1"><br><b>🌱 Fase 1</b><br>Primeiros passos</td>
    <td align="center" width="33%"><img src="Screenshots/fase2.png" alt="Fase 2"><br><b>🔥 Fase 2</b><br>Escada e coração</td>
    <td align="center" width="33%"><img src="Screenshots/fase3.png" alt="Fase 3"><br><b>💀 Fase 3</b><br>Cogumelos e a chave</td>
  </tr>
</table>

---

## 🛠️ Tecnologias

| | Uso |
| --- | --- |
| 🎮 **Unity 6** (6000.7.0f1 LTS) | Engine, template Universal 2D |
| 💻 **C#** | Lógica do jogo |
| 🧱 **Tilemap e Tile Palette** | Montagem dos cenários |
| 🎞️ **Animator e Animation** | Animações do personagem |
| 🔤 **TextMeshPro** | Interface (HUD e tela de vitória) |

---

## 🧰 Como abrir o projeto

1. Instale a **Unity 6000.7.0f1** pelo Unity Hub.
2. Clone este repositório:
   ```bash
   git clone https://github.com/SEU-USUARIO/NOME-DO-REPOSITORIO.git
   ```
3. No Unity Hub, clique em **Adicionar** > **Adicionar projeto do disco** e escolha a pasta clonada.
4. Abra a cena `Assets/Scenes/Fase1` e aperte **Play** ▶️.

> ⏳ A primeira abertura demora, porque o Unity recria a pasta `Library`.

---

## 📁 Estrutura do projeto

```
Assets/
├── 🎞️ Animations/   clipes e Animator Controller
├── 🎵 Audio/        música e efeitos sonoros
├── 🧩 Prefabs/      moeda, obstáculo, inimigo, coração, cogumelos e chave
├── 🎬 Scenes/       Fase1, Fase2 e Fase3
├── 📜 Scripts/      código em C#
├── 🖼️ Sprites/      arte do jogo
└── 🔤 TextMesh Pro/ recursos da interface
```

### 📜 Scripts principais

| Script | Função |
| --- | --- |
| `PlayerController` | 🏃 Movimento, pulo, escalada e parâmetros do Animator |
| `CameraFollow` | 🎥 Câmera que segue o jogador |
| `GameManager` | 🧠 Vidas, pontos e reinício da fase |
| `Hazard` | ☠️ Tira uma vida ao contato |
| `EnemyPatrol` | 👾 Patrulha com detecção de parede e beirada |
| `Collectible` e `HeartPickup` | 🪙 Moedas e corações |
| `LevelEnd` | 🔑 Troca de fase e tela de vitória |
| `HUD` | 📊 Vidas e pontos na tela |
| `AudioManager` | 🎵 Música e efeitos |

---

## 🙏 Créditos

- 🎨 **Arte:** [Pixel Platformer](https://kenney.nl), de Kenney, licença CC0 (domínio público).
- 🔊 **Áudio:** (preencher com título, autor, fonte e licença da música e dos efeitos de pulo, moeda e dano).

---

<p align="center">
  Feito com 💙 na Unity · UniFECAF · 2026
</p>
