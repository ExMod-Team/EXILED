# EXILED → LabAPI event migration table

Source: EXILED branch `15.0Events` (commit `7d208474`), compared with LabAPI branch `public-beta` on 2026-12-10. Each EXILED event is matched to the LabAPI event that fires for the same game action. Group A and B were decided by comparing the **settable properties** of both event args classes, plus known differences in when the event fires.

## Groups

| Group | Meaning | Events |
|---|---|---|
| **A** | Switch to LabAPI. Every property EXILED lets plugins change can be written back to the LabAPI args. Delete the patch. | 87 |
| **B** | LabAPI has the event, but something is lost: a settable property, cancelling, one-to-many mapping, or a patch that already calls LabAPI. Keep the patch until the gap is solved. | 93 |
| **C** | EXILED-only. No LabAPI event exists. Keep the patch. | 84 |
| Keep | No Harmony patch to delete: fed by a game delegate or EXILED itself. | 14 |
| Done | Already backed by LabAPI (Scp127 pattern). | 14 |
| | **Total** | **292** |

Switching all group A events lets you delete **75 patch files** outright. 4 more patch files serve an A event but also a B or C event, so they can only shrink.

**What this table does not check yet:**

- **Where the event fires.** Group A means the args line up, not that LabAPI fires in exactly the same cases as the EXILED patch. Check each call site when you migrate it.
- **Read-only data LabAPI lacks.** Only settable properties are compared. A read-only EXILED property that LabAPI cannot supply (for example `Banned.IsForced`) was only caught where noted by hand.
- **Mutable collections.** Lists and dictionaries that plugins edit in place (for example `ExplodingGrenade` targets, `RespawningTeam.SpawnQueue`) are not counted as settable on either side.
- **Stable vs beta.** LabAPI `public-beta` is assumed to match the `LabApi.dll` the 15.0 game build ships.

## Group A: switch to LabAPI and delete the patch (87)

