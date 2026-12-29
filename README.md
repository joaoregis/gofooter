# Gofooter: mod de trapaças para o Gofoot

Mod para o [Gofoot](https://store.steampowered.com/) (Steam). O jogo é feito em Godot 4 + C# .NET 8. Apertando **F1** dentro do jogo, abre um painel com trapaças para o **seu** time na carreira: dinheiro, salários, energia, lesões, cartões, peneira, resultado das partidas, forma dos jogadores, inscrição em competições, propostas de emprego e mais.

> **Aviso.** Projeto de fã, sem nenhuma ligação com os desenvolvedores do Gofoot. Este repositório não traz nenhum arquivo nem código do jogo: você precisa ter o jogo. O mod é carregado pelo [Gofoot Mod Loader](https://github.com/joaoregis/gofoot-mod-loader), que altera o jogo instalado no seu PC; use por sua conta e risco.

---

## Sumário

- [Gofooter: mod de trapaças para o Gofoot](#gofooter-mod-de-trapaças-para-o-gofoot)
  - [Sumário](#sumário)
  - [O que o mod faz](#o-que-o-mod-faz)
    - [Opções liga/desliga (painel F1)](#opções-ligadesliga-painel-f1)
    - [Seletores](#seletores)
    - [Ações](#ações)
      - [Detalhes da proposta de clube](#detalhes-da-proposta-de-clube)
  - [Requisitos](#requisitos)
  - [Instalação](#instalação)
    - [1. Instalar o Gofoot Mod Loader](#1-instalar-o-gofoot-mod-loader)
    - [2. Instalar o mod](#2-instalar-o-mod)
    - [3. Conferir](#3-conferir)
  - [Uso](#uso)
    - [Saí do time: as trapaças continuam?](#saí-do-time-as-trapaças-continuam)
  - [Desinstalar](#desinstalar)
  - [Quando o jogo atualiza na Steam](#quando-o-jogo-atualiza-na-steam)
  - [Como funciona por dentro](#como-funciona-por-dentro)
  - [Estrutura do repositório](#estrutura-do-repositório)
  - [Adicionar uma trapaça nova](#adicionar-uma-trapaça-nova)
    - [1. Decompilar o jogo para achar a função certa](#1-decompilar-o-jogo-para-achar-a-função-certa)
    - [2. Escrever o patch](#2-escrever-o-patch)
    - [3. Registrar no menu](#3-registrar-no-menu)
    - [4. Instalar e conferir](#4-instalar-e-conferir)
  - [Arquivos que o mod cria](#arquivos-que-o-mod-cria)
  - [Problemas comuns](#problemas-comuns)
  - [Limitações conhecidas](#limitações-conhecidas)

---

## O que o mod faz

### Opções liga/desliga (painel F1)

| Opção no menu | O que faz |
|---|---|
| Salários do elenco = 1 (contrato intacto) | A folha conta 1 por jogador. O valor do contrato não muda: desligou, volta ao normal. |
| Salários dos juniores = 1 | O mesmo para a base. |
| Energia sempre 100% | Os jogadores não cansam durante a partida. |
| Sem lesões | Não há lesão em partida. Lesões de eventos aleatórios não são cobertas. |
| Sem cartão amarelo / Sem cartão vermelho | Zera a chance de cartão (inclusive o segundo amarelo). |
| Sem suspensões | Ninguém fica suspenso por cartões. Suspensões por apostas não são cobertas. |
| Peneira sempre 5 estrelas | Todo garoto da peneira sai com talento máximo. |
| Peneira de graça | A peneira custa 0. |
| Juniores sem indisciplina | Tira a chance de indisciplina dos juniores. |
| Juniores com foguinho no máximo | Juniores sempre "em chamas": evolução 1,9x. Atualiza depois de cada jogo. |
| Mostrar talento escondido | Troca as estrelas pelo número de talento quando a dificuldade esconde o talento (todos ou só os formados na base). |
| Evolução 2x (treino) | Os ganhos de atributo no treino são dobrados. |
| Patrocínio em dobro | Toda receita de patrocínio entra em dobro. |
| Diretoria sempre satisfeita | A confiança da diretoria não cai. Use junto com "Nunca ser demitido". |
| Torcida sempre satisfeita | A torcida sempre aparece satisfeita. |
| Nunca ser demitido | A demissão fica desligada, em qualquer prestígio. |
| Janela de transferências sempre aberta | Você negocia fora da janela. O calendário e o ícone do painel do jogo continuam mostrando a janela real, e os clubes da IA seguem o calendário normal. |

### Seletores

| Seletor | Opções |
|---|---|
| **Resultado** | Normal · Sempre vencer · Sempre empatar · Sempre perder · Placar fixo. No **Placar fixo** você escolhe o placar exato do tempo normal (ex.: 5x0, 2x3, até 15 gols por lado); os gols saem espalhados ao longo do jogo, nenhum lado passa do número escolhido, e a disputa de pênaltis, se houver, fica normal. Mexe no resultado de cada chute e pênalti, inclusive na disputa de pênaltis. A partir dos 85 minutos, força um chute para o lado que precisa marcar. Vale por partida: ignora o placar agregado de mata-mata em ida e volta. |
| **Fase do elenco** | Normal · Excelente · Muito boa · OK · Ruim · Muito ruim. Fixa a fase (forma) de todo o elenco. |

### Ações

| Ação | Onde | O que faz |
|---|---|---|
| **Adicionar ao caixa** | Coluna esquerda | Põe a quantia escolhida no caixa e lança como receita na categoria que você escolher (outras receitas, venda de jogadores, patrocínio, TV, ingressos…), para o balanço ficar coerente. |
| **Dispensar jogador** | Tabela "Elenco" | Libera um jogador de graça: ele vai para o primeiro clube que puder pagá-lo, pelo fluxo de dispensa do próprio jogo. Com contrato vencido, usa o "Dispensar" do jogo e ele fica livre no mercado. Pede confirmação (clique duas vezes). |
| **Evolução dos juniores** | Tabela "Juniores" | Define a evolução (%) de cada junior. O botão "Máx" põe 100%. |
| **Competições ▸** | Abre uma coluna | Inscreve o seu time em qualquer competição do país dele (ex.: estadual, Série D) **a partir da próxima temporada**. Na virada da temporada, o clube mais fraco da competição sai para dar lugar ao seu. Se o seu time estava em outra divisão do mesmo grupo, esse clube fica com a vaga que era sua, então nenhuma competição muda de tamanho. A inscrição pendente fica guardada no próprio save (salve o jogo depois de inscrever). |
| **Proposta de clube ▸** | Abre uma coluna | Faz **qualquer clube** oferecer o cargo de técnico a você. Tem barra de busca (ignora acentos) e filtros por país, por competição e "sem técnico". O botão **Propor** cria uma proposta de verdade do jogo: ela aparece na janela de propostas normal, e aceitar ou recusar segue as regras do jogo. |

#### Detalhes da proposta de clube

- Feche o F1 e a janela de propostas do jogo abre. Se você estiver em outra tela, ela aparece quando clicar em avançar.
- Se aceitar, você sai do clube atual (se tiver um) e o técnico do clube novo é substituído. Se o clube não tiver técnico, você só assume. Funciona também desempregado.
- **Fechar a janela de propostas no X recusa todas as propostas pendentes.** Isso é do jogo. Por isso o mod não cria proposta nova enquanto essa janela estiver aberta.
- Não aparecem clubes de outro técnico humano. Clubes que te consideram "traíra" recusam a proposta, como no jogo normal.

---

## Requisitos

- Windows 10/11
- Gofoot instalado pela Steam
- [Gofoot Mod Loader](https://github.com/joaoregis/gofoot-mod-loader)
- [.NET SDK](https://dotnet.microsoft.com/download), para compilar o mod
- PowerShell (já vem no Windows)

---

## Instalação

### 1. Instalar o Gofoot Mod Loader

Baixe os dois repositórios lado a lado e instale o loader primeiro, seguindo o README dele:

```powershell
git clone https://github.com/joaoregis/gofoot-mod-loader.git
git clone https://github.com/joaoregis/gofooter.git
```

### 2. Instalar o mod

**Feche o jogo** (as DLLs ficam travadas enquanto ele roda) e rode, com a pasta do seu jogo:

```powershell
cd gofooter
.\scripts\deploy.ps1 -Game "C:\Program Files (x86)\Steam\steamapps\common\Gofoot"
```

O script compila o mod e copia `GofootMod.dll` e `mod.json` para `<jogo>\mods\gofooter\`. As opções de uma versão antiga (`gofootmod.json`) são aproveitadas. Pode rodar de novo quantas vezes quiser.

### 3. Conferir

Abra o jogo pela Steam, espere chegar ao menu e rode:

```powershell
.\scripts\check-log.ps1 -Game "C:\Program Files (x86)\Steam\steamapps\common\Gofoot"
```

Ele deve terminar com `PASS: N declared target(s) patched, no errors`. Avisos `warn:` sobre "human-team filter" são esperados (essas funções do jogo já só rodam para o time humano).

---

## Uso

1. Abra o jogo pela Steam e carregue a sua carreira.
2. Aperte **F1** para abrir ou fechar o painel.
3. Arraste o painel pelo título para mudar de lugar.
4. As opções liga/desliga são salvas na hora em `mods\config\gofooter.json` e continuam valendo nas próximas vezes que abrir o jogo.
5. As tabelas (elenco, juniores, competições, clubes) são recarregadas toda vez que o painel abre, então sempre mostram o save atual.

**Antes de testar algo que mexe no save** (dispensar, inscrever em competição, aceitar proposta), prefira uma carreira de teste. De qualquer forma, o mod faz backup automático dos saves toda vez que o jogo abre (veja [Arquivos que o mod cria](#arquivos-que-o-mod-cria)).

### Saí do time: as trapaças continuam?

Não. Cada trapaça confere se o time é o **seu** time atual. Se você pedir demissão ou trocar de clube, os efeitos passam para o clube novo, e o antigo volta a ser um clube normal.

---

## Desinstalar

Com o jogo fechado:

```powershell
.\scripts\deploy.ps1 uninstall
```

Isso apaga o mod da pasta `mods`. Para só desligar, use **Opções → Mods** no jogo. Para voltar ao jogo original, desinstale também o loader.

---

## Quando o jogo atualiza na Steam

A Steam substitui a DLL do jogo, então nenhum mod carrega: o F1 não faz nada. Para voltar:

1. Feche o jogo e instale de novo o Gofoot Mod Loader (`deploy.ps1` dele).
2. Rode `.\scripts\deploy.ps1` deste repositório, abra o jogo e rode `.\scripts\check-log.ps1`.
3. Se aparecer `FAIL` ou `ERROR patch X`, a atualização renomeou ou mudou alguma função que o mod usa. Só a trapaça afetada para de funcionar; as outras continuam, porque cada patch é aplicado separadamente. Para consertar, regenere o código decompilado (veja abaixo) e ajuste o patch correspondente.

---

## Como funciona por dentro

O Gofoot é um jogo Godot 4 com a lógica em C#, numa DLL .NET **não ofuscada**: `data_BrasfootRevival_windows_x86_64\BrasfootRevival.dll`.

1. **Loader**: o Gofoot Mod Loader entra no começo do jogo, copia os saves, carrega o Harmony e chama `Entry.Load` de cada mod em `mods\`.
2. **Entrada (`Entry.cs`)**: aplica os patches e cria o painel F1.
3. **Patches (`src/GofootMod/Patches/*.cs`)**: cada trapaça é uma classe Harmony (prefix, postfix ou transpiler) que:
   - não faz nada se a opção estiver desligada (`Settings.On("<id>")`);
   - só age no time humano (`Human.cs`, que usa `HumanCoachService.IsHumanTeam` do jogo);
   - de preferência mexe na **função de cálculo mais estreita** (uma chance, um custo, um multiplicador) em vez de alterar o save. Assim, desligar a opção desfaz o efeito.
4. **Menu (`Menu.cs`)**: o painel é montado só com nós Godot comuns (`CanvasLayer`, `CheckBox`, `GridContainer`…) e lambdas nos sinais. O mod **nunca** cria subclasse de `Node`: uma assembly de mod não ganha binding de script do Godot. O F1 é lido no `ProcessFrame` da árvore.
5. **Ações** (dinheiro, dispensa, competições, proposta) usam os serviços e "intents" do próprio jogo sempre que existem (`FinanceService`, `ReleasePlayerFreeIntent`, `CoachJobMarketService`…). Assim o save fica do jeito que o jogo espera.

Cada classe de patch é aplicada separadamente (`CreateClassProcessor(type).Patch()` dentro de um `try`): se uma atualização do jogo quebrar uma função, só aquela trapaça falha, e isso fica registrado em `mods\loader.log`.

---

## Estrutura do repositório

```
gofooter/
├── src/GofootMod/            # o mod (net8.0)
│   ├── Entry.cs              # ponto de entrada, chamado pelo loader
│   ├── mod.json              # nome, versão e versão do loader
│   ├── Menu.cs               # painel F1 (opções, seletores, tabelas, colunas)
│   ├── Settings.cs           # opções liga/desliga → mods\config\gofooter.json
│   ├── Log.cs                # escreve em mods\loader.log
│   ├── Human.cs              # "é o time humano?"
│   ├── Money.cs              # ação: adicionar ao caixa
│   ├── Squad.cs              # ações: dispensar jogador, evolução dos juniores
│   ├── Leagues.cs            # ação: inscrição em competições (próxima temporada)
│   ├── JobOffer.cs           # ação: proposta de emprego de qualquer clube
│   └── Patches/              # uma trapaça por arquivo
├── scripts/
│   ├── deploy.ps1            # compila e instala (ou "uninstall")
│   └── check-log.ps1         # verificação PASS/FAIL do último run
├── FEATURES.md               # cada trapaça → a função do jogo que ela modifica
├── CLAUDE.md                 # instruções do projeto para o Claude Code
└── .claude/skills/           # /add-feature e /game-update para o Claude Code
```

Ficam **fora** do Git (`.gitignore`): `decompiled/` (código do jogo decompilado), `backup/` (cópias locais), `graphify-out/` e `bin/`/`obj/`.

---

## Adicionar uma trapaça nova

Convenção: **uma trapaça = um arquivo `src/GofootMod/Patches/<Id>.cs` + uma entrada em `Menu.Features` + uma linha em `FEATURES.md`.**

### 1. Decompilar o jogo para achar a função certa

```powershell
dotnet tool install -g ilspycmd
ilspycmd -p -o decompiled -r "<pasta de dados>" "<pasta de dados>\original\BrasfootRevival.dll"
# <pasta de dados> = <jogo>\data_BrasfootRevival_windows_x86_64
```

Procure em `decompiled/` a função que **decide** o valor: uma chance, um custo ou um multiplicador. Ela é melhor alvo do que uma função que grava estado.

### 2. Escrever o patch

```csharp
using HarmonyLib;

namespace GofootMod.Patches;

// Quem comete a falta é o time que defende; chance 0 = a falta nunca vira amarelo.
[HarmonyPatch(typeof(MatchEngine), "CalcYellowChance")] // método privado: nome em string
static class NoYellow
{
    static void Postfix(MatchEngine.LiveMatch lm, ref float __result)
    {
        if (Settings.On("noyellow") && Human.Team(lm.DefendTeamId)) __result = 0f;
    }
}
```

Regras:

- Sempre retorne cedo se `Settings.On(id)` for falso ou se o objeto não for do time humano (`Human.Team(...)`).
- Prefira calcular a mutar: o que vai pro save continua lá mesmo depois de desligar a opção.

### 3. Registrar no menu

Em `src/GofootMod/Menu.cs`:

```csharp
new("noyellow", "Sem cartão amarelo"),
```

### 4. Instalar e conferir

```powershell
.\scripts\deploy.ps1
# abra o jogo, ligue a opção no F1, teste
.\scripts\check-log.ps1
```

O `check-log.ps1` lê todos os `[HarmonyPatch(typeof(X), nameof(X.Y))]` ou `"Y"` de `src/` e confere que cada um apareceu como `patched X.Y` no log do último run.

> Com o [Claude Code](https://claude.com/claude-code), os skills `/add-feature` e `/game-update` (em `.claude/skills/`) automatizam esse fluxo.

---

## Arquivos que o mod cria

| Arquivo | Onde | Para quê |
|---|---|---|
| `config\gofooter.json` | `<jogo>\mods\` | quais opções estão ligadas |
| `loader.log` | `<jogo>\mods\` | log da última execução, de todos os mods: carregamento, patches aplicados, ações, erros |
| `mod_backups\<data-hora>\` | `%APPDATA%\Godot\app_userdata\BrasfootRevival\` | cópia da pasta `saves` toda vez que o jogo abre com mods, feita pelo loader; guarda as 5 mais recentes |
| chave `gofootmod_league_add` | dentro do save da carreira | inscrições em competições esperando a virada de temporada |

Para restaurar um save: feche o jogo e copie os arquivos de um backup em `mod_backups\...` de volta para `%APPDATA%\Godot\app_userdata\BrasfootRevival\saves\`.

---

## Problemas comuns

| Sintoma | Causa / solução |
|---|---|
| F1 não faz nada | Veja em **Opções → Mods** se o mod carregou. Se a aba Mods não existe, o jogo atualizou: instale o loader de novo. |
| `Close Gofoot first` | O jogo (ou um processo `Gofoot` perdido) está aberto. Feche pelo Gerenciador de Tarefas. |
| Erro de build: `GofootLoader.dll` não encontrada | O repositório `gofoot-mod-loader` precisa estar ao lado deste e já compilado (`deploy.ps1` dele). |
| `FAIL: no gofooter lines` | O jogo não foi aberto depois da instalação, ou a pasta passada em `-Game` está errada. |
| `ERROR patch X` no log | Uma atualização do jogo mudou a função X. Só aquela trapaça para; veja [Quando o jogo atualiza](#quando-o-jogo-atualiza-na-steam). |
| A opção "não funciona" | Algumas só aparecem depois de um evento do jogo: o foguinho dos juniores atualiza depois de uma partida; a inscrição em competições vale na próxima temporada; a fase e o talento aparecem quando você reabre a tela. |
| Quero o jogo original de volta | `.\scripts\deploy.ps1 uninstall`, ou "Verificar integridade dos arquivos" na Steam. |

Logs úteis:

- `<jogo>\mods\loader.log`
- `%APPDATA%\Godot\app_userdata\BrasfootRevival\logs\godot.log`

---

## Limitações conhecidas

- Só Windows, e só a versão Steam (o caminho e o nome da DLL são os dela).
- Feito na versão 0.6.5 e reconferido na 0.7.6 (os alvos dos patches são aplicados sem erro). Atualizações podem quebrar trapaças específicas.
- "Sem lesões" não cobre lesões de eventos aleatórios. "Sem suspensões" não cobre punições por apostas.
- "Resultado" vale por partida: não leva em conta o agregado de ida e volta.
- Com a janela sempre aberta, o ícone de janela no painel do jogo continua mostrando o calendário real.
- A inscrição em competição só vale na **próxima** temporada, porque a temporada atual já tem tabela e jogos.
