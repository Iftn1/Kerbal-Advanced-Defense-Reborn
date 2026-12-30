# KAD RadarLink

[English](#english) · [简体中文](#简体中文)

## English

RadarLink lets a directional tracking radar turn toward a contact outside its current field of view. BDA+ still handles detection, data sharing and lock attempts.

### Try it in flight

1. Enable a search radar and a compatible tracking radar on the active vessel. Try the AN/SPS-49(V) and AN/SPG-55 together.
2. Click a contact in the BDA+ radar window. BDA+ tries to lock first. If that fails and the contact lies outside an idle tracking radar's sector, RadarLink turns one eligible mount and retries through BDA+.
3. Click the same contact again to cancel while the mount is turning. Only one manual acquisition can run at a time.

Each enabled mount follows its own single lock, including a lock acquired directly by BDA+. With multiple locks the mount holds its heading until only one remains. Losing the last lock ends tracking. Set `followLockedTarget = false` on `KADRadarLink` or `KADRadarServo` to stop moving the mount once acquisition succeeds.

**Contacts from other vessels.** Fit a BDA+ radar data receiver on the receiving vessel, establish the link in BDA+ and enable `allowLinkedContacts` on the receiving mount. Click the shared contact on that vessel's radar display. Only the local mount moves. Existing BDA+ locks, including remote locks, take priority. RadarLink does not create network links or select targets for the AI.

[View the demonstration](../../gallery/Demonstration%20of%20Radar%20Linkage%20Functionality.gif)

### Breaking Ground mounts

Use a motorized rotation servo if the radar model has no built-in pivot. Install BDA+, Harmony and ModuleManager. Keep [KAD_RadarServo.cfg](../../KerbalAdvancedDefenseReborn/Patches/KAD_RadarServo.cfg) beside `KADRadarLink.dll` in `Patches` and retain [KAD_Radar.cfg](../../KerbalAdvancedDefenseReborn/Localization/KAD_Radar.cfg) in `Localization`.

1. Mount the servo horizontally. Attach a forward-facing directional radar to its moving side. Structural parts may sit between them.
2. For pitch control, place one motorized hinge between the servo and the radar. Unlock both motors and give them enough torque to move the assembly.
3. Keep the BDA+ turret ID at zero on a dedicated radar mount. Open the **rotation servo's** part menu in the editor or in flight and enable **Radar Link**. It defaults to off. The hinge is detected automatically.

The nearest parent rotation servo controls the radar. The plugin uses the named sensor when available and otherwise uses the part transform. Radars with a built-in `KADRadarLink` are excluded. Keep weapons on separate mounts. Manual and weapon controls take priority.

The servo uses its own speed and travel limits. By default, linked contacts are allowed and acquisition times out after 15 seconds. The timer stops on lock. Tracking ends if the lock or control of the mount is lost.

### Built-in yaw pivot

Add a second `MODULE` alongside `ModuleRadar` inside the same `PART`. This example uses the KADR AN/MPQ-53. Replace the transform names for other models.

```cfg
MODULE
{
    name = KADRadarLink
    yawTransformName = KAD_MPQ53_Yaw
    radarTransformName = radarAxis
    rotationSpeed = 30
    acquisitionTimeout = 10
    followLockedTarget = true
    returnToStandby = false
    allowLinkedContacts = true
}
```

| Field | Default | Behavior |
| --- | --- | --- |
| `yawTransformName` | Required | Freely rotating pivot with local Y pointing up. Parent the sensor and moving meshes to it. |
| `radarTransformName` | Empty | Matches a directional `ModuleRadar` with `canLock = true`. Omit only when one eligible radar has a named sensor. |
| `rotationSpeed` | 30 | Positive yaw speed in degrees per second. |
| `acquisitionTimeout` | 10 | Positive time limit in seconds for a lock attempt. |
| `followLockedTarget` | true | Follow a single lock after acquisition. |
| `returnToStandby` | false | Return to the initial heading after cancellation, timeout or loss of the last lock. |
| `allowLinkedContacts` | false | Accept contacts from an existing BDA+ link. The example enables this. |

The sensor's local Y axis points along the radar boresight. Give each independently rotating radar a separate pivot and sensor. Keep the pivot separate from transforms used by animations or BDA+ scanning. The built-in module provides yaw only, with no mechanical stops.

### Dual-face search

For a part with one omnidirectional search-only `ModuleRadar`, set `omnidirectional = true`, `canScan = true` and `canLock = false` in that radar module. Add this sibling module to the same part.

```cfg
MODULE
{
    name = KADDualRadar
    dualFace = true
}
```

Each search step runs a second scan 180° away with the same elevation, beam width and detection settings. At 30°/s the antenna takes 12 seconds per revolution and sweeps each bearing every 6 seconds. The circular display shows two opposite sweeps using the stock texture or thin lines. Remote vessels receive contacts only. Each enabled radar incurs one extra scan per step. Remove the module or set `dualFace = false` to restore single-face search.

### Troubleshooting

Search `KSP.log` for `[KADRadarLink]`. Look for `Configurable manual handoff ready` and, for built-in pivots, `Bound`. For dual-face operation, check for both `Dual-face search ready` and `Dual-face display ready`. If the servo switch is missing, check that the rotation servo has both `ModuleRoboticRotationServo` and `ModuleCustomTurret` after ModuleManager applies its patches.

---

## 简体中文

RadarLink 可以让定向跟踪雷达转向当前视场外的目标。目标探测、数据共享和锁定判定仍由 BDA+ 负责。

### 在飞行中试用

1. 在当前控制的载具上开启搜索雷达和支持联动的跟踪雷达。可以先试试 AN/SPS-49(V) 与 AN/SPG-55 的组合。
2. 在 BDA+ 雷达窗口中点击目标。BDA+ 会先尝试锁定。如果锁定失败，且目标位于某台空闲跟踪雷达的视场外，RadarLink 会驱动一台符合条件的雷达转向目标，再调用 BDA+ 重试锁定。
3. 转向过程中再次点击同一目标即可取消。一次只能处理一个手动锁定请求。

每个已启用的雷达座都会跟随自己锁定的单个目标，包括 BDA+ 直接锁定的目标。同时锁定多个目标时，雷达座保持当前朝向，直到只剩一个锁定目标。失去最后一个锁定目标后停止跟随。若只希望雷达在锁定前转向，可在 `KADRadarLink` 或 `KADRadarServo` 中设置 `followLockedTarget = false`。

**使用其他载具提供的目标**　在接收方载具上安装 BDA+ 雷达数据接收器，先在 BDA+ 中建立数据链，再为接收方雷达座启用 `allowLinkedContacts`。在接收方雷达界面点击共享目标时，只有本机雷达座会转动。BDA+ 已有的锁定优先，包括远端锁定。RadarLink 不会自动建立数据链，也不会替 AI 选择目标。

[查看联动演示](../../gallery/Demonstration%20of%20Radar%20Linkage%20Functionality.gif)

### 使用「Breaking Ground」转轴和铰链

雷达模型没有内置转轴时，可使用带电机的旋转伺服器。安装 BDA+、Harmony 和 ModuleManager，确保 [KAD_RadarServo.cfg](../../KerbalAdvancedDefenseReborn/Patches/KAD_RadarServo.cfg) 与 `KADRadarLink.dll` 同在 `Patches` 下，并保留 `Localization` 下的 [KAD_Radar.cfg](../../KerbalAdvancedDefenseReborn/Localization/KAD_Radar.cfg)。

1. 水平安装旋转伺服器，将定向雷达装在转轴的活动端，让雷达正面朝前。中间可以连接结构件。
2. 如需控制俯仰，在转轴和雷达之间安装一个带电机的铰链。解锁两个电机，并确保扭矩足以带动整个组件。
3. 将雷达专用转轴的 BDA+ 炮塔 ID 保持为零。在编辑器或飞行场景中，右键点击**旋转伺服器**，打开默认关闭的**雷达联动**开关。插件会自动识别铰链。

雷达由父级路径上最近的旋转伺服器控制。插件优先使用模型中指定的传感器节点，未指定时使用部件自身的坐标系。内置 `KADRadarLink` 的雷达不参与外部转轴联动。建议武器和雷达分别安装在独立的转轴上，手动控制和武器控制优先。

转轴沿用自身的速度和角度限制。默认允许使用数据链共享目标，锁定尝试的超时时间为 15 秒。锁定成功后停止计时。失去锁定或转轴控制权时，雷达停止跟随。

### 配置内置方位转轴

在同一个 `PART` 内新增一个与 `ModuleRadar` 平级的 `MODULE`。以下示例使用 KADR 的 AN/MPQ-53，其他模型需替换对应的节点名。

```cfg
MODULE
{
    name = KADRadarLink
    yawTransformName = KAD_MPQ53_Yaw
    radarTransformName = radarAxis
    rotationSpeed = 30
    acquisitionTimeout = 10
    followLockedTarget = true
    returnToStandby = false
    allowLinkedContacts = true
}
```

| 字段 | 默认值 | 作用 |
| --- | --- | --- |
| `yawTransformName` | 必填 | 可自由回转的方位轴，本地 Y 轴朝上。传感器和随动网格放在该节点下。 |
| `radarTransformName` | 空 | 匹配启用了 `canLock = true` 的定向 `ModuleRadar`。只有一台符合条件且已指定传感器节点的雷达时可省略。 |
| `rotationSpeed` | 30 | 方位转速，单位为度每秒，必须为正数。 |
| `acquisitionTimeout` | 10 | 尝试锁定的超时时间，单位为秒，必须为正数。 |
| `followLockedTarget` | true | 成功锁定单个目标后持续跟随。 |
| `returnToStandby` | false | 取消、超时或失去最后一个锁定目标后回到初始朝向。 |
| `allowLinkedContacts` | false | 允许使用已有 BDA+ 数据链中的共享目标。上方示例启用了此项。 |

传感器的本地 Y 轴指向雷达探测方向。每台独立旋转的雷达都应有各自的转轴和传感器。方位轴应与动画或 BDA+ 扫描使用的节点分开。内置模块只控制方位，不提供俯仰驱动或机械限位。

### 双面搜索

如果部件只有一台全向搜索雷达，请在其 `ModuleRadar` 中设置 `omnidirectional = true`、`canScan = true` 和 `canLock = false`，再在同一部件内添加以下平级模块。

```cfg
MODULE
{
    name = KADDualRadar
    dualFace = true
}
```

每次搜索时，插件都会在相反方向额外执行一次扫描，沿用相同的仰角、波束宽度和探测设置。以 30°/秒旋转时，天线每 12 秒转一圈，每 6 秒扫过同一方位。圆形雷达界面会用原版纹理或细线显示两条相差 180° 的扫描线。远端载具只能接收目标信息。每台启用双面搜索的雷达每步都会多执行一次扫描。移除模块或设置 `dualFace = false` 即可恢复单面搜索。

### 故障排查

在 `KSP.log` 中搜索 `[KADRadarLink]`，检查是否出现 `Configurable manual handoff ready`。内置转轴还应出现 `Bound` 绑定记录。双面搜索需分别检查 `Dual-face search ready` 和 `Dual-face display ready`。若转轴菜单里没有联动开关，请确认 ModuleManager 应用补丁后，旋转伺服器上同时存在 `ModuleRoboticRotationServo` 和 `ModuleCustomTurret`。
