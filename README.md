# TrapRun

**TrapRun** é um jogo 3D de plataformas e obstáculos desenvolvido em Unity. O jogador tem de alcançar o fim do percurso no menor tempo possível, ultrapassando plataformas, quedas, canhões e NPCs que patrulham o cenário.

O projeto reúne um nível jogável, sistemas de progresso e reposicionamento, uma interface de tempo e desafios que aumentam a dificuldade ao longo do percurso.

![Gameplay do TrapRun](docs/figures/TrapRun.jpg)

---

## Vídeo de demonstração

[Assistir ou transferir o vídeo de gameplay](https://github.com/belarminooO/TrapRun/releases/download/gameplay-demo/TrapRunVideo.mp4)

---

## Tecnologias

- **Unity 6.0.39f1** e **C#**
- **Universal Render Pipeline (URP)**
- **Unity Input System**
- **Unity AI Navigation** e `NavMesh`
- Prefabs, física e sistema de partículas do Unity

---

## Funcionalidades

- Percurso 3D de plataformas com obstáculos e zonas de queda.
- Checkpoints que guardam o progresso e reposicionam o jogador.
- Cronómetro e barra de progresso na interface.
- Canhões com disparo temporizado, projéteis e efeitos visuais.
- NPC com patrulha, deteção do jogador e perseguição através de `NavMesh`.
- Dados de navegação, prefabs e perfis de renderização incluídos no projeto.

---

## Processo de desenvolvimento

O nível foi construído como um percurso vertical de dificuldade progressiva. A lógica principal está organizada em componentes Unity responsáveis pelos checkpoints, pela interface, pelos canhões e pelo comportamento dos NPCs.

A cena principal, `Assets/onlyup.unity`, agrega os elementos do nível. Os checkpoints iniciam e terminam a contagem de tempo, enquanto as quedas ou colisões com projéteis devolvem o jogador ao último ponto seguro alcançado.

---

## O que foi consolidado

- Programação de comportamentos de jogo em C# com `MonoBehaviour`.
- Uso de `Collider`, triggers, `Rigidbody` e instanciamento de projéteis.
- Construção de sistemas de checkpoints, progresso e temporizador.
- Navegação de NPCs com `NavMeshAgent` e máquinas de estado de animação.
- Organização de cenas, prefabs, materiais e assets num projeto Unity.

---

## Executar o projeto

1. Instale o [Git LFS](https://git-lfs.com/) e execute uma vez:

   ```bash
   git lfs install
   ```

2. Clone o repositório e obtenha os assets LFS:

   ```bash
   git clone https://github.com/belarminooO/TrapRun.git
   cd TrapRun
   git lfs pull
   ```

3. Abra a pasta no **Unity Hub** com o **Unity 6.0.39f1**.
4. Abra `Assets/onlyup.unity` e carregue em **Play** no Editor.

> O repositório é privado. Os ficheiros binários pesados do projeto são geridos por Git LFS; não desative o respetivo download ao clonar. O envio completo dos assets para o GitHub encontra-se temporariamente pausado, pelo que o projeto só ficará integralmente disponível após a sincronização LFS ser retomada e concluída.

---

## Estrutura do projeto

| Localização | Conteúdo |
| --- | --- |
| `Assets/onlyup.unity` | Cena principal do jogo |
| `Assets/scripts/` | Checkpoints, canhões, IA, interface e lógica de jogo |
| `Assets/Prefabs/` | Prefabs utilizados no percurso |
| `Assets/onlyup/` | Dados de navegação e perfis de volume |
| `Assets/Settings/` | Configuração de renderização URP |
| `Packages/` | Dependências do Unity |

---

## Contactos

<a href="https://www.linkedin.com/in/belarmino-sacate-1b830037b/">
  <img align="center" alt="LinkedIn" width="24px" src="https://upload.wikimedia.org/wikipedia/commons/c/ca/LinkedIn_logo_initials.png" />
  LinkedIn Profile
</a>
<br>
<br>
<a href="mailto:belarmino.s.bs@gmail.com">
  <img align="center" alt="Gmail" width="24px" src="https://upload.wikimedia.org/wikipedia/commons/4/4e/Gmail_Icon.png" />
  belarmino.s.bs@gmail.com
</a>