| EXILED event | LabAPI event | Patch to delete | Note |
|---|---|---|---|
| `Item.ChangingAttachments` | `PlayerEvents.ChangingAttachments` | [Item/ChangingAttachments.cs](EXILED/Exiled.Events/Patches/Events/Item/ChangingAttachments.cs) |  |
| `Item.InspectedItem` | `PlayerEvents.InspectedItem`<br>`PlayerEvents.InspectedKeycard` | [Item/Inspect.cs](EXILED/Exiled.Events/Patches/Events/Item/Inspect.cs) |  |
| `Item.InspectingItem` | `PlayerEvents.InspectingItem`<br>`PlayerEvents.InspectingKeycard` | [Item/Inspect.cs](EXILED/Exiled.Events/Patches/Events/Item/Inspect.cs) |  |
| `Item.KeycardInteracting` | `ServerEvents.ThrownKeycardInteractingDoor` | [Item/KeycardInteracting.cs](EXILED/Exiled.Events/Patches/Events/Item/KeycardInteracting.cs) |  |
| `Item.ReceivingPreference` | `PlayerEvents.SendingAttachmentsPrefs` | [Item/ReceivingPreference.cs](EXILED/Exiled.Events/Patches/Events/Item/ReceivingPreference.cs) |  |
| `Map.Decontaminating` | `ServerEvents.LczDecontaminationStarting` | [Map/Decontaminating.cs](EXILED/Exiled.Events/Patches/Events/Map/Decontaminating.cs) |  |
| `Map.ElevatorSequencesUpdated` | `ServerEvents.ElevatorSequenceChanged` | [Map/ElevatorSequencesUpdated.cs](EXILED/Exiled.Events/Patches/Events/Map/ElevatorSequencesUpdated.cs) |  |
| `Map.GeneratorActivating` | `ServerEvents.GeneratorActivating` | [Map/GeneratorActivating.cs](EXILED/Exiled.Events/Patches/Events/Map/GeneratorActivating.cs) |  |
| `Player.ActivatingWarheadPanel` | `PlayerEvents.UnlockingWarheadButton` | [Player/ActivatingWarheadPanel.cs](EXILED/Exiled.Events/Patches/Events/Player/ActivatingWarheadPanel.cs) |  |
| `Player.AimingDownSight` | `PlayerEvents.AimedWeapon` | [Player/Aiming.cs](EXILED/Exiled.Events/Patches/Events/Player/Aiming.cs) |  |
| `Player.ChangedItem` | `PlayerEvents.ChangedItem` | [Player/ChangedItem.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangedItem.cs) |  |
| `Player.ChangingDisruptorMode` | `PlayerEvents.ToggledDisruptorFiringMode` | [Player/ChangingDisruptorMode.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingDisruptorMode.cs) |  |
| `Player.ChangingGroup` | `PlayerEvents.GroupChanging` | [Player/ChangingGroup.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingGroup.cs) |  |
| `Player.ChangingMoveState` | `PlayerEvents.MovementStateChanged` | [Player/ChangingMoveState.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingMoveState.cs) |  |
| `Player.ChangingNickname` | `PlayerEvents.ChangingNickname` | [Player/ChangingNickname.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingNickname.cs) |  |
| `Player.ChangingSpectatedPlayer` | `PlayerEvents.ChangedSpectator` | [Player/ChangingSpectatedPlayerPatch.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingSpectatedPlayerPatch.cs) |  |
| `Player.DamagingDoor` | `PlayerEvents.DoorDamaging` | [Player/DamagingDoor.cs](EXILED/Exiled.Events/Patches/Events/Player/DamagingDoor.cs) |  |
| `Player.DamagingWindow` | `PlayerEvents.DamagingWindow` | [Player/DamagingWindow.cs](EXILED/Exiled.Events/Patches/Events/Player/DamagingWindow.cs) |  |
| `Player.DroppedAmmo` | `PlayerEvents.DroppedAmmo` | [Player/DroppingAmmo.cs](EXILED/Exiled.Events/Patches/Events/Player/DroppingAmmo.cs) |  |
| `Player.DroppedItem` | `PlayerEvents.DroppedItem`<br>`PlayerEvents.ThrewItem` | [Player/DroppingItem.cs](EXILED/Exiled.Events/Patches/Events/Player/DroppingItem.cs) |  |
| `Player.DroppingAmmo` | `PlayerEvents.DroppingAmmo` | [Player/DroppingAmmo.cs](EXILED/Exiled.Events/Patches/Events/Player/DroppingAmmo.cs) |  |
| `Player.DroppingItem` | `PlayerEvents.DroppingItem`<br>`PlayerEvents.ThrowingItem` | [Player/DroppingItem.cs](EXILED/Exiled.Events/Patches/Events/Player/DroppingItem.cs) |  |
| `Player.DryfiringWeapon` | `PlayerEvents.DryFiringWeapon` | [Player/DryFire.cs](EXILED/Exiled.Events/Patches/Events/Player/DryFire.cs) |  |
| `Player.Dying` | `PlayerEvents.Dying` | [Player/DyingAndDied.cs](EXILED/Exiled.Events/Patches/Events/Player/DyingAndDied.cs) |  |
| `Player.EnteringEnvironmentalHazard` | `PlayerEvents.EnteringHazard` | [Player/EnteringSinkholeEnvironmentalHazard.cs](EXILED/Exiled.Events/Patches/Events/Player/EnteringSinkholeEnvironmentalHazard.cs)<br>[Player/EnteringTantrumEnvironmentalHazard.cs](EXILED/Exiled.Events/Patches/Events/Player/EnteringTantrumEnvironmentalHazard.cs) |  |
| `Player.EnteringPocketDimension` | `PlayerEvents.EnteringPocketDimension` | [Player/EnteringPocketDimension.cs](EXILED/Exiled.Events/Patches/Events/Player/EnteringPocketDimension.cs) |  |
| `Player.ExitingEnvironmentalHazard` | `PlayerEvents.LeavingHazard` | [Player/ExitingSinkholeEnvironmentalHazard.cs](EXILED/Exiled.Events/Patches/Events/Player/ExitingSinkholeEnvironmentalHazard.cs)<br>[Player/ExitingTantrumEnvironmentalHazard.cs](EXILED/Exiled.Events/Patches/Events/Player/ExitingTantrumEnvironmentalHazard.cs) |  |
| `Player.Hurting` | `PlayerEvents.Hurting` | [Player/Hurting.cs](EXILED/Exiled.Events/Patches/Events/Player/Hurting.cs) |  |
| `Player.InteractingElevator` | `PlayerEvents.InteractingElevator` | [Player/InteractingElevator.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingElevator.cs) |  |
| `Player.IntercomSpeaking` | `PlayerEvents.UsingIntercom` | [Player/IntercomSpeaking.cs](EXILED/Exiled.Events/Patches/Events/Player/IntercomSpeaking.cs) |  |
| `Player.IssuingMute` | `PlayerEvents.Muting` | [Player/IssuingMute.cs](EXILED/Exiled.Events/Patches/Events/Player/IssuingMute.cs) |  |
| `Player.Left` | `PlayerEvents.Left` | [Player/Left.cs](EXILED/Exiled.Events/Patches/Events/Player/Left.cs) |  |
| `Player.ReceivingEffect` | `PlayerEvents.UpdatingEffect` | [Player/ReceivingStatusEffect.cs](EXILED/Exiled.Events/Patches/Events/Player/ReceivingStatusEffect.cs) |  |
| `Player.RevokingMute` | `PlayerEvents.Unmuting` | [Player/RevokingMute.cs](EXILED/Exiled.Events/Patches/Events/Player/RevokingMute.cs) |  |
| `Player.RoomChanged` | `PlayerEvents.RoomChanged` | [Player/ChangedRoom.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangedRoom.cs) |  |
| `Player.SendingAdminChatMessage` | `ServerEvents.SendingAdminChat` | [Player/SendingAdminChatMessage.cs](EXILED/Exiled.Events/Patches/Events/Player/SendingAdminChatMessage.cs) |  |
| `Player.SpawnedRagdoll` | `PlayerEvents.SpawnedRagdoll` | [Player/SpawningRagdoll.cs](EXILED/Exiled.Events/Patches/Events/Player/SpawningRagdoll.cs) |  |
| `Player.Spawning` | `PlayerEvents.Spawning` | [Player/Spawning.cs](EXILED/Exiled.Events/Patches/Events/Player/Spawning.cs) |  |
| `Player.ThrownProjectile` | `PlayerEvents.ThrewProjectile` | [Player/ThrownProjectile.cs](EXILED/Exiled.Events/Patches/Events/Player/ThrownProjectile.cs) |  |
| `Player.TogglingFlashlight` | `PlayerEvents.TogglingFlashlight` | [Player/TogglingFlashlight.cs](EXILED/Exiled.Events/Patches/Events/Player/TogglingFlashlight.cs) |  |
| `Player.TogglingWeaponFlashlight` | `PlayerEvents.TogglingWeaponFlashlight` | [Player/TogglingWeaponFlashlight.cs](EXILED/Exiled.Events/Patches/Events/Player/TogglingWeaponFlashlight.cs) |  |
| `Player.UsedItem` | `PlayerEvents.UsedItem` | [Player/UsedItemByHolstering.cs](EXILED/Exiled.Events/Patches/Events/Player/UsedItemByHolstering.cs) |  |
| `Player.UsingRadioBattery` | `PlayerEvents.UsingRadio` | [Player/UsingRadioBattery.cs](EXILED/Exiled.Events/Patches/Events/Player/UsingRadioBattery.cs) |  |
| `Player.ZoneChanged` | `PlayerEvents.ZoneChanged` | [Player/ChangedRoom.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangedRoom.cs) |  |
| `Scp049.Attacking` | `Scp049Events.Attacking` | [Scp049/Attacking.cs](EXILED/Exiled.Events/Patches/Events/Scp049/Attacking.cs) |  |
| `Scp049.FinishingRecall` | `Scp049Events.ResurrectingBody` | [Scp049/FinishingRecall.cs](EXILED/Exiled.Events/Patches/Events/Scp049/FinishingRecall.cs) |  |
| `Scp049.StartingRecall` | `Scp049Events.StartingResurrection` | [Scp049/StartingRecall.cs](EXILED/Exiled.Events/Patches/Events/Scp049/StartingRecall.cs) |  |
| `Scp0492.ConsumingCorpse` | `Scp0492Events.StartingConsumingCorpse` | [Scp0492/Consuming.cs](EXILED/Exiled.Events/Patches/Events/Scp0492/Consuming.cs) |  |
| `Scp079.GainingExperience` | `Scp079Events.GainingExperience` | [Scp079/GainingExperience.cs](EXILED/Exiled.Events/Patches/Events/Scp079/GainingExperience.cs) |  |
| `Scp079.LosingSignal` | `Scp079Events.LostSignalChanging` | [Scp079/Lost.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Lost.cs) |  |
| `Scp079.LostSignal` | `Scp079Events.LostSignalChanged` | [Scp079/Lost.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Lost.cs) |  |
| `Scp079.Recontained` | `Scp079Events.Recontained` | [Scp079/Recontain.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Recontain.cs) |  |
| `Scp079.Recontaining` | `Scp079Events.Recontaining` | [Scp079/Recontaining.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Recontaining.cs) |  |
| `Scp096.Charging` | `Scp096Events.Charging` | [Scp096/Charging.cs](EXILED/Exiled.Events/Patches/Events/Scp096/Charging.cs) |  |
| `Scp096.Enraging` | `Scp096Events.Enraging` | [Scp096/Enraging.cs](EXILED/Exiled.Events/Patches/Events/Scp096/Enraging.cs) |  |
| `Scp096.StartPryingGate` | `Scp096Events.PryingGate` | [Scp096/StartPryingGate.cs](EXILED/Exiled.Events/Patches/Events/Scp096/StartPryingGate.cs) |  |
| `Scp096.TryingNotToCry` | `Scp096Events.TryingNotToCry` | [Scp096/TryingNotToCry.cs](EXILED/Exiled.Events/Patches/Events/Scp096/TryingNotToCry.cs) |  |
| `Scp106.Attacking` | `Scp106Events.Attacking` | [Scp106/Attacking.cs](EXILED/Exiled.Events/Patches/Events/Scp106/Attacking.cs) |  |
| `Scp106.Teleporting` | `Scp106Events.UsingHunterAtlas` | [Scp106/Teleporting.cs](EXILED/Exiled.Events/Patches/Events/Scp106/Teleporting.cs) |  |
| `Scp1509.Resurrecting` | `PlayerEvents.Scp1509Resurrecting` | [Scp1509/Resurrecting.cs](EXILED/Exiled.Events/Patches/Events/Scp1509/Resurrecting.cs) |  |
| `Scp173.AddingObserver` | `Scp173Events.AddingObserver` | [Scp173/Observers.cs](EXILED/Exiled.Events/Patches/Events/Scp173/Observers.cs) |  |
| `Scp173.RemovedObserver` | `Scp173Events.RemovedObserver` | [Scp173/Observers.cs](EXILED/Exiled.Events/Patches/Events/Scp173/Observers.cs) |  |
| `Scp173.UsingBreakneckSpeeds` | `Scp173Events.BreakneckSpeedChanging` | [Scp173/UsingBreakneckSpeeds.cs](EXILED/Exiled.Events/Patches/Events/Scp173/UsingBreakneckSpeeds.cs) |  |
| `Scp3114.Dancing` | `Scp3114Events.StartDancing` | [Scp3114/Dancing.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Dancing.cs) |  |
| `Scp3114.Disguised` | `Scp3114Events.Disguised` | [Scp3114/Disguising.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Disguising.cs) |  |
| `Scp3114.Disguising` | `Scp3114Events.Disguising` | [Scp3114/Disguising.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Disguising.cs) |  |
| `Scp3114.Revealed` | `Scp3114Events.Revealed` | [Scp3114/Revealing.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Revealing.cs) |  |
| `Scp3114.Revealing` | `Scp3114Events.Revealing` | [Scp3114/Revealing.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Revealing.cs) |  |
| `Scp3114.Strangling` | `Scp3114Events.StrangleStarting` | [Scp3114/Strangling.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Strangling.cs) |  |
| `Scp330.InteractingScp330` | `PlayerEvents.InteractingScp330` | [Scp330/InteractingScp330.cs](EXILED/Exiled.Events/Patches/Events/Scp330/InteractingScp330.cs) |  |
| `Scp914.UpgradedInventoryItem` | `Scp914Events.ProcessedInventoryItem` | [Scp914/UpgradedPlayer.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradedPlayer.cs) |  |
| `Scp914.UpgradedPickup` | `Scp914Events.ProcessedPickup` | [Scp914/UpgradedPickup.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradedPickup.cs) |  |
| `Scp914.UpgradingPickup` | `Scp914Events.ProcessingPickup` | [Scp914/UpgradingPickup.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradingPickup.cs) |  |
| `Scp939.Clawed` | `Scp939Events.Attacked` | [Scp939/Clawed.cs](EXILED/Exiled.Events/Patches/Events/Scp939/Clawed.cs) |  |
| `Scp939.Lunging` | `Scp939Events.Lunging` | [Scp939/Lunge.cs](EXILED/Exiled.Events/Patches/Events/Scp939/Lunge.cs) |  |
| `Scp939.PlacedAmnesticCloud` | `Scp939Events.CreatedAmnesticCloud` | [Scp939/PlacedAmnesticCloud.cs](EXILED/Exiled.Events/Patches/Events/Scp939/PlacedAmnesticCloud.cs) |  |
| `Server.CompletingObjective` | `ObjectiveEvents.Completing` | [Server/CompletingObjective.cs](EXILED/Exiled.Events/Patches/Events/Server/CompletingObjective.cs) |  |
| `Server.LocalReporting` | `PlayerEvents.ReportingPlayer` | [Server/Reporting.cs](EXILED/Exiled.Events/Patches/Events/Server/Reporting.cs) |  |
| `Server.ReportingCheater` | `PlayerEvents.ReportingCheater` | [Server/Reporting.cs](EXILED/Exiled.Events/Patches/Events/Server/Reporting.cs) |  |
| `Server.RestartingRound` | `ServerEvents.RoundRestarted` | [Server/RestartingRound.cs](EXILED/Exiled.Events/Patches/Events/Server/RestartingRound.cs) | no args; LabAPI ServerEvents.RoundRestarted can replace the patch (check timing) |
| `Server.SelectingRespawnTeam` | `ServerEvents.WaveTeamSelecting` | [Server/SelectingRespawnTeam.cs](EXILED/Exiled.Events/Patches/Events/Server/SelectingRespawnTeam.cs) |  |
| `Server.WaitingForPlayers` | `ServerEvents.WaitingForPlayers` | [Server/WaitingForPlayers.cs](EXILED/Exiled.Events/Patches/Events/Server/WaitingForPlayers.cs) | no args; LabAPI ServerEvents.WaitingForPlayers can replace the patch |
| `Warhead.ChangingLeverStatus` | `PlayerEvents.InteractingWarheadLever` | [Warhead/ChangingLeverStatus.cs](EXILED/Exiled.Events/Patches/Events/Warhead/ChangingLeverStatus.cs) |  |
| `Warhead.DeadmanSwitchInitiating` | `ServerEvents.DeadmanSequenceActivating` | [Warhead/DeadmanSwitchStart.cs](EXILED/Exiled.Events/Patches/Events/Warhead/DeadmanSwitchStart.cs) |  |
| `Warhead.Detonated` | `WarheadDetonated` | [Warhead/Detonation.cs](EXILED/Exiled.Events/Patches/Events/Warhead/Detonation.cs) | no args; LabAPI WarheadDetonated can replace the patch |
| `Warhead.Detonating` | `WarheadEvents.Detonating` | [Warhead/Detonation.cs](EXILED/Exiled.Events/Patches/Events/Warhead/Detonation.cs) |  |
| `Warhead.Starting` | `WarheadEvents.Starting` | [Warhead/Starting.cs](EXILED/Exiled.Events/Patches/Events/Warhead/Starting.cs) |  |

