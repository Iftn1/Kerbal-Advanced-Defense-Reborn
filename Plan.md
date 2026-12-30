# Plan

The square shows where a part or feature is available. The circle tracks its development status. This comparison uses the [V0.7.0 tag](https://github.com/Iftn1/Kerbal-Advanced-Defense-Reborn/tree/V0.7.0) as the release baseline.

| Availability | Development status |
| --- | --- |
| 🟩 Included in V0.7.0 | 🟢 Complete, feedback welcome |
| 🟦 Added on `dev` since V0.7.0 | 🟡 In progress or awaiting testing |
| 🟥 Outside both builds | 🔵 Planned |
| | 🔴 Blocked or needs a rework |
| | ⚪ Unknown or untested |

## Plugin testing

- 🟦 [RadarLink](Code/RadarLink/README.md) — 🟡 Check manual acquisition and single-target following on the AN/MPQ-53 and 5N63S with local and linked contacts.
- 🟦 Naval RadarLink — 🟡 Select an AN/SPS-49(V) contact outside the AN/SPG-55 sector and verify that the director turns, locks and follows the target.
- 🟦 Breaking Ground mounts — 🟡 Test the Radar Link switch on a rotation servo, with and without a pitch hinge.
- 🟦 Dual-face search — 🟡 Verify that the 5N64S shows two opposite sweeps and that a single-face radar on the same vessel keeps one sweep.
- 🟦 [Special rounds](Code/SpecialRounds/Example.cfg.txt) — 🟡 Check smoke, illumination and countermeasures on compatible naval guns and verify English and Chinese shell names.
- 🟦 [SkyBloom-16](KerbalAdvancedDefenseReborn/Parts/Guns/SkyBloom16) — 🟡 Disable infinite ammo and hold fire. Check that all 16 tubes fire in sequence and stop when empty. Verify the ten [firework shapes](Code/SpecialRounds/README.md) in flight.

## Surface-to-Air

- 🟩9M33M3 Osa          -🟢Completed, feedback needed
- 🟩FIM-92K Stinger     -🟢Completed, feedback needed
- 🟩IRIS-T SLM          -🟢Completed, feedback needed
- 🟩IRIS-T SLS          -🟢Completed, feedback needed
- 🟩MIM-104E Patriot    -🟢Completed, feedback needed
- 🟩S-300PS 5V55R       -🟢Completed, feedback needed
- 🟩Rapier Mk1          -🟢Completed, feedback needed
- 🟩Rapier Mk1E         -🟢Completed, feedback needed
- 🟩Rapier Mk2          -🟢Completed, feedback needed
- 🟩Type 81 Tan-SAM     -🟢Completed, feedback needed
- 🟩9M38M1 Buk          -🟢Completed, feedback needed
- 🟩9M37M Strela-10     -🟢Completed, feedback needed
- 🟦M-1 Volna 4K90 (V-600, SA-N-1) -🟡Naval variant with blue-grey paint. Flight testing pending.
- 🟦S-125 Neva 5V24 (V-600P, SA-3a) -🟡Land variant with olive paint. Flight testing pending.
- 🟩RIM-2C Terrier      -🟢Completed, feedback needed
- 🟩RIM-2D Terrier      -🟢Completed, feedback needed
- 🟩RIM-2E Terrier      -🟢Completed, feedback needed
- 🟩RIM-8A Talos        -🟢Completed, need more test
- 🟩RIM-8B Talos        -🟢Completed, need more test
- 🟩RIM-24A Tartar      -🟢Completed, feedback needed
- 🟩RIM-24B Tartar      -🟢Completed, feedback needed
- 🟩RIM-24C Tartar      -🟢Completed, feedback needed
- 🟥FB-10A              -🔵
- 🟥S-75/SA-2           -🔵
- 🟥S-25/SA-1           -🔵
- 🟥CIM-10 Bomarc       -🔵
- 🟥MIM-23 Hawk         -🔵
- 🟥2K12 Kub/SA-6       -🔵
- 🟥9M330 Tor/SA-15     -🔵

## Surface-to-Surface | Anti-tank

- 🟥Type 302 ATGM       -🔴Model reset, data reset
- 🟥9K79_Tochka         -🔴Model reset, data reset
- 🟥RW61_380mm          -🔴Model reset, data reset
- 🟥9K72/SS-1           -🔵

## Anti-Ship | Cruise Missile

- 🟥AGM-84D             -🟡Model reset complete, data reset complete, currently testing.
- 🟩SS-N-3|P-35         -🟢Completed, feedback needed
- 🟩3M44 Progress       -🟢Completed, feedback needed
- 🟥YJ-83K              -🔴Model reset, data reset.
- 🟥SeaEagle            -🔴Model reset, data reset.
- 🟥SS-N-2              -🔵
- 🟥BGM-109 Tomahawk    -🔵
- 🟥P-500/SS-N-12       -🔵
- 🟥P-700/SS-N-19       -🔵
- 🟥AGM-119 Penguin     -🔵
- 🟩YJ-8                -🟢Completed, feedback needed
- 🟩YJ-81K              -🟢Completed, feedback needed

## Anti-Radiation

- 🟩CM-102              -🟢Completed, feedback needed
- 🟩Kh-58U              -🟢Completed, feedback needed
- 🟥Kh-25MPU            -🔵
- 🟥Kh-25MP             -🔵
- 🟥Kh-27PS             -🔵
- 🟥AIM-9C|AGM-122A     -🟡

## Air-to-Ground


- 🟦AGM-65G Maverick     -🟡Flight testing
- 🟦AGM-179 JAGM-MR      -🟡Flight testing
- 🟦 [BA-11A Blue Arrow](KerbalAdvancedDefenseReborn/Parts/AirToGround/BA11A) — 🟡 Check the rebuilt model on an existing craft. Inspect the dome, markings and exhaust alignment in flight.
- 🟦Brimstone            -🟡Flight testing
- 🟦CM-502KG             -🟡Flight testing
- 🟦Spike LR II          -🟡Flight testing

## Air-to-Air

- 🟦PW-C Pye Wacket (conventional) -🟡Flight testing
- 🟦PW-N Pye Wacket (nuclear) -🟡Flight testing

- 🟩PL-5EII             -🟢Completed, feedback needed
- 🟩Super 530D          -🟢Completed, feedback needed
- 🟩Red Top             -🟢Completed, feedback needed
- 🟩PL-15               -🟢Completed, feedback needed

- 🟩AIM-7A              -🟢Completed, feedback needed
- 🟩AIM-7B              -🟢Completed, feedback needed
- 🟩AIM-7C              -🟢Completed, feedback needed
- 🟩AIM-7D              -🟢Completed, feedback needed
- 🟩AIM-7E              -🟢Completed, feedback needed
- 🟩AIM-7E2             -🟢Completed, feedback needed
- 🟩AIM-7F              -🟢Completed, feedback needed
- 🟩AIM-7M              -🟢Completed, feedback needed

- 🟩AIM-9B              -🟢Completed, feedback needed
- 🟥AIM-9C              -🟡
- 🟥AIM-9D              -🟡
- 🟥AIM-9E              -🟡
- 🟥AIM-9B FGW.2        -🟡
- 🟥AIM-9G              -🟡
- 🟥AIM-9H              -🟡
- 🟥AIM-9J              -🟡
- 🟥AIM-9P              -🟡
- 🟥AIM-9P-3            -🟡
- 🟥AIM-9L              -🟡
- 🟥AIM-9M              -🟡
- 🟥AIM-9X              -🟡

- 🟩AIM-26A             -🟢Completed, feedback needed
- 🟩AIM-26B             -🟢Completed, feedback needed

- 🟥R-77                -🟡
- 🟥R-77-1              -🟡
- 🟥R-77M               -🟡
- 🟥R-77-PD             -🟡

- 🟥R-73                -🔴Model reset, data reset.
- 🟥R-74                -🔵

- 🟩R60MK               -🟢Completed, feedback needed
- 🟩R60K                -🟢Completed, feedback needed
- 🟩R-40R               -🟢Completed, feedback needed
- 🟩R-40T               -🟢Completed, feedback needed
- 🟩R40RD               -🟢Completed, feedback needed
- 🟩R40TD               -🟢Completed, feedback needed

- 🟥R-37                -🔵
- 🟥R-37M               -🔵

- 🟥R-33                -🔵
- 🟥R-33S               -🔵

- 🟥R-27R               -🟡
- 🟥R-27T               -🟡
- 🟥R-27P               -🟡
- 🟥R-27A               -🟡
- 🟥R-27ER              -🟡
- 🟥R-27ET              -🟡
- 🟥R-27EP              -🟡
- 🟥R-27EA              -🟡

- 🟩R-23R               -🟢Completed, feedback needed
- 🟩R-23T               -🟢Completed, feedback needed
- 🟩R-24R               -🟢Completed, feedback needed
- 🟩R-24RM              -🟢Completed, feedback needed
- 🟩R-24T               -🟢Completed, feedback needed
- 🟩R-24TM              -🟢Completed, feedback needed

- 🟥RS-1U               -🔵
- 🟥RS-2US              -🔵
- 🟥R-55                -🔵

- 🟥R-8MR               -🔵
- 🟥R-8MT               -🔵
- 🟥R-98MR              -🔵
- 🟥R-98MT              -🔵

- 🟥R-4R                -🔵
- 🟥R-4T                -🔵
- 🟥R-4MR               -🔵
- 🟥R-4MT               -🔵

- 🟩R-3R                -🟢Completed, feedback needed
- 🟩R-3S                -🟢Completed, feedback needed
- 🟥R-13M1              -🔵
- 🟥R-13M               -🔵

- 🟥AAM-3               -🔵
- 🟥AIM-54C+            -🔵
- 🟥R.511               -🔵
- 🟥R.550 Magic2        -🔵
- 🟥AIM-4D|GAR-1D       -🔵
- 🟥AIM-4B|GAR-2        -🔵
- 🟥AIM-4F|GAR-3A       -🔵
- 🟥AIM-4G|GAR-4A       -🔵
- 🟥TY-90               -🔵

## Bombs

- 🟩AN-Mk 1 AP            -🟢Completed, feedback needed
- 🟩Fritz X               -🟢Completed, feedback needed
- 🟩Tallboy 12,000 lb     -🟢Completed, feedback needed
- 🟩Type 99 No.80 Mk5     -🟢Completed, feedback needed
- 🟥Mk 83 1,000 lb        -🔵
- 🟩Aerial Flare Bomb     -🟢Completed, feedback needed
- 🟥AGM-62A               -🔵

## NuclearBomb|Warhead

- 🟩RDS-220|Tsar 100MT  -🟢Completed, feedback needed
- 🟩B-61(5kT)           -🟢Completed, feedback needed
- 🟩RN28(5kT)           -🟢Completed, feedback needed
- 🟥狂飙一号|Kuangbiao-1 -🔵
- 🟥AN-52               -🔵
- 🟥YellowSun|GreenGrass-🔵
- 🟥Red Beard           -🔵
- 🟩MK-8                -🟢Completed, feedback needed
- 🟥Mk-12               -🔵
- 🟥MK-17|MK-24         -🔵
- 🟩MK-28FI             -🟢Completed, feedback needed
- 🟩B-41|MK-41          -🟢Completed, feedback needed
- 🟩B-53|MK-53          -🟢Completed, feedback needed
- 🟥B-57|MK-57          -🔵
- 🟥B-83                -🔵
- 🟥RDS-4               -🔵
- 🟩RDS-220|Tsar        -🟢Completed, feedback needed
- 🟥W80                 -🔵
- 🟩W88                 -🟢Completed, feedback needed
- 🟥W48                 -🔵
- 🟥ICBMSS-6“Sapwood”   -🔵

## Missile Launchers

- 🟩B-187               -🟢Completed, feedback needed
- 🟦 [GML Mk 7 Talos](KerbalAdvancedDefenseReborn/Parts/Turrets/Mk7_Talos) — 🟡 Test both rails with the RIM-8A and RIM-8B. Check deck clearance through the full elevation range, then fire and reload both rails.
- 🟥ZIF-101             -🔵

## Gun | machine gun | Turret | Shells

- 🟦 Haiyang Shan Railgun (HYS-936) — 🟡 Test turret movement, APHE firing and power draw with and without a generator.

- 🟩10cm/65 Type 98       -🟢Completed, feedback needed
- 🟩10.5cm SK C/33        -🟢Completed, feedback needed
- 🟩3"/50 Mark 21         -🟢Completed, feedback needed
- 🟩90mm/50 Ansaldo 1938  -🟢Completed, feedback needed
- 🟩2cm Flakvierling 38   -🟢Completed, feedback needed
- 🟩Oerlikon 20mm Mk20    -🟢Completed, feedback needed
- 🟩Type 96 25mm Triple   -🟢Completed, feedback needed
- 🟩Breda 37/54 M1939     -🟢Completed, feedback needed
- 🟩3.7cm SK C/30 Twin    -🟢Completed, feedback needed
- 🟩Bofors 40mm Mk I      -🟢Completed, feedback needed
- 🟩Bofors 40mm Mk 4 Quad -🟢Completed, feedback needed
- 🟩M2HB Twin             -🟢Completed, feedback needed
- 🟩37mm/67 66-K          -🟢Completed, feedback needed
- 🟩DShK 1938             -🟢Completed, feedback needed
- 🟩QF 2-pounder Mk VIA   -🟢Completed, feedback needed
- 🟩14"/45 Vickers Twin   -🟢Completed, feedback needed
- 🟩380mm/45 Mle 1935     -🟢Completed, feedback needed
- 🟩38cm SK C/34          -🟢Completed, feedback needed
- 🟩381mm/50 Ansaldo 1934 -🟢Completed, feedback needed
- 🟩16"/50 Mk 7           -🟢Completed, feedback needed
- 🟩41cm/45 3rd Year      -🟢Completed, feedback needed
- 🟩46cm/45 Type 94       -🟢Completed, feedback needed
- 🟩BL 14"/45 Mk VII      -🟢Completed, feedback needed
- 🟩BL 15"/42 Mk I        -🟢Completed, feedback needed
- 🟩BL 16"/45 Mk I        -🟢Completed, feedback needed
- 🟩28cm SK C/28          -🟢Completed, feedback needed
- 🟩180mm/57 B-1-P        -🟢Completed, feedback needed
- 🟩20.3cm/50 No.3        -🟢Completed, feedback needed
- 🟩20.3cm SK C/34        -🟢Completed, feedback needed
- 🟩8"/55 Mk 16           -🟢Completed, feedback needed
- 🟩12"/50 Mk 8           -🟢Completed, feedback needed
- 🟩10.5cm SK L/40        -🟢Completed, feedback needed
- 🟩14cm/50 3rd Year      -🟢Completed, feedback needed
- 🟩6"/47 Mk 16           -🟢Completed, feedback needed
- 🟩15.5cm/60 3rd Year    -🟢Completed, feedback needed
- 🟩BL 6"/50 Mk XXI       -🟢Completed, feedback needed
- 🟩Kiangnan 152mm        -🟢Completed, feedback needed
- 🟩5"/38 Mk 12 Mk30      -🟢Completed, feedback needed
- 🟩12.7cm/50 Type 3      -🟢Completed, feedback needed
- 🟩5"/38 Mk 12 Mk28      -🟢Completed, feedback needed
- 🟩130mm B-2LM           -🟢Completed, feedback needed
- 🟩138mm Mle 1929        -🟢Completed, feedback needed
- 🟩QF 4.5"/45 Mk IV      -🟢Completed, feedback needed
- 🟩14"/50 M1909 FortDrum -🟢Completed, feedback needed
- 🟩ETM-1 Naval Magazine  -🟢Completed, feedback needed
- 🟩1-01A Ammo Box        -🟢Completed, feedback needed
- 🟩9x19mm Ammo Backpack  -🟢Completed, feedback needed
- 🟩Sten Mk. II           -🟢Completed, feedback needed

## Vehicle Body

- 🟩Fixed Flag Pole       -🟢Completed, feedback needed

## Torpedo

- 🟩Type 93 Long Lance    -🟢Completed, feedback needed
- 🟩Type 91 Mod 2         -🟢Completed, feedback needed
- 🟩Mark XII (aerial)     -🟢Completed, feedback needed
- 🟩Mark 15               -🟢Completed, feedback needed
- 🟩Mark 14 quintuple     -🟢Completed, feedback needed
- 🟩610mm quadruple       -🟢Completed, feedback needed

## Depth bomb | Mines

- 🟩Depth Charge Mark 9   -🟢Completed, feedback needed
- 🟩Type 3 Depth Charge   -🟢Completed, feedback needed
- 🟩Depth Charge Rack     -🟢Completed, feedback needed

## Rocket | Rocket Pods

- 🟩HVAR                  -🟢Completed, feedback needed
- 🟩TinyTim               -🟢Completed, feedback needed

## Lasers

- 🟦LY-1 Liaoyuan-1 naval laser -🟢Completed, feedback needed

## Radars

- 🟦5N63S Flap Lid B -🟢Completed, feedback needed
- 🟦5N64S Big Bird -🟢Completed, feedback needed
- 🟦AN/SPS-49(V) -🟡Long-range air search, awaiting in-game testing
- 🟦AN/SPG-55 -🟡Tracking and illumination, awaiting RadarLink testing
- 🟦AN/TPS-59(V)3 -🟢Completed, feedback needed
- 🟦AN/MPQ-53 -🟢RadarLink supported, feedback welcome
- 🟦9S18M3 Buk -🟢Search radar, feedback welcome

- 🟩Type 2 Mk2 Model1 Kai-2 -🟢Completed, feedback needed
- 🟩FuMO 61 Hohentwiel U  -🟢Completed, feedback needed
- 🟩Type 281 radar        -🟢Completed, feedback needed
- 🟩Mark 25 FC radar      -🟢Completed, feedback needed
- 🟩NRF-1 Naval RangeFinder -🟢Completed, feedback needed
- 🟥RP-S radar          -🔵
- 🟥RP-SM radar         -🔵

- 🟥RP-9 radar          -🔵
- 🟥RP-11 radar         -🔵
- 🟥RP-15 radar         -🔵
- 🟥RP-26 radar         -🔵
- 🟥RP-26M radar        -🔵

- 🟩RP-25 radar         -🟢Completed, feedback needed
- 🟩RP-25M radar        -🟢Completed, feedback needed

- 🟩RP-23D-III radar    -🟢Completed, feedback needed
- 🟩RP-23ML radar       -🟢Completed, feedback needed
- 🟩RP-23MLA-II radar   -🟢Completed, feedback needed

- 🟩RP-22SM radar       -🟢Completed, feedback needed
- 🟩RP-21M radar        -🟢Completed, feedback needed

- 🟩RP-31 radar         -🟢Completed, feedback needed
- 🟩RP-31M radar        -🟢Completed, feedback needed

## IRST

- 🟩TP-23-1 IRST        -🟢Completed, feedback needed
- 🟩TP-26 IRST          -🟢Completed, feedback needed
- 🟩TP-26Sh1 IRST       -🟢Completed, feedback needed
- 🟩8TK IRST            -🟢Completed, feedback needed

## Future categories

- Engines
- Missile racks
- Anti-satellite and space warfare equipment
