# EXILED → LabAPI event migration table

Source: EXILED branch `15.0Events` (commit `7d208474`), compared with LabAPI branch `public-beta` on 2026-12-10. Updated on 2026-12-11 after group A was migrated, again after the group B events whose patch only re-raised the event beside the LabAPI call were moved to LabAPI, again after the remaining group B rows were rechecked against the game IL, and again after the patches that failed on the 15.0 game build were fixed. Each EXILED event is matched to the LabAPI event that fires for the same game action. Group A and B were decided by comparing the **settable properties** of both event args classes, plus known differences in when the event fires.

## Groups

| Group | Meaning | Events |
|---|---|---|
| **A** | Switch to LabAPI. Every property EXILED lets plugins change can be written back to the LabAPI args. Delete the patch. | 0 |
| **B** | LabAPI has the event, but something is lost: a settable property, cancelling, one-to-many mapping, or a patch that already calls LabAPI. Keep the patch until the gap is solved. | 90 |
| **C** | EXILED-only. No LabAPI event exists. Keep the patch. | 84 |
| Keep | No Harmony patch to delete: fed by a game delegate or EXILED itself. | 14 |
| Done | Backed by LabAPI through a bridge (Scp127 pattern). | 104 |
| | **Total** | **292** |

Group A is done: **53 patch files** were deleted and 5 were trimmed to the part that serves a B or C event. Moving 23 group B events whose patch already called LabAPI deleted 10 more and trimmed 2. A recheck of the remaining B rows moved 9 more events and deleted 13 more files (76 deleted and 7 trimmed in all).

**Limits of this table:**

- **Where the event fires.** Checked against the 15.0 game IL for every former group A event. Differences that remain for migrated events are listed in the **Done** table.
- **Read-only data LabAPI lacks.** Only settable properties are compared. A read-only EXILED property that LabAPI cannot supply (for example `Banned.IsForced`) was only caught where noted by hand.
- **Mutable collections.** Lists and dictionaries that plugins edit in place (for example `ExplodingGrenade` targets, `RespawningTeam.SpawnQueue`) are not counted as settable on either side.
- **Public handler methods.** 86 `Handlers.*.OnX` methods of migrated events now take the LabAPI args instead of the EXILED args, and `Item.OnSwinging`, `Item.OnChargingJailbird` and `Item.OnJailbirdChargeComplete` were replaced by one `Item.OnProcessingJailbirdMessage`. A plugin that raises one of these events by calling `OnX` directly will no longer compile. Subscribing to the events is unchanged.
- **Stable vs beta.** LabAPI `public-beta` is assumed to match the `LabApi.dll` the 15.0 game build ships.

## Group A: switch to LabAPI and delete the patch (0)

All 87 events that were here are handled on `15.0Events`: 58 now run on LabAPI (see **Done**), 29 moved to **Group B** because LabAPI fires in fewer cases, at a different stage, or without data EXILED exposes.

## Group B: LabAPI exists, gap to solve first (90)

29 of these were in group A and moved here after their call sites were checked against the 15.0 game IL. The 22 events whose only gap was that their patch already raised the event beside the LabAPI call moved to **Done** on 2026-12-11. `Player.UsingItem` followed: the one property it loses, `Cooldown`, already did nothing on 15.0. A recheck of every remaining row moved 9 more events to **Done**, where the gap was only a filter, a fan-out or a wrong LabAPI match, and corrected the gap text of several rows below. The rows that still say "Patch already calls LabAPI" also lose a settable property or data, so they stay here.