## Group B: LabAPI exists, gap to solve first (93)

| EXILED event | LabAPI event | Patch | Gap |
|---|---|---|---|
| `Cassie.SendingCassieMessage` | `ServerEvents.CassieQueuingAnnouncement` | [Cassie/SendingCassieMessage.cs](EXILED/Exiled.Events/Patches/Events/Cassie/SendingCassieMessage.cs) | Not settable in LabAPI: `CustomSubtitles`, `GlitchScale`, `IsCustomAnnouncement`, `MakeHold`, `MakeNoise`, `SubtitleSource`, `Words` |
| `Item.ChargingJailbird` | `PlayerEvents.ProcessingJailbirdMessage` | [Item/JailbirdPatch.cs](EXILED/Exiled.Events/Patches/Events/Item/JailbirdPatch.cs) | Filter on ChargeLoadTriggered |
| `Item.JailbirdChargeComplete` | `PlayerEvents.ProcessingJailbirdMessage` | [Item/JailbirdPatch.cs](EXILED/Exiled.Events/Patches/Events/Item/JailbirdPatch.cs) | Filter on ChargeStarted |
| `Item.Swinging` | `PlayerEvents.ProcessingJailbirdMessage` | [Item/JailbirdPatch.cs](EXILED/Exiled.Events/Patches/Events/Item/JailbirdPatch.cs) | One LabAPI event for all jailbird messages; filter on AttackTriggered |
| `Map.AnnouncingDecontamination` | `ServerEvents.LczDecontaminationAnnounced` | [Map/AnnouncingDecontamination.cs](EXILED/Exiled.Events/Patches/Events/Map/AnnouncingDecontamination.cs) | LabAPI is the after event; EXILED fires before the announcement |
| `Map.AnnouncingScpTermination` | `ServerEvents.CassieQueuingScpTermination` | [Map/AnnouncingScpTermination.cs](EXILED/Exiled.Events/Patches/Events/Map/AnnouncingScpTermination.cs) | Not settable in LabAPI: `DamageHandler` |
| `Map.ExplodingGrenade` | `ServerEvents.ProjectileExploding`<br>`ServerEvents.ExplosionSpawning` | [Map/BreakingScp2176.cs](EXILED/Exiled.Events/Patches/Events/Map/BreakingScp2176.cs)<br>[Map/ExplodingFragGrenade.cs](EXILED/Exiled.Events/Patches/Events/Map/ExplodingFragGrenade.cs) | EXILED exposes a mutable target list; ProjectileExploding is already used by the SpawningGrenadeEffect bridge |
| `Map.Generating` | `ServerEvents.MapGenerating` | [Map/Generating.cs](EXILED/Exiled.Events/Patches/Events/Map/Generating.cs) | Not settable in LabAPI: `TargetEzLayout`, `TargetHczLayout`, `TargetLczLayout`. Patch already calls LabAPI |
| `Map.PlacingBulletHole` | `PlayerEvents.PlacingBulletHole` | [Map/PlacingBulletHole.cs](EXILED/Exiled.Events/Patches/Events/Map/PlacingBulletHole.cs) | Not settable in LabAPI: `Rotation` |
| `Map.SpawningItem` | `ServerEvents.ItemSpawning` | [Map/SpawningItem.cs](EXILED/Exiled.Events/Patches/Events/Map/SpawningItem.cs) | Not settable in LabAPI: `ShouldInitiallySpawn`, `TriggerDoor` |
| `Player.ActivatingGenerator` | `PlayerEvents.ActivatingGenerator` | [Player/InteractingGenerator.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingGenerator.cs) | Patch already calls LabAPI |
| `Player.Banned` | `PlayerEvents.Banned`<br>`ServerEvents.BanIssued` | [Player/Banned.cs](EXILED/Exiled.Events/Patches/Events/Player/Banned.cs) | LabAPI has no IsForced; PlayerBanned has no BanDetails |
| `Player.Banning` | `PlayerEvents.Banning` | [Player/Banning.cs](EXILED/Exiled.Events/Patches/Events/Player/Banning.cs) | Not settable in LabAPI: `Player`, `Target` |
| `Player.CancelledItemUse` | `PlayerEvents.CancelledUsingItem` | [Player/UsingAndCancellingItemUse.cs](EXILED/Exiled.Events/Patches/Events/Player/UsingAndCancellingItemUse.cs) | Patch already calls LabAPI |
| `Player.CancellingItemUse` | `PlayerEvents.CancellingUsingItem` | [Player/UsingAndCancellingItemUse.cs](EXILED/Exiled.Events/Patches/Events/Player/UsingAndCancellingItemUse.cs) | Patch already calls LabAPI |
| `Player.ChangingItem` | `PlayerEvents.ChangingItem` | [Player/ChangingItem.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingItem.cs) | Not settable in LabAPI: `Item` |
| `Player.ChangingRadioPreset` | `PlayerEvents.ChangingRadioRange` | [Player/ChangingRadioPreset.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingRadioPreset.cs) | Patch already calls LabAPI |
| `Player.ChangingRole` | `PlayerEvents.ChangingRole` | [Player/ChangingRoleAndSpawned.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingRoleAndSpawned.cs) | Not settable in LabAPI: `ShouldPreserveInventory`. Shared patch that already calls LabAPI; inventory/ammo/spawn flags handling |
| `Player.ClosingGenerator` | `PlayerEvents.ClosingGenerator` | [Player/InteractingGenerator.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingGenerator.cs) | Patch already calls LabAPI |
| `Player.ConsumingItem` | `PlayerEvents.ItemUsageEffectsApplying` | [Player/ConsumingItem.cs](EXILED/Exiled.Events/Patches/Events/Player/ConsumingItem.cs) | EXILED patches Consumable.ActivateEffects; check whether LabAPI ItemUsageEffectsApplying fires there or at UsingItemCompleted |
| `Player.DamagingShootingTarget` | `PlayerEvents.DamagingShootingTarget` | [Player/DamagingShootingTarget.cs](EXILED/Exiled.Events/Patches/Events/Player/DamagingShootingTarget.cs) | Not settable in LabAPI: `Distance` |
| `Player.Destroying` | `PlayerEvents.Leaving` | [Player/Destroying.cs](EXILED/Exiled.Events/Patches/Events/Player/Destroying.cs) | EXILED fires on ReferenceHub.OnDestroy (also for dummies/host) |
| `Player.Died` | `PlayerEvents.Death` | [Player/DyingAndDied.cs](EXILED/Exiled.Events/Patches/Events/Player/DyingAndDied.cs) | Not settable in LabAPI: `DamageHandler` |
| `Player.EarningAchievement` | `PlayerEvents.ReceivedAchievement` | [Player/EarningAchievement.cs](EXILED/Exiled.Events/Patches/Events/Player/EarningAchievement.cs) | Not settable in LabAPI: `IsAllowed` (LabAPI cannot cancel). LabAPI is the after event only |
| `Player.Escaped` | `PlayerEvents.Escaped` | [Player/EscapingAndEscaped.cs](EXILED/Exiled.Events/Patches/Events/Player/EscapingAndEscaped.cs) | Patch already calls LabAPI |
| `Player.Escaping` | `PlayerEvents.Escaping` | [Player/EscapingAndEscaped.cs](EXILED/Exiled.Events/Patches/Events/Player/EscapingAndEscaped.cs) | Patch already calls LabAPI |
| `Player.EscapingPocketDimension` | `PlayerEvents.LeavingPocketDimension` | [Player/EscapingPocketDimension.cs](EXILED/Exiled.Events/Patches/Events/Player/EscapingPocketDimension.cs) | Not settable in LabAPI: `TeleportPosition`. LabAPI uses one event for success and failure |
| `Player.FailingEscapePocketDimension` | `PlayerEvents.LeavingPocketDimension` | [Player/FailingEscapePocketDimension.cs](EXILED/Exiled.Events/Patches/Events/Player/FailingEscapePocketDimension.cs) | LabAPI uses one event for success and failure |
| `Player.Handcuffing` | `PlayerEvents.Cuffing` | [Player/ProcessDisarmMessage.cs](EXILED/Exiled.Events/Patches/Events/Player/ProcessDisarmMessage.cs) | Patch already calls LabAPI |
| `Player.Hurt` | `PlayerEvents.Hurt` | [Player/Hurting.cs](EXILED/Exiled.Events/Patches/Events/Player/Hurting.cs) | Not settable in LabAPI: `DamageHandler`, `HandlerOutput`. EXILED lets plugins change HandlerOutput after damage |
| `Player.InteractingDoor` | `PlayerEvents.InteractingDoor` | [Player/InteractingDoor.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingDoor.cs) | Not settable in LabAPI: `CanInteract`, `Door`. EXILED fires for locked doors and can bypass the lock (CanInteract); patch already calls LabAPI |
| `Player.InteractingLocker` | `PlayerEvents.InteractingLocker` | [Player/InteractingLocker.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingLocker.cs) | Patch already calls LabAPI |
| `Player.InteractingShootingTarget` | `PlayerEvents.InteractingShootingTarget` | [Player/InteractingShootingTarget.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingShootingTarget.cs) | Not settable in LabAPI: `NewAutoResetTime`, `NewMaxHp` |
| `Player.Joined` | `PlayerEvents.Joined` | [Player/Joined.cs](EXILED/Exiled.Events/Patches/Events/Player/Joined.cs) | EXILED fires on ReferenceHub.Start; check where LabAPI fires Joined |
| `Player.Jumping` | `PlayerEvents.Jumped` | [Player/Jumping.cs](EXILED/Exiled.Events/Patches/Events/Player/Jumping.cs) | Not settable in LabAPI: `Direction`, `IsAllowed` (LabAPI cannot cancel), `Speed`. LabAPI is after-only; EXILED lets plugins cancel and change Direction/Speed |
| `Player.Kicked` | `PlayerEvents.Kicked` | [Player/Kicked.cs](EXILED/Exiled.Events/Patches/Events/Player/Kicked.cs) | EXILED patches ServerConsole.Disconnect, so it fires for every disconnect with a reason; LabAPI Kicked fires only for kicks |
| `Player.Kicking` | `PlayerEvents.Kicking` | [Player/Kicking.cs](EXILED/Exiled.Events/Patches/Events/Player/Kicking.cs) | Not settable in LabAPI: `Player`, `Target` |
| `Player.OpeningGenerator` | `PlayerEvents.OpeningGenerator` | [Player/InteractingGenerator.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingGenerator.cs) | Patch already calls LabAPI |
| `Player.PickingUpItem` | `PlayerEvents.PickingUpItem`<br>`PlayerEvents.PickingUpAmmo`<br>`PlayerEvents.PickingUpArmor`<br>`PlayerEvents.PickingUpScp330` | [Player/PickingUp330.cs](EXILED/Exiled.Events/Patches/Events/Player/PickingUp330.cs)<br>[Player/PickingUpAmmo.cs](EXILED/Exiled.Events/Patches/Events/Player/PickingUpAmmo.cs)<br>[Player/PickingUpArmor.cs](EXILED/Exiled.Events/Patches/Events/Player/PickingUpArmor.cs)<br>[Player/PickingUpItem.cs](EXILED/Exiled.Events/Patches/Events/Player/PickingUpItem.cs)<br>[Player/PickingUpScp244.cs](EXILED/Exiled.Events/Patches/Events/Player/PickingUpScp244.cs) | One EXILED event over 4 LabAPI events; 5 patches already call LabAPI |
| `Player.PreAuthenticating` | `PlayerEvents.PreAuthenticating` | [Player/PreAuthenticating.cs](EXILED/Exiled.Events/Patches/Events/Player/PreAuthenticating.cs) | EXILED args have Reject/Delay/Redirect/RejectBanned methods that must be rebuilt on LabAPI's CustomReject/ForceReject |
| `Player.ReceivingVoiceMessage` | `PlayerEvents.ReceivingVoiceMessage` | [Player/ReceivingVoiceMessage.cs](EXILED/Exiled.Events/Patches/Events/Player/ReceivingVoiceMessage.cs) | Patch already calls LabAPI; hot path |
| `Player.RemovedHandcuffs` | `PlayerEvents.Uncuffed` | [Player/ProcessDisarmMessage.cs](EXILED/Exiled.Events/Patches/Events/Player/ProcessDisarmMessage.cs) | Patch already calls LabAPI |
| `Player.RemovingHandcuffs` | `PlayerEvents.Uncuffing` | [Player/ProcessDisarmMessage.cs](EXILED/Exiled.Events/Patches/Events/Player/ProcessDisarmMessage.cs) | Patch already calls LabAPI |
| `Player.RotatingRevolver` | `PlayerEvents.SpinningRevolver` | [Player/RotatingRevolver.cs](EXILED/Exiled.Events/Patches/Events/Player/RotatingRevolver.cs) | Not settable in LabAPI: `Rotations` |
| `Player.SearchingPickup` | `PlayerEvents.SearchingPickup`<br>`PlayerEvents.SearchingAmmo`<br>`PlayerEvents.SearchingArmor` | [Player/SearchingPickupEvent.cs](EXILED/Exiled.Events/Patches/Events/Player/SearchingPickupEvent.cs) | Not settable in LabAPI: `SearchCompletor`, `SearchSession`, `SearchTime`. One EXILED event over 3 LabAPI events |
| `Player.SendingValidCommand` | `ServerEvents.CommandExecuting` | [Player/SendingValidGameConsoleCommand.cs](EXILED/Exiled.Events/Patches/Events/Player/SendingValidGameConsoleCommand.cs)<br>[Player/SendingValidRACommand.cs](EXILED/Exiled.Events/Patches/Events/Player/SendingValidRACommand.cs) | Not settable in LabAPI: `Response`. Patches already call LabAPI (RA + game console) |
| `Player.SentValidCommand` | `ServerEvents.CommandExecuted` | [Player/SendingValidGameConsoleCommand.cs](EXILED/Exiled.Events/Patches/Events/Player/SendingValidGameConsoleCommand.cs)<br>[Player/SendingValidRACommand.cs](EXILED/Exiled.Events/Patches/Events/Player/SendingValidRACommand.cs) | Patches already call LabAPI (RA + game console) |
| `Player.Shooting` | `PlayerEvents.ShootingWeapon` | [Player/Shooting.cs](EXILED/Exiled.Events/Patches/Events/Player/Shooting.cs) | Not settable in LabAPI: `Direction` |
| `Player.Shot` | `PlayerEvents.ShotWeapon` | [Player/Shot.cs](EXILED/Exiled.Events/Patches/Events/Player/Shot.cs) | Not settable in LabAPI: `CanHurt`, `CanSpawnImpactEffects`. EXILED lets plugins change CanHurt; LabAPI is after-only |
| `Player.Spawned` | `PlayerEvents.ChangedRole`<br>`PlayerEvents.Spawned` | [Player/ChangingRoleAndSpawned.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingRoleAndSpawned.cs) | Shared patch that already calls LabAPI with ChangingRole |
| `Player.SpawningRagdoll` | `PlayerEvents.SpawningRagdoll` | [Player/SpawningRagdoll.cs](EXILED/Exiled.Events/Patches/Events/Player/SpawningRagdoll.cs) | Not settable in LabAPI: `DamageHandlerBase`, `Info`, `Nickname`, `Position`, `RagdollScale`, `Role`, `Rotation`, `Scale` |
| `Player.StayingOnEnvironmentalHazard` | `PlayerEvents.StayingInHazard` | [Player/StayingOnEnvironmentalHazard.cs](EXILED/Exiled.Events/Patches/Events/Player/StayingOnEnvironmentalHazard.cs)<br>[Player/StayingOnSinkholeEnvironmentalHazard.cs](EXILED/Exiled.Events/Patches/Events/Player/StayingOnSinkholeEnvironmentalHazard.cs)<br>[Player/StayingOnTantrumEnvironmentalHazard.cs](EXILED/Exiled.Events/Patches/Events/Player/StayingOnTantrumEnvironmentalHazard.cs) | LabAPI passes a list of players per hazard; EXILED fires per player |
| `Player.StoppingGenerator` | `PlayerEvents.DeactivatingGenerator` | [Player/InteractingGenerator.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingGenerator.cs) | Patch already calls LabAPI |
| `Player.ThrowingRequest` | `PlayerEvents.ThrowingProjectile` | [Player/ThrowingRequest.cs](EXILED/Exiled.Events/Patches/Events/Player/ThrowingRequest.cs) | Not settable in LabAPI: `RequestType`, `Throwable` |
| `Player.TogglingNoClip` | `PlayerEvents.TogglingNoclip` | [Player/TogglingNoClip.cs](EXILED/Exiled.Events/Patches/Events/Player/TogglingNoClip.cs) | Patch already calls LabAPI |
| `Player.TogglingRadio` | `PlayerEvents.TogglingRadio` | [Player/TogglingRadio.cs](EXILED/Exiled.Events/Patches/Events/Player/TogglingRadio.cs) | Patch already calls LabAPI |
| `Player.Transmitting` | `PlayerEvents.SendingVoiceMessage` | [Player/VoiceChatting.cs](EXILED/Exiled.Events/Patches/Events/Player/VoiceChatting.cs) | Radio channel only; patch already calls LabAPI |
| `Player.TriggeringTesla` | `PlayerEvents.TriggeringTesla`<br>`PlayerEvents.IdlingTesla` | [Player/TriggeringTesla.cs](EXILED/Exiled.Events/Patches/Events/Player/TriggeringTesla.cs) | Not settable in LabAPI: `DisableTesla`, `IsInHurtingRange`, `IsInIdleRange`, `IsTriggerable`. One EXILED event over 2 LabAPI events; patch already calls LabAPI |
| `Player.UnlockingGenerator` | `PlayerEvents.UnlockingGenerator` | [Player/InteractingGenerator.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingGenerator.cs) | Patch already calls LabAPI |
| `Player.UsingItem` | `PlayerEvents.UsingItem` | [Player/UsingAndCancellingItemUse.cs](EXILED/Exiled.Events/Patches/Events/Player/UsingAndCancellingItemUse.cs) | Not settable in LabAPI: `Cooldown`. Patch already calls LabAPI |
| `Player.UsingItemCompleted` | `PlayerEvents.ItemUsageEffectsApplying` | [Player/UsingItemCompleted.cs](EXILED/Exiled.Events/Patches/Events/Player/UsingItemCompleted.cs) | LabAPI ItemUsageEffectsApplying ("about to complete using an item", cancellable) matches either this or ConsumingItem; check where the game calls it |
| `Player.Verified` | `PlayerEvents.Joined` | [Player/Verified.cs](EXILED/Exiled.Events/Patches/Events/Player/Verified.cs) | EXILED fires on FinalizeAuthentication; only one of Joined/Verified can map to LabAPI Joined |
| `Player.VoiceChatting` | `PlayerEvents.SendingVoiceMessage` | [Player/VoiceChatting.cs](EXILED/Exiled.Events/Patches/Events/Player/VoiceChatting.cs) | Patch already calls LabAPI; hot path |
| `Scp049.ActivatingSense` | `Scp049Events.UsingSense` | [Scp049/ActivatingSense.cs](EXILED/Exiled.Events/Patches/Events/Scp049/ActivatingSense.cs) | Not settable in LabAPI: `Duration`, `FailedCooldown` |
| `Scp049.FinishingSense` | `Scp049Events.SenseLostTarget`<br>`Scp049Events.SenseKilledTarget` | [Scp049/FinishingSense.cs](EXILED/Exiled.Events/Patches/Events/Scp049/FinishingSense.cs) | Not settable in LabAPI: `CooldownTime`, `IsAllowed` (LabAPI cannot cancel). LabAPI is after-only |
| `Scp049.SendingCall` | `Scp049Events.UsingDoctorsCall` | [Scp049/SendingCall.cs](EXILED/Exiled.Events/Patches/Events/Scp049/SendingCall.cs) | Not settable in LabAPI: `Duration` |
| `Scp0492.ConsumedCorpse` | `Scp0492Events.ConsumedCorpse` | [Scp0492/Consumed.cs](EXILED/Exiled.Events/Patches/Events/Scp0492/Consumed.cs) | Not settable in LabAPI: `ConsumeHeal` |
| `Scp079.ChangingCamera` | `Scp079Events.ChangingCamera` | [Scp079/ChangingCamera.cs](EXILED/Exiled.Events/Patches/Events/Scp079/ChangingCamera.cs) | Not settable in LabAPI: `AuxiliaryPowerCost`. Patch already calls LabAPI |
| `Scp079.GainingLevel` | `Scp079Events.LevelingUp` | [Scp079/GainingLevel.cs](EXILED/Exiled.Events/Patches/Events/Scp079/GainingLevel.cs) | Not settable in LabAPI: `NewLevel` |
| `Scp079.InteractingTesla` | `Scp079Events.UsingTesla` | [Scp079/InteractingTesla.cs](EXILED/Exiled.Events/Patches/Events/Scp079/InteractingTesla.cs) | Not settable in LabAPI: `AuxiliaryPowerCost` |
| `Scp079.LockingDown` | `Scp079Events.LockingDownRoom` | [Scp079/LockingDown.cs](EXILED/Exiled.Events/Patches/Events/Scp079/LockingDown.cs) | Not settable in LabAPI: `AuxiliaryPowerCost` |
| `Scp079.Pinging` | `Scp079Events.Pinging` | [Scp079/Pinging.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Pinging.cs) | Not settable in LabAPI: `AuxiliaryPowerCost` |
| `Scp079.RoomBlackout` | `Scp079Events.BlackingOutRoom` | [Scp079/RoomBlackout.cs](EXILED/Exiled.Events/Patches/Events/Scp079/RoomBlackout.cs) | Not settable in LabAPI: `AuxiliaryPowerCost`, `BlackoutDuration`, `Cooldown` |
| `Scp079.ZoneBlackout` | `Scp079Events.BlackingOutZone` | [Scp079/ZoneBlackout.cs](EXILED/Exiled.Events/Patches/Events/Scp079/ZoneBlackout.cs) | Not settable in LabAPI: `AuxiliaryPowerCost`, `BlackoutDuration`, `Cooldown` |
| `Scp096.CalmingDown` | `Scp096Events.ChangingState` | [Scp096/CalmingDown.cs](EXILED/Exiled.Events/Patches/Events/Scp096/CalmingDown.cs) | Not settable in LabAPI: `ShouldClearEnragedTimeLeft`. Generic state event; filter on calm-down |
| `Scp106.ExitStalking` | `Scp106Events.ChangingStalkMode` | [Scp106/ExitStalking.cs](EXILED/Exiled.Events/Patches/Events/Scp106/ExitStalking.cs) | One LabAPI event for enter and exit |
| `Scp106.Stalking` | `Scp106Events.ChangingStalkMode` | [Scp106/Stalking.cs](EXILED/Exiled.Events/Patches/Events/Scp106/Stalking.cs) | Not settable in LabAPI: `MinimumVigor`. One LabAPI event for enter and exit |
| `Scp1509.TriggeringAttack` | `PlayerEvents.ProcessingScp1509Message` | [Scp1509/InspectingAndTriggeringAttack.cs](EXILED/Exiled.Events/Patches/Events/Scp1509/InspectingAndTriggeringAttack.cs) | Generic message event; filter on attack |
| `Scp173.Blinking` | `Scp173Events.Teleporting` | [Scp173/Blinking.cs](EXILED/Exiled.Events/Patches/Events/Scp173/Blinking.cs) | Not settable in LabAPI: `BlinkCooldown` |
| `Scp914.Activating` | `Scp914Events.Activating` | [Scp914/InteractingEvents.cs](EXILED/Exiled.Events/Patches/Events/Scp914/InteractingEvents.cs) | Patch (InteractingEvents) already calls LabAPI |
| `Scp914.ChangingKnobSetting` | `Scp914Events.KnobChanging` | [Scp914/InteractingEvents.cs](EXILED/Exiled.Events/Patches/Events/Scp914/InteractingEvents.cs) | Patch (InteractingEvents) already calls LabAPI |
| `Scp914.UpgradingInventoryItem` | `Scp914Events.ProcessingInventoryItem` | [Scp914/UpgradingPlayer.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradingPlayer.cs) | Patch already calls LabAPI |
| `Scp914.UpgradingPlayer` | `Scp914Events.ProcessingPlayer` | [Scp914/UpgradingPlayer.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradingPlayer.cs) | Not settable in LabAPI: `HeldOnly`, `UpgradeItems`. Patch already calls LabAPI |
| `Scp939.ChangingFocus` | `Scp939Events.Focused` | [Scp939/Focus.cs](EXILED/Exiled.Events/Patches/Events/Scp939/Focus.cs) | Not settable in LabAPI: `IsAllowed` (LabAPI cannot cancel). LabAPI is after-only |
| `Scp939.PlacingAmnesticCloud` | `Scp939Events.CreatingAmnesticCloud` | [Scp939/PlacingAmnesticCloud.cs](EXILED/Exiled.Events/Patches/Events/Scp939/PlacingAmnesticCloud.cs) | Not settable in LabAPI: `Cooldown`, `IsReady` |
| `Scp939.PlacingMimicPoint` | `Scp939Events.MimickingEnvironment` | [Scp939/PlacingMimicPoint.cs](EXILED/Exiled.Events/Patches/Events/Scp939/PlacingMimicPoint.cs) | Not settable in LabAPI: `Position` |
| `Scp939.ValidatingVisibility` | `PlayerEvents.ValidatedVisibility` | [Scp939/ValidatingVisibility.cs](EXILED/Exiled.Events/Patches/Events/Scp939/ValidatingVisibility.cs) | Not settable in LabAPI: `IsAllowed` (LabAPI cannot cancel), `IsLateSeen`. LabAPI is generic player visibility and after-only; EXILED is SCP-939 only |
| `Server.EndingRound` | `ServerEvents.RoundEnding` | [Server/RoundEnd.cs](EXILED/Exiled.Events/Patches/Events/Server/RoundEnd.cs) | Not settable in LabAPI: `ClassList`, `IsForceEnded`. Patch already calls LabAPI |
| `Server.RespawningTeam` | `ServerEvents.WaveRespawning` | [Server/RespawningTeam.cs](EXILED/Exiled.Events/Patches/Events/Server/RespawningTeam.cs) | Not settable in LabAPI: `MaximumRespawnAmount`, `SpawnQueue`, `Wave` |
| `Server.RoundEnded` | `ServerEvents.RoundEnded` | [Server/RoundEnd.cs](EXILED/Exiled.Events/Patches/Events/Server/RoundEnd.cs) | Not settable in LabAPI: `ClassList`, `TimeToRestart`. Patch already calls LabAPI |
| `Server.RoundStarting` | `ServerEvents.RoundStarting` | [Server/RoundStarting.cs](EXILED/Exiled.Events/Patches/Events/Server/RoundStarting.cs) | Not settable in LabAPI: `OriginalTimeLeft`, `TimeLeft`, `TopPlayer` |
| `Server.Unbanned` | `ServerEvents.BanRevoked` | [Server/Unban.cs](EXILED/Exiled.Events/Patches/Events/Server/Unban.cs) | Not settable in LabAPI: `TargetId` |
| `Server.Unbanning` | `ServerEvents.BanRevoking` | [Server/Unban.cs](EXILED/Exiled.Events/Patches/Events/Server/Unban.cs) | Not settable in LabAPI: `TargetId` |

