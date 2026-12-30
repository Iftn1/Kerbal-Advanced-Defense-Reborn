<p align="center">
  <img src="https://raw.githubusercontent.com/Iftn1/Kerbal-Advanced-Defense-Reborn/refs/heads/dev/KerbalAdvancedDefenseReborn/Flags/KADRflag.png" width="300" alt="项目Logo" />
</p>

<p align="center">
  <!-- Discord -->
  <a href="https://discord.gg/hDZxW3uEK8">
    <img src="https://img.shields.io/discord/1548356014968016967?logo=discord&logoColor=white&label=Discord&color=5865F2&style=flat-square" alt="KADR">
  </a>
  
  <!-- CKAN Downloads (已改为 HTML img 语法) -->
  <a href="https://github.com/KSP-CKAN/CKAN-meta"> 
    <img src="https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fraw.githubusercontent.com%2FKSP-CKAN%2FCKAN-meta%2Fmaster%2Fdownload_counts.json&query=$.KerbalAdvancedDefenseReborn&label=CKAN%20Downloads&color=brightgreen&style=flat-square" alt="CKAN Downloads">
  </a>

  <!-- License -->
  <a href="LICENSE">
    <img src="https://img.shields.io/github/license/Iftn1/Kerbal-Advanced-Defense-Reborn?style=flat-square&color=blue" alt="License">
  </a>

  <!-- Stars -->
  <a href="https://github.com/Iftn1/Kerbal-Advanced-Defense-Reborn/stargazers">
    <img src="https://img.shields.io/github/stars/Iftn1/Kerbal-Advanced-Defense-Reborn?style=flat-square&color=yellow" alt="Stars">
  </a>

  <!-- Last Commit -->
  <a href="https://github.com/Iftn1/Kerbal-Advanced-Defense-Reborn/commits/dev">
    <img src="https://img.shields.io/github/last-commit/Iftn1/Kerbal-Advanced-Defense-Reborn/dev?style=flat-square&color=green" alt="Last Commit on dev">
  </a>

  <!-- Commits since latest -->
  <a href="https://github.com/Iftn1/Kerbal-Advanced-Defense-Reborn/commits/dev">
    <img src="https://img.shields.io/github/commits-since/Iftn1/Kerbal-Advanced-Defense-Reborn/latest/dev?style=flat-square&color=blue" alt="Commits since latest release on dev">
  </a>
</p>

# Kerbal Advanced Defense Reborn (KADR)

KADR adds historical and experimental weapons, radars and naval equipment to Kerbal Space Program with BDArmory Plus.

