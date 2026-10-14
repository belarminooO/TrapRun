# TrapRun

TrapRun é um jogo 3D de obstáculos desenvolvido em Unity. O objetivo é progredir pelo percurso, recolher checkpoints e alcançar o fim no menor tempo possível, evitando quedas, canhões e NPCs.

## Funcionalidades

- Sistema de checkpoints e reposicionamento após quedas ou impactos.
- Cronómetro e indicador de progresso.
- Canhões com disparo temporizado e projéteis.
- NPC com patrulha e perseguição através de `NavMesh`.
- Cena principal, prefabs, perfis de renderização e scripts em C#.

## Tecnologias

- Unity `6000.0.39f1`
- C#
- Universal Render Pipeline (URP)
- Unity Input System e AI Navigation

## Abrir o projeto

1. Clone este repositório.
2. No Unity Hub, adicione a pasta do projeto.
3. Abra-o com Unity `6000.0.39f1`.
4. Abra a cena `Assets/onlyup.unity` e execute-a no Editor.

## Assets de terceiros

O projeto original continha cerca de 6,8 GB de pacotes e texturas de terceiros. Esses ficheiros não são distribuídos neste repositório, quer pelo tamanho, quer para respeitar as respetivas licenças. Por isso, algumas referências visuais da cena podem aparecer em falta numa cópia nova.

O repositório preserva o trabalho autoral do jogo — cena, scripts, prefabs, configurações e dados de navegação. Para reconstruir a versão completa, importe no Unity os pacotes licenciados/originais usados no projeto e associe os assets em falta.

Também foi excluída uma faixa de áudio comercial existente no projeto original.

## Estrutura

```text
Assets/
├── scripts/       # lógica de checkpoints, canhões, IA e interface
├── Prefabs/       # prefabs do jogo
├── onlyup.unity   # cena principal
├── onlyup/        # dados de NavMesh e volume
├── Settings/      # configuração de renderização
└── Shader/        # shader graph personalizado
```

## Direitos de autor

© 2025 Belarmino. Todos os direitos reservados. Os assets de terceiros permanecem sujeitos às suas licenças originais.