## Group C: EXILED-only, keep the patch (84)

| EXILED event | Patch | Note |
|---|---|---|
| `Item.Cackling` | [Item/Cackling.cs](EXILED/Exiled.Events/Patches/Events/Item/Cackling.cs) |  |
| `Item.ChangingAmmo` | [Item/ChangingAmmo.cs](EXILED/Exiled.Events/Patches/Events/Item/ChangingAmmo.cs) |  |
| `Item.ChangingMicroHIDPickupState` | [Player/ChangingMicroHIDState.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingMicroHIDState.cs) |  |
| `Item.DisruptorFiring` | [Item/DisruptorFiring.cs](EXILED/Exiled.Events/Patches/Events/Item/DisruptorFiring.cs) |  |
| `Item.JailbirdChangedWearState` | [Item/JailbirdWearState.cs](EXILED/Exiled.Events/Patches/Events/Item/JailbirdWearState.cs) |  |
| `Item.JailbirdChangingWearState` | [Item/JailbirdWearState.cs](EXILED/Exiled.Events/Patches/Events/Item/JailbirdWearState.cs) |  |
| `Item.Punching` | [Item/Punching.cs](EXILED/Exiled.Events/Patches/Events/Item/Punching.cs) |  |
| `Item.UsingRadioPickupBattery` | [Item/UsingRadioPickupBattery.cs](EXILED/Exiled.Events/Patches/Events/Item/UsingRadioPickupBattery.cs) |  |
| `Map.AnnouncingChaosEntrance` | [Map/AnnouncingChaosEntrance.cs](EXILED/Exiled.Events/Patches/Events/Map/AnnouncingChaosEntrance.cs) | LabAPI only has the generic CassieQueuingAnnouncement |
| `Map.AnnouncingNtfEntrance` | [Map/AnnouncingNtfEntrance.cs](EXILED/Exiled.Events/Patches/Events/Map/AnnouncingNtfEntrance.cs)<br>[Map/AnnouncingNtfMiniEntrance.cs](EXILED/Exiled.Events/Patches/Events/Map/AnnouncingNtfMiniEntrance.cs) | LabAPI only has the generic CassieQueuingAnnouncement |
| `Map.ChangedIntoGrenade` | [Map/ChangingIntoGrenade.cs](EXILED/Exiled.Events/Patches/Events/Map/ChangingIntoGrenade.cs) |  |
| `Map.ChangingIntoGrenade` | [Map/ChangingIntoGrenade.cs](EXILED/Exiled.Events/Patches/Events/Map/ChangingIntoGrenade.cs) |  |
| `Map.FillingLocker` | [Map/FillingLocker.cs](EXILED/Exiled.Events/Patches/Events/Map/FillingLocker.cs) |  |
| `Map.PlacingPickupIntoPocketDimension` | [Map/PlacingPickupIntoPocketDimension.cs](EXILED/Exiled.Events/Patches/Events/Map/PlacingPickupIntoPocketDimension.cs) |  |
| `Map.Scp244Spawning` | [Map/Scp244Spawning.cs](EXILED/Exiled.Events/Patches/Events/Map/Scp244Spawning.cs) |  |
| `Map.SpawningRoomConnector` | [Map/SpawningRoomConnector.cs](EXILED/Exiled.Events/Patches/Events/Map/SpawningRoomConnector.cs) |  |
| `Map.SpawningTeamVehicle` | [Map/SpawningTeamVehicle.cs](EXILED/Exiled.Events/Patches/Events/Map/SpawningTeamVehicle.cs) |  |
| `Map.TurningOffLights` | [Map/TurningOffLights.cs](EXILED/Exiled.Events/Patches/Events/Map/TurningOffLights.cs) | LabAPI RoomLightChanged is an after event only |
| `Player.ActivatingWorkstation` | [Player/ActivatingWorkstation.cs](EXILED/Exiled.Events/Patches/Events/Player/ActivatingWorkstation.cs) |  |
| `Player.ChangedEmotion` | [Player/Emotion.cs](EXILED/Exiled.Events/Patches/Events/Player/Emotion.cs) |  |
| `Player.ChangedRatio` | [Player/ChangedAspectRatio.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangedAspectRatio.cs) |  |
| `Player.ChangingDangerState` | [Player/ChangingDangerState.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingDangerState.cs) |  |
| `Player.ChangingEmotion` | [Player/Emotion.cs](EXILED/Exiled.Events/Patches/Events/Player/Emotion.cs) |  |
| `Player.ChangingMicroHIDState` | [Player/ChangingMicroHIDState.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingMicroHIDState.cs) |  |
| `Player.ChangingWearables` | [Player/ChangingWearables.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingWearables.cs) |  |
| `Player.DeactivatingWorkstation` | [Player/DeactivatingWorkstation.cs](EXILED/Exiled.Events/Patches/Events/Player/DeactivatingWorkstation.cs) |  |
| `Player.DrinkingCoffee` | [Player/DrinkingCoffee.cs](EXILED/Exiled.Events/Patches/Events/Player/DrinkingCoffee.cs) |  |
| `Player.DroppingNothing` | [Player/DroppingItem.cs](EXILED/Exiled.Events/Patches/Events/Player/DroppingItem.cs) |  |
| `Player.EnteringKillerCollision` | [Player/EnteringKillerCollision.cs](EXILED/Exiled.Events/Patches/Events/Player/EnteringKillerCollision.cs) |  |
| `Player.ExplodingMicroHID` | [Player/ExplodingMicroHID.cs](EXILED/Exiled.Events/Patches/Events/Player/ExplodingMicroHID.cs) |  |
| `Player.Healed` | [Player/Healing.cs](EXILED/Exiled.Events/Patches/Events/Player/Healing.cs) |  |
| `Player.Healing` | [Player/Healing.cs](EXILED/Exiled.Events/Patches/Events/Player/Healing.cs) |  |
| `Player.Hit` | [Player/Hit.cs](EXILED/Exiled.Events/Patches/Events/Player/Hit.cs) |  |
| `Player.Interacted` | [Player/Interacted.cs](EXILED/Exiled.Events/Patches/Events/Player/Interacted.cs) | LabAPI has 8 type-specific Interacted* events, no generic one |
| `Player.InteractingEmergencyButton` | [Player/InteractingEmergencyButton.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingEmergencyButton.cs) |  |
| `Player.Landing` | [Player/Landing.cs](EXILED/Exiled.Events/Patches/Events/Player/Landing.cs) |  |
| `Player.MakingNoise` | [Player/MakingNoise.cs](EXILED/Exiled.Events/Patches/Events/Player/MakingNoise.cs) |  |
| `Player.MicroHIDOpeningDoor` | [Player/MicroHIDOpeningDoor.cs](EXILED/Exiled.Events/Patches/Events/Player/MicroHIDOpeningDoor.cs) |  |
| `Player.PlayingAudioLog` | [Player/PlayingAudioLog.cs](EXILED/Exiled.Events/Patches/Events/Player/PlayingAudioLog.cs) |  |
| `Player.ReceivingGunSound` | [Player/ReceivingGunSound.cs](EXILED/Exiled.Events/Patches/Events/Player/ReceivingGunSound.cs) |  |
| `Player.ReservedSlot` | [Player/ReservedSlotPatch.cs](EXILED/Exiled.Events/Patches/Events/Player/ReservedSlotPatch.cs) |  |
| `Player.SavingByAntiScp207` | [Player/SavingByAntiScp207.cs](EXILED/Exiled.Events/Patches/Events/Player/SavingByAntiScp207.cs) |  |
| `Player.Scp1576TransmissionEnded` | [Player/Scp1576TransmissionEnded.cs](EXILED/Exiled.Events/Patches/Events/Player/Scp1576TransmissionEnded.cs) |  |
| `Player.SendingGunSound` | [Player/SendingGunSound.cs](EXILED/Exiled.Events/Patches/Events/Player/SendingGunSound.cs) |  |
| `Player.TogglingOverwatch` | [Player/TogglingOverwatch.cs](EXILED/Exiled.Events/Patches/Events/Player/TogglingOverwatch.cs) |  |
| `Player.UsingMicroHIDEnergy` | [Player/UsingMicroHIDEnergy.cs](EXILED/Exiled.Events/Patches/Events/Player/UsingMicroHIDEnergy.cs) |  |
| `Scp0492.TriggeringBloodlust` | [Scp0492/TriggeringBloodlustEvent.cs](EXILED/Exiled.Events/Patches/Events/Scp0492/TriggeringBloodlustEvent.cs) |  |
| `Scp079.ChangingSpeakerStatus` | [Scp079/ChangingSpeakerStatus.cs](EXILED/Exiled.Events/Patches/Events/Scp079/ChangingSpeakerStatus.cs) | LabAPI Scp079SpeakerChanged is a different thing (nearest speaker on camera switch) |
| `Scp079.ElevatorTeleporting` | [Scp079/ElevatorTeleporting.cs](EXILED/Exiled.Events/Patches/Events/Scp079/ElevatorTeleporting.cs) |  |
| `Scp079.TriggeringDoor` | [Scp079/TriggeringDoor.cs](EXILED/Exiled.Events/Patches/Events/Scp079/TriggeringDoor.cs) | EXILED is door open/close; LabAPI only has lock/unlock (Scp079LockingDoor/UnlockingDoor) |
| `Scp096.RemovingTarget` | [Scp096/RemovingTarget.cs](EXILED/Exiled.Events/Patches/Events/Scp096/RemovingTarget.cs) |  |
| `Scp1344.ChangedStatus` | [Scp1344/Status.cs](EXILED/Exiled.Events/Patches/Events/Scp1344/Status.cs) |  |
| `Scp1344.ChangingStatus` | [Scp1344/Status.cs](EXILED/Exiled.Events/Patches/Events/Scp1344/Status.cs) |  |
| `Scp1344.Deactivated` | [Scp1344/Deactivating.cs](EXILED/Exiled.Events/Patches/Events/Scp1344/Deactivating.cs) |  |
| `Scp1344.Deactivating` | [Scp1344/Deactivating.cs](EXILED/Exiled.Events/Patches/Events/Scp1344/Deactivating.cs) |  |
| `Scp1344.TryingDeactivating` | [Scp1344/Deactivating.cs](EXILED/Exiled.Events/Patches/Events/Scp1344/Deactivating.cs) |  |
| `Scp1507.AttackingDoor` | [Scp1507/AttackingDoor.cs](EXILED/Exiled.Events/Patches/Events/Scp1507/AttackingDoor.cs) |  |
| `Scp1507.Screaming` | [Scp1507/Scream.cs](EXILED/Exiled.Events/Patches/Events/Scp1507/Scream.cs) |  |
| `Scp1507.SpawningFlamingos` | [Scp1507/SpawningFlamingos.cs](EXILED/Exiled.Events/Patches/Events/Scp1507/SpawningFlamingos.cs) |  |
| `Scp1507.UsingTape` | [Scp1507/TapeUsing.cs](EXILED/Exiled.Events/Patches/Events/Scp1507/TapeUsing.cs) |  |
| `Scp173.BeingObserved` | [Scp173/BeingObserved.cs](EXILED/Exiled.Events/Patches/Events/Scp173/BeingObserved.cs) |  |
| `Scp173.BlinkingRequest` | [Scp173/BlinkingRequest.cs](EXILED/Exiled.Events/Patches/Events/Scp173/BlinkingRequest.cs) |  |
| `Scp244.DamagingScp244` | [Scp244/DamagingScp244.cs](EXILED/Exiled.Events/Patches/Events/Scp244/DamagingScp244.cs) |  |
| `Scp244.OpeningScp244` | [Scp244/UpdateScp244.cs](EXILED/Exiled.Events/Patches/Events/Scp244/UpdateScp244.cs) |  |
| `Scp244.UsingScp244` | [Scp244/UsingScp244.cs](EXILED/Exiled.Events/Patches/Events/Scp244/UsingScp244.cs) |  |
| `Scp2536.FindingPosition` | [Scp2536/FindingPosition.cs](EXILED/Exiled.Events/Patches/Events/Scp2536/FindingPosition.cs) |  |
| `Scp2536.FoundPosition` | [Scp2536/FoundPosition.cs](EXILED/Exiled.Events/Patches/Events/Scp2536/FoundPosition.cs) |  |
| `Scp2536.GrantingGift` | [Scp2536/GrantingGift.cs](EXILED/Exiled.Events/Patches/Events/Scp2536/GrantingGift.cs) |  |
| `Scp2536.OpeningGift` | [Scp2536/OpeningGift.cs](EXILED/Exiled.Events/Patches/Events/Scp2536/OpeningGift.cs) |  |
| `Scp3114.Slapped` | [Scp3114/Slapped.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Slapped.cs) |  |
| `Scp3114.TryUseBody` | [Scp3114/TryUseBody.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/TryUseBody.cs) |  |
| `Scp3114.VoiceLines` | [Scp3114/VoiceLines.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/VoiceLines.cs) |  |
| `Scp330.DroppingScp330` | [Scp330/DroppingCandy.cs](EXILED/Exiled.Events/Patches/Events/Scp330/DroppingCandy.cs) |  |
| `Scp330.EatenScp330` | [Scp330/EatingScp330.cs](EXILED/Exiled.Events/Patches/Events/Scp330/EatingScp330.cs) |  |
| `Scp330.EatingScp330` | [Scp330/EatingScp330.cs](EXILED/Exiled.Events/Patches/Events/Scp330/EatingScp330.cs) |  |
| `Scp559.Interacting` | [Scp559/Interacting.cs](EXILED/Exiled.Events/Patches/Events/Scp559/Interacting.cs) |  |
| `Scp559.Spawning` | [Scp559/Spawning.cs](EXILED/Exiled.Events/Patches/Events/Scp559/Spawning.cs) |  |
| `Scp939.PlayingFootstep` | [Scp939/PlayingFootstep.cs](EXILED/Exiled.Events/Patches/Events/Scp939/PlayingFootstep.cs) |  |
| `Scp939.PlayingSound` | [Scp939/PlayingSound.cs](EXILED/Exiled.Events/Patches/Events/Scp939/PlayingSound.cs) |  |
| `Scp939.PlayingVoice` | [Scp939/PlayingVoice.cs](EXILED/Exiled.Events/Patches/Events/Scp939/PlayingVoice.cs) |  |
| `Scp939.SavingVoice` | [Scp939/SavingVoice.cs](EXILED/Exiled.Events/Patches/Events/Scp939/SavingVoice.cs) |  |
| `Scp939.UpdatedCloudState` | [Scp939/CreatedAmnesticCloud.cs](EXILED/Exiled.Events/Patches/Events/Scp939/CreatedAmnesticCloud.cs) |  |
| `Server.AddingUnitName` | [Server/AddingUnitName.cs](EXILED/Exiled.Events/Patches/Events/Server/AddingUnitName.cs) |  |
| `Server.ChoosingStartTeamQueue` | [Server/ChoosingStartTeamQueue.cs](EXILED/Exiled.Events/Patches/Events/Server/ChoosingStartTeamQueue.cs) |  |

