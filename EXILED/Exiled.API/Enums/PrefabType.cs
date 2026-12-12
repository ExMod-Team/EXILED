// -----------------------------------------------------------------------
// <copyright file="PrefabType.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Enums
{
    using System;

    using Exiled.API.Features.Attributes;

    /// <summary>
    /// Type of prefab.
    /// </summary>
    /// <seealso cref="Features.PrefabHelper"/>
    public enum PrefabType
    {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
#pragma warning disable SA1602 // Enumeration items should be documented
        [Prefab(3816198336, "Player")]
        Player,

        [Prefab(1883254029, "EZ BreakableDoor")]
        EZBreakableDoor,

        [Prefab(2295511789, "HCZ BreakableDoor")]
        HCZBreakableDoor,

        [Prefab(3038351124, "LCZ BreakableDoor")]
        LCZBreakableDoor,

        // TODO: refactor HCZ door wall connector support
        [Prefab(400539138, "HCZ OneSided")]
        HCZOneSided,

        [Prefab(2060920286, "HCZ TwoSided")]
        HCZTwoSided,

        [Prefab(3343949480, "OpenHallway")]
        HCZOpenHallway,

        [Prefab(3999209566, "Broken Electrical Box Open Connector")]
        HCZOpenHallway_Construct_A,

        [Prefab(38976586, "Pipes Long Open Connector")]
        HCZOpenHallway_Clutter_A,

        [Prefab(1687661105, "Simple Boxes Open Connector")]
        HCZOpenHallway_Clutter_B,

        [Prefab(147203050, "Pipes Short Open Connector")]
        HCZOpenHallway_Clutter_C,

        [Prefab(1102032353, "Boxes Ladder Open Connector")]
        HCZOpenHallway_Clutter_D,

        [Prefab(2490430134, "Tank-Supported Shelf Open Connector")]
        HCZOpenHallway_Clutter_E,

        [Prefab(2673083832, "Angled Fences Open Connector")]
        HCZOpenHallway_Clutter_F,

        [Prefab(2536312960, "Huge Orange Pipes Open Connector")]
        HCZOpenHallway_Clutter_G,

        [Prefab(2176035362, "HCZ BulkDoor")]
        HCZBulkDoor,

        [Prefab(1704345398, "sportTargetPrefab")]
        SportTarget,

        [Prefab(858699872, "dboyTargetPrefab")]
        DBoyTarget,

        [Prefab(3613149668, "binaryTargetPrefab")]
        BinaryTarget,

        [Prefab(1306864341, "TantrumObj")]
        TantrumObj,

        [Prefab(1321952889, "PrimitiveObjectToy")]
        PrimitiveObjectToy,

        [Prefab(3956448839, "LightSourceToy")]
        LightSourceToy,

        [Prefab(712426663, "SpeakerToy")]
        SpeakerToy,

        [Prefab(2672653014, "KeycardPickup")]
        RegularKeycardPickup,

        // TODO: remove duplicate with KeycardPickupChaos
        [Prefab(2842703865, "KeycardPickup_Chaos")]
        ChaosKeycardPickup,

        [Prefab(248357067, "RadioPickup")]
        RadioPickup,

        [Prefab(1925130715, "FirearmPickup")]
        FirearmPickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(1925130715, "Com15Pickup")]
        Com15Pickup,

        [Prefab(2808038258, "MedkitPickup")]
        MedkitPickup,

        [Prefab(2606539874, "FlashlightPickup")]
        FlashlightPickup,

        [Prefab(2974277164, "MicroHidPickup")]
        MicroHidPickup,

        [Prefab(1367360155, "SCP500Pickup")]
        SCP500Pickup,

        [Prefab(689511071, "SCP207Pickup")]
        SCP207Pickup,

        [Prefab(4056235189, "Ammo12gaPickup")]
        Ammo12gaPickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(212068596, "E11SRPickup")]
        E11SRPickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(1982658896, "CrossvecPickup")]
        CrossvecPickup,

        [Prefab(2474630775, "Ammo556mmPickup")]
        Ammo556mmPickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(3462306180, "Fsp9Pickup")]
        Fsp9Pickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(2405374689, "LogicerPickup")]
        LogicerPickup,

        [Prefab(1273232029, "HegPickup")]
        HegPickup,

        [Prefab(3871663704, "FlashbangPickup")]
        FlashbangPickup,

        [Prefab(1499866827, "Ammo44calPickup")]
        Ammo44calPickup,

        [Prefab(3685499023, "Ammo762mmPickup")]
        Ammo762mmPickup,

        [Prefab(2344368365, "Ammo9mmPickup")]
        Ammo9mmPickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(1749039070, "Com18Pickup")]
        Com18Pickup,

        [Prefab(3525743409, "Scp018Projectile")]
        Scp018Projectile,

        [Prefab(3711531185, "SCP268Pickup")]
        SCP268Pickup,

        [Prefab(1573779433, "AdrenalinePrefab")]
        AdrenalinePrefab,

        [Prefab(3124923193, "PainkillersPickup")]
        PainkillersPickup,

        [Prefab(3134959991, "CoinPickup")]
        CoinPickup,

        [Prefab(941440279, "Light Armor Pickup")]
        LightArmorPickup,

        [Prefab(3118088094, "Combat Armor Pickup")]
        CombatArmorPickup,

        [Prefab(3164421243, "Heavy Armor Pickup")]
        HeavyArmorPickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(1861159387, "RevolverPickup")]
        RevolverPickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(3814984482, "AkPickup")]
        AkPickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(3180035653, "ShotgunPickup")]
        ShotgunPickup,

        [Prefab(464602874, "Scp330Pickup")]
        Scp330Pickup,

        [Prefab(1983050408, "Scp2176Projectile")]
        Scp2176Projectile,

        [Prefab(2088018000, "SCP244APickup Variant")]
        SCP244APickup,

        [Prefab(3030062014, "SCP244BPickup Variant")]
        SCP244BPickup,

        [Prefab(2702950243, "SCP1853Pickup")]
        SCP1853Pickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(3881162440, "DisruptorPickup")]
        DisruptorPickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(504857316, "Com45Pickup")]
        Com45Pickup,

        [Prefab(303271247, "SCP1576Pickup")]
        SCP1576Pickup,

        [Prefab(2915316078, "JailbirdPickup")]
        JailbirdPickup,

        [Prefab(1209253563, "AntiSCP207Pickup")]
        AntiSCP207Pickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(2216560136, "FRMG0Pickup")]
        FRMG0Pickup,

        [Obsolete("This prefab no longer exists")]
        [Prefab(74988289, "A7Pickup")]
        A7Pickup,

        [Prefab(3532394942, "LanternPickup")]
        LanternPickup,

        [Prefab(4143962266, "SCP1344Pickup")]
        Scp1344Pickup,

        [Prefab(825024811, "Amnestic Cloud Hazard")]
        AmnesticCloudHazard,

        [Prefab(2286635216, "Scp018PedestalStructure Variant")]
        Scp018PedestalStructure,

        [Prefab(664776131, "Scp207PedestalStructure Variant")]
        Scp207PedestalStructure,

        [Prefab(3724306703, "Scp244PedestalStructure Variant")]
        Scp244PedestalStructure,

        [Prefab(3849573771, "Scp268PedestalStructure Variant")]
        Scp268PedestalStructure,

        [Prefab(373821065, "Scp500PedestalStructure Variant")]
        Scp500PedestalStructure,

        [Prefab(3962534659, "Scp1853PedestalStructure Variant")]
        Scp1853PedestalStructure,

        [Prefab(3578915554, "Scp2176PedestalStructure Variant")]
        Scp2176PedestalStructure,

        [Prefab(3372339835, "Scp1576PedestalStructure Variant")]
        Scp1576PedestalStructure,

        [Prefab(2399831573, "AntiScp207PedestalStructure Variant")]
        AntiScp207PedestalStructure,

        [Prefab(1763950070, "Scp1344PedestalStructure Variant")]
        Scp1344PedestalStructure,

        [Prefab(2830750618, "LargeGunLockerStructure")]
        LargeGunLockerStructure,

        [Prefab(2372810204, "Experimental Weapon Locker")]
        ExperimentalLockerStructure,

        [Prefab(3352879624, "RifleRackStructure")]
        RifleRackStructure,

        [Prefab(1964083310, "MiscLocker")]
        MiscLocker,

        [Prefab(2724603877, "Scp079GeneratorStructure")]
        GeneratorStructure,

        [Prefab(1783091262, "Spawnable Work Station Structure")]
        WorkstationStructure,

        [Prefab(4040822781, "RegularMedkitStructure")]
        RegularMedkitStructure,

        [Prefab(2525847434, "AdrenalineMedkitStructure")]
        AdrenalineMedkitStructure,

        [Prefab(427210814, "HegProjectile")]
        HegProjectile,

        [Prefab(2409733045, "FlashbangProjectile")]
        FlashbangProjectile,

        [Prefab(1062458989, "SCP-173 Ragdoll")]
        Scp173Ragdoll,

        [Obsolete("This prefab no longer exists")]
        [Prefab(1951328980, "Ragdoll_1")]
        Ragdoll1,

        [Prefab(992490681, "SCP-106 Ragdoll")]
        Scp106Ragdoll,

        [Obsolete("This prefab no longer exists")]
        [Prefab(3219675689, "Ragdoll_4")]
        Ragdoll4,

        [Prefab(417388851, "SCP-049 Ragdoll")]
        Ragdoll7,

        [Obsolete("This prefab no longer exists")]
        [Prefab(3185790062, "Ragdoll_6")]
        Ragdoll6,

        [Obsolete("This prefab no longer exists")]
        [Prefab(2567420661, "Ragdoll_8")]
        Ragdoll8,

        [Prefab(149379640, "SCP-096 Ragdoll")]
        Scp096Ragdoll,

        [Prefab(1862774274, "Zombie Ragdoll")]
        Ragdoll10,

        [Obsolete("This prefab no longer exists")]
        [Prefab(2710373253, "Ragdoll_Tut")]
        RagdollTutorial,

        [Obsolete("This prefab no longer exists")]
        [Prefab(1389252654, "Ragdoll_12")]
        Ragdoll12,

        [Prefab(3175759689, "SCP-939 Ragdoll")]
        Scp939Ragdoll,

        [Prefab(3721192489, "SCP-3114 Ragdoll")]
        Scp3114Ragdoll,

        [Prefab(2588580243, "ElevatorChamber")]
        ElevatorChamber,

        [Prefab(1757973841, "ElevatorChamber Gates")]
        ElevatorChamber_Gates,

        [Prefab(912031041, "ElevatorChamberNuke")]
        ElevatorChamberNuke,

        [Prefab(3087007600, "CapybaraToy")]
        CapybaraToy,

        [Prefab(3539746802, "Sinkhole")]
        Sinkhole,

        [Prefab(1548138668, "Auto Humanoid Ragdoll")]
        AutoRagdoll,

        [Prefab(1323017091, "ElevatorChamberCargo")]
        ElevatorChamberCargo,

        [Prefab(359728307, "InvisibleInteractableToy")]
        InvisibleInteractableToy,

        [Prefab(1824808402, "EzArmCameraToy")]
        EzArmCameraToy,

        [Prefab(3375932423, "EzCameraToy")]
        EzCameraToy,

        [Prefab(144958943, "HczCameraToy")]
        HczCameraToy,

        [Prefab(2026969629, "LczCameraToy")]
        LczCameraToy,

        [Prefab(1734743361, "SzCameraToy")]
        SzCameraToy,

        [Prefab(2842703865, "KeycardPickup_Chaos")]
        KeycardPickupChaos,

        [Prefab(162530276, "TextToy")]
        TextToy,

        [Prefab(4046276968, "Spawnable Unsecured Pryable GateDoor")]
        SpawnableUnsecuredPryableGateDoor,

        [Prefab(2332883846, "CullableParentToy")]
        CullableParentToy,

        [Prefab(3938583646, "WaypointToy")]
        WaypointToy,

        [Obsolete("Only available for Halloween.")]
        [Prefab(1891631329, "PrismaticCloud")]
        PrismaticCloud,

        [Prefab(2157375951, "TantrumObj (Brown Candy)")]
        TantrumObjBrownCandy,

        [Prefab(1145481038, "Scp1509Pickup")]
        Scp1509Pickup,

        [Obsolete("Only available for Halloween and AprilFools.")]
        [Prefab(1359696107, "Hubert Moon")]
        HubertMoon,

        [Obsolete("Only available for Halloween and AprilFools.")]
        [Prefab(4075838184, "Scp018Projectile Halloween")]
        Scp018ProjectileHalloween,

        [Obsolete("Only available for Halloween and AprilFools.")]
        [Prefab(3262457219, "JailbirdPickup Halloween")]
        JailbirdPickupHalloween,

        [Prefab(1712001893, "Scp1509PedestalStructure Variant")]
        Scp1509PedestalStructureVariant,

        [Obsolete("Only available for Halloween and AprilFools.")]
        [Prefab(517392265, "SCP-173 Ragdoll - MrNutty Sombrero Variant")]
        Scp173RagdollMrNuttySombreroVariant,

        [Obsolete("Only available for Halloween and AprilFools.")]
        [Prefab(2174094462, "SCP-049 Ragdoll Halloween")]
        Scp049RagdollHalloween,

        [Obsolete("Only available for Halloween and AprilFools.")]
        [Prefab(4255002108, "SCP-096 Ragdoll Halloween")]
        Scp096RagdollHalloween,

        [Obsolete("Only available for Halloween and AprilFools.")]
        [Prefab(2556293836, "Zombie Ragdoll Halloween")]
        ZombieRagdollHalloween,

        [Obsolete("Only available for Halloween and AprilFools.")]
        [Prefab(213466224, "SCP-939 Ragdoll Halloween")]
        Scp939RagdollHalloween,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(689741320, "SCP-559 Cake")]
        Scp559Cake,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(2657863153, "SCP-956")]
        Scp956,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(1205960739, "SCP-2536 Tree")]
        Scp2536,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(2102014206, "Snowpile")]
        Snowpile,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(3401975113, "Scp018Projectile Christmas")]
        Scp018ProjectileChristmas,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(3223468476, "SnowballProjectile")]
        SnowballProjectile,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(296717882, "CoalPickup")]
        CoalPickup,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(409273101, "TapePlayerPickup")]
        Scp1507TapePickup,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(3971391978, "Scp021JPickup")]
        Scp021JPickup,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(142820664, "CoalProjectile")]
        CoalProjectile,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(2405470903, "Scp2536Projectile")]
        Scp2536Projectile,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(1496232901, "SCP-173 Ragdoll Variant")]
        Scp173RagdollChristmas,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(6069361, "SnowPoop - TantrumObj")]
        SnowTantrum,

        [Obsolete("Only available for Christmas and AprilFools.")]
        [Prefab(3654754970, "SCP-1507 Ragdoll")]
        Scp1507Ragdoll,

        [Prefab(2731931609, "Elevator Gate A Chamber")]
        ElevatorGateAChamber,

        [Prefab(3241267286, "DiagonalCargoElevator_GateB")]
        DiagonalCargoElevator,

        [Prefab(1939239137, "Scp914ElevatorChamber")]
        Scp914ElevatorChamber,

        [Prefab(3322540250, "MiniwaveElevator-chamber")]
        MiniwaveElevator,

        [Prefab(3681138314, "BlastDoor")]
        BlastDoor,

        [Prefab(820519043, "914 Door")]
        Lcz914Door,

        [Prefab(338897195, "Airlock Doors")]
        AirlockDoors,

        [Prefab(1886941126, "Cargo Elevator Door")]
        CargoElevatorDoor,

        [Prefab(691108850, "Nuke Elevator Door")]
        NukeElevatorDoor,

        [Prefab(3435881095, "Checkpoint Gate")]
        CheckpointGate,

        [Prefab(4040215894, "Checkpoint Single")]
        CheckpointSingle,

        [Prefab(1196041917, "Diagonal Cargo Elevator Door")]
        DiagonalCargoElevatorDoor,

        [Prefab(3491221603, "Elevator Door Gate A")]
        GateAElevatorDoor,

        [Prefab(3404893689, "Elevator Door")]
        ElevatorDoor,

        [Prefab(3480643938, "EZ Keycard BreakableDoor")]
        EzKeycardBreakableDoor,

        [Prefab(3199336142, "EZ PortallessBreakableDoor")]
        EzPortallessBreakableDoor,

        [Prefab(1345283399, "Keycard BreakableDoor")]
        KeycardBreakableDoor,

        [Prefab(3662719048, "Keycard Pryable GateDoor")]
        KeycardPryableDoor,

        [Prefab(3889179371, "LCZ PortallessBreakableDoor")]
        LczPortallessBreakableDoor,

        [Prefab(3692969284, "Prison BreakableDoor")]
        PrisonBreakableDoor,

        [Prefab(2350528778, "Unsecured Pryable GateDoor")]
        UnsecuredPryableDoor,

        [Prefab(2973459945, "Barbed Wire")]
        BarbedWire,

        [Prefab(2702927953, "MetalGate")]
        MetalGate,

        [Prefab(1946755374, "Tesla Gate Rework")]
        TeslaGateRework,

        [Prefab(299746732, "Tesla Gate")]
        TeslaGate,

        [Prefab(2527986335, "ChaosShoes")]
        ChaosShoes,

        [Prefab(1654545931, "ClassDShoes")]
        ClassDShoes,

        [Prefab(1953250745, "GuardShoes")]
        GuardShoes,

        [Prefab(564970011, "MTFShoes")]
        MtfShoes,

        [Prefab(1030036853, "ScientistShoes")]
        ScientistShoes,

        [Prefab(1897589383, "Landline Phone")]
        LandlinePhone,

        [Prefab(3845715626, "GarageDoor_White Variant")]
        WhiteGarageDoor,

        [Prefab(4275521551, "GarageDoor_White_Tall")]
        TallWhiteGarageDoor,

        [Prefab(1623066001, "GarageDoor_Yellow")]
        YellowGarageDoor,

        [Prefab(2748436286, "SZ Exterior Double Door")]
        SzExteriorDoubleDoor,

        [Prefab(177599042, "SZ Exterior Single door")]
        SzExteriorSingleDoor,

        [Prefab(2316551888, "SZ Interior Single door")]
        SzInteriorSingleDoor,

        [Prefab(370796892, "EmergencySurfaceGeneratorStructure")]
        EmergencyGenerator,

        [Prefab(2901306580, "EngineerPersonnelLocker")]
        EngineerLocker,

        [Prefab(3354554057, "FacilityGuardPersonnelLocker")]
        FacilityGuardLocker,

        [Prefab(4209168462, "OfficeWorkerPersonnelLocker")]
        OfficeWorkerLocker,

        [Prefab(1860682831, "ScientistPersonnelLocker")]
        ScientistLocker,

        [Prefab(4050610409, "VacantPersonnelLocker")]
        VacantLocker,

        [Prefab(533918364, "PedestalStructure")]
        PedestalStructure,

        [Prefab(1448962126, "PedestalStructureRounded Variant")]
        RoundedPedestalStructure,

        [Prefab(2277050383, "Work Station")]
        WorkStation,
    }
}