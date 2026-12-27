# KAD RadarLink

Click a radar contact in the BDA+ window. If the normal lock attempt fails, RadarLink can turn one idle directional radar on the active vessel towards an out-of-sector contact and retry through BDA+. Click the same contact to cancel. Only one manual acquisition runs at a time. Once a lock succeeds BDA+ handles tracking.

## Part setup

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