## Keep: no patch involved (14)

| EXILED event | Source |
|---|---|
| `Map.Generated` | LabAPI MapGenerated exists if you want it |
| `Map.PickupAdded` | LabAPI PickupCreated exists |
| `Map.PickupDestroyed` | LabAPI PickupDestroyed exists |
| `Player.ItemAdded` | game delegate InventoryExtensions.OnItemAdded |
| `Player.ItemRemoved` | game delegate InventoryExtensions.OnItemRemoved |
| `Server.AllPlayersSpawned` | game delegate RoleAssigner.OnPlayersSpawned |
| `Server.ReloadedConfigs` | EXILED-internal |
| `Server.ReloadedGameplay` | EXILED-internal |
| `Server.ReloadedPermissions` | EXILED-internal |
| `Server.ReloadedPlugins` | EXILED-internal |
| `Server.ReloadedRA` | EXILED-internal |
| `Server.ReloadedTranslations` | EXILED-internal |
| `Server.RespawnedTeam` | game delegate WaveManager.OnWaveSpawned |
| `Server.RoundStarted` | game delegate CharacterClassManager.OnRoundStarted |

## Done: already backed by LabAPI (14)

| EXILED event | LabAPI event |
|---|---|
| `Map.SpawningGrenadeEffect` | `ServerEvents.ProjectileExploding` |
| `Player.FlippingCoin` | `PlayerEvents.FlippingCoin` |
| `Player.ReloadedWeapon` | `PlayerEvents.ReloadedWeapon` |
| `Player.ReloadingWeapon` | `PlayerEvents.ReloadingWeapon` |
| `Player.ShowingHitMarker` | `PlayerEvents.SendingHitmarker` |
| `Player.UnloadedWeapon` | `PlayerEvents.UnloadedWeapon` |
| `Player.UnloadingWeapon` | `PlayerEvents.UnloadingWeapon` |
| `Scp096.AddingTarget` | `Scp096Events.AddingTarget` |
| `Scp127.GainedExperience` | `Scp127Events.GainExperience` |
| `Scp127.GainingExperience` | `Scp127Events.GainingExperience` |
| `Scp127.Talked` | `Scp127Events.Talked` |
| `Scp127.Talking` | `Scp127Events.Talking` |
| `Scp173.PlacingTantrum` | `Scp173Events.CreatingTantrum` |
| `Warhead.Stopping` | `WarheadEvents.Stopping` |