| |
| :---: |
| ![cntr-img](https://github.com/user-attachments/assets/57363a89-b287-4184-b8a4-7927cc1f8447) |

| | |
| :---: | :---: |
| ![lft-img](https://github.com/user-attachments/assets/19534860-622e-4c02-be37-7ebddb4650aa) | ![rgt-img](https://github.com/user-attachments/assets/d698f3de-7721-465a-b54d-7345a0f6e633) |

## Installation

1. Download a [release](https://github.com/Iftn1/Kerbal-Advanced-Defense-Reborn/releases) or use the `dev` branch to try the features below.
2. Install [BDArmory Plus](https://github.com/BrettRyland/BDArmory), ModuleManager and Harmony for KSP. Both KADR plugins use Harmony.
3. Copy the entire `KerbalAdvancedDefenseReborn` folder into `GameData`. Keep the DLLs in `Patches` and the language files in `Localization` together with the parts.

VABOrganizer is optional. Breaking Ground is only needed for custom servo mounts.

## What's new on `dev` since V0.7.0

### RadarLink

Pair a **5N64S Big Bird** search radar with a **5N63S Flap Lid B** tracking radar. The 5N64S scans in two opposite directions at once. Its antenna turns once every 12 seconds, so each bearing is swept every 6 seconds. The circular radar display shows both sweeps.

1. Enable both radars and click a contact on the BDA+ display.
2. BDA+ tries to lock first. If the contact is outside the tracking radar's sector, RadarLink can turn an idle mount toward it and retry. Click the same contact again to cancel acquisition.
3. The mount follows a single locked target. With several locks it holds its heading until only one remains.

You can also use the **9S18M3** or **AN/TPS-59(V)3** for search and the **AN/MPQ-53** for tracking. To use contacts from another vessel, equip the receiving vessel with a BDA+ radar data receiver and establish the link in BDA+ first. RadarLink turns the local mount.

For a custom mount, put a directional radar on a Breaking Ground rotation servo and enable **Radar Link** on the servo. An optional motorized hinge between them controls pitch. Leave the turret ID at zero and unlock both motors.

[Watch the radar demonstration](gallery/Demonstration%20of%20Radar%20Linkage%20Functionality.gif) · [Mount setup and configuration](Code/RadarLink/README.md)

### GML Mk 7 and BA-11A

The [GML Mk 7](KerbalAdvancedDefenseReborn/Parts/Turrets/Mk7_Talos) carries two Talos missiles. Snap the top node of a RIM-8A or RIM-8B to the underside of each arm. Both arms turn and elevate together.

The rebuilt [BA-11A Blue Arrow](KerbalAdvancedDefenseReborn/Parts/AirToGround/BA11A) has a blue band, a glossy optical dome and markings on both sides. Its attachment node and flight settings are unchanged.

### Haiyang Shan Railgun

Select **HYS-936** in the BDA+ weapon manager to fire blue-white tracer rounds. This experimental turret uses fictional performance settings. It carries 24 rounds, but its 3,000 EC battery powers only six shots at 500 EC each. Add a generator or extra batteries for sustained fire.

### Special rounds

- Compatible naval guns can fire smoke, illumination and countermeasure rounds. The ammunition selector shows localized shell names. See the [example configuration](Code/SpecialRounds/Example.cfg.txt) for the available effects.

### SkyBloom-16 fireworks

Mount the [SkyBloom-16](KerbalAdvancedDefenseReborn/Parts/Guns/SkyBloom16) with its tubes pointing up. Select **SkyBloom-16** in the BDA+ weapon manager and hold fire to launch all 16 shots. Each burst picks one of ten shapes at random. See [Special Rounds](Code/SpecialRounds/README.md) to choose a fixed shape or color.

## Notes

- The inventory below follows `dev`. See the [development plan / 开发计划](Plan.md) for release and testing status.
- Some missiles require a radar or targeting pod on the launch craft.
- Feedback and contributions are welcome!

## Localization

- English (en-us)
- 简体中文 (zh-cn)

## Current Arsenal

### Surface-to-Air

| 9M33M3 Osa | 9M37M Strela-10 | 9M38M1 Buk | Type 81 Tan-SAM | FIM-92K Stinger | IRIS-T SLM | IRIS-T SLS | Rapier Mk1 |
|---|---|---|---|---|---|---|---|
| Rapier Mk1E | Rapier Mk2 | MIM-104E Patriot (PAC-2) | S-300PS 5V55R | RIM-2C Terrier | RIM-2D Terrier | RIM-2E Terrier | RIM-8A Talos |
| RIM-8B Talos | RIM-24A Tartar | RIM-24B Tartar | RIM-24C Tartar |  |  |  |  |

### Anti-Ship

| Category | Weapons |
| --- | --- |
| Anti-ship | P-35, 3M44 Progress, YJ-8 (C-801), YJ-81K (C-801K) |

### Air-to-Ground

| Category | Weapons |
| --- | --- |
| Anti-Radiation | CM-102, Kh-58U |
| AGM | AGM-65G Maverick, AGM-179 JAGM-MR, Brimstone, BA-11A Blue Arrow, CM-502KG, Spike LR II |
| Guided Bomb | Fritz X |
| Unguided Bomb | AN-Mk 1 AP, Type 99 No.80 Mk 5, Tallboy 12,000 lb, Aerial Flare Bomb |
| Rocket | HVAR, Tiny Tim |

### Air-to-Air

| Category | Weapons |
| --- | --- |
| IR (Fox 2) | PL-5EII, Red Top, R-3S, R-73, R-60MK, R-60K, R-23T, R-24T, R-24TM, R-40T, R-40TD, AIM-9B |
| SARH (Fox 1) | AIM-7A, AIM-7C, AIM-7D, AIM-7E, AIM-7E2, AIM-7F, AIM-7M, R-3R, R-23R, R-24R, R-24RM, R-40R, R-40RD, AIM-26B, Super 530D |
| ARH (Fox 3) | PL-15, AIM-7B |
| Experimental | PW-C Pye Wacket (conventional), PW-N Pye Wacket (nuclear) |

### Lasers

- LY-1 Liaoyuan-1 naval laser

### Wunderwaffe

| Category | Weapons |
| --- | --- |
| Nuclear Bomb | B-28FI, B-61, MK-8, B-41 (Mk 41), RN-28, B-53, Tsar Bomba (50Mt), Tsar Bomba (100Mt) |
| Nuclear Warhead | W88 |
| Nuclear Missile | AIM-26A, RIM-8B, 3M44, RIM-2D, PW-N Pye Wacket |
| Nuclear Shell | 16"/50 Mk 7 — W23 |

### Radars and Rangefinders

| Role | Equipment |
| --- | --- |
| Ground search | 5N64S Big Bird, 9S18M3 Buk, AN/TPS-59(V)3 |
| Ground tracking and guidance | 5N63S Flap Lid B, AN/MPQ-53 |
| Airborne | RP-21M, RP-22SM, RP-23D-III, RP-23ML, RP-23MLA-II, RP-25, RP-25M, RP-31, RP-31M |
| Naval search | Type 2 Mark 2 Model 1 Kai-2, FuMO 61 Hohentwiel U, Type 281 |
| Naval fire control and ranging | Mark 25 Fire Control Radar, NRF-1 Naval Range Finder |

### IRST

| 8TK/8TP | TP-26Sh-1 | TP-26 | TP-23 |  |  |  |  |
|---|---|---|---|---|---|---|---|

### Missile Launchers

| B-187 M-11 Shtorm | GML Mk 7 Talos |  |  |  |  |  |  |
|---|---|---|---|---|---|---|---|

### Fireworks

| Launcher | Ammunition | Capacity |
| --- | --- | --- |
| SkyBloom-16 | Festival Star | 16 shots |

### Naval Guns — Experimental

| Mount | Ammunition | Resource |
| --- | --- | --- |
| [Haiyang Shan Railgun](KerbalAdvancedDefenseReborn/Parts/Guns/HaiyangShan_EMRG) | [HYS-936 APHE](KerbalAdvancedDefenseReborn/BulletDefs/KAD_HaiyangShan.cfg) | `203Shells` |

### Naval Guns — Battleship (BB)

| 16"/50 Mk 7 | 16"/45 BL Mk I | 15"/42 BL Mk I | 14"/45 Mk VII | 14"/45 Vickers Twin | 46cm/45 Type 94 | 41cm/45 3rd Year Type | 38cm SK C/34 |
|---|---|---|---|---|---|---|---|
| 381mm/50 Ansaldo 1934 | 380mm/45 Mle 1935 |  |  |  |  |  |  |

### Naval Guns — Battlecruiser / Large Cruiser / Coastal

| 12"/50 Mk 8 | 28cm SK C/28 | 14"/50 M1909 (Fort Drum) | 10.5cm SK L/40 (Mitsubishi) |  |  |  |  |
|---|---|---|---|---|---|---|---|

### Naval Guns — Heavy Cruiser (CA)

| 8"/55 Mk 16 | 20.3cm/50 3rd Year Type No.3 | 20.3cm SK C/34 | 180mm/57 B-1-P |  |  |  |  |
|---|---|---|---|---|---|---|---|

### Naval Guns — Light Cruiser (CL)

| 6"/47 Mk 16 | 15.5cm/60 3rd Year Type | 14cm/50 3rd Year Type | BL 6"/50 Mk XXI | Kiangnan 152mm |  |  |  |
|---|---|---|---|---|---|---|---|

### Naval Guns — Destroyer (DD)

| 5"/38 Mk 12 (Mark 28 Mod 0 twin) | 5"/38 Mk 12 (Mark 30 single) | 12.7cm/50 3rd Year Type | 130mm B-2LM | 138mm Mle 1929 | QF 4.5"/45 Mk IV |  |  |
|---|---|---|---|---|---|---|---|

### Naval Guns — Dual-Purpose / Anti-Aircraft

| 10cm/65 Type 98 | 10.5cm SK C/33 | 3"/50 Mark 21 | 90mm/50 Ansaldo 1938 |  |  |  |  |
|---|---|---|---|---|---|---|---|

### Naval Guns — Anti-Aircraft Machine Guns

| 2cm Flakvierling 38 | Oerlikon 20mm Mk 20 Twin | Type 96 25mm Triple | Breda 37/54 Model 1939 | 3.7cm SK C/30 Twin | QF 2-pounder Pom-pom Mk VIA | Bofors 40mm L/60 (QF Mk I) | Bofors 40mm L/60 (Mark 4 Quad) |
|---|---|---|---|---|---|---|---|
| M2HB Browning Twin | 37mm/67 66-K | 12.7mm DShK 1938 |  |  |  |  |  |

### Torpedoes

| Type 93 Long Lance | Type 91 Mod 2 | Mark 15 | Mark XII (aerial) | Mark 14 quintuple tubes | 610mm quadruple tubes |  |  |
|---|---|---|---|---|---|---|---|

### Depth Charges

| Depth Charge Mark 9 Mod 2 | Type 3 Depth Charge | Depth Charge Rack |  |  |  |  |  |
|---|---|---|---|---|---|---|---|

### Naval Auxiliary

| ETM-1 Universal Naval Magazine | 1-01A Universal Ammunition Box | 9x19mm Parabellum Ammunition Backpack | Sten Mk. II Submachine Gun | Fixed Flag Pole |  |  |  |
|---|---|---|---|---|---|---|---|
