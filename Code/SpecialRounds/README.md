# KAD Special Rounds 1.2.1

[English](#english) · [简体中文](#简体中文)

## English

Special Rounds adds smoke, illumination, countermeasures and fireworks to BDA+ ballistic ammunition. It also displays localized ammunition names, even for ordinary rounds.

### Installation

Install BDArmory Plus, Harmony for KSP and ModuleManager. Copy the full [KerbalAdvancedDefenseReborn](../../KerbalAdvancedDefenseReborn) folder into `GameData`.

### Configure a round

To keep the original ammunition available, duplicate its `BULLET` node, give the copy a unique `name` and a distinct `DisplayName`, then add the new internal name to the gun's ammunition list. Editing a shared definition affects every gun that uses it. Only `PooledBullet` projectiles are supported. Missiles, rockets and lasers are unaffected.

Add one or more of these lines inside the copy. All switches default to `False`. Keep the field names as shown. Boolean values are case-insensitive.

| Setting | Effect | Default trigger |
| --- | --- | --- |
| `smoke = True` | Stationary BDA+ smoke for about 10 seconds | First valid contact |
| `illumination = True` | Slowly descending warm-white light, no parachute | 2 s |
| `countermeasure = True` | Both IR flares and radar chaff | 1 s |
| `flare = True` | IR flares only | 1 s |
| `chaff = True` | Radar chaff only | 1 s |
| `firework = True` | Aerial firework burst | 2 s |

**Timing.** A positive `deployTime`, such as `deployTime = 1.5`, sets the delay in game seconds after firing. Keep it shorter than the projectile lifetime. Otherwise the plugin respects BDA+ proximity checks and valid Timed or Flak delays. If no timer applies, all selected effects share the first applicable default in this order — fireworks or illumination, countermeasures, then smoke.

**Impact.** The first valid hit or water entry releases the effects early, even for delayed or penetrating rounds. Fireworks are skipped on contact, but other selected effects still run. Expiry and scene changes do not trigger a burst.

**Gameplay.** Special effects replace direct damage and the normal explosion. Ammo consumption, trajectory and recoil are unchanged. For dedicated special rounds, set `tntMass = 0` and remove unused damage settings so the weapon menu and AI do not estimate damage from the original round. With all switches off, normal BDA+ behavior applies.

Chaff affects **all loaded vessels within 100 m**, including allies, through `VesselChaffInfo`. This radius is a gameplay setting. Illumination lasts about 30 seconds and fades over the last 3 seconds. Up to 12 lights can be active. Visibility varies with graphics settings, camera and materials.

### Fireworks

Mount [SkyBloom-16](../../KerbalAdvancedDefenseReborn/Parts/Guns/SkyBloom16) with the tubes facing up. Select it in the BDA+ weapon manager and hold fire. Disable infinite ammunition to check the firing order and the 16-shot limit.

```cfg
firework = True
deployTime = 1.8
fireworkShape = Random
fireworkSize = 34
fireworkCount = 96
fireworkDuration = 2.8
// fireworkColor = 255, 80, 80, 255
```

| Field | Accepted values | Default |
| --- | --- | --- |
| `fireworkShape` | Sphere, Ring, Willow, Chrysanthemum, Heart, Star, DoubleRing, Spiral, Saturn, Palm or Random | Random |
| `fireworkSize` | Burst radius, 2–120 m | 40 m |
| `fireworkCount` | 8–240 particles | 100 |
| `fireworkDuration` | 0.5–6 s | 3 s |
| `fireworkColor` | Comma-separated RGB or RGBA integers, 0–255 | Random color |

Up to 12 firework bursts can be visible at once. Uncomment the color line to use a fixed color.

### Labels and troubleshooting

The plugin matches effects by `name`. The ammunition selector uses `DisplayName` from KADR or third-party rounds. Plain text and KSP localization keys are supported. Empty or unresolved names retain the BDA+ category label. Both languages are in [KAD_Ammo.cfg](../../KerbalAdvancedDefenseReborn/Localization/KAD_Ammo.cfg).

Restart KSP after configuration changes. Search `KSP.log` for `[KADSpecialRounds]`. `DisplayName enabled` confirms the label hook. The `Ready` line counts special round definitions. A count of zero means only the label feature is active.

---

## 简体中文

Special Rounds 为 BDA+ 炮弹添加烟幕、照明、干扰和烟花效果，也能在弹药栏显示本地化名称。普通炮弹同样支持名称显示。

### 安装

安装 BDArmory Plus、Harmony for KSP 和 ModuleManager，将整个 [KerbalAdvancedDefenseReborn](../../KerbalAdvancedDefenseReborn) 文件夹复制到 `GameData`。

### 配置弹种

如果想保留原弹，请复制它的 `BULLET` 节点，为副本指定唯一的 `name` 和便于区分的 `DisplayName`，再将新弹的内部名称加入火炮弹种列表。直接修改共用弹种会影响所有使用它的火炮。插件只处理 `PooledBullet` 弹丸，导弹、火箭和激光不受影响。

在副本内加入下表中的一行或多行。所有开关默认为 `False`。字段名请按表中拼写，布尔值不区分大小写。

| 配置 | 效果 | 默认触发时机 |
| --- | --- | --- |
| `smoke = True` | 生成位置固定的 BDA+ 烟幕，持续约 10 秒 | 首次有效接触 |
| `illumination = True` | 释放缓慢下降的暖白色光源，无实体降落伞 | 2 秒 |
| `countermeasure = True` | 同时释放红外诱饵和雷达箔条 | 1 秒 |
| `flare = True` | 仅释放红外诱饵 | 1 秒 |
| `chaff = True` | 仅释放雷达箔条 | 1 秒 |
| `firework = True` | 在空中绽放烟花 | 2 秒 |

**定时规则**　将 `deployTime` 设为正数即可指定发射后的延迟时间，例如 `deployTime = 1.5` 表示 1.5 个游戏秒。延迟应短于弹丸寿命。未指定正数时，沿用 BDA+ 的近炸判定及有效的 Timed 或 Flak 定时。若没有有效定时，依次采用烟花或照明、干扰、烟幕的默认时间，所有已选效果同时触发。

**碰撞与入水**　首次有效碰撞或入水会提前释放效果，延迟引信弹和穿透弹也按此规则处理。烟花遇到碰撞或入水时不会绽放，组合中的其他效果仍会触发。弹丸到期回收或切换场景不会额外触发效果。

**游戏行为**　特殊效果会取代直接命中伤害和普通爆炸，弹药消耗、弹道及后坐保持不变。建议将专用特殊弹的 `tntMass` 设为 `0` 并移除不再使用的伤害字段，避免武器菜单和 AI 沿用原弹参数估算伤害。关闭所有开关即可保留 BDA+ 原有行为。

箔条通过 `VesselChaffInfo` 影响**释放点 100 米内所有已加载的载具，包括友军**。这个半径是游戏设定。照明持续约 30 秒，最后 3 秒逐渐变暗，同时最多存在 12 个光源。实际亮度受画质、相机和材质影响。

### 烟花弹

将 [“星火”16 管组合烟花](../../KerbalAdvancedDefenseReborn/Parts/Guns/SkyBloom16) 的筒口朝上安装，在 BDA+ 武器管理器中选择 SkyBloom-16，按住开火键即可连续燃放。关闭无限弹药后，可以检查各管的发射顺序和 16 发用量。

```cfg
firework = True
deployTime = 1.8
fireworkShape = Random
fireworkSize = 34
fireworkCount = 96
fireworkDuration = 2.8
// fireworkColor = 255, 80, 80, 255
```

| 字段 | 可选值 | 默认值 |
| --- | --- | --- |
| `fireworkShape` | Sphere、Ring、Willow、Chrysanthemum、Heart、Star、DoubleRing、Spiral、Saturn、Palm 或 Random | Random（随机） |
| `fireworkSize` | 扩散半径，2–120 米 | 40 米 |
| `fireworkCount` | 8–240 个粒子 | 100 个 |
| `fireworkDuration` | 0.5–6 秒 | 3 秒 |
| `fireworkColor` | 用英文逗号分隔的 RGB 或 RGBA 整数，每项 0–255 | 随机颜色 |

同时最多显示 12 组烟花。去掉颜色配置行开头的 `//` 即可使用固定颜色。

### 弹药名称与排查

插件按 `name` 匹配特殊效果，弹药栏则显示 KADR 或第三方弹种的 `DisplayName`。名称可以是普通文本或 KSP 本地化键。名称为空或键无法解析时，沿用 BDA+ 的弹种分类。中英文名称均在 [KAD_Ammo.cfg](../../KerbalAdvancedDefenseReborn/Localization/KAD_Ammo.cfg) 中。

修改配置后完全重启 KSP，在 `KSP.log` 中搜索 `[KADSpecialRounds]`。看到 `DisplayName enabled` 表示名称显示已启用。`Ready` 行列出已启用特殊效果的弹种数量。数量为零时，仅名称显示功能生效。