## Patch files that become deletable after group A (75)

- [Events/Item/ChangingAttachments.cs](EXILED/Exiled.Events/Patches/Events/Item/ChangingAttachments.cs)
- [Events/Item/Inspect.cs](EXILED/Exiled.Events/Patches/Events/Item/Inspect.cs)
- [Events/Item/KeycardInteracting.cs](EXILED/Exiled.Events/Patches/Events/Item/KeycardInteracting.cs)
- [Events/Item/ReceivingPreference.cs](EXILED/Exiled.Events/Patches/Events/Item/ReceivingPreference.cs)
- [Events/Map/Decontaminating.cs](EXILED/Exiled.Events/Patches/Events/Map/Decontaminating.cs)
- [Events/Map/ElevatorSequencesUpdated.cs](EXILED/Exiled.Events/Patches/Events/Map/ElevatorSequencesUpdated.cs)
- [Events/Map/GeneratorActivating.cs](EXILED/Exiled.Events/Patches/Events/Map/GeneratorActivating.cs)
- [Events/Player/ActivatingWarheadPanel.cs](EXILED/Exiled.Events/Patches/Events/Player/ActivatingWarheadPanel.cs)
- [Events/Player/Aiming.cs](EXILED/Exiled.Events/Patches/Events/Player/Aiming.cs)
- [Events/Player/ChangedItem.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangedItem.cs)
- [Events/Player/ChangedRoom.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangedRoom.cs)
- [Events/Player/ChangingDisruptorMode.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingDisruptorMode.cs)
- [Events/Player/ChangingGroup.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingGroup.cs)
- [Events/Player/ChangingMoveState.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingMoveState.cs)
- [Events/Player/ChangingNickname.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingNickname.cs)
- [Events/Player/ChangingSpectatedPlayerPatch.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingSpectatedPlayerPatch.cs)
- [Events/Player/DamagingDoor.cs](EXILED/Exiled.Events/Patches/Events/Player/DamagingDoor.cs)
- [Events/Player/DamagingWindow.cs](EXILED/Exiled.Events/Patches/Events/Player/DamagingWindow.cs)
- [Events/Player/DroppingAmmo.cs](EXILED/Exiled.Events/Patches/Events/Player/DroppingAmmo.cs)
- [Events/Player/DryFire.cs](EXILED/Exiled.Events/Patches/Events/Player/DryFire.cs)
- [Events/Player/EnteringPocketDimension.cs](EXILED/Exiled.Events/Patches/Events/Player/EnteringPocketDimension.cs)
- [Events/Player/EnteringSinkholeEnvironmentalHazard.cs](EXILED/Exiled.Events/Patches/Events/Player/EnteringSinkholeEnvironmentalHazard.cs)
- [Events/Player/EnteringTantrumEnvironmentalHazard.cs](EXILED/Exiled.Events/Patches/Events/Player/EnteringTantrumEnvironmentalHazard.cs)
- [Events/Player/ExitingSinkholeEnvironmentalHazard.cs](EXILED/Exiled.Events/Patches/Events/Player/ExitingSinkholeEnvironmentalHazard.cs)
- [Events/Player/ExitingTantrumEnvironmentalHazard.cs](EXILED/Exiled.Events/Patches/Events/Player/ExitingTantrumEnvironmentalHazard.cs)
- [Events/Player/InteractingElevator.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingElevator.cs)
- [Events/Player/IntercomSpeaking.cs](EXILED/Exiled.Events/Patches/Events/Player/IntercomSpeaking.cs)
- [Events/Player/IssuingMute.cs](EXILED/Exiled.Events/Patches/Events/Player/IssuingMute.cs)
- [Events/Player/Left.cs](EXILED/Exiled.Events/Patches/Events/Player/Left.cs)
- [Events/Player/ReceivingStatusEffect.cs](EXILED/Exiled.Events/Patches/Events/Player/ReceivingStatusEffect.cs)
- [Events/Player/RevokingMute.cs](EXILED/Exiled.Events/Patches/Events/Player/RevokingMute.cs)
- [Events/Player/SendingAdminChatMessage.cs](EXILED/Exiled.Events/Patches/Events/Player/SendingAdminChatMessage.cs)
- [Events/Player/Spawning.cs](EXILED/Exiled.Events/Patches/Events/Player/Spawning.cs)
- [Events/Player/ThrownProjectile.cs](EXILED/Exiled.Events/Patches/Events/Player/ThrownProjectile.cs)
- [Events/Player/TogglingFlashlight.cs](EXILED/Exiled.Events/Patches/Events/Player/TogglingFlashlight.cs)
- [Events/Player/TogglingWeaponFlashlight.cs](EXILED/Exiled.Events/Patches/Events/Player/TogglingWeaponFlashlight.cs)
- [Events/Player/UsedItemByHolstering.cs](EXILED/Exiled.Events/Patches/Events/Player/UsedItemByHolstering.cs)
- [Events/Player/UsingRadioBattery.cs](EXILED/Exiled.Events/Patches/Events/Player/UsingRadioBattery.cs)
- [Events/Scp049/Attacking.cs](EXILED/Exiled.Events/Patches/Events/Scp049/Attacking.cs)
- [Events/Scp049/FinishingRecall.cs](EXILED/Exiled.Events/Patches/Events/Scp049/FinishingRecall.cs)
- [Events/Scp049/StartingRecall.cs](EXILED/Exiled.Events/Patches/Events/Scp049/StartingRecall.cs)
- [Events/Scp0492/Consuming.cs](EXILED/Exiled.Events/Patches/Events/Scp0492/Consuming.cs)
- [Events/Scp079/GainingExperience.cs](EXILED/Exiled.Events/Patches/Events/Scp079/GainingExperience.cs)
- [Events/Scp079/Lost.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Lost.cs)
- [Events/Scp079/Recontain.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Recontain.cs)
- [Events/Scp079/Recontaining.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Recontaining.cs)
- [Events/Scp096/Charging.cs](EXILED/Exiled.Events/Patches/Events/Scp096/Charging.cs)
- [Events/Scp096/Enraging.cs](EXILED/Exiled.Events/Patches/Events/Scp096/Enraging.cs)
- [Events/Scp096/StartPryingGate.cs](EXILED/Exiled.Events/Patches/Events/Scp096/StartPryingGate.cs)
- [Events/Scp096/TryingNotToCry.cs](EXILED/Exiled.Events/Patches/Events/Scp096/TryingNotToCry.cs)
- [Events/Scp106/Attacking.cs](EXILED/Exiled.Events/Patches/Events/Scp106/Attacking.cs)
- [Events/Scp106/Teleporting.cs](EXILED/Exiled.Events/Patches/Events/Scp106/Teleporting.cs)
- [Events/Scp1509/Resurrecting.cs](EXILED/Exiled.Events/Patches/Events/Scp1509/Resurrecting.cs)
- [Events/Scp173/Observers.cs](EXILED/Exiled.Events/Patches/Events/Scp173/Observers.cs)
- [Events/Scp173/UsingBreakneckSpeeds.cs](EXILED/Exiled.Events/Patches/Events/Scp173/UsingBreakneckSpeeds.cs)
- [Events/Scp3114/Dancing.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Dancing.cs)
- [Events/Scp3114/Disguising.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Disguising.cs)
- [Events/Scp3114/Revealing.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Revealing.cs)
- [Events/Scp3114/Strangling.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Strangling.cs)
- [Events/Scp330/InteractingScp330.cs](EXILED/Exiled.Events/Patches/Events/Scp330/InteractingScp330.cs)
- [Events/Scp914/UpgradedPickup.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradedPickup.cs)
- [Events/Scp914/UpgradedPlayer.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradedPlayer.cs)
- [Events/Scp914/UpgradingPickup.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradingPickup.cs)
- [Events/Scp939/Clawed.cs](EXILED/Exiled.Events/Patches/Events/Scp939/Clawed.cs)
- [Events/Scp939/Lunge.cs](EXILED/Exiled.Events/Patches/Events/Scp939/Lunge.cs)
- [Events/Scp939/PlacedAmnesticCloud.cs](EXILED/Exiled.Events/Patches/Events/Scp939/PlacedAmnesticCloud.cs)
- [Events/Server/CompletingObjective.cs](EXILED/Exiled.Events/Patches/Events/Server/CompletingObjective.cs)
- [Events/Server/Reporting.cs](EXILED/Exiled.Events/Patches/Events/Server/Reporting.cs)
- [Events/Server/RestartingRound.cs](EXILED/Exiled.Events/Patches/Events/Server/RestartingRound.cs)
- [Events/Server/SelectingRespawnTeam.cs](EXILED/Exiled.Events/Patches/Events/Server/SelectingRespawnTeam.cs)
- [Events/Server/WaitingForPlayers.cs](EXILED/Exiled.Events/Patches/Events/Server/WaitingForPlayers.cs)
- [Events/Warhead/ChangingLeverStatus.cs](EXILED/Exiled.Events/Patches/Events/Warhead/ChangingLeverStatus.cs)
- [Events/Warhead/DeadmanSwitchStart.cs](EXILED/Exiled.Events/Patches/Events/Warhead/DeadmanSwitchStart.cs)
- [Events/Warhead/Detonation.cs](EXILED/Exiled.Events/Patches/Events/Warhead/Detonation.cs)
- [Events/Warhead/Starting.cs](EXILED/Exiled.Events/Patches/Events/Warhead/Starting.cs)

## Patch files that serve an A event but cannot be deleted yet (4)

- [Events/Player/DroppingItem.cs](EXILED/Exiled.Events/Patches/Events/Player/DroppingItem.cs): also serves `Player.DroppingNothing` (C)
- [Events/Player/DyingAndDied.cs](EXILED/Exiled.Events/Patches/Events/Player/DyingAndDied.cs): also serves `Player.Died` (B)
- [Events/Player/Hurting.cs](EXILED/Exiled.Events/Patches/Events/Player/Hurting.cs): also serves `Player.Hurt` (B)
- [Events/Player/SpawningRagdoll.cs](EXILED/Exiled.Events/Patches/Events/Player/SpawningRagdoll.cs): also serves `Player.SpawningRagdoll` (B)
