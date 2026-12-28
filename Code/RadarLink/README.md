# KAD RadarLink

Click a radar contact in the BDA+ window. If the normal lock attempt fails, RadarLink can turn one idle directional radar on the active vessel towards an out-of-sector contact and retry through BDA+. Click the same contact to cancel. Only one manual acquisition runs at a time. On the active vessel, each enabled mount follows its own single BDA+ lock, including a direct lock. With multiple simultaneous locks the mount holds its orientation until one remains. Losing the lock ends following. Set followLockedTarget = false on KADRadarLink or KADRadarServo for acquisition only.

## Breaking Ground servo mounts

Attach a motorized rotation servo to the vessel. Fit one directional BDA+ radar on its moving side. Structural parts and one optional motorized pitch hinge can sit between them. Start with a horizontal servo and a forward-facing radar. Leave the BDA+ turret ID at zero on a dedicated radar mount. Unlock both motors and enable Radar Link on the rotation servo in the editor or in flight.

The switch defaults to off. The nearest rotation servo in the parent chain owns the radar. A named radar sensor takes priority over the part transform. Radars with an internal KADRadarLink are excluded. Use separate mounts for weapons and radars.

Click a contact outside the radar sector. BDA+ tries first. If it cannot lock, the servo turns using its own speed and limits. The acquisition timer ends on lock. The servo and optional pitch hinge then follow the contact until unlock or loss of control. Manual and weapon control take precedence. The patch enables contacts from existing BDA+ links and sets a 15 second timeout. Install Patches/KAD_RadarServo.cfg alongside the DLL and localization file.

## Built-in pivot setup

Add a sibling MODULE alongside ModuleRadar in the same PART. This example uses the KADR MPQ-53 model.

```cfg
	MODULE
	{
		name = KADRadarLink
		yawTransformName = KAD_MPQ53_Yaw
		radarTransformName = radarAxis
		rotationSpeed = 30
		acquisitionTimeout = 10
		returnToStandby = false
		allowLinkedContacts = true
	}
```

- Use a freely rotating yaw pivot with local Y up. Put the sensor transform and moving visuals below it. BDA+ uses the sensor's local Y as its boresight. Keep the pivot separate from any animation or scan transform controlled by another module.
- radarTransformName selects a matching directional ModuleRadar with canLock enabled. Omit it for a single eligible radar with a named sensor. Give each independently rotating radar a distinct pivot and sensor.
- rotationSpeed is in degrees per second and acquisitionTimeout is in seconds. Both must be positive. Defaults are 30 and 10.
- returnToStandby defaults to false. When enabled the pivot returns to its initial orientation after cancellation, timeout or release of the last lock.
- allowLinkedContacts defaults to false. Enable it to accept contacts from active BDA+ radar links. Establish the link in BDA+ first. Only local pivots move. Existing BDA+ locks, including remote locks, take precedence.
- No pitch drive, mechanical stops, automatic networking or AI targeting is added.

## Dual-face surveillance

Add this sibling module to a part with one omnidirectional search-only ModuleRadar (canScan = true and canLock = false).

~~~cfg
    MODULE
    {
        name = KADDualRadar
        dualFace = true
    }
~~~

Each normal search step also runs a second BDA+ search 180 degrees away using the same elevation, beam width, and detection settings. At 30 degrees per second the antenna completes one revolution in 12 seconds and sweeps a fixed bearing twice. The circular radar display draws both sweeps 180 degrees apart using the stock texture or thin lines. Remote data links share contacts only. This adds another search pass per step on opted-in radars. Remove the module or set dualFace = false to restore single-face search.
