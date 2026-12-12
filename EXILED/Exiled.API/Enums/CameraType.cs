// -----------------------------------------------------------------------
// <copyright file="CameraType.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1124 // Do not use regions
#pragma warning disable CS1591 // XML Comment Missing
#pragma warning disable SA1602 // Enumeration items should be documented

namespace Exiled.API.Enums
{
    using Features;

    /// <summary>
    /// Unique identifier for the different types of SCP-079 cameras.
    /// </summary>
    /// <seealso cref="Camera.Type"/>
    /// <seealso cref="Camera.Get(CameraType)"/>
    /// <seealso cref="Camera.TryGet(CameraType, out Camera)"/>
    public enum CameraType
    {
        /// <summary>
        /// Represents an unknown camera.
        /// </summary>
        Unknown,
        #region Ez
        EzChkptHall,
        EzCrossing,
        EzCurve,
        EzHallway,
        EzThreeWay,
        EzGateA,
        EzGateB,
        EzIntercomBottom,
        EzIntercomHall,
        EzIntercomPanel,
        EzIntercomStairs,
        EzLargeOffice,
        EzLoadingDock,
        EzMinorOffice,
        EzTwoStoryOffice,
        #endregion
        #region Hcz
        Hcz049ContChamber,
        Hcz049ElevTop,
        Hcz049Hallway,
        Hcz049TopFloor,
        Hcz049Outside,
        Hcz079Airlock,
        Hcz079ContChamber,
        Hcz079Hallway,
        Hcz079KillSwitch,
        Hcz096ContChamber,
        Hcz106Bridge,
        Hcz106Catwalk,
        Hcz106Recontainment,
        HczChkptEz,
        HczChkptHcz,
        [System.Obsolete("This Camera no longer exist.")]
        HczHIDChamber,
        [System.Obsolete("This Camera no longer exist.")]
        HczHIDHallway,
        Hcz939,
        HczArmory,
        HczArmoryInterior,
        HczCrossing,
        HczElevSysA,
        HczElevSysB,
        HczElevSysC,
        HczHallway,
        HczThreeWay,
        HczTeslaGate,
        HczTestroomBridge,
        HczTestroomMain,
        HczTestroomOffice,
        HczWarheadArmory,
        HczWarheadControl,
        HczWarheadHallway,
        [System.Obsolete("This Camera no longer exist.")]
        HczWarheadTop,
        #endregion
        #region Lcz
        LczPtBottom,
        LczPtContChamber,
        LczPtHall,
        LczPtStairs,
        Lcz914Airlock,
        Lcz914ElevatorLower,
        Lcz914ElevatorUpper,
        Lcz914Stairwell,
        Lcz914Hallway,
        Lcz914ContChamber,
        LczAirlock,
        LczArmory,
        LczCellblockBack,
        LczCellblockEntry,
        LczChkptAEntry,
        LczChkptAInner,
        LczChkptBEntry,
        LczChkptBInner,
        LczChkptCEntry,
        LczChkptCInner,
        LczGlassroom,
        LczGlassroomEntry,
        LczGreenhouse,
        LczGreenhouse2,
        LczCrossing,
        LczCurve,
        LczElevSysA,
        LczElevSysB,
        LczElevSysC,
        LczHallway,
        LczThreeWay,
        LczPcOffice,
        LczRestrooms,
        LczTcHallway,
        LczTestChamber,
        #endregion
        #region Surface
        ExitPassage,
        GateASurface,
        GateBSurface,
        MainStreet,
        SurfaceAirlock,
        SurfaceBridge,
        TunnelEntrance,
        #endregion
        #region new
        Hcz173Outside,
        Hcz173Stairs,
        Hcz173ContChamber,
        [System.Obsolete("This Camera no longer exist.")]
        Hcz173Hallway,
        HczCurve,
        HczJunkMain,
        HczJunkHallway,
        HczCornerDeep,
        HczDSS08,
        HczMicroHIDStairs,
        HczPipesHallway,
        HczWarheadStarboardElevator,
        HczMicroHIDMain,
        HczWarheadTopElevators,
        HczWarheadConnector,
        HczWarheadPortElevator,
        HczMicroHIDLab,
        HczPipesMain,
        HczScp127Lab,
        HczScp127Containment,
        HczServersUpperStorage,
        HczLowerServerStorage,
        HczServerStaircase,
        #endregion

        #region custom
        EzArmCameraToy,
        EzCameraToy,
        HczCameraToy,
        LczCameraToy,
        SzCameraToy,
        #endregion

        #region new
        HczDss12,
        EzGateAInterior,
        EzGateAElevators,
        EzGateBInterior,
        EzGateBSide,
        EzGateAStairwell,
        EzGateAUpper,
        HczLoadingBay,
        HczLoadingBayRamp,
        HczLoadingBayStairwell,
        #endregion

        // Cassie Surface Room
        CassieMainLobby,
        CassieAuxBridge,
        CassieObservationRoom,
        CassieUtilityRoom,
        CassieUnderPass,
        CassieChamber,
        CassieLoadDock,

        // GateA Surface
        GateALockerRoom,
        GateAEntrance,
        GateAJanitorRoom,
        GateAStaircase,
        GateACheckpoint,
        GateAElevators,
        GateALockerEvac,
        GateAFireExit,
        GateARoad,

        // GateB Surface
        GateBCargoDock,
        GateB1_B,
        GateBUnloadArea,
        GateBConnector,
        GateBElevator,
        GateBTunnel,
        GateBSanitation,
        Site02Entrance,

        // Garage
        GarageInterior,
        GarageUnderpass,
        GarageBackDoor,
        GarageEntrance,
    }
}