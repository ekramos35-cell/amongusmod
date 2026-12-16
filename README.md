# Among Us Visual Mod — etapa de diagnóstico

Este pacote prepara a próxima etapa do contador visual de tarefas.

**Importante:** esta versão ainda NÃO substitui a barra por `4/10`. Ela procura no log os tipos e métodos relacionados a tarefas/progresso, para identificarmos o componente correto da versão instalada do jogo antes de escrever o patch definitivo.

## Arquivos
- `AmongUsVisualModPlugin.cs`: plugin de diagnóstico.
- `AmongUsVisualMod.csproj`: projeto .NET 6.
- `nuget.config`: fontes NuGet.
- `.github/workflows/build.yml`: compilação automática no GitHub Actions.

## Próxima etapa
Depois de compilar e executar no PC com BepInEx instalado, verificar `Among Us/BepInEx/LogOutput.log` e procurar por `[TASK-CANDIDATE]`. Compartilhar essas linhas para implementar a alteração visual com precisão.

A versão de diagnóstico não altera partidas, tarefas ou dados de outros jogadores.