| EXILED event | LabAPI event | Patch | Gap |
|---|---|---|---|
| `Cassie.SendingCassieMessage` | `ServerEvents.CassieQueuingAnnouncement` | [Cassie/SendingCassieMessage.cs](EXILED/Exiled.Events/Patches/Events/Cassie/SendingCassieMessage.cs) | Not settable in LabAPI: `CustomSubtitles`, `GlitchScale`, `IsCustomAnnouncement`, `MakeHold`, `MakeNoise`, `SubtitleSource`, `Words` |
| `Item.KeycardInteracting` | `ServerEvents.ThrownKeycardInteractingDoor` | [Item/KeycardInteracting.cs](EXILED/Exiled.Events/Patches/Events/Item/KeycardInteracting.cs) | The EXILED patch rewrites the lock check so the event fires for locked doors (IsAllowed = unlocked && permission). LabAPI returns before its event when the door is locked or not interactable. |
| `Map.AnnouncingDecontamination` | `ServerEvents.LczDecontaminationAnnounced` | [Map/AnnouncingDecontamination.cs](EXILED/Exiled.Events/Patches/Events/Map/AnnouncingDecontamination.cs) | LabAPI is the after event; EXILED fires before the announcement 15.0 removed the fields the old patch read from `UpdateSpeaker`; the patch now sits in `UpdateCountdown`, before the announcement is sent. |
| `Map.AnnouncingScpTermination` | `ServerEvents.CassieQueuingScpTermination` | [Map/AnnouncingScpTermination.cs](EXILED/Exiled.Events/Patches/Events/Map/AnnouncingScpTermination.cs) | The EXILED patch was rewritten for 15.0 (see **Patches fixed for the 15.0 game build**). LabAPI CassieQueuingScpTermination fires when the announcement is queued and lets plugins change `Announcement` (EXILED's `TerminationCause`), but it does not fire for an SCP added to an announcement that is already queued. `DamageHandler` is not applied by the patch. |
| `Map.ExplodingGrenade` | `ServerEvents.ProjectileExploding`<br>`ServerEvents.ExplosionSpawning` | [Map/BreakingScp2176.cs](EXILED/Exiled.Events/Patches/Events/Map/BreakingScp2176.cs)<br>[Map/ExplodingFragGrenade.cs](EXILED/Exiled.Events/Patches/Events/Map/ExplodingFragGrenade.cs) | EXILED exposes a mutable target list; ProjectileExploding is already used by the SpawningGrenadeEffect bridge |
| `Map.Generating` | `ServerEvents.MapGenerating` | [Map/Generating.cs](EXILED/Exiled.Events/Patches/Events/Map/Generating.cs) | Not settable in LabAPI: `TargetEzLayout`, `TargetHczLayout`, `TargetLczLayout`. Patch already calls LabAPI |
| `Map.PlacingBulletHole` | `PlayerEvents.PlacingBulletHole` | [Map/PlacingBulletHole.cs](EXILED/Exiled.Events/Patches/Events/Map/PlacingBulletHole.cs) | Not settable in LabAPI: `Rotation` |
| `Map.SpawningItem` | `ServerEvents.ItemSpawning` | [Map/SpawningItem.cs](EXILED/Exiled.Events/Patches/Events/Map/SpawningItem.cs) | Not settable in LabAPI: `ShouldInitiallySpawn`, `TriggerDoor` |
| `Player.Banned` | `PlayerEvents.Banned`<br>`ServerEvents.BanIssued` | [Player/Banned.cs](EXILED/Exiled.Events/Patches/Events/Player/Banned.cs) | LabAPI has no IsForced; PlayerBanned has no BanDetails |
| `Player.Banning` | `PlayerEvents.Banning` | [Player/Banning.cs](EXILED/Exiled.Events/Patches/Events/Player/Banning.cs) | Not settable in LabAPI: `Player`, `Target` |
| `Player.ChangedItem` | `PlayerEvents.ChangedItem` | [Player/ChangedItem.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangedItem.cs) | The patch is on Inventory.CurInstance's setter, so it also fires when a held item is consumed or destroyed; LabAPI fires only in ServerSelectItem. |
| `Player.ChangingItem` | `PlayerEvents.ChangingItem` | [Player/ChangingItem.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingItem.cs) | Not settable in LabAPI: `Item` |
| `Player.ChangingRole` | `PlayerEvents.ChangingRole` | [Player/ChangingRoleAndSpawned.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingRoleAndSpawned.cs) | Not settable in LabAPI: `ShouldPreserveInventory`. Shared patch that already calls LabAPI; inventory/ammo/spawn flags handling |
| `Player.ConsumingItem` | `PlayerEvents.ItemUsageEffectsApplying` | [Player/ConsumingItem.cs](EXILED/Exiled.Events/Patches/Events/Player/ConsumingItem.cs) | EXILED patches Consumable.ActivateEffects, which also runs from EquipUpdate and OnRemoved; LabAPI ItemUsageEffectsApplying only fires when a use completes (UsableItemsController.Update). |
| `Player.DamagingDoor` | `PlayerEvents.DoorDamaging` | [Player/DamagingDoor.cs](EXILED/Exiled.Events/Patches/Events/Player/DamagingDoor.cs) | Patch is always on (no EventPatch) because it carries the fix for NW issue 817 (damage <= 0); LabAPI has no Footprint, only the hub. The EXILED patch was fixed for 15.0 and now runs right after LabAPI's DoorDamaging. |
| `Player.DamagingShootingTarget` | `PlayerEvents.DamagingShootingTarget` | [Player/DamagingShootingTarget.cs](EXILED/Exiled.Events/Patches/Events/Player/DamagingShootingTarget.cs) | Not settable in LabAPI: `Distance` |
| `Player.DamagingWindow` | `PlayerEvents.DamagingWindow` | [Player/DamagingWindow.cs](EXILED/Exiled.Events/Patches/Events/Player/DamagingWindow.cs) | After LabAPI's event the game keeps its own damage value and handler, so EXILED's Handler/Damage changes would be ignored. The EXILED patch was fixed for 15.0 (`BreakableGlass.Damage` returns `bool` now). |
| `Player.Destroying` | `PlayerEvents.Leaving` | [Player/Destroying.cs](EXILED/Exiled.Events/Patches/Events/Player/Destroying.cs) | EXILED fires on ReferenceHub.OnDestroy (also for dummies/host) |
| `Player.Died` | `PlayerEvents.Death` | [Player/Died.cs](EXILED/Exiled.Events/Patches/Events/Player/Died.cs) | Fires at the same spot as LabAPI Death (end of KillPlayer), and `DamageHandler` is not applied by the patch. LabAPI Death has no ragdoll; a bridge would have to take it from LabAPI SpawnedRagdoll, which fires inside KillPlayer. |
| `Player.DroppedAmmo` | `PlayerEvents.DroppedAmmo` | [Player/DroppingAmmo.cs](EXILED/Exiled.Events/Patches/Events/Player/DroppingAmmo.cs) | LabAPI ignores Amount/Type changes in ServerDropAmmo and fires DroppedAmmo once per pickup (EXILED gives the whole list). The EXILED patch still matches 15.0. |
| `Player.DroppingAmmo` | `PlayerEvents.DroppingAmmo` | [Player/DroppingAmmo.cs](EXILED/Exiled.Events/Patches/Events/Player/DroppingAmmo.cs) | LabAPI ignores Amount/Type changes in ServerDropAmmo and fires DroppedAmmo once per pickup (EXILED gives the whole list). The EXILED patch still matches 15.0. |
| `Player.DryfiringWeapon` | `PlayerEvents.DryFiringWeapon` | [Player/DryFire.cs](EXILED/Exiled.Events/Patches/Events/Player/DryFire.cs) | LabAPI does not fire for the shotgun (PumpActionModule.ShootOneBarrel); EXILED does. |
| `Player.EarningAchievement` | `PlayerEvents.ReceivedAchievement` | [Player/EarningAchievement.cs](EXILED/Exiled.Events/Patches/Events/Player/EarningAchievement.cs) | Not settable in LabAPI: `IsAllowed` (LabAPI cannot cancel). LabAPI is the after event only |
| `Player.EnteringPocketDimension` | `PlayerEvents.EnteringPocketDimension` | [Player/EnteringPocketDimension.cs](EXILED/Exiled.Events/Patches/Events/Player/EnteringPocketDimension.cs) | LabAPI fires when the PocketCorroding effect is enabled and has no SCP-106; EXILED exposes Scp106. |
| `Player.EscapingPocketDimension` | `PlayerEvents.LeavingPocketDimension` | [Player/EscapingPocketDimension.cs](EXILED/Exiled.Events/Patches/Events/Player/EscapingPocketDimension.cs) | Not settable in LabAPI: `TeleportPosition`. LabAPI uses one event for success and failure |
| `Player.Hurt` | `PlayerEvents.Hurt` | [Player/Hurt.cs](EXILED/Exiled.Events/Patches/Events/Player/Hurt.cs) | Not settable in LabAPI: `DamageHandler`, `HandlerOutput`. EXILED lets plugins change HandlerOutput after damage |
| `Player.InteractingDoor` | `PlayerEvents.InteractingDoor` | [Player/InteractingDoor.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingDoor.cs) | Not settable in LabAPI: `CanInteract`, `Door`. EXILED fires for locked doors and can bypass the lock (CanInteract); patch already calls LabAPI |
| `Player.InteractingElevator` | `PlayerEvents.InteractingElevator` | [Player/InteractingElevator.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingElevator.cs) | EXILED exposes IsCalledFromInside (separate door and chamber patches); LabAPI fires once in ElevatorChamber.ServerInteract with a panel but no inside/outside flag. |
| `Player.InteractingShootingTarget` | `PlayerEvents.InteractingShootingTarget` | [Player/InteractingShootingTarget.cs](EXILED/Exiled.Events/Patches/Events/Player/InteractingShootingTarget.cs) | Not settable in LabAPI: `NewAutoResetTime`, `NewMaxHp` |
| `Player.IssuingMute` | `PlayerEvents.Muting` | [Player/IssuingMute.cs](EXILED/Exiled.Events/Patches/Events/Player/IssuingMute.cs) | LabAPI fires only from the RA mute commands, and the game ignores a changed IsIntercom there (the commands pass a constant). The EXILED patch on VoiceChatMutes.IssueLocalMute also covers EXILED's Player.Mute() and writes IsIntercom back. It fires after the mute ID is built, so a changed IsIntercom changes the voice flag but not the saved ID (this was already the case). |
| `Player.Joined` | `PlayerEvents.Joined` | [Player/Joined.cs](EXILED/Exiled.Events/Patches/Events/Player/Joined.cs) | Always-on patch on ReferenceHub.Start that also creates the EXILED Player; LabAPI Joined fires later, at authentication. |
| `Player.Jumping` | `PlayerEvents.Jumped` | [Player/Jumping.cs](EXILED/Exiled.Events/Patches/Events/Player/Jumping.cs) | Not settable in LabAPI: `Direction`, `IsAllowed` (LabAPI cannot cancel), `Speed`. LabAPI is after-only; EXILED lets plugins cancel and change Direction/Speed |
| `Player.Kicked` | `PlayerEvents.Kicked` | [Player/Kicked.cs](EXILED/Exiled.Events/Patches/Events/Player/Kicked.cs) | EXILED patches ServerConsole.Disconnect, so it fires for every disconnect with a reason; LabAPI Kicked fires only for kicks |
| `Player.Kicking` | `PlayerEvents.Kicking` | [Player/Kicking.cs](EXILED/Exiled.Events/Patches/Events/Player/Kicking.cs) | Not settable in LabAPI: `Player`, `Target` |
| `Player.Left` | `PlayerEvents.Left` | [Player/Left.cs](EXILED/Exiled.Events/Patches/Events/Player/Left.cs) | Always-on patch (logs the disconnect, skips the host) on OnServerDisconnect; LabAPI fires later in ReferenceHub.OnDestroy, alongside EXILED's own player cleanup. |
| `Player.PreAuthenticating` | `PlayerEvents.PreAuthenticating` | [Player/PreAuthenticating.cs](EXILED/Exiled.Events/Patches/Events/Player/PreAuthenticating.cs) | EXILED fires before the game's signature, token-expiry, rate-limit, ban and whitelist checks; LabAPI fires after them. The data and the Reject/Delay/Redirect methods map onto LabAPI's args (CustomReject/ForceReject). |
| `Player.ReceivingEffect` | `PlayerEvents.UpdatingEffect` | [Player/ReceivingStatusEffect.cs](EXILED/Exiled.Events/Patches/Events/Player/ReceivingStatusEffect.cs) | The patch is always on because it also fixes NW's Duration not resetting to 0; LabAPI also fires for duration-only changes (ServerChangeDuration). |
| `Player.RevokingMute` | `PlayerEvents.Unmuting` | [Player/RevokingMute.cs](EXILED/Exiled.Events/Patches/Events/Player/RevokingMute.cs) | LabAPI fires only from the RA mute commands, and the game ignores a changed IsIntercom there (the commands pass a constant). The EXILED patch on VoiceChatMutes.RevokeLocalMute also covers EXILED's Player.UnMute() and writes IsIntercom back. It fires after the mute ID is built, so a changed IsIntercom changes the voice flag but not the saved ID (this was already the case). |
| `Player.RotatingRevolver` | `PlayerEvents.SpinningRevolver` | [Player/RotatingRevolver.cs](EXILED/Exiled.Events/Patches/Events/Player/RotatingRevolver.cs) | Not settable in LabAPI: `Rotations` |
| `Player.SearchingPickup` | `PlayerEvents.SearchingPickup`<br>`PlayerEvents.SearchingAmmo`<br>`PlayerEvents.SearchingArmor` | [Player/SearchingPickupEvent.cs](EXILED/Exiled.Events/Patches/Events/Player/SearchingPickupEvent.cs) | Not settable in LabAPI: `SearchCompletor`, `SearchSession`, `SearchTime`. One EXILED event over 3 LabAPI events |
| `Player.SendingValidCommand` | `ServerEvents.CommandExecuting` | [Player/SendingValidGameConsoleCommand.cs](EXILED/Exiled.Events/Patches/Events/Player/SendingValidGameConsoleCommand.cs)<br>[Player/SendingValidRACommand.cs](EXILED/Exiled.Events/Patches/Events/Player/SendingValidRACommand.cs) | Not settable in LabAPI: `Response`. Patches already call LabAPI (RA + game console) The game console patch was rebuilt for 15.0, which runs the command inside try/finally; both events still fire only for commands that exist. |
| `Player.SentValidCommand` | `ServerEvents.CommandExecuted` | [Player/SendingValidGameConsoleCommand.cs](EXILED/Exiled.Events/Patches/Events/Player/SendingValidGameConsoleCommand.cs)<br>[Player/SendingValidRACommand.cs](EXILED/Exiled.Events/Patches/Events/Player/SendingValidRACommand.cs) | LabAPI CommandExecuted fires before the reply is sent (EXILED after), also for server-console commands and when the command throws, and has the split arguments instead of the raw query. The patches stay for `SendingValidCommand` anyway. |
| `Player.Shooting` | `PlayerEvents.ShootingWeapon` | [Player/Shooting.cs](EXILED/Exiled.Events/Patches/Events/Player/Shooting.cs) | EXILED fires inside ShotBacktrackData.ProcessShot after the shooter is backtracked, and `Direction` sets the camera directly; LabAPI ShootingWeapon fires in the action modules before that, so the backtracking would undo a changed Direction. LabAPI has no ShotBacktrackData/ClaimedTarget, and for the disruptor it fires when charging starts. |
| `Player.Shot` | `PlayerEvents.ShotWeapon` | [Player/Shot.cs](EXILED/Exiled.Events/Patches/Events/Player/Shot.cs) | Not settable in LabAPI: `CanHurt`, `CanSpawnImpactEffects`. EXILED lets plugins change CanHurt; LabAPI is after-only |
| `Player.Spawned` | `PlayerEvents.ChangedRole`<br>`PlayerEvents.Spawned` | [Player/ChangingRoleAndSpawned.cs](EXILED/Exiled.Events/Patches/Events/Player/ChangingRoleAndSpawned.cs) | LabAPI ChangedRole gives the old role only as a `RoleTypeId`; EXILED's `OldRole` is the role object. The always-on patch has to stay anyway: it sets `Player.Role` and hands out the loadout |
| `Player.SpawningRagdoll` | `PlayerEvents.SpawningRagdoll` | [Player/SpawningRagdoll.cs](EXILED/Exiled.Events/Patches/Events/Player/SpawningRagdoll.cs) | Not settable in LabAPI: `DamageHandlerBase`, `Info`, `Nickname`, `Position`, `RagdollScale`, `Role`, `Rotation`, `Scale` |
| `Player.ThrowingRequest` | `PlayerEvents.ThrowingProjectile` | [Player/ThrowingRequest.cs](EXILED/Exiled.Events/Patches/Events/Player/ThrowingRequest.cs) | Not settable in LabAPI: `RequestType`, `Throwable` |
| `Player.ThrownProjectile` | `PlayerEvents.ThrewProjectile` | [Player/ThrownProjectile.cs](EXILED/Exiled.Events/Patches/Events/Player/ThrownProjectile.cs) | LabAPI misses throws from ThrowableItem.OnRemoved (e.g. dying with a cooked grenade); CustomGrenade relies on this event to track its projectiles. |
| `Player.TriggeringTesla` | `PlayerEvents.TriggeringTesla`<br>`PlayerEvents.IdlingTesla` | [Player/TriggeringTesla.cs](EXILED/Exiled.Events/Patches/Events/Player/TriggeringTesla.cs) | Not settable in LabAPI: `DisableTesla`, `IsInHurtingRange`, `IsInIdleRange`, `IsTriggerable`. One EXILED event over 2 LabAPI events; patch already calls LabAPI |
| `Player.Verified` | `PlayerEvents.Joined` | [Player/Verified.cs](EXILED/Exiled.Events/Patches/Events/Player/Verified.cs) | Always-on patch on FinalizeAuthentication (and CmdSetNick in offline mode) that also fills Player.Dictionary and IsVerified; LabAPI Joined fires at the same stage, but the patch has to stay for the bookkeeping. |
| `Scp049.ActivatingSense` | `Scp049Events.UsingSense` | [Scp049/ActivatingSense.cs](EXILED/Exiled.Events/Patches/Events/Scp049/ActivatingSense.cs) | Not settable in LabAPI: `Duration`, `FailedCooldown` |
| `Scp049.FinishingSense` | `Scp049Events.SenseLostTarget`<br>`Scp049Events.SenseKilledTarget` | [Scp049/FinishingSense.cs](EXILED/Exiled.Events/Patches/Events/Scp049/FinishingSense.cs) | Not settable in LabAPI: `CooldownTime`, `IsAllowed` (LabAPI cannot cancel). LabAPI is after-only |
| `Scp049.SendingCall` | `Scp049Events.UsingDoctorsCall` | [Scp049/SendingCall.cs](EXILED/Exiled.Events/Patches/Events/Scp049/SendingCall.cs) | Not settable in LabAPI: `Duration` |
| `Scp079.ChangingCamera` | `Scp079Events.ChangingCamera` | [Scp079/ChangingCamera.cs](EXILED/Exiled.Events/Patches/Events/Scp079/ChangingCamera.cs) | Not settable in LabAPI: `AuxiliaryPowerCost`. Patch already calls LabAPI |
| `Scp079.GainingExperience` | `Scp079Events.GainingExperience` | [Scp079/GainingExperience.cs](EXILED/Exiled.Events/Patches/Events/Scp079/GainingExperience.cs) | LabAPI fires only in Scp079RewardManager.GrantExp; EXILED's patch on ServerGrantExperience also covers the RA command and Scp079Role.AddExperience. |
| `Scp079.GainingLevel` | `Scp079Events.LevelingUp` | [Scp079/GainingLevel.cs](EXILED/Exiled.Events/Patches/Events/Scp079/GainingLevel.cs) | Not settable in LabAPI: `NewLevel` |
| `Scp079.InteractingTesla` | `Scp079Events.UsingTesla` | [Scp079/InteractingTesla.cs](EXILED/Exiled.Events/Patches/Events/Scp079/InteractingTesla.cs) | Not settable in LabAPI: `AuxiliaryPowerCost` |
| `Scp079.LockingDown` | `Scp079Events.LockingDownRoom` | [Scp079/LockingDown.cs](EXILED/Exiled.Events/Patches/Events/Scp079/LockingDown.cs) | Not settable in LabAPI: `AuxiliaryPowerCost` Patch rebuilt for 15.0 (the import had commented it out); EXILED still fires before LabAPI's LockingDownRoom. |
| `Scp079.LosingSignal` | `Scp079Events.LostSignalChanging` | [Scp079/Lost.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Lost.cs) | LabAPI fires only for SCP-2176 (HandleShatter); EXILED's ServerLoseSignal patch also covers Scp079Role.LoseSignal and the camera-sync path. |
| `Scp079.LostSignal` | `Scp079Events.LostSignalChanged` | [Scp079/Lost.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Lost.cs) | LabAPI fires only for SCP-2176 (HandleShatter); EXILED's ServerLoseSignal patch also covers Scp079Role.LoseSignal and the camera-sync path. |
| `Scp079.Pinging` | `Scp079Events.Pinging` | [Scp079/Pinging.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Pinging.cs) | Not settable in LabAPI: `AuxiliaryPowerCost` |
| `Scp079.Recontaining` | `Scp079Events.Recontaining` | [Scp079/Recontaining.cs](EXILED/Exiled.Events/Patches/Events/Scp079/Recontaining.cs) | EXILED fires when the recontainment sequence starts (Scp079Recontainer.Recontain) and deny stops it; LabAPI Recontaining fires per SCP-079 at the kill step (TryKill079). |
| `Scp079.RoomBlackout` | `Scp079Events.BlackingOutRoom` | [Scp079/RoomBlackout.cs](EXILED/Exiled.Events/Patches/Events/Scp079/RoomBlackout.cs) | Not settable in LabAPI: `AuxiliaryPowerCost`, `BlackoutDuration`, `Cooldown` |
| `Scp079.ZoneBlackout` | `Scp079Events.BlackingOutZone` | [Scp079/ZoneBlackout.cs](EXILED/Exiled.Events/Patches/Events/Scp079/ZoneBlackout.cs) | Not settable in LabAPI: `AuxiliaryPowerCost`, `BlackoutDuration`, `Cooldown` |
| `Scp096.CalmingDown` | `Scp096Events.ChangingState` | [Scp096/CalmingDown.cs](EXILED/Exiled.Events/Patches/Events/Scp096/CalmingDown.cs) | Not settable in LabAPI: `ShouldClearEnragedTimeLeft`. Generic state event; filter on calm-down |
| `Scp106.Stalking` | `Scp106Events.ChangingStalkMode` | [Scp106/Stalking.cs](EXILED/Exiled.Events/Patches/Events/Scp106/Stalking.cs) | Not settable in LabAPI: `MinimumVigor`. One LabAPI event for enter and exit |
| `Scp106.Teleporting` | `Scp106Events.UsingHunterAtlas` | [Scp106/Teleporting.cs](EXILED/Exiled.Events/Patches/Events/Scp106/Teleporting.cs) | EXILED fires at teleport time (GetSafePosition) with the resolved safe position; LabAPI UsingHunterAtlas fires when the ability is requested with the raw destination. |
| `Scp1509.TriggeringAttack` | `PlayerEvents.ProcessingScp1509Message` | [Scp1509/TriggeringAttack.cs](EXILED/Exiled.Events/Patches/Events/Scp1509/TriggeringAttack.cs) | LabAPI ProcessingScp1509Message fires before the game's AllowAttack, controllable and attack-cooldown checks; EXILED fires only when the attack really starts (just before `_attackTriggered` is set), so a filter on the message type would fire for blocked attacks too. |
| `Scp173.Blinking` | `Scp173Events.Teleporting` | [Scp173/Blinking.cs](EXILED/Exiled.Events/Patches/Events/Scp173/Blinking.cs) | Not settable in LabAPI: `BlinkCooldown` |
| `Scp3114.Dancing` | `Scp3114Events.StartDancing` | [Scp3114/Dancing.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Dancing.cs) | Always-on patch; EXILED also raises it when the dance stops and exposes DanceType; LabAPI StartDancing only covers the start. |
| `Scp3114.Disguised` | `Scp3114Events.Disguised` | [Scp3114/Disguising.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Disguising.cs) | EXILED Disguising fires when the disguise completes (ServerComplete) and deny cancels it there; LabAPI Disguising fires when it starts (ServerValidateBegin). Disguised shares that patch and fires after the ragdoll is converted. |
| `Scp3114.Disguising` | `Scp3114Events.Disguising` | [Scp3114/Disguising.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Disguising.cs) | EXILED Disguising fires when the disguise completes (ServerComplete) and deny cancels it there; LabAPI Disguising fires when it starts (ServerValidateBegin). Disguised shares that patch and fires after the ragdoll is converted. |
| `Scp3114.Strangling` | `Scp3114Events.StrangleStarting` | [Scp3114/Strangling.cs](EXILED/Exiled.Events/Patches/Events/Scp3114/Strangling.cs) | LabAPI fires in the SyncTarget setter, after ProcessAttackRequest already enabled the Strangled effect, so a deny would leave the effect on the target. |
| `Scp330.InteractingScp330` | `PlayerEvents.InteractingScp330` | [Scp330/InteractingScp330.cs](EXILED/Exiled.Events/Patches/Events/Scp330/InteractingScp330.cs) | The patch removes the game's IsHuman check and EXILED starts IsAllowed = Player.IsHuman, so plugins can let non-humans take candy; LabAPI fires after the IsHuman check. |
| `Scp914.UpgradedInventoryItem` | `Scp914Events.ProcessedInventoryItem` | [Scp914/UpgradedPlayer.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradedPlayer.cs) | LabAPI exposes only the first resulting pickup/item; EXILED gives the original and the full result array. |
| `Scp914.UpgradedPickup` | `Scp914Events.ProcessedPickup` | [Scp914/UpgradedPickup.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradedPickup.cs) | LabAPI exposes only the first resulting pickup/item; EXILED gives the original and the full result array. |
| `Scp914.UpgradingPlayer` | `Scp914Events.ProcessingPlayer` | [Scp914/UpgradingPlayer.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradingPlayer.cs) | Not settable in LabAPI: `HeldOnly`, `UpgradeItems`. Patch already calls LabAPI. Fixed for 15.0 by removing the broken UpgradingInventoryItem part |
| `Scp939.ChangingFocus` | `Scp939Events.Focused` | [Scp939/Focus.cs](EXILED/Exiled.Events/Patches/Events/Scp939/Focus.cs) | Not settable in LabAPI: `IsAllowed` (LabAPI cannot cancel). LabAPI is after-only 15.0 moved the key handling into the shared `KeySyncSubroutine<Scp939Role>.ServerProcessCmd`; the patch targets it and raises only for `Scp939FocusKeySync`. |
| `Scp939.Clawed` | `Scp939Events.Attacked` | [Scp939/Clawed.cs](EXILED/Exiled.Events/Patches/Events/Scp939/Clawed.cs) | EXILED raises it once per claw swing; LabAPI Attacked fires per damaged target and also for lunge hits. |
| `Scp939.PlacingAmnesticCloud` | `Scp939Events.CreatingAmnesticCloud` | [Scp939/PlacingAmnesticCloud.cs](EXILED/Exiled.Events/Patches/Events/Scp939/PlacingAmnesticCloud.cs) | Not settable in LabAPI: `Cooldown`, `IsReady` |
| `Scp939.PlacingMimicPoint` | `Scp939Events.MimickingEnvironment` | [Scp939/PlacingMimicPoint.cs](EXILED/Exiled.Events/Patches/Events/Scp939/PlacingMimicPoint.cs) | Not settable in LabAPI: `Position` |
| `Scp939.ValidatingVisibility` | `PlayerEvents.ValidatedVisibility` | [Scp939/ValidatingVisibility.cs](EXILED/Exiled.Events/Patches/Events/Scp939/ValidatingVisibility.cs) | Not settable in LabAPI: `IsAllowed` (LabAPI cannot cancel), `IsLateSeen`. LabAPI is generic player visibility and after-only; EXILED is SCP-939 only |
| `Server.CompletingObjective` | `ObjectiveEvents.Completing` | [Server/CompletingObjective.cs](EXILED/Exiled.Events/Patches/Events/Server/CompletingObjective.cs) | LabAPI ObjectiveCompletingBaseEventArgs has no objective instance (EXILED exposes Objective), and LabAPI fires per objective type (OnKill/OnServerRoleSet/...), not in FactionObjectiveBase.ServerSendUpdate. |
| `Server.EndingRound` | `ServerEvents.RoundEnding` | [Server/RoundEnd.cs](EXILED/Exiled.Events/Patches/Events/Server/RoundEnd.cs) | EXILED fires on every round-end check with IsAllowed = whether the round would end, so plugins can force the end (`IsForceEnded` just sets IsAllowed); LabAPI RoundEnding only fires once the round is ending. `ClassList` is not applied by the patch. The always-on parts of the patch (`Round.IgnoredPlayers`, `Round.LastClassList`) stay anyway. |
| `Server.RespawningTeam` | `ServerEvents.WaveRespawning` | [Server/RespawningTeam.cs](EXILED/Exiled.Events/Patches/Events/Server/RespawningTeam.cs) | Not settable in LabAPI: `MaximumRespawnAmount`, `SpawnQueue`, `Wave` |
| `Server.RoundEnded` | `ServerEvents.RoundEnded` | [Server/RoundEnd.cs](EXILED/Exiled.Events/Patches/Events/Server/RoundEnd.cs) | Not settable in LabAPI: `TimeToRestart` (the patch writes it to the restart delay). `ClassList` is not applied by the patch. Patch already calls LabAPI |
| `Server.RoundStarting` | `ServerEvents.RoundStarting` | [Server/RoundStarting.cs](EXILED/Exiled.Events/Patches/Events/Server/RoundStarting.cs) | Not settable in LabAPI: `OriginalTimeLeft`, `TimeLeft`, `TopPlayer` |
| `Server.Unbanned` | `ServerEvents.BanRevoked` | [Server/Unban.cs](EXILED/Exiled.Events/Patches/Events/Server/Unban.cs) | Fires at the same spot as LabAPI BanRevoked (end of RemoveBan), and `TargetId` is not applied by the patch, but LabAPI only gives BanDetails, which is null when no ban matched the ID. The patch stays for `Unbanning` anyway. |
| `Server.Unbanning` | `ServerEvents.BanRevoking` | [Server/Unban.cs](EXILED/Exiled.Events/Patches/Events/Server/Unban.cs) | Not settable in LabAPI: `TargetId` |
| `Server.WaitingForPlayers` | `ServerEvents.WaitingForPlayers` | [Server/WaitingForPlayers.cs](EXILED/Exiled.Events/Patches/Events/Server/WaitingForPlayers.cs) | LabAPI fires in CharacterClassManager.Start; EXILED patch is a ReferenceHub.Start postfix that also creates Server.Host. Start order between the two components is not guaranteed, so plugins could see a stale Server.Host. |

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
| `Player.DroppingNothing` | [Player/DroppingNothing.cs](EXILED/Exiled.Events/Patches/Events/Player/DroppingNothing.cs) |  |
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
| `Scp079.ElevatorTeleporting` | [Scp079/ElevatorTeleporting.cs](EXILED/Exiled.Events/Patches/Events/Scp079/ElevatorTeleporting.cs) | Patch restored for 15.0 (the import had commented it out); the room now comes from `TryGetCurrentCamera`. |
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
| `Scp173.BeingObserved` | [Scp173/BeingObserved.cs](EXILED/Exiled.Events/Patches/Events/Scp173/BeingObserved.cs) | Patch fixed for 15.0 (new anchor). |
| `Scp173.BlinkingRequest` | [Scp173/BlinkingRequest.cs](EXILED/Exiled.Events/Patches/Events/Scp173/BlinkingRequest.cs) |  |
| `Scp244.DamagingScp244` | [Scp244/DamagingScp244.cs](EXILED/Exiled.Events/Patches/Events/Scp244/DamagingScp244.cs) |  |
| `Scp244.OpeningScp244` | [Scp244/UpdateScp244.cs](EXILED/Exiled.Events/Patches/Events/Scp244/UpdateScp244.cs) |  |
| `Scp244.UsingScp244` | [Scp244/UsingScp244.cs](EXILED/Exiled.Events/Patches/Events/Scp244/UsingScp244.cs) |  |
| `Scp2536.FindingPosition` | [Scp2536/FindingPosition.cs](EXILED/Exiled.Events/Patches/Events/Scp2536/FindingPosition.cs) |  |
| `Scp2536.FoundPosition` | [Scp2536/FoundPosition.cs](EXILED/Exiled.Events/Patches/Events/Scp2536/FoundPosition.cs) | Patch fixed for 15.0: it popped the method's `bool` result and never pushed it back. |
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
| `Scp939.SavingVoice` | [Scp939/SavingVoice.cs](EXILED/Exiled.Events/Patches/Events/Scp939/SavingVoice.cs) | 15.0 made `OnAnyPlayerKilled` inherited, which Harmony cannot patch on the derived class; the patch now targets `MimicryRecorder.OnKillAssist`. |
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

## Done: backed by LabAPI (104)

Each event has a bridge method in `Handlers/<Location>.cs` that builds the EXILED args from the LabAPI args, invokes the EXILED event and writes the settable values back. The bridges are subscribed in `Handlers/Internal/Registration/<Location>.cs`. Call sites were compared with the 15.0 `Northwood.SCPSL.dll` IL.

| EXILED event | LabAPI event | Behaviour change vs. the old patch |
|---|---|---|
| `Item.ChangingAttachments` | `PlayerEvents.ChangingAttachments` | Same call site. The game now uses the held firearm, not the serial the client sent (old patch looked up `msg.WeaponSerial`). |
| `Item.ChargingJailbird` | `PlayerEvents.ProcessingJailbirdMessage` | Same call site (the old patch fired just before LabAPI's event). Raised for the `ChargeLoadTriggered` message; a deny still takes the jailbird out of the hand and equips it again. |
| `Item.InspectedItem` | `PlayerEvents.InspectedItem`<br>`PlayerEvents.InspectedKeycard` | LabAPI fires after the game's own checks, with IsAllowed starting true. Keycards come from InspectingKeycard/InspectedKeycard (two overloads). Old keycard/jailbird/1344 patches passed the game's "already inspecting" flag in as IsAllowed (inverted). SCP-1509 inspect hooks removed from its patch (now Scp1509/TriggeringAttack.cs). LabAPI also covers SCP-1509 (it did before via the SCP-1509 patch). |
| `Item.InspectingItem` | `PlayerEvents.InspectingItem`<br>`PlayerEvents.InspectingKeycard` | LabAPI fires after the game's own checks, with IsAllowed starting true. Keycards come from InspectingKeycard/InspectedKeycard (two overloads). Old keycard/jailbird/1344 patches passed the game's "already inspecting" flag in as IsAllowed (inverted). SCP-1509 inspect hooks removed from its patch (now Scp1509/TriggeringAttack.cs). LabAPI also covers SCP-1509 (it did before via the SCP-1509 patch). |
| `Item.JailbirdChargeComplete` | `PlayerEvents.ProcessingJailbirdMessage` | Same call site. Raised for the `ChargeStarted` message; a deny still takes the jailbird out of the hand and gives it back. |
| `Item.ReceivingPreference` | `PlayerEvents.SendingAttachmentsPrefs` | None: same call site. |
| `Item.Swinging` | `PlayerEvents.ProcessingJailbirdMessage` | Same call site. Raised for the `AttackTriggered` message. `Item.OnSwinging`, `OnChargingJailbird` and `OnJailbirdChargeComplete` were replaced by one `Item.OnProcessingJailbirdMessage`. |
| `Map.Decontaminating` | `ServerEvents.LczDecontaminationStarting` | Same method, after NetworkServer.active check. |
| `Map.ElevatorSequencesUpdated` | `ServerEvents.ElevatorSequenceChanged` | LabAPI fires when the sequence changes (StartSequence / Update). It can fire twice for one change: StartSequence raises it, and Update then compares against the value from before StartSequence. Old setter postfix also fired for the initial set in Start and for ServerSetDestinationInstantly. |
| `Map.GeneratorActivating` | `ServerEvents.GeneratorActivating` | LabAPI fires only when a generator finishes activating (GeneratorBase.ServerUpdate). The old patch sat in the Engaged setter, so it also fired for API/recontainer sets. An EXILED deny still restarts the lever delay; without that the game would raise the event again every frame. Emergency generators (15.0) are skipped (EXILED Generator wraps Scp079Generator only). The bridge skips activations a LabAPI plugin already denied: the game raises those again every frame, and the old patch never saw them. |
| `Map.SpawningGrenadeEffect` | `ServerEvents.ProjectileExploding` | The bridge now starts from LabAPI's IsAllowed. Before, it always started from true and so could undo a deny from another LabAPI plugin. |
| `Player.ActivatingGenerator` | `PlayerEvents.ActivatingGenerator` | Same call site. LabAPI also fires for the emergency generator (`EmergencyGenerator`); the bridge skips it, because EXILED's generator wrapper only covers `Scp079Generator` (the old patch passed the emergency generator in as one). |
| `Player.ActivatingWarheadPanel` | `PlayerEvents.UnlockingWarheadButton` | EXILED IsAllowed now maps to LabAPI CanOpen. A denied player now gets the game's own "no permission" path; the old patch returned silently. |
| `Player.AimingDownSight` | `PlayerEvents.AimedWeapon` | Now fires after aiming is applied (LabAPI AimedWeapon); old patch fired before. |
| `Player.CancelledItemUse` | `PlayerEvents.CancelledUsingItem` | None: same call site. |
| `Player.CancellingItemUse` | `PlayerEvents.CancellingUsingItem` | None: same call site. |
| `Player.ChangingDisruptorMode` | `PlayerEvents.ToggledDisruptorFiringMode` | Now fires after the mode is applied (LabAPI ToggledDisruptorFiringMode). It was informational before too (NewMode read-only). |
| `Player.ChangingGroup` | `PlayerEvents.GroupChanging` | None: same call site. |
| `Player.ChangingMoveState` | `PlayerEvents.MovementStateChanged` | LabAPI fires when the client's movement data is applied (FpcSyncData.TryApply). The old setter patch also fired for spawn resets and server-driven movement (dummies). Read-only args. |
| `Player.ChangingNickname` | `PlayerEvents.ChangingNickname` | LabAPI fires in NicknameSync.DisplayName setter. EXILED API Player.CustomName writes Network_displayName directly, so it no longer raises the event. |
| `Player.ChangingRadioPreset` | `PlayerEvents.ChangingRadioRange` | None: same call site. |
| `Player.ChangingSpectatedPlayer` | `PlayerEvents.ChangedSpectator` | LabAPI fires when the spectator picks a target (after the change). The initial target set in SpectatorRole.SpawnObject no longer raises it. |
| `Player.ClosingGenerator` | `PlayerEvents.ClosingGenerator` | Same call site. LabAPI also fires for the emergency generator (`EmergencyGenerator`); the bridge skips it, because EXILED's generator wrapper only covers `Scp079Generator` (the old patch passed the emergency generator in as one). |
| `Player.DroppedItem` | `PlayerEvents.DroppedItem` | LabAPI fires in Inventory.ServerDropItem. The old EXILED patch was broken on 15.0: CmdDropItem only forwards to ServerDropItem, so the Stloc_2 anchor was missing and the DroppedItem block landed at index 0 (null ev -> NRE on every drop once subscribed). DroppingItem.cs is now DroppingNothing.cs (DroppingNothing only, C). |
| `Player.DroppingItem` | `PlayerEvents.DroppingItem` | LabAPI fires in Inventory.ServerDropItem. The old EXILED patch was broken on 15.0: CmdDropItem only forwards to ServerDropItem, so the Stloc_2 anchor was missing and the DroppedItem block landed at index 0 (null ev -> NRE on every drop once subscribed). DroppingItem.cs is now DroppingNothing.cs (DroppingNothing only, C). |
| `Player.Dying` | `PlayerEvents.Dying` | Same spot (start of KillPlayer); deny now correctly returns false. |
| `Player.EnteringEnvironmentalHazard` | `PlayerEvents.EnteringHazard` | LabAPI fires in the EnvironmentalHazard base, so it now covers every hazard (amnestic cloud, prismatic cloud, temporary hazards), not only sinkhole/tantrum. Sinkhole: only non-SCPs (old patch fired before the SCP check). Exiting also fires on role change and hazard destroy. |
| `Player.Escaped` | `PlayerEvents.Escaped` | Same spot, after the role change. `OldRole` is the role object kept from LabAPI's Escaping event, because the role has already changed when LabAPI's Escaped fires. Not raised if a plugin starts another escape inside this one's role change. |
| `Player.Escaping` | `PlayerEvents.Escaping` | Fires inside LabAPI's event instead of right after it, so a LabAPI deny now reaches EXILED as IsAllowed false (the old patch did not run after a LabAPI deny). |
| `Player.ExitingEnvironmentalHazard` | `PlayerEvents.LeavingHazard` | LabAPI fires in the EnvironmentalHazard base, so it now covers every hazard (amnestic cloud, prismatic cloud, temporary hazards), not only sinkhole/tantrum. Sinkhole: only non-SCPs (old patch fired before the SCP check). Exiting also fires on role change and hazard destroy. |
| `Player.FailingEscapePocketDimension` | `PlayerEvents.LeavingPocketDimension` | The old patch was on PocketDimensionTeleport.Kill, which the game only reaches from TryExit/TryKill when LabAPI's `IsSuccessful` is false; the bridge fires on that. A deny stops the kill as before. The bridge decides from `IsSuccessful` when EXILED's handler runs; a LabAPI handler that runs later and changes it can make an EXILED deny block a successful exit, or let the kill happen without the event. |
| `Player.FlippingCoin` | `PlayerEvents.FlippingCoin` | Pilot migration. |
| `Player.Handcuffing` | `PlayerEvents.Cuffing` | Same spot. The old patch was broken on 15.0. |
| `Player.Hurting` | `PlayerEvents.Hurting` | LabAPI fires after the spawn-protection check and after the role processed the damage handler (old patch fired before both). Spawn-protected players no longer raise Hurting. Amount changes still write through the shared handler object. |
| `Player.InteractingLocker` | `PlayerEvents.InteractingLocker` | Same call site. EXILED's IsAllowed is LabAPI's CanOpen; the chamber index is looked up from LabAPI's chamber. |
| `Player.IntercomSpeaking` | `PlayerEvents.UsingIntercom` | Bridged from LabAPI UsingIntercom, filtered to IntercomState.Ready (LabAPI also re-checks the current speaker every frame). If the first candidate is denied, the game now tries the next candidate in the same frame. |
| `Player.OpeningGenerator` | `PlayerEvents.OpeningGenerator` | Same call site. LabAPI also fires for the emergency generator (`EmergencyGenerator`); the bridge skips it, because EXILED's generator wrapper only covers `Scp079Generator` (the old patch passed the emergency generator in as one). |
| `Player.PickingUpItem` | `PlayerEvents.PickingUpItem`<br>`PlayerEvents.PickingUpAmmo`<br>`PlayerEvents.PickingUpArmor`<br>`PlayerEvents.PickingUpScp330` | Same call sites (items, SCP-244, ammo, armor). SCP-330: the old patch on Scp330Bag.ServerProcessPickup fired twice when the player had no bag (again from the new bag's OnAdded) and also for bags added with a pickup outside a search; it now fires once, from the pickup search. A deny resets the pickup's InUse as before. |
| `Player.ReceivingVoiceMessage` | `PlayerEvents.ReceivingVoiceMessage` | None: same call site, once per listener. |
| `Player.ReloadedWeapon` | `PlayerEvents.ReloadedWeapon` | LabAPI fires earlier in StopReloadingAndUnloading: before IsReloading/IsUnloading are reset and before the RPC (old patch: at the end). |
| `Player.ReloadingWeapon` | `PlayerEvents.ReloadingWeapon` |  |
| `Player.RemovedHandcuffs` | `PlayerEvents.Uncuffed` | Player uncuffs: LabAPI Uncuffed, after the target is freed (the old patch raised it before, next to RemovingHandcuffs). Cuffer died / out of range: still the [Uncuff.cs](EXILED/Exiled.Events/Patches/Events/Player/Uncuff.cs) patch. |
| `Player.RemovingHandcuffs` | `PlayerEvents.Uncuffing` | Player uncuffs: LabAPI Uncuffing, only when the game's own `CanUndisarm` check passes (LabAPI fires before it). Cuffer died / out of range: still the [Uncuff.cs](EXILED/Exiled.Events/Patches/Events/Player/Uncuff.cs) patch. The old player-uncuff patch was broken on 15.0. |
| `Player.RoomChanged` | `PlayerEvents.RoomChanged` | Same method. ZoneChanged is still raised from OnRoomChanged. |
| `Player.SendingAdminChatMessage` | `ServerEvents.SendingAdminChat` | LabAPI fires after the game drops empty messages and cuts long ones, so a whitespace-only message no longer raises the event. The bridge checks a message an EXILED plugin rewrote the same way (empty: denied; over 2000 characters: cut). On deny the game's own message goes to the sender (old patch sent "AdminChatMessage Cancel by a plugin"). |
| `Player.ShowingHitMarker` | `PlayerEvents.SendingHitmarker` |  |
| `Player.SpawnedRagdoll` | `PlayerEvents.SpawnedRagdoll` | Same timing (after NetworkServer.Spawn). Info/handler read from the ragdoll, so EXILED SpawningRagdoll changes are still visible. |
| `Player.Spawning` | `PlayerEvents.Spawning` | Bridged from LabAPI Spawning, filtered to UseSpawnPoint (EXILED never fired otherwise). Rotation: horizontal is applied immediately; the full override still runs after MouseLook exists. |
| `Player.StayingOnEnvironmentalHazard` | `PlayerEvents.StayingInHazard` | LabAPI fires once per hazard with every player in it; the bridge raises EXILED's event for each player. The EXILED event has nothing to set or deny. It fires just before the hazard's OnStay loop instead of inside OnStay, so a LabAPI plugin that removes a player after EXILED's handler still leaves the event raised for that player. |
| `Player.StoppingGenerator` | `PlayerEvents.DeactivatingGenerator` | The game has one `DeactivatingGenerator` call; the old patch inserted the event before it twice, so it fired twice per lever pull on 15.0. Now once. LabAPI also fires for the emergency generator (`EmergencyGenerator`); the bridge skips it, because EXILED's generator wrapper only covers `Scp079Generator` (the old patch passed the emergency generator in as one). |
| `Player.TogglingFlashlight` | `PlayerEvents.TogglingFlashlight` | Same call site. Only NewState is written back, as before: EXILED's IsAllowed flips NewState, and a LabAPI deny would skip the server's state broadcast and leave the client's light out of sync. |
| `Player.TogglingNoClip` | `PlayerEvents.TogglingNoclip` | Same call site. As before, it fires on every noclip key press with IsAllowed true, even without noclip permission (CustomRoles uses it as an ability key), and EXILED can only block the toggle, not grant noclip. |
| `Player.TogglingRadio` | `PlayerEvents.TogglingRadio` | None: same call sites. |
| `Player.TogglingWeaponFlashlight` | `PlayerEvents.TogglingWeaponFlashlight` | None: same call site. |
| `Player.Transmitting` | `PlayerEvents.SendingVoiceMessage` | Raised by the VoiceChatting bridge: only if VoiceChatting did not deny, and when the speaker's previous voice message was on the radio channel, as before. |
| `Player.UnloadedWeapon` | `PlayerEvents.UnloadedWeapon` | LabAPI fires earlier in StopReloadingAndUnloading: before IsReloading/IsUnloading are reset and before the RPC (old patch: at the end). |
| `Player.UnloadingWeapon` | `PlayerEvents.UnloadingWeapon` |  |
| `Player.UnlockingGenerator` | `PlayerEvents.UnlockingGenerator` | Same call site. EXILED's IsAllowed is LabAPI's CanOpen (denied sound and permission feedback). LabAPI also fires for the emergency generator (`EmergencyGenerator`); the bridge skips it, because EXILED's generator wrapper only covers `Scp079Generator` (the old patch passed the emergency generator in as one). |
| `Player.UsedItem` | `PlayerEvents.UsedItem` | Normal use now comes from LabAPI UsedItem (fires after CurrentUsable is reset); the Internal Round ServerOnUsingCompleted hook was removed. Holstering path still via UsedItemByHolstering patch. `Usable.Use()` in Exiled.API raised EXILED's event through that hook; it now raises LabAPI UsedItem itself, so it still fires the event. |
| `Player.UsingItem` | `PlayerEvents.UsingItem` | Same call site for every usable except the SCP-330 bag. LabAPI also fires it when a candy is picked from the bag (`Scp330NetworkHandler.ServerSelectCandy`), which is when the bag starts being used; the old patch never fired for the bag, because the bag cannot start through `ServerReceivedStatus` (`Scp330Bag.CanStartUsing` is false). `Cooldown` starts at 0 and setting it does nothing, as on 15.0 before: the game checks the cooldown before the event. A LabAPI deny now shows as IsAllowed false. |
| `Player.UsingItemCompleted` | `PlayerEvents.ItemUsageEffectsApplying` | Same spot (the old patch sat right after LabAPI's check). Not raised when LabAPI already denied. An EXILED deny still cancels the use and sends the cancel status to the client. The old patch was always on; the event now patches nothing. |
| `Player.UsingRadioBattery` | `PlayerEvents.UsingRadio` | None: same call site. |
| `Player.VoiceChatting` | `PlayerEvents.SendingVoiceMessage` | None: same call site. The same bridge raises `Transmitting`. |
| `Player.ZoneChanged` | `PlayerEvents.RoomChanged` | Raised from the RoomChanged bridge when the zone differs, as before. |
| `Scp049.Attacking` | `Scp049Events.Attacking` | None: same call site. |
| `Scp049.FinishingRecall` | `Scp049Events.ResurrectingBody` | None: same call site. |
| `Scp049.StartingRecall` | `Scp049Events.StartingResurrection` | Now fires after the game's own checks (old patch fired at method start); still fires when the game would refuse. Deny still returns error 1. |
| `Scp0492.ConsumedCorpse` | `Scp0492Events.ConsumingCorpse` | Was matched to LabAPI ConsumedCorpse (the after event). LabAPI ConsumingCorpse fires at the same spot and has a settable `HealAmount`, which is what `ConsumeHeal` fed; it is written back. |
| `Scp0492.ConsumingCorpse` | `Scp0492Events.StartingConsumingCorpse` | Same spot; ErrorCode written back (LabAPI IsAllowed maps to Error the same way EXILED does). |
| `Scp079.Recontained` | `Scp079Events.Recontained` | Same spot (after the kill in TryKill079); recontainer instance taken from Exiled.API.Features.Recontainer.Base. |
| `Scp096.AddingTarget` | `Scp096Events.AddingTarget` | Pilot migration. |
| `Scp096.Charging` | `Scp096Events.Charging` | Same spot as the old patches. |
| `Scp096.Enraging` | `Scp096Events.Enraging` | Same spot as the old patches. |
| `Scp096.StartPryingGate` | `Scp096Events.PryingGate` | Fires in PryableDoor.TryPryGate after the game's door checks (old patch fired in the command before the state/distance checks). LabAPI also fires for the `Gate.TryPry(Player)` API; the bridge skips players who are not SCP-096, as the old patch only covered SCP-096's ability. |
| `Scp096.TryingNotToCry` | `Scp096Events.TryingNotToCry` | Fires when the ability actually turns on (after the game validated the wall); attempts the game rejects no longer raise it. |
| `Scp106.Attacking` | `Scp106Events.Attacking` | Same spot as the old patches. |
| `Scp106.ExitStalking` | `Scp106Events.ChangingStalkMode` | Same call site (ServerSetStalk). Raised only when stalk mode is being turned off. |
| `Scp127.GainedExperience` | `Scp127Events.GainExperience` |  |
| `Scp127.GainingExperience` | `Scp127Events.GainingExperience` |  |
| `Scp127.Talked` | `Scp127Events.Talked` |  |
| `Scp127.Talking` | `Scp127Events.Talking` |  |
| `Scp1509.Resurrecting` | `PlayerEvents.Scp1509Resurrecting` | Fires before the game's None/null checks and before the cooldown is set (old patch: at the start of ServerApplyResurrectEffects). Skipped when no spectator is chosen or the role is None, as before (the game does not revive then). A deny now also skips the cooldown and the client RPC; the old patch only skipped ServerApplyResurrectEffects, so the cooldown was still set, the RPC sent and LabAPI's Resurrected raised. |
| `Scp173.AddingObserver` | `Scp173Events.AddingObserver` | LabAPI fires before `Observers.Add`; the old patch ran after it (and removed the observer on deny), so a handler now sees the list without the new observer. It now also fires with IsAllowed false when a LabAPI plugin denied; the old patch did not fire then. |
| `Scp173.PlacingTantrum` | `Scp173Events.CreatingTantrum` | Pilot migration. |
| `Scp173.RemovedObserver` | `Scp173Events.RemovedObserver` | Same spot as the old patches. |
| `Scp173.UsingBreakneckSpeeds` | `Scp173Events.BreakneckSpeedChanging` | Same spot as the old patch. Turning on keeps EXILED's default (IsAllowed starts false while on cooldown). Turning off now starts allowed: it also runs from ResetObject during a role change, when EXILED's cached role may already be the new one. |
| `Scp3114.Revealed` | `Scp3114Events.Revealed` | Same spots (Identity.Update = automatic, Reveal.ServerProcessCmd = manual); IsManualReveal = !Forced. |
| `Scp3114.Revealing` | `Scp3114Events.Revealing` | Same spots (Identity.Update = automatic, Reveal.ServerProcessCmd = manual); IsManualReveal = !Forced. An EXILED deny of the automatic reveal still extends the disguise and resends the identity; without that the game would retry every frame. |
| `Scp914.Activating` | `Scp914Events.Activating` | Fires inside LabAPI's event, after LabAPI read the knob. EXILED's KnobSetting sets the machine directly, so a change is copied into LabAPI's KnobSetting, which the game applies. Edge case: EXILED's KnobSetting reads the machine, not a value an earlier LabAPI handler set, and only a change of the machine's knob is copied. |
| `Scp914.ChangingKnobSetting` | `Scp914Events.KnobChanging` | None: same call site. |
| `Scp914.UpgradingInventoryItem` | `Scp914Events.ProcessingInventoryItem` | The old part of the patch was broken on 15.0. A KnobSetting change now carries over to the player's next items, as in LabAPI; the old patch reset it for each item. |
| `Scp914.UpgradingPickup` | `Scp914Events.ProcessingPickup` | Same spot; OutputPosition/KnobSetting/IsAllowed written back. |
| `Scp939.Lunging` | `Scp939Events.Lunging` | Bridged from LabAPI Lunging filtered to Scp939LungeState.Triggered (fires on the state change instead of at the start of TriggerLunge). |
| `Scp939.PlacedAmnesticCloud` | `Scp939Events.CreatedAmnesticCloud` | Same spot (after ServerSetup). |
| `Server.LocalReporting` | `PlayerEvents.ReportingPlayer` | Same spot. Reason write-back now works (old patch stored into the `reason` arg, but 15.0 reads a closure field). ServerPort = ServerConsole.PortToReport. |
| `Server.ReportingCheater` | `PlayerEvents.ReportingCheater` | Same spot. Reason write-back now works (old patch stored into the `reason` arg, but 15.0 reads a closure field). ServerPort = ServerConsole.PortToReport. |
| `Server.RestartingRound` | `ServerEvents.RoundRestarted` | LabAPI RoundRestarted fires at the start of ServerRestartRound, after the NetworkServer.active check (old prefix fired before it). Signature unchanged. |
| `Server.SelectingRespawnTeam` | `ServerEvents.WaveTeamSelecting` | Fires before _nextWave is stored (old patch fired just after); Wave written back as SpawnableWaveBase. |
| `Warhead.ChangingLeverStatus` | `PlayerEvents.InteractingWarheadLever` | CurrentState = !LabAPI Enabled. |
| `Warhead.DeadmanSwitchInitiating` | `ServerEvents.DeadmanSequenceActivating` | On deny the game now calls DeadmanSwitch.Reset(true) (old patch just returned). |
| `Warhead.Detonated` | `WarheadEvents.Detonated` | Same spot (after RpcDetonate). OnDetonated now takes WarheadDetonatedEventArgs. |
| `Warhead.Detonating` | `WarheadEvents.Detonating` | Fires inside LabAPI event (after LabAPI's player lookup). EXILED deny still resets countdown (kept in bridge, only when EXILED flips allow->deny). |
| `Warhead.Starting` | `WarheadEvents.Starting` | None: same call site. |
| `Warhead.Stopping` | `WarheadEvents.Stopping` | LabAPI fires after the game's own checks (more than 10 s left, warhead not locked); the old patch fired before them, so EXILED's event no longer fires for a stop the game ignores. |

## Deleted patch files (76)

- Events/Item/ChangingAttachments.cs
- Events/Item/Inspect.cs
- Events/Item/JailbirdPatch.cs
- Events/Item/ReceivingPreference.cs
- Events/Map/Decontaminating.cs
- Events/Map/ElevatorSequencesUpdated.cs
- Events/Map/GeneratorActivating.cs
- Events/Player/ActivatingWarheadPanel.cs
- Events/Player/Aiming.cs
- Events/Player/ChangedRoom.cs
- Events/Player/ChangingDisruptorMode.cs
- Events/Player/ChangingGroup.cs
- Events/Player/ChangingMoveState.cs
- Events/Player/ChangingNickname.cs
- Events/Player/ChangingRadioPreset.cs
- Events/Player/ChangingSpectatedPlayerPatch.cs
- Events/Player/EnteringSinkholeEnvironmentalHazard.cs
- Events/Player/EnteringTantrumEnvironmentalHazard.cs
- Events/Player/EscapingAndEscaped.cs
- Events/Player/ExitingSinkholeEnvironmentalHazard.cs
- Events/Player/ExitingTantrumEnvironmentalHazard.cs
- Events/Player/FailingEscapePocketDimension.cs
- Events/Player/FlippingCoin.cs
- Events/Player/InteractingGenerator.cs
- Events/Player/InteractingLocker.cs
- Events/Player/IntercomSpeaking.cs
- Events/Player/PickingUp330.cs
- Events/Player/PickingUpAmmo.cs
- Events/Player/PickingUpArmor.cs
- Events/Player/PickingUpItem.cs
- Events/Player/PickingUpScp244.cs
- Events/Player/ReceivingVoiceMessage.cs
- Events/Player/ReloadedAndUnloaded.cs
- Events/Player/SendingAdminChatMessage.cs
- Events/Player/Spawning.cs
- Events/Player/StayingOnEnvironmentalHazard.cs
- Events/Player/StayingOnSinkholeEnvironmentalHazard.cs
- Events/Player/StayingOnTantrumEnvironmentalHazard.cs
- Events/Player/TogglingFlashlight.cs
- Events/Player/TogglingNoClip.cs
- Events/Player/TogglingRadio.cs
- Events/Player/TogglingWeaponFlashlight.cs
- Events/Player/UsingAndCancellingItemUse.cs
- Events/Player/UsingItemCompleted.cs
- Events/Player/UsingRadioBattery.cs
- Events/Player/VoiceChatting.cs
- Events/Scp049/Attacking.cs
- Events/Scp049/FinishingRecall.cs
- Events/Scp049/StartingRecall.cs
- Events/Scp0492/Consumed.cs
- Events/Scp0492/Consuming.cs
- Events/Scp079/Recontain.cs
- Events/Scp096/AddingTarget.cs
- Events/Scp096/Charging.cs
- Events/Scp096/Enraging.cs
- Events/Scp096/StartPryingGate.cs
- Events/Scp096/TryingNotToCry.cs
- Events/Scp106/Attacking.cs
- Events/Scp106/ExitStalking.cs
- Events/Scp1509/Resurrecting.cs
- Events/Scp173/Observers.cs
- Events/Scp173/PlacingTantrum.cs
- Events/Scp173/UsingBreakneckSpeeds.cs
- Events/Scp3114/Revealing.cs
- Events/Scp914/InteractingEvents.cs
- Events/Scp914/UpgradingPickup.cs
- Events/Scp939/Lunge.cs
- Events/Scp939/PlacedAmnesticCloud.cs
- Events/Server/Reporting.cs
- Events/Server/RestartingRound.cs
- Events/Server/SelectingRespawnTeam.cs
- Events/Warhead/ChangingLeverStatus.cs
- Events/Warhead/DeadmanSwitchStart.cs
- Events/Warhead/Detonation.cs
- Events/Warhead/Starting.cs
- Events/Warhead/Stopping.cs

## Patch files trimmed to their B/C part (7)

- [Events/Player/Hurt.cs](EXILED/Exiled.Events/Patches/Events/Player/Hurt.cs) (was `Hurting.cs`): only `Player.Hurt` (B). Also fixed for 15.0: `HandlerOutput` was stored into local 1, which is now the damage-processing role; the handler output is local 3.
- [Events/Player/Died.cs](EXILED/Exiled.Events/Patches/Events/Player/Died.cs) (was `DyingAndDied.cs`): only `Player.Died` (B). Also fixed for 15.0: it replaced the first `pop` (now the `OnAnyPlayerDied` null-check) instead of the one after `ServerSpawnRagdoll`, and its early exit jumped to `ret` with an empty stack although `KillPlayer` now returns `bool`.
- [Events/Player/DroppingNothing.cs](EXILED/Exiled.Events/Patches/Events/Player/DroppingNothing.cs) (was `DroppingItem.cs`): only `Player.DroppingNothing` (C). The old patch was broken on 15.0: `CmdDropItem` only forwards to `ServerDropItem`, so the `Stloc_2` anchor was missing and the DroppedItem block was inserted at index 0, reading a null local on every drop.
- [Events/Player/SpawningRagdoll.cs](EXILED/Exiled.Events/Patches/Events/Player/SpawningRagdoll.cs): only `Player.SpawningRagdoll` (B).
- [Events/Scp1509/TriggeringAttack.cs](EXILED/Exiled.Events/Patches/Events/Scp1509/TriggeringAttack.cs) (was `InspectingAndTriggeringAttack.cs`): only `Scp1509.TriggeringAttack` (C).
- [Events/Player/Uncuff.cs](EXILED/Exiled.Events/Patches/Events/Player/Uncuff.cs) (was `ProcessDisarmMessage.cs`): only the `Uncuff` class, which raises `RemovingHandcuffs`/`RemovedHandcuffs` when the cuffer dies or is out of range. The deleted `ProcessDisarmMessage` class was broken on 15.0. Its `OnRemovingHandcuffs`/`OnRemovedHandcuffs` lookups now name the parameter type, because those methods gained LabAPI overloads.
- [Events/Scp914/UpgradingPlayer.cs](EXILED/Exiled.Events/Patches/Events/Scp914/UpgradingPlayer.cs): only `Scp914.UpgradingPlayer` (B). The removed UpgradingInventoryItem part inserted the event after LabAPI's `newobj` with its args still on the stack, which broke the whole patch on 15.0; the rest now passes the IL check.

[Events/Player/UsedItemByHolstering.cs](EXILED/Exiled.Events/Patches/Events/Player/UsedItemByHolstering.cs) stays: LabAPI has no event for using up an item by holstering it.

## Patches fixed for the 15.0 game build

Found on 2026-12-11 by running each EXILED patch method against the 15.0 `Northwood.SCPSL.dll` outside the game: Harmony resolves the target as it does in the game, the injected parameters are checked, and the IL a transpiler returns is checked for stack depth at every branch and `ret`, missing members and exceptions. None of these files were changed by the migration; they came in with the 15.0 import. After the fixes below, all 276 patch methods pass for their 279 targets. The check does not catch a patch that produces valid IL in the wrong place, so each fix was also compared with the 15.0 IL by hand.

| Patch | Target | Problem and fix |
|---|---|---|
| [Map/AnnouncingDecontamination](EXILED/Exiled.Events/Patches/Events/Map/AnnouncingDecontamination.cs) | `DecontaminationController.UpdateCountdown` | Commented out in the import: 15.0 removed `_nextPhase`/`_curFunction`. Now raised in `UpdateCountdown` with the phase index and `_currentPhase.Function`, before the announcement is sent. |
| [Map/AnnouncingScpTermination](EXILED/Exiled.Events/Patches/Events/Map/AnnouncingScpTermination.cs) | `CassieScpTerminationAnnouncement.OnStartedPlaying` | Invalid IL. A C# helper now raises the event for each victim before the game builds the announcement; a denied victim is removed and the last `TerminationCause` is announced. The old loop also removed from the list it was enumerating. |
| [Player/Banning](EXILED/Exiled.Events/Patches/Events/Player/Banning.cs) | `BanPlayer.BanUser` | Invalid IL: `BanUser` returns `bool` since 15.0. A deny returns `false`. |
| [Player/DamagingDoor](EXILED/Exiled.Events/Patches/Events/Player/DamagingDoor.cs) | `BreakableDoor.ServerDamage` | Invalid IL. New anchor: right after LabAPI's DoorDamaging write-back, before `RemainingHealth -= hp`. |
| [Player/DamagingWindow](EXILED/Exiled.Events/Patches/Events/Player/DamagingWindow.cs) | `BreakableGlass.Damage` | Invalid IL: `Damage` returns `bool` now. A deny returns `false`. |
| [Player/PreAuthenticating](EXILED/Exiled.Events/Patches/Events/Player/PreAuthenticating.cs) | `ProcessConnectionRequest` | Anchor not found: the `ldstr` anchor was compared by reference. It is compared by value now; the locals still match 15.0. |
| [Server/RoundEnd](EXILED/Exiled.Events/Patches/Events/Server/RoundEnd.cs) | `RoundSummary._ProcessServerSideCode` (iterator `MoveNext`) | Same `ldstr` reference comparison, changed to a value comparison. |
| [Player/SendingValidGameConsoleCommand](EXILED/Exiled.Events/Patches/Events/Player/SendingValidGameConsoleCommand.cs) | `QueryProcessor.ProcessGameConsoleQuery` | Invalid IL: 15.0 runs the command inside try/catch/finally. Rebuilt on the new locals: a deny sends the reply and returns before the try; SentValidCommand stays in the finally and only fires for commands that exist. |
| [Scp079/ElevatorTeleporting](EXILED/Exiled.Events/Patches/Events/Scp079/ElevatorTeleporting.cs) | `Scp079ElevatorStateChanger.ServerProcessCmd` | Commented out in the import. `CurrentCamera` is now `TryGetCurrentCamera(out camera)`; the room comes from that local. |
| [Scp079/LockingDown](EXILED/Exiled.Events/Patches/Events/Scp079/LockingDown.cs) | `Scp079LockdownRoomAbility.ServerProcessCmd` | Commented out in the import. Rebuilt before LabAPI's LockingDownRoom; `AuxiliaryPowerCost` still replaces `_cost`, and a deny returns without the RPC as before. |
| [Scp173/BeingObserved](EXILED/Exiled.Events/Patches/Events/Scp173/BeingObserved.cs) | `Scp173ObserversTracker.IsObservedBy` | Invalid IL. New anchor after `GetObservationStatus`. |
| [Scp2536/FoundPosition](EXILED/Exiled.Events/Patches/Events/Scp2536/FoundPosition.cs) | `Scp2536Controller.ServerFindTarget` | Invalid IL since the patch was added: it popped the `bool` result and never pushed it back. It now returns `true`. |
| [Scp939/Focus](EXILED/Exiled.Events/Patches/Events/Scp939/Focus.cs) | `KeySyncSubroutine<Scp939Role>.ServerProcessCmd` | Not applied: `Scp939FocusKeySync` inherits the method since 15.0, and Harmony only finds declared methods. The code is shared with other key-sync abilities, so the event is only raised for `Scp939FocusKeySync`. |
| [Scp939/SavingVoice](EXILED/Exiled.Events/Patches/Events/Scp939/SavingVoice.cs) | `MimicryRecorder.OnKillAssist` | Not applied: `OnAnyPlayerKilled` is inherited. The event is raised at the start of `OnKillAssist`, and a deny skips saving the voice. |
| [Fixes/GrenadePropertiesFix](EXILED/Exiled.Events/Patches/Fixes/GrenadePropertiesFix.cs) | `ThrowableItem.ServerThrow` | Invalid IL: `ServerThrow` returns the projectile now. The error path returns `null`. |

`Player/ReceivingGunSound` and `Player/SendingGunSound` were on the first list by mistake: the first check did not call their `Prepare()` method. Both pass.

Deleted because Northwood fixed the bug in 15.0 (no other file referenced them):

- Fixes/FixScp1507DestroyingDoor.cs: `TryAttackDoor` now passes `new Footprint(Owner)`.
- Fixes/Fix106RegenerationWithScp244.cs: `Hypothermia.CanBeAffected` checks `Scp106Role.IsStalking`.
- Fixes/FixElevatorChamberAwake.cs: already an empty class whose body said it was fixed by Northwood.
