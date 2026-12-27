# Parrain

*[中文说明见下方](#parrain-1)*

A fan-made character mod for **Slay the Spire 2** featuring Parrain, a character from the Japanese manga *Hetalia World☆Stars Gangsta*. It adds him as a new playable character with his own card pool, starting relic and mechanics.

This is an unofficial fan-made mod. All rights to the original work belong to its original author.

**Latest version:** v0.1.1-beta (recommended; needs the game's Steam beta branch) · v0.1.0 for the official game release · requires BaseLib 3.4.7 or newer

> A District Leader from a filthy otherworld.
> Master of the District's martial arts. Carried cards appear to possess special effects.

## Features

### The character

- **Parrain**, a new character with 75 HP and his own card pool and theme colour.
- Starting deck: 4 Strikes, 4 Defends, Ideation and Paint.
- English and Simplified Chinese (简体中文) text.

### Cards

101 cards: 86 in Parrain's pool, plus 15 token cards that other cards create.

| Rarity | Cards |
|---|---|
| Basic | 4 |
| Common | 20 |
| Uncommon | 35 |
| Rare | 25 |
| Ancient | 2 |
| Token | 15 |

### Mechanics

- **Sillage:** a value from 1 to 6 that goes down by 1 at the start of your turn. Many cards set, raise or lower it, or get stronger at certain values. A bar on the combat screen shows the current value.
- **Stay on Field:** after you play these cards, they go to the **Field** instead of your Discard Pile. The Field holds up to 10 cards. While a card is on the Field, it keeps triggering its "On Field" effect until it expires. Depending on the card, it expires after a number of turns or a number of cards played, and then moves to your Discard Pile, Exhausts or returns to your Hand. A button above the Exhaust Pile shows the cards on the Field.

### Starting relic

- **Formula Journal:** at the start of each of your first 3 turns of combat, add a Composing into your Hand.
- **Formula Compilation:** its upgraded version, from the Ancient Orobas's Touch of Orobas. It adds a Composing+ for the first 5 turns instead.

## Requirements

- **Slay the Spire 2** on Steam.
- **[BaseLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3737335127)**, version 3.4.7 or newer. Subscribe to it on the Steam Workshop.

## Installation

Download the zip from the [Releases](https://github.com/OmoguTango/ParrainProj/releases) page. Pick the one that matches your game branch, because a build for one branch freezes combat on the other:

| Your game branch | Download |
|---|---|
| Steam beta branch | [v0.1.1-beta](https://github.com/OmoguTango/ParrainProj/releases/tag/v0.1.1-beta) — **latest, recommended** |
| Official release (default) | [v0.1.0](https://github.com/OmoguTango/ParrainProj/releases/tag/v0.1.0) |

To switch to the beta branch, right-click Slay the Spire 2 in Steam, choose **Properties → Betas**, and select the beta.

1. Subscribe to BaseLib on the Steam Workshop.
2. In Steam, right-click Slay the Spire 2 and choose **Manage → Browse local files**.
3. Create a `mods` folder there if there isn't one already.
4. Copy the `ParrainProj` folder (`ParrainProj.dll`, `ParrainProj.json`, `ParrainProj.pck`) into `mods`, so the files sit at `mods/ParrainProj/ParrainProj.dll`.
5. Start the game and accept the mod prompt. Parrain appears on the character select screen.

## Version history

### v0.1.1-beta (latest, game beta branch only)

- Updated for the game's beta branch. On the beta, v0.1.0 freezes combat when Press the Attack, Flambé or Impromptu trigger.
- **Mediation:** moves to your Discard Pile after you play 12 cards (was 15); 9 when upgraded.
- **Aria:** upgrading now makes it add Flow in Rhythm+ instead of giving it Innate.

### v0.1.0

First release.

- Parrain as a playable character, with his starting deck and the Formula Journal relic.
- 101 cards: 86 in his pool and 15 tokens.
- The Sillage and Stay on Field mechanics, with the Sillage bar and the Field pile button.
- English and Simplified Chinese text.

## Roadmap

Planned, in this order:

1. Placeholder art for powers.
2. New custom relics.
3. Custom potions.
4. Multiplayer support, and multiplayer-exclusive cards.

## Building from source

The mod is written in C# (.NET 9) on top of BaseLib, with Godot 4.5.1 (MegaDot) for the resource pack.

- `dotnet build` compiles the mod and copies the DLL into the game's `mods/ParrainProj/` folder.
- `dotnet publish` also exports `ParrainProj.pck` (images and localization). It needs MegaDot 4.5.1, set as `GodotPath` in `Directory.Build.props`. The game won't load a `.pck` exported by a newer Godot version.

The game install is found automatically through Steam. If that fails, set `Sts2Path` in `Directory.Build.props`.

---

## Parrain

这是一个为 **杀戮尖塔2**（Slay the Spire 2）制作的同人角色模组，角色为日本漫画《黑塔利亚 World☆Stars Gangsta》中的 Parrain。模组将他加入为新的可选角色，并带有专属卡池、初始遗物和机制。

本模组为非官方同人作品，版权归原作者所有。

**最新版本：** v0.1.1-beta（推荐；需要游戏的 Steam 测试版分支）· 正式版游戏使用 v0.1.0 · 需要 BaseLib 3.4.7 或更高版本

> 来自污秽异界的地区领袖。
> 精通当地体术，随身携带的卡牌似乎有特殊效果。

### 功能

#### 角色

- **Parrain**：新角色，75 点生命，拥有专属卡池和主题色。
- 初始牌组：4 张打击、4 张防御、构思和绘画。
- 支持英文和简体中文。

#### 卡牌

共 101 张卡牌：Parrain 卡池中 86 张，另有 15 张由其他卡牌生成的衍生牌。

| 稀有度 | 数量 |
|---|---|
| 基础 | 4 |
| 普通 | 20 |
| 罕见 | 35 |
| 稀有 | 25 |
| 先古 | 2 |
| 衍生 | 15 |

#### 机制

- **香韵：** 一个 1 到 6 的数值，每回合开始时降低 1。许多卡牌会设定、提升或降低香韵，或在特定数值时变得更强。战斗界面上的计量条会显示当前数值。
- **保留在场：** 打出这类卡牌后，它们会进入**场上**，而不是弃牌堆。场上最多容纳 10 张牌。牌在场时会持续触发其“在场”效果，直到到期。根据卡牌不同，到期条件为经过一定回合数或打出一定数量的卡牌，之后进入弃牌堆、被消耗或返回手牌。消耗牌堆上方的按钮可以查看场上的牌。

#### 初始遗物

- **配方手账：** 在每场战斗的前 3 个回合开始时，将一张调香加入你的手牌。
- **配方合集：** 它的升级版本，通过先古之民欧洛巴斯的“欧洛巴斯之触”获得。改为在前 5 个回合加入调香+。

### 前置需求

- Steam 版 **杀戮尖塔2**。
- **[BaseLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3737335127)** 3.4.7 或更高版本，在 Steam 创意工坊订阅即可。

### 安装

从 [Releases](https://github.com/OmoguTango/ParrainProj/releases) 页面下载压缩包。请选择与你的游戏分支对应的版本，否则战斗会卡住：

| 游戏分支 | 下载 |
|---|---|
| Steam 测试版（beta） | [v0.1.1-beta](https://github.com/OmoguTango/ParrainProj/releases/tag/v0.1.1-beta)——**最新，推荐** |
| 正式版（默认） | [v0.1.0](https://github.com/OmoguTango/ParrainProj/releases/tag/v0.1.0) |

切换到测试版：在 Steam 中右键杀戮尖塔2，选择 **属性 → 测试版**，然后选择测试版分支。

1. 在 Steam 创意工坊订阅 BaseLib。
2. 在 Steam 中右键杀戮尖塔2，选择 **管理 → 浏览本地文件**。
3. 如果没有 `mods` 文件夹，请新建一个。
4. 将 `ParrainProj` 文件夹（`ParrainProj.dll`、`ParrainProj.json`、`ParrainProj.pck`）复制到 `mods` 中，使文件路径为 `mods/ParrainProj/ParrainProj.dll`。
5. 启动游戏并确认加载模组。Parrain 会出现在角色选择界面。

### 版本记录

#### v0.1.1-beta（最新，仅限游戏测试版分支）

- 适配游戏测试版分支。在测试版中，v0.1.0 会在乘胜追击、火焰烹调或即兴效果触发时导致战斗卡住。
- **调解：** 累计打出 12 张卡牌后进入弃牌堆（原为 15 张）；升级后为 9 张。
- **咏叹调：** 升级后改为加入随律而动+，不再获得固有。

#### v0.1.0

首个版本。

- 新增可选角色 Parrain，包含初始牌组和遗物配方手账。
- 共 101 张卡牌：卡池中 86 张，另有 15 张衍生牌。
- 香韵与保留在场机制，以及香韵计量条和场上牌堆按钮。
- 支持英文和简体中文。

### 开发计划

按以下顺序进行：

1. 能力的占位图。
2. 新的自定义遗物。
3. 自定义药水。
4. 多人模式支持，以及多人模式专属卡牌。

### 从源码构建

模组使用 C#（.NET 9）基于 BaseLib 编写，资源包使用 Godot 4.5.1（MegaDot）导出。

- `dotnet build` 编译模组，并将 DLL 复制到游戏的 `mods/ParrainProj/` 文件夹。
- `dotnet publish` 还会导出 `ParrainProj.pck`（图片和本地化文本）。需要 MegaDot 4.5.1，在 `Directory.Build.props` 中设置 `GodotPath`。游戏无法加载由更新版本 Godot 导出的 `.pck`。

游戏安装路径会通过 Steam 自动查找。如果查找失败，请在 `Directory.Build.props` 中设置 `Sts2Path`。
