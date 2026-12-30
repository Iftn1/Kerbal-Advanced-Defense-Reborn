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
3. Copy the entire `KerbalAdvancedDefenseReborn` folder into `GameData`.

VABOrganizer is optional. Breaking Ground is only needed for custom servo mounts.

## Notes

- See the [development plan / 开发计划](Plan.md) for release and testing status.
- Some missiles require a radar or targeting pod on the launch craft.
- Feedback and contributions are welcome!

## Localization

- English (en-us)
- 简体中文 (zh-cn)

## Current Arsenal

**172 parts**. Select a model to open its configuration file. Each part appears once, including nuclear variants. The total excludes ammunition definitions.

[Air defense (25)](#air-defense) · [Air-to-air missiles (32)](#air-to-air-missiles) · [Strike weapons (28)](#strike-weapons) · [Radars and optical sensors (27)](#radars-and-optical-sensors)

[Naval guns (45)](#naval-guns) · [Torpedoes and depth charges (9)](#torpedoes-and-depth-charges) · [Equipment and fireworks (6)](#equipment-and-fireworks)

### Air defense

| Category | Parts | Count |
| --- | --- | ---: |
| Ground-based SAMs | [9M33M3 Osa-AKM](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/9M33M3/KAD9M33M3.cfg) · [9M37M Strela-10](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/Strela10_9M37M/KAD9M37M.cfg) · [9M38M1 Buk](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/BUK_9M38M1/KAD9M38M1.cfg) · [S-125 Neva 5V24 (SA-3a)](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/S-125/KAD5V24.cfg) · [S-300PS 5V55R](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/S300PS_5V55R/KADS300PS5V55R.cfg) | 5 |
| Ground-based SAMs | [FIM-92K Stinger](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/FIM92K/KADFIM92K.cfg) · [Type 81 Tan-SAM](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/Type81_TanSAM/KADType81.cfg) · [IRIS-T SLM](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/IRIST_SLM/KADIRISTSLM.cfg) · [IRIS-T SLS](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/IRIST_SLS/KADIRIST_SLS.cfg) · [MIM-104E Patriot (PAC-2)](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/MIM104E_Patriot/KADMIM104E.cfg) | 5 |
| Rapier | [Rapier Mk 1](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/RapierMk1/KADRapierMk1.cfg) · [Rapier Mk 1E](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/RapierMk1E/KADRapierMk1E.cfg) · [Rapier Mk 2](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/RapierMk2/KADRapierMk2.cfg) | 3 |
| Naval SAMs | [M-1 Volna 4K90 (SA-N-1)](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/SA-N-1/KADSAN1.cfg) · [RIM-2C Terrier](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/RIM2C/KADRIM2C.cfg) · [RIM-2D Terrier (nuclear)](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/RIM2D/KADRIM2D.cfg) · [RIM-2E Terrier](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/RIM2E/KADRIM2E.cfg) | 4 |
| Naval SAMs | [RIM-8A Talos](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/RIM8A/KADRIM8A.cfg) · [RIM-8B Talos (nuclear)](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/RIM8B/KADRIM8B.cfg) · [RIM-24A Tartar](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/RIM24A/KADRIM24A.cfg) · [RIM-24B Tartar](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/RIM24B/KADRIM24B.cfg) · [RIM-24C Tartar](KerbalAdvancedDefenseReborn/Parts/SurfaceToAir/RIM24C/KADRIM24C.cfg) | 5 |
| Twin-arm launchers | [B-187 M-11 Shtorm](KerbalAdvancedDefenseReborn/Parts/Turrets/B-187/KADB-187.cfg) · [GML Mk 7 Talos](KerbalAdvancedDefenseReborn/Parts/Turrets/Mk7_Talos/KADMk7Talos.cfg) | 2 |
| Naval laser | [LY-1 Liaoyuan-1](KerbalAdvancedDefenseReborn/Parts/Laser/LY1/LY1.cfg) | 1 |

### Air-to-air missiles

| Category | Parts | Count |
| --- | --- | ---: |
| Infrared | [AIM-9B](KerbalAdvancedDefenseReborn/Parts/AirToAir/AIM9B/KADAIM9B.cfg) · [PL-5EII](KerbalAdvancedDefenseReborn/Parts/AirToAir/PL5EII/KADPL5EII.cfg) · [Red Top](KerbalAdvancedDefenseReborn/Parts/AirToAir/RedTop/KADRedTop.cfg) · [R-3S](KerbalAdvancedDefenseReborn/Parts/AirToAir/R-3S/KADR3S.cfg) · [R-60K](KerbalAdvancedDefenseReborn/Parts/AirToAir/R60K/KADR60K.cfg) · [R-60MK](KerbalAdvancedDefenseReborn/Parts/AirToAir/R60MK/KADR60MK.cfg) · [R-73](KerbalAdvancedDefenseReborn/Parts/AirToAir/R73/KADR73.cfg) | 7 |
| Infrared | [R-23T](KerbalAdvancedDefenseReborn/Parts/AirToAir/R23T/KADR23T.cfg) · [R-24T](KerbalAdvancedDefenseReborn/Parts/AirToAir/R24T/KADR24T.cfg) · [R-24TM](KerbalAdvancedDefenseReborn/Parts/AirToAir/R24TM/KADR24TM.cfg) · [R-40T](KerbalAdvancedDefenseReborn/Parts/AirToAir/R40T/KADR40T.cfg) · [R-40TD](KerbalAdvancedDefenseReborn/Parts/AirToAir/R40TD/KADR40TD.cfg) | 5 |
| AIM-7 Sparrow | [AIM-7A](KerbalAdvancedDefenseReborn/Parts/AirToAir/AIM7A/KADAIM7A.cfg) · [AIM-7B](KerbalAdvancedDefenseReborn/Parts/AirToAir/AIM7B/KADAIM7B.cfg) · [AIM-7C](KerbalAdvancedDefenseReborn/Parts/AirToAir/AIM7C/KADAIM7C.cfg) · [AIM-7D](KerbalAdvancedDefenseReborn/Parts/AirToAir/AIM7D/KADAIM7D.cfg) · [AIM-7E](KerbalAdvancedDefenseReborn/Parts/AirToAir/AIM7E/KADAIM7E.cfg) · [AIM-7E2](KerbalAdvancedDefenseReborn/Parts/AirToAir/AIM7E2/KADAIM7E2.cfg) · [AIM-7F](KerbalAdvancedDefenseReborn/Parts/AirToAir/AIM7F/KADAIM7F.cfg) · [AIM-7M](KerbalAdvancedDefenseReborn/Parts/AirToAir/AIM7M/KADAIM7M.cfg) | 8 |
| Radar-guided | [R-3R](KerbalAdvancedDefenseReborn/Parts/AirToAir/R-3R/KADR3R.cfg) · [R-23R](KerbalAdvancedDefenseReborn/Parts/AirToAir/R23R/KADR23R.cfg) · [R-24R](KerbalAdvancedDefenseReborn/Parts/AirToAir/R24R/KADR24R.cfg) · [R-24RM](KerbalAdvancedDefenseReborn/Parts/AirToAir/R24RM/KADR24RM.cfg) · [R-40R](KerbalAdvancedDefenseReborn/Parts/AirToAir/R40R/KADR40R.cfg) · [R-40RD](KerbalAdvancedDefenseReborn/Parts/AirToAir/R40RD/KADR40RD.cfg) | 6 |
| Radar-guided | [AIM-26A (nuclear)](KerbalAdvancedDefenseReborn/Parts/AirToAir/AIM26A/KADAIM26A.cfg) · [AIM-26B](KerbalAdvancedDefenseReborn/Parts/AirToAir/AIM26B/KADAIM26B.cfg) · [PL-15](KerbalAdvancedDefenseReborn/Parts/AirToAir/PL15/KADPL15.cfg) · [Super 530D](KerbalAdvancedDefenseReborn/Parts/AirToAir/Super530D/KADSuper530D.cfg) | 4 |
| Experimental | [PW-C Pye Wacket (conventional)](KerbalAdvancedDefenseReborn/Parts/AirToAir/PyeWacket/PW_C.cfg) · [PW-N Pye Wacket (nuclear)](KerbalAdvancedDefenseReborn/Parts/AirToAir/PyeWacket/PW_N.cfg) | 2 |

### Strike weapons

| Category | Parts | Count |
| --- | --- | ---: |
| Air-to-ground | [AGM-65G Maverick](KerbalAdvancedDefenseReborn/Parts/AirToGround/AGM65G_Maverick/KADAGM65G.cfg) · [AGM-179 JAGM-MR](KerbalAdvancedDefenseReborn/Parts/AirToGround/AGM179_JAGM/KADAGM179.cfg) · [Brimstone](KerbalAdvancedDefenseReborn/Parts/AirToGround/Brimstone/KADBrimstone.cfg) · [BA-11A Blue Arrow](KerbalAdvancedDefenseReborn/Parts/AirToGround/BA11A/KADBA11A.cfg) · [CM-502KG](KerbalAdvancedDefenseReborn/Parts/AirToGround/CM502KG/KADCM502KG.cfg) · [Spike LR II](KerbalAdvancedDefenseReborn/Parts/AirToGround/SpikeLR2/KADSpikeLR2.cfg) | 6 |
| Anti-radiation | [CM-102](KerbalAdvancedDefenseReborn/Parts/AntiRadiation/CM102/KADCM102.cfg) · [Kh-58U](KerbalAdvancedDefenseReborn/Parts/AntiRadiation/Kh58U/KADKh58U.cfg) | 2 |
| Anti-ship | [P-35 Sepal](KerbalAdvancedDefenseReborn/Parts/AntiShip/P35/KADP6Shaddock.cfg) · [3M44 Progress (nuclear)](KerbalAdvancedDefenseReborn/Parts/AntiShip/3M44/KAD3M44.cfg) · [YJ-8 (C-801)](KerbalAdvancedDefenseReborn/Parts/AntiShip/YJ8/KADYJ8.cfg) · [YJ-81 (C-801K)](KerbalAdvancedDefenseReborn/Parts/AntiShip/YJ81/KADYJ81.cfg) | 4 |
| Aircraft rockets | [HVAR](KerbalAdvancedDefenseReborn/Parts/Rockets/AB_HVAR/KAD_AB_HVAR_USN.cfg) · [Tiny Tim](KerbalAdvancedDefenseReborn/Parts/Rockets/TinyTim/KADTinyTim.cfg) | 2 |
| Guided bomb | [Fritz X](KerbalAdvancedDefenseReborn/Parts/Bombs/AB_FritzX/KAD_AB_FritzX_LW.cfg) | 1 |
| Unguided bombs | [AN-Mk 1 AP (1,600 lb)](KerbalAdvancedDefenseReborn/Parts/Bombs/AB_AN-Mk1/KAD_AB_AN-Mk1_USN.cfg) · [Type 99 No. 80 Mk 5](KerbalAdvancedDefenseReborn/Parts/Bombs/AB_Type99No80/KAD_AB_Type99No80_IJN.cfg) · [Tallboy (12,000 lb)](KerbalAdvancedDefenseReborn/Parts/Bombs/AB_Tallboy12klb/KAD_AB_Tallboy12klb_RAF.cfg) · [Aerial Flare Bomb](KerbalAdvancedDefenseReborn/Parts/Bombs/FlareBomb/KAD_FlareBomb.cfg) | 4 |
| Nuclear bombs | [B-28FI](KerbalAdvancedDefenseReborn/Parts/Bombs/B28FI/KADB28FI.cfg) · [B-53](KerbalAdvancedDefenseReborn/Parts/Bombs/B53/KADB53.cfg) · [B-61](KerbalAdvancedDefenseReborn/Parts/Bombs/B61/KADB61.cfg) · [Mk 41 (B-41)](KerbalAdvancedDefenseReborn/Parts/Bombs/MK41/KADMK41.cfg) · [Mk 8](KerbalAdvancedDefenseReborn/Parts/Bombs/MK8/KADMK8.cfg) · [RN-28](KerbalAdvancedDefenseReborn/Parts/Bombs/RN28/KADRN28.cfg) | 6 |
| Nuclear bombs | [AN602 Tsar Bomba (50 Mt)](KerbalAdvancedDefenseReborn/Parts/Bombs/TsarBomba/KADTsar.cfg) · [AN602 Tsar Bomba (100 Mt)](KerbalAdvancedDefenseReborn/Parts/Bombs/TsarBomba/KADTsar100.cfg) | 2 |
| Warhead | [W88 thermonuclear warhead](KerbalAdvancedDefenseReborn/Parts/Bombs/W88/KADW88.cfg) | 1 |

### Radars and optical sensors

| Category | Parts | Count |
| --- | --- | ---: |
| Ground search | [5N64S Big Bird](KerbalAdvancedDefenseReborn/Parts/Radar/5N64S/5N64S.cfg) · [9S18M3 Buk](KerbalAdvancedDefenseReborn/Parts/Radar/9S18M3/9S18M3.cfg) · [AN/TPS-59(V)3](KerbalAdvancedDefenseReborn/Parts/Radar/ANTPS59/ANTPS59.cfg) | 3 |
| Ground tracking | [5N63S Flap Lid B](KerbalAdvancedDefenseReborn/Parts/Radar/5N63S/5N63S.cfg) · [AN/MPQ-53 Patriot](KerbalAdvancedDefenseReborn/Parts/Radar/MPQ53/MPQ53.cfg) | 2 |
| Naval air search | [AN/SPS-49(V)](KerbalAdvancedDefenseReborn/Parts/Radar/ANSPS49/ANSPS49.cfg) · [Type 2 Mark 2 Model 1 Kai-2](KerbalAdvancedDefenseReborn/Parts/Radar/RA_21GoKai2/KAD_RA_21GoKai2_IJN.cfg) · [Type 281](KerbalAdvancedDefenseReborn/Parts/Radar/RA_Type281/KAD_RA_Type281_RN.cfg) | 3 |
| Naval surface search | [SG](KerbalAdvancedDefenseReborn/Parts/Radar/SG/SG_Radar.cfg) · [SO](KerbalAdvancedDefenseReborn/Parts/Radar/SO/SO_Radar.cfg) · [FuMO 61 Hohentwiel U](KerbalAdvancedDefenseReborn/Parts/Radar/RA_FuMO61/KAD_RA_FuMO61_KM.cfg) | 3 |
| Naval fire control | [AN/SPG-55](KerbalAdvancedDefenseReborn/Parts/Radar/ANSPG55/ANSPG55.cfg) · [Mark 25 Fire Control Radar](KerbalAdvancedDefenseReborn/Parts/Radar/Mk25FC_USN/Mk25FC_USN.cfg) · [NRF-1 Naval Range Finder](KerbalAdvancedDefenseReborn/Parts/Radar/RangeFinder/KAD_RangeFinder.cfg) | 3 |
| Airborne radar | [RP-21M](KerbalAdvancedDefenseReborn/Parts/Radar/RP21M_Sapfir21/RP21M_Sapfir21.cfg) · [RP-22SM](KerbalAdvancedDefenseReborn/Parts/Radar/RP22SM_Sapfir21/RP22SM_Sapfir21.cfg) · [RP-23D-III](KerbalAdvancedDefenseReborn/Parts/Radar/RP23D_III_Sapfir23/RP23D_III_Sapfir23.cfg) · [RP-23ML](KerbalAdvancedDefenseReborn/Parts/Radar/RP23ML_Sapfir23/RP23ML_Sapfir23.cfg) · [RP-23MLA-II](KerbalAdvancedDefenseReborn/Parts/Radar/RP23MLA_II_Sapfir23/RP23MLA_II_Sapfir23.cfg) | 5 |
| Airborne radar | [RP-25](KerbalAdvancedDefenseReborn/Parts/Radar/RP25_FoxFire/RP25_FoxFire.cfg) · [RP-25M](KerbalAdvancedDefenseReborn/Parts/Radar/RP25M_HighLark/RP25M_HighLark.cfg) · [RP-31](KerbalAdvancedDefenseReborn/Parts/Radar/RP31_FlashDance/RP31_FlashDance.cfg) · [RP-31M](KerbalAdvancedDefenseReborn/Parts/Radar/RP31M_FlashDance/RP31M_FlashDance.cfg) | 4 |
| Infrared search and track (IRST) | [8TK/8TP](KerbalAdvancedDefenseReborn/Parts/IRST/8TK/8TK.cfg) · [TP-23](KerbalAdvancedDefenseReborn/Parts/IRST/TP23/TP23.cfg) · [TP-26](KerbalAdvancedDefenseReborn/Parts/IRST/TP26/TP26.cfg) · [TP-26Sh-1](KerbalAdvancedDefenseReborn/Parts/IRST/TP26Sh1/TP26Sh1.cfg) | 4 |

### Naval guns

| Category | Parts | Count |
| --- | --- | ---: |
| Battleship | [16"/50 Mk 7](KerbalAdvancedDefenseReborn/Parts/Guns/BB_406x3Mk7/KAD_BB_406x3Mk7_USN.cfg) · [BL 16"/45 Mk I](KerbalAdvancedDefenseReborn/Parts/Guns/BB_BL16MkIx3/KAD_BB_BL16MkIx3_RN.cfg) · [BL 15"/42 Mk I](KerbalAdvancedDefenseReborn/Parts/Guns/BB_BL15Mk1x2/KAD_BB_BL15Mk1x2_RN.cfg) · [BL 14"/45 Mk VII](KerbalAdvancedDefenseReborn/Parts/Guns/BB_BL14Mk7x4/KAD_BB_BL14Mk7x4_RN.cfg) · [Vickers 14"/45 twin](KerbalAdvancedDefenseReborn/Parts/Guns/BB_356x2/KAD_BB_356x2_IJN.cfg) | 5 |
| Battleship | [46 cm/45 Type 94](KerbalAdvancedDefenseReborn/Parts/Guns/BB_460x3/KAD_BB_460x3_IJN.cfg) · [41 cm/45 3rd Year Type](KerbalAdvancedDefenseReborn/Parts/Guns/BB_410x2/KAD_BB_410x2_IJN.cfg) · [38 cm SK C/34](KerbalAdvancedDefenseReborn/Parts/Guns/BB_380x2/KAD_BB_380x2_KM.cfg) · [381 mm/50 Ansaldo 1934](KerbalAdvancedDefenseReborn/Parts/Guns/BB_381x3/KAD_BB_381x3_RM.cfg) · [380 mm/45 Mle 1935](KerbalAdvancedDefenseReborn/Parts/Guns/BB_380M1935x4/KAD_BB_380M1935x4_FNFL.cfg) | 5 |
| Battlecruiser and large cruiser | [28 cm SK C/28](KerbalAdvancedDefenseReborn/Parts/Guns/BC_283x3/KAD_BC_283x3_KM.cfg) · [12"/50 Mk 8](KerbalAdvancedDefenseReborn/Parts/Guns/CB_12inx3Mk8/KAD_CB_12inx3Mk8_USN.cfg) | 2 |
| Heavy cruiser | [8"/55 Mk 16](KerbalAdvancedDefenseReborn/Parts/Guns/CA_203x3Mk16/KAD_CA_203x3Mk16_USN.cfg) · [20.3 cm/50 3rd Year Type No. 3](KerbalAdvancedDefenseReborn/Parts/Guns/CA_203x2_IJN/KAD_CA_203x2_IJN.cfg) · [20.3 cm SK C/34](KerbalAdvancedDefenseReborn/Parts/Guns/CA_203x2_KM/KAD_CA_203x2_KM.cfg) · [180 mm/57 B-1-P](KerbalAdvancedDefenseReborn/Parts/Guns/CA_180B-1-P/KAD_CA_180B-1-P_SN.cfg) | 4 |
| Light cruiser | [6"/47 Mk 16](KerbalAdvancedDefenseReborn/Parts/Guns/CL_152x3Mk16/KAD_CL_152x3Mk16_USN.cfg) · [15.5 cm/60 3rd Year Type](KerbalAdvancedDefenseReborn/Parts/Guns/CL_155x3/KAD_CL_155x3_IJN.cfg) · [14 cm/50 3rd Year Type](KerbalAdvancedDefenseReborn/Parts/Guns/CL_140x2/KAD_CL_140x2_IJN.cfg) · [BL 6"/50 Mk XXI](KerbalAdvancedDefenseReborn/Parts/Guns/CL_BL6inMk21x2/KAD_CL_BL6inMk21x2_ROCN.cfg) · [Kiangnan 152 mm](KerbalAdvancedDefenseReborn/Parts/Guns/CL_KN152/KAD_CL_KN152_ROCN.cfg) | 5 |
| Destroyer | [5"/38 Mk 12 (Mk 30 single)](KerbalAdvancedDefenseReborn/Parts/Guns/DD_127/KAD_DD_127_USN.cfg) · [5"/38 Mk 12 (Mk 28 Mod 0 twin)](KerbalAdvancedDefenseReborn/Parts/Guns/DD_127x2_USN/KAD_DD_127x2_USN.cfg) · [12.7 cm/50 3rd Year Type Model C](KerbalAdvancedDefenseReborn/Parts/Guns/DD_127x2_IJN/KAD_DD_127x2_IJN.cfg) | 3 |
| Destroyer | [130 mm B-2LM](KerbalAdvancedDefenseReborn/Parts/Guns/DD_130B-2LM/KAD_DD_130B-2LM_SN.cfg) · [138 mm Mle 1929](KerbalAdvancedDefenseReborn/Parts/Guns/DD_138M1929x2/KAD_DD_138M1929x2_FNFL.cfg) · [QF 4.5"/45 Mk IV](KerbalAdvancedDefenseReborn/Parts/Guns/DD_QF45/KAD_DD_QF45_RN.cfg) | 3 |
| Coastal defense | [14"/50 M1909 (Fort Drum)](KerbalAdvancedDefenseReborn/Parts/Guns/FD_356FortDrum/KAD_FD_356FortDrum_USA.cfg) · [10.5 cm SK L/40 (Mitsubishi)](KerbalAdvancedDefenseReborn/Parts/Guns/CD_105SKL40/KAD_CD_105SKL40_CN.cfg) | 2 |
| Dual-purpose and AA | [10 cm/65 Type 98](KerbalAdvancedDefenseReborn/Parts/Guns/AA_DD_100x2/KAD_AA_DD_100x2_IJN.cfg) · [10.5 cm SK C/33](KerbalAdvancedDefenseReborn/Parts/Guns/AA_SC_105SKC33/KAD_AA_SC_105SKC33_KM.cfg) · [3"/50 Mk 21](KerbalAdvancedDefenseReborn/Parts/Guns/AA_SC_3inchMark21/KAD_AA_SC_3inchMark21_USN.cfg) · [90 mm/50 Ansaldo 1938](KerbalAdvancedDefenseReborn/Parts/Guns/AA_SC_90A1938/KAD_AA_SC_90A1938_RM.cfg) | 4 |
| Light AA | [M2HB Browning twin](KerbalAdvancedDefenseReborn/Parts/Guns/AA_MG_50M2HBx2/KAD_AA_MG_50M2HBx2_USN.cfg) · [12.7 mm DShK 1938](KerbalAdvancedDefenseReborn/Parts/Guns/AA_MG_DShK1938/KAD_AA_MG_DShK1938_SN.cfg) · [2 cm Flakvierling 38](KerbalAdvancedDefenseReborn/Parts/Guns/AA_MG_20FlaK38x4/KAD_AA_MG_20FlaK38x4_KM.cfg) · [Oerlikon 20 mm Mk 20 twin](KerbalAdvancedDefenseReborn/Parts/Guns/AA_MG_20Oerlikonx2/KAD_AA_MG_20Oerlikonx2_USN.cfg) · [Type 96 25 mm triple](KerbalAdvancedDefenseReborn/Parts/Guns/AA_MG_25Type96x3/KAD_AA_MG_25Type96x3_IJN.cfg) | 5 |
| Light AA | [Breda 37/54 Model 1939](KerbalAdvancedDefenseReborn/Parts/Guns/AA_MG_37Breda/KAD_AA_MG_37Breda_RM.cfg) · [3.7 cm SK C/30 twin](KerbalAdvancedDefenseReborn/Parts/Guns/AA_MG_37SKC30/KAD_AA_MG_37SKC30_KM.cfg) · [37 mm/67 66-K](KerbalAdvancedDefenseReborn/Parts/Guns/AA_MG_66K/KAD_AA_MG_66K_SN.cfg) · [QF 2-pounder Pom-pom Mk VIA](KerbalAdvancedDefenseReborn/Parts/Guns/AA_MG_QF2pdrx8/KAD_AA_MG_QF2pdrx8_RN.cfg) | 4 |
| Bofors 40 mm | [40 mm L/60 QF Mk I twin](KerbalAdvancedDefenseReborn/Parts/Guns/AA_MG_40Boforsx2/KAD_AA_MG_40Boforsx2_RN.cfg) · [40 mm L/60 Mk 4 quad](KerbalAdvancedDefenseReborn/Parts/Guns/AA_MG_40Boforsx4/KAD_AA_MG_40Boforsx4_USN.cfg) | 2 |
| Experimental | [Haiyang Shan Railgun](KerbalAdvancedDefenseReborn/Parts/Guns/HaiyangShan_EMRG/HaiyangShan_EMRG.cfg) | 1 |

The 16"/50 Mk 7 supports the [W23 nuclear shell](KerbalAdvancedDefenseReborn/BulletDefs/KAD_Naval.cfg). The railgun fires [HYS-936 APHE](KerbalAdvancedDefenseReborn/BulletDefs/KAD_HaiyangShan.cfg) and uses `203Shells`.

### Torpedoes and depth charges

| Category | Parts | Count |
| --- | --- | ---: |
| Ship-launched torpedoes | [Type 93 Long Lance](KerbalAdvancedDefenseReborn/Parts/Torpedo/TO_Type93/KAD_TO_Type93_IJN.cfg) · [Mark 15](KerbalAdvancedDefenseReborn/Parts/Torpedo/MK15/Mark15_USN.cfg) | 2 |
| Aerial torpedoes | [Type 91 Mod 2 Thunder Fish](KerbalAdvancedDefenseReborn/Parts/Torpedo/TO_AT_Type91/KAD_TO_AT_Type91_IJN.cfg) · [18" Mark XII](KerbalAdvancedDefenseReborn/Parts/Torpedo/TO_AT_MarkXII/KAD_TO_AT_MarkXII_RN.cfg) | 2 |
| Torpedo tubes | [Mark 14 quintuple mount](KerbalAdvancedDefenseReborn/Parts/Torpedo/Mk14x5/Mk14x5.cfg) · [610 mm quadruple mount](KerbalAdvancedDefenseReborn/Parts/Torpedo/TP_610x4/KAD_TP_610x4_IJN.cfg) | 2 |
| Depth charges | [Mark 9 Mod 2](KerbalAdvancedDefenseReborn/Parts/DepthCharges/DC_Mark9/KAD_DC_Mark9_USN.cfg) · [Type 3](KerbalAdvancedDefenseReborn/Parts/DepthCharges/DC_Type3/KAD_DC_Type3_IJN.cfg) · [Depth Charge Rack](KerbalAdvancedDefenseReborn/Parts/DepthCharges/DepthChargeRack/KAD_DepthChargeRack.cfg) | 3 |

### Equipment and fireworks

| Category | Parts | Count |
| --- | --- | ---: |
| Ammunition storage | [ETM-1 Universal Naval Magazine](KerbalAdvancedDefenseReborn/Parts/Guns/ShipMagazine/KAD_ShipMagazine.cfg) · [1-01A Universal Ammunition Box](KerbalAdvancedDefenseReborn/Parts/Guns/univAmmoBox/KAD_univAmmoBox.cfg) | 2 |
| Personal equipment | [Sten Mk II submachine gun](KerbalAdvancedDefenseReborn/Parts/Guns/FPS_StenSMG/KAD_FPS_StenSMG_BA.cfg) · [9×19 mm Parabellum ammunition backpack](KerbalAdvancedDefenseReborn/Parts/Guns/FPS_9mmAmmoPack/KAD_FPS_9mmAmmoPack.cfg) | 2 |
| Accessories | [Fixed Flag Pole](KerbalAdvancedDefenseReborn/Parts/VehicleBody/Flag/KAD_Flag.cfg) | 1 |
| Fireworks | [SkyBloom-16 (16 Festival Star shots)](KerbalAdvancedDefenseReborn/Parts/Guns/SkyBloom16/SkyBloom.cfg) | 1 |
