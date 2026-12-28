# Gofooter: mod de trapaças para o Gofoot

Mod para o [Gofoot](https://store.steampowered.com/) (Steam). O jogo é feito em Godot 4 + C# .NET 8. Apertando **F1** dentro do jogo, abre um painel com trapaças para o **seu** time na carreira: dinheiro, salários, energia, lesões, cartões, peneira, resultado das partidas, forma dos jogadores, inscrição em competições, propostas de emprego e mais.

> **Aviso.** Projeto de fã, sem nenhuma ligação com os desenvolvedores do Gofoot. Este repositório não traz nenhum arquivo nem código do jogo: você precisa ter o jogo. O mod altera o executável do jogo instalado no seu PC; use por sua conta e risco.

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
    - [1. Clonar](#1-clonar)
    - [2. Apontar para a pasta do jogo](#2-apontar-para-a-pasta-do-jogo)
    - [3. Copiar a DLL original do jogo (só na primeira vez)](#3-copiar-a-dll-original-do-jogo-só-na-primeira-vez)
    - [4. Instalar](#4-instalar)
    - [5. Conferir](#5-conferir)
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
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), para compilar o mod e o instalador
- PowerShell (já vem no Windows)

---

## Instalação

### 1. Clonar

```powershell
git clone https://github.com/joaoregis/gofooter.git
cd gofooter
```

### 2. Apontar para a pasta do jogo

O caminho padrão é:

```
C:\Program Files (x86)\Steam\steamapps\common\Gofoot\data_BrasfootRevival_windows_x86_64
```

Se o seu jogo está em outro lugar, troque esse caminho nos três arquivos onde ele aparece:

| Arquivo | Linha |
|---|---|
| `src/GofootMod/GofootMod.csproj` | `<GameData ...>` |
| `tools/Patcher/Program.cs` | `var game = ... ?? @"..."` |
| `scripts/check-log.ps1` | `param([string]$GameData = '...')` |

Dica: na Steam, clique com o botão direito em Gofoot → Gerenciar → Explorar arquivos locais. A pasta certa é a `data_BrasfootRevival_windows_x86_64` lá dentro.

### 3. Copiar a DLL original do jogo (só na primeira vez)

O mod é compilado contra uma cópia **original** (sem patch) da DLL do jogo, guardada em `backup/pristine/`. Essa pasta não vai pro Git, então crie-a uma vez. Faça isso **antes de qualquer instalação**, com o jogo intacto. Se já tiver mexido nele, use "Verificar integridade dos arquivos" na Steam antes.

```powershell
$game = "E:\SteamLibrary\steamapps\common\Gofoot\data_BrasfootRevival_windows_x86_64"  # ajuste
New-Item -ItemType Directory -Force backup\pristine | Out-Null
Copy-Item "$game\BrasfootRevival.dll", "$game\BrasfootRevival.deps.json" backup\pristine
```

### 4. Instalar

**Feche o jogo** (a DLL fica travada enquanto ele roda) e rode:

```powershell
.\scripts\deploy.ps1
```

Esse script:

1. compila o mod (`src/GofootMod`);
2. roda o instalador (`tools/Patcher`), que injeta o carregador na DLL do jogo e copia `GofootMod.dll` e `0Harmony.dll` para a pasta do jogo.

Pode rodar de novo quantas vezes quiser: o instalador sempre parte da cópia original, então nunca aplica o patch duas vezes.

### 5. Conferir

Abra o jogo pela Steam, espere chegar ao menu e rode:

```powershell
.\scripts\check-log.ps1
```

Ele deve terminar com `PASS: N declared target(s) patched, no errors`. Avisos `warn:` sobre "human-team filter" são esperados (essas funções do jogo já só rodam para o time humano).

---

## Uso

1. Abra o jogo pela Steam e carregue a sua carreira.
2. Aperte **F1** para abrir ou fechar o painel.
3. Arraste o painel pelo título para mudar de lugar.
4. As opções liga/desliga são salvas na hora em `gofootmod.json` e continuam valendo nas próximas vezes que abrir o jogo.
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

Isso devolve a DLL e o `deps.json` originais e apaga os arquivos do mod da pasta do jogo. Outra opção é "Verificar integridade dos arquivos" na Steam.

---

## Quando o jogo atualiza na Steam

A Steam substitui a DLL do jogo, então o mod para de carregar: o F1 não faz nada. Para voltar:

1. Feche o jogo e rode `.\scripts\deploy.ps1` de novo. O instalador percebe a DLL nova sem patch, atualiza `backup/pristine/` sozinho e avisa: `WARNING: the game was updated`.
2. Abra o jogo e rode `.\scripts\check-log.ps1`.
3. Se aparecer `FAIL` ou `ERROR patch X`, a atualização renomeou ou mudou alguma função que o mod usa. Só a trapaça afetada para de funcionar; as outras continuam, porque cada patch é aplicado separadamente. Para consertar, regenere o código decompilado (veja abaixo) e ajuste o patch correspondente.

---

## Como funciona por dentro

O Gofoot é um jogo Godot 4 com a lógica em C#, numa DLL .NET **não ofuscada**: `data_BrasfootRevival_windows_x86_64\BrasfootRevival.dll`. Por isso dá pra modificar o jogo sem nenhum carregador de mods de terceiros:

```
 tools/Patcher (Mono.Cecil)                   src/GofootMod (net8.0)
 ───────────────────────────                  ─────────────────────────────
 BrasfootRevival.dll                          Entry.Init(gameManager)
   GameManager._Ready() {                       ├─ backup dos saves
 +   GofootMod.Entry.Init(this);  ─────────►    ├─ Settings.Load()   (gofootmod.json)
     ...código original...                      ├─ Harmony.PatchAll  (Patches/*.cs)
   }                                            └─ Menu.Create       (painel F1)
 BrasfootRevival.deps.json
 +  "GofootMod.dll"
```

1. **Instalador (`tools/Patcher`)**: com Mono.Cecil, insere duas instruções IL no começo de `GameManager._Ready` (`ldarg.0; call GofootMod.Entry::Init(object)`) e lista `GofootMod.dll` no `deps.json`, para o .NET carregá-la junto com o jogo. Ele sempre parte de `backup/pristine/` e grava num arquivo temporário antes de trocar, então nunca deixa uma DLL quebrada pela metade.
2. **Carregamento do Harmony (`Entry.cs`)**: o Godot carrega o jogo num `AssemblyLoadContext` isolado. O `0Harmony.dll` fica de propósito **fora** do `deps.json` e é resolvido pelo próprio mod nos dois contextos. Assim existe uma cópia só, e o MonoMod não quebra com tipos duplicados.
3. **Patches (`src/GofootMod/Patches/*.cs`)**: cada trapaça é uma classe Harmony (prefix, postfix ou transpiler) que:
   - não faz nada se a opção estiver desligada (`Settings.On("<id>")`);
   - só age no time humano (`Human.cs`, que usa `HumanCoachService.IsHumanTeam` do jogo);
   - de preferência mexe na **função de cálculo mais estreita** (uma chance, um custo, um multiplicador) em vez de alterar o save. Assim, desligar a opção desfaz o efeito.
4. **Menu (`Menu.cs`)**: o painel é montado só com nós Godot comuns (`CanvasLayer`, `CheckBox`, `GridContainer`…) e lambdas nos sinais. O mod **nunca** cria subclasse de `Node`: uma assembly de mod não ganha binding de script do Godot. O F1 é lido no `ProcessFrame` da árvore.
5. **Ações** (dinheiro, dispensa, competições, proposta) usam os serviços e "intents" do próprio jogo sempre que existem (`FinanceService`, `ReleasePlayerFreeIntent`, `CoachJobMarketService`…). Assim o save fica do jeito que o jogo espera.

Cada classe de patch é aplicada separadamente (`CreateClassProcessor(type).Patch()` dentro de um `try`): se uma atualização do jogo quebrar uma função, só aquela trapaça falha, e isso fica registrado em `gofootmod.log`.

---

## Estrutura do repositório

```
gofooter/
├── src/GofootMod/            # o mod (net8.0)
│   ├── Entry.cs              # ponto de entrada, carregamento do Harmony, backup dos saves
│   ├── Menu.cs               # painel F1 (opções, seletores, tabelas, colunas)
│   ├── Settings.cs           # opções liga/desliga → gofootmod.json
│   ├── Log.cs                # gofootmod.log
│   ├── Human.cs              # "é o time humano?"
│   ├── Money.cs              # ação: adicionar ao caixa
│   ├── Squad.cs              # ações: dispensar jogador, evolução dos juniores
│   ├── Leagues.cs            # ação: inscrição em competições (próxima temporada)
│   ├── JobOffer.cs           # ação: proposta de emprego de qualquer clube
│   └── Patches/              # uma trapaça por arquivo
├── tools/Patcher/            # instalador/desinstalador (Mono.Cecil)
├── scripts/
│   ├── deploy.ps1            # compila e instala (ou "uninstall")
│   └── check-log.ps1         # verificação PASS/FAIL do último run
├── FEATURES.md               # cada trapaça → a função do jogo que ela modifica
├── CLAUDE.md                 # instruções do projeto para o Claude Code
└── .claude/skills/           # /add-feature e /game-update para o Claude Code
```

Ficam **fora** do Git (`.gitignore`): `decompiled/` (código do jogo decompilado), `backup/` (DLL original e cópias de saves), `graphify-out/` e `bin/`/`obj/`.

---

## Adicionar uma trapaça nova

Convenção: **uma trapaça = um arquivo `src/GofootMod/Patches/<Id>.cs` + uma entrada em `Menu.Features` + uma linha em `FEATURES.md`.**

### 1. Decompilar o jogo para achar a função certa

```powershell
dotnet tool install -g ilspycmd
ilspycmd -p -o decompiled -r "<pasta do jogo>" backup\pristine\BrasfootRevival.dll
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
| `gofootmod.json` | pasta do jogo (`data_BrasfootRevival_windows_x86_64`) | quais opções estão ligadas |
| `gofootmod.log` | pasta do jogo | log de cada execução: carregamento, patches aplicados, ações, erros |
| `gofootmod_backups\<data-hora>\` | `%APPDATA%\Godot\app_userdata\BrasfootRevival\` | cópia da pasta `saves` toda vez que o jogo abre, antes de qualquer patch; guarda as 5 mais recentes |
| chave `gofootmod_league_add` | dentro do save da carreira | inscrições em competições esperando a virada de temporada |

Para restaurar um save: feche o jogo e copie os arquivos de um backup em `gofootmod_backups\...` de volta para `%APPDATA%\Godot\app_userdata\BrasfootRevival\saves\`.

---

## Problemas comuns

| Sintoma | Causa / solução |
|---|---|
| F1 não faz nada | O jogo atualizou ou o mod não foi instalado. Rode `.\scripts\deploy.ps1` com o jogo fechado e depois `.\scripts\check-log.ps1`. |
| `Close Gofoot first` | O jogo (ou um processo `Gofoot` perdido) está aberto. Feche pelo Gerenciador de Tarefas. |
| Erro de build: `BrasfootRevival.dll` não encontrada | Falta o passo 3 da instalação (`backup\pristine`). |
| `FAIL: no init line in gofootmod.log` | O jogo não foi aberto depois da instalação, ou a pasta configurada está errada. |
| `ERROR patch X` no log | Uma atualização do jogo mudou a função X. Só aquela trapaça para; veja [Quando o jogo atualiza](#quando-o-jogo-atualiza-na-steam). |
| A opção "não funciona" | Algumas só aparecem depois de um evento do jogo: o foguinho dos juniores atualiza depois de uma partida; a inscrição em competições vale na próxima temporada; a fase e o talento aparecem quando você reabre a tela. |
| Quero o jogo original de volta | `.\scripts\deploy.ps1 uninstall`, ou "Verificar integridade dos arquivos" na Steam. |

Logs úteis:

- `<pasta do jogo>\gofootmod.log`
- `%APPDATA%\Godot\app_userdata\BrasfootRevival\logs\godot.log`

---

## Limitações conhecidas

- Só Windows, e só a versão Steam (o caminho e o nome da DLL são os dela).
- Feito na versão 0.6.5 e reconferido na 0.7.6 (os alvos dos patches são aplicados sem erro). Atualizações podem quebrar trapaças específicas.
- "Sem lesões" não cobre lesões de eventos aleatórios. "Sem suspensões" não cobre punições por apostas.
- "Resultado" vale por partida: não leva em conta o agregado de ida e volta.
- Com a janela sempre aberta, o ícone de janela no painel do jogo continua mostrando o calendário real.
- A inscrição em competição só vale na **próxima** temporada, porque a temporada atual já tem tabela e jogos.
