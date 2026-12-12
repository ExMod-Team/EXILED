// -----------------------------------------------------------------------
// <copyright file="Camera.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Enums;

    using Exiled.API.Extensions;
    using Exiled.API.Interfaces;

    using MapGeneration;

    using PlayerRoles.PlayableScps.Scp079;
    using PlayerRoles.PlayableScps.Scp079.Cameras;
    using PlayerRoles.PlayableScps.Scp079.GUI;

    using UnityEngine;

    using CameraType = Enums.CameraType;

    /// <summary>
    /// The in-game Scp079Camera.
    /// </summary>
    public class Camera : IWrapper<Scp079Camera>, IWorldSpace
    {
        /// <summary>
        /// A <see cref="Dictionary{TKey,TValue}"/> containing all known <see cref="Scp079Camera"/>s and their corresponding <see cref="Camera"/>.
        /// </summary>
        internal static readonly Dictionary<Scp079Camera, Camera> Camera079ToCamera = new(250, new ComponentsEqualityComparer());

        private static readonly Dictionary<string, CameraType> NameToCameraType = new()
        {
            // Entrance Zone
            ["CHKPT (EZ HALL)"] = CameraType.EzChkptHall,
            ["EZ CROSSING"] = CameraType.EzCrossing,
            ["EZ CURVE"] = CameraType.EzCurve,
            ["EZ HALLWAY"] = CameraType.EzHallway,
            ["EZ THREE-WAY"] = CameraType.EzThreeWay,
            ["GATE A"] = CameraType.EzGateA,
            ["GATE B"] = CameraType.EzGateB,
            ["INTERCOM BOTTOM"] = CameraType.EzIntercomBottom,
            ["INTERCOM HALL"] = CameraType.EzIntercomHall,
            ["INTERCOM PANEL"] = CameraType.EzIntercomPanel,
            ["INTERCOM STAIRS"] = CameraType.EzIntercomStairs,
            ["LARGE OFFICE"] = CameraType.EzLargeOffice,
            ["LOADING DOCK"] = CameraType.EzLoadingDock,
            ["MINOR OFFICE"] = CameraType.EzMinorOffice,
            ["TWO-STORY OFFICE"] = CameraType.EzTwoStoryOffice,

            // Heavy Containment Zone
            ["049 OUTSIDE"] = CameraType.Hcz049Outside,
            ["049 CONT CHAMBER"] = CameraType.Hcz049ContChamber,
            ["049/173 TOP"] = CameraType.Hcz049ElevTop,
            ["049 HALLWAY"] = CameraType.Hcz049Hallway,
            ["173 OUTSIDE"] = CameraType.Hcz173Outside,
            ["049/173 BOTTOM"] = CameraType.Hcz049TopFloor,
            ["079 AIRLOCK"] = CameraType.Hcz079Airlock,
            ["079 CONT CHAMBER"] = CameraType.Hcz079ContChamber,
            ["079 HALLWAY"] = CameraType.Hcz079Hallway,
            ["079 KILL SWITCH"] = CameraType.Hcz079KillSwitch,
            ["096 CONT CHAMBER"] = CameraType.Hcz096ContChamber,
            ["106 BRIDGE"] = CameraType.Hcz106Bridge,
            ["106 CATWALK"] = CameraType.Hcz106Catwalk,
            ["106 RECONTAINMENT"] = CameraType.Hcz106Recontainment,
            ["CHKPT (EZ)"] = CameraType.HczChkptEz,
            ["CHKPT (HCZ)"] = CameraType.HczChkptHcz,
            ["HCZ 939"] = CameraType.Hcz939,
            ["HCZ ARMORY"] = CameraType.HczArmory,
            ["HCZ ARMORY INTERIOR"] = CameraType.HczArmoryInterior,
            ["HCZ CROSSING"] = CameraType.HczCrossing,
            ["HCZ ELEV SYS A"] = CameraType.HczElevSysA,
            ["HCZ ELEV SYS B"] = CameraType.HczElevSysB,
            ["HCZ ELEV SYS C"] = CameraType.HczElevSysC,
            ["HCZ HALLWAY"] = CameraType.HczHallway,
            ["HCZ THREE-WAY"] = CameraType.HczThreeWay,
            ["TESLA GATE"] = CameraType.HczTeslaGate,
            ["TESTROOM BRIDGE"] = CameraType.HczTestroomBridge,
            ["TESTROOM MAIN"] = CameraType.HczTestroomMain,
            ["TESTROOM OFFICE"] = CameraType.HczTestroomOffice,
            ["WARHEAD ARMORY"] = CameraType.HczWarheadArmory,
            ["WARHEAD CONTROL"] = CameraType.HczWarheadControl,
            ["WARHEAD HALLWAY"] = CameraType.HczWarheadHallway,
            ["173 STAIRS"] = CameraType.Hcz173Stairs,
            ["173 CONT CHAMBER"] = CameraType.Hcz173ContChamber,

            // Light Containment Zone
            ["PT BOTTOM"] = CameraType.LczPtBottom,
            ["PT HALL"] = CameraType.LczPtHall,
            ["PT STAIRS"] = CameraType.LczPtStairs,
            ["PT CONT CHAMBER"] = CameraType.LczPtContChamber,

            ["914 AIRLOCK"] = CameraType.Lcz914Airlock,
            ["914 ELEVATOR LOWER"] = CameraType.Lcz914ElevatorLower,
            ["914 ELEVATOR UPPER"] = CameraType.Lcz914ElevatorUpper,
            ["914 STAIRWELL"] = CameraType.Lcz914Stairwell,
            ["914 HALLWAY"] = CameraType.Lcz914Hallway,
            ["914 CONT CHAMBER"] = CameraType.Lcz914ContChamber,
            ["AIRLOCK"] = CameraType.LczAirlock,
            ["ARMORY"] = CameraType.LczArmory,
            ["CELLBLOCK BACK"] = CameraType.LczCellblockBack,
            ["CELLBLOCK ENTRY"] = CameraType.LczCellblockEntry,
            ["CHKPT A ENTRY"] = CameraType.LczChkptAEntry,
            ["CHKPT A INNER"] = CameraType.LczChkptAInner,
            ["CHKPT B ENTRY"] = CameraType.LczChkptBEntry,
            ["CHKPT B INNER"] = CameraType.LczChkptBInner,
            ["CHKPT C ENTRY"] = CameraType.LczChkptCEntry,
            ["CHKPT C INNER"] = CameraType.LczChkptCInner,
            ["GLASSROOM"] = CameraType.LczGlassroom,
            ["GLASSROOM ENTRY"] = CameraType.LczGlassroomEntry,
            ["GREENHOUSE"] = CameraType.LczGreenhouse,
            ["GREENHOUSE 2"] = CameraType.LczGreenhouse2,
            ["LCZ CROSSING"] = CameraType.LczCrossing,
            ["LCZ CURVE"] = CameraType.LczCurve,
            ["LCZ ELEV SYS A"] = CameraType.LczElevSysA,
            ["LCZ ELEV SYS B"] = CameraType.LczElevSysB,
            ["LCZ ELEV SYS C"] = CameraType.LczElevSysC,
            ["LCZ HALLWAY"] = CameraType.LczHallway,
            ["LCZ THREE-WAY"] = CameraType.LczThreeWay,
            ["PC OFFICE"] = CameraType.LczPcOffice,
            ["RESTROOMS"] = CameraType.LczRestrooms,
            ["TC HALLWAY"] = CameraType.LczTcHallway,
            ["TEST CHAMBER"] = CameraType.LczTestChamber,

            // Surface
            ["EXIT PASSAGE"] = CameraType.ExitPassage,
            ["GATE A SURFACE"] = CameraType.GateASurface,
            ["GATE B SURFACE"] = CameraType.GateBSurface,
            ["MAIN STREET"] = CameraType.MainStreet,
            ["SURFACE AIRLOCK"] = CameraType.SurfaceAirlock,
            ["SURFACE BRIDGE"] = CameraType.SurfaceBridge,
            ["TUNNEL ENTRANCE"] = CameraType.TunnelEntrance,

            // new
            ["HCZ CURVE"] = CameraType.HczCurve,
            ["JUNK MAIN"] = CameraType.HczJunkMain,
            ["JUNK HALLWAY"] = CameraType.HczJunkHallway,
            ["CORNER DEEP"] = CameraType.HczCornerDeep,
            ["DSS-08"] = CameraType.HczDSS08,
            ["MICROHID STAIRS"] = CameraType.HczMicroHIDStairs,
            ["PIPES HALLWAY"] = CameraType.HczPipesHallway,
            ["PIPES MAIN"] = CameraType.HczPipesMain,
            ["WARHEAD STARBOARD ELEVATOR"] = CameraType.HczWarheadStarboardElevator,
            ["MICROHID MAIN"] = CameraType.HczMicroHIDMain,
            ["MICROHID LAB"] = CameraType.HczMicroHIDLab,
            ["WARHEAD TOP ELEVATORS"] = CameraType.HczWarheadTopElevators,
            ["WARHEAD CONNECTOR"] = CameraType.HczWarheadConnector,
            ["WARHEAD PORT ELEVATOR"] = CameraType.HczWarheadPortElevator,
            ["HCZ SCP-127 LAB"] = CameraType.HczScp127Lab,
            ["HCZ SCP-127 CONTAINMENT"] = CameraType.HczScp127Containment,
            ["HCZ SERVERS UPPER STORAGE"] = CameraType.HczServersUpperStorage,
            ["HCZ LOWER SERVER STORAGE"] = CameraType.HczLowerServerStorage,
            ["HCZ SERVERS STAIRCASE"] = CameraType.HczServerStaircase,
            ["DSS-12"] = CameraType.HczDss12,
            ["GATE A INTERIOR"] = CameraType.EzGateAInterior,
            ["GATE A ELEVATORS"] = CameraType.EzGateAElevators,
            ["GATE B INTERIOR"] = CameraType.EzGateBInterior,
            ["GATE B SIDE"] = CameraType.EzGateBSide,
            ["GATE A STAIRWELL"] = CameraType.EzGateAStairwell,
            ["GATE A UPPER"] = CameraType.EzGateAUpper,

            ["LOADING BAY"] = CameraType.HczLoadingBay,
            ["HCZ LOADING RAMP"] = CameraType.HczLoadingBayRamp,
            ["STAIRWELL"] = CameraType.HczLoadingBayStairwell,

            // New SurfaceZone

            // Cassie Surface Room
            ["CASSIE MAIN LOBBY"] = CameraType.CassieMainLobby,
            ["CASSIE AUX BRIDGE"] = CameraType.CassieAuxBridge,
            ["CASSIE OBSERVATION ROOM"] = CameraType.CassieObservationRoom,
            ["CASSIE UTILITY ROOM"] = CameraType.CassieUtilityRoom,
            ["CASSIE UNDERPASS"] = CameraType.CassieUnderPass,
            ["CASSIE CHAMBER"] = CameraType.CassieChamber,
            ["CASSIE LOAD DOCK"] = CameraType.CassieLoadDock,

            // GateA Surface
            ["GATE A LOCKER ROOM"] = CameraType.GateALockerRoom,
            ["GATE A ENTRANCE"] = CameraType.GateAEntrance,
            ["GATE A JANITOR ROOM"] = CameraType.GateAJanitorRoom,
            ["GATE A STAIRCASE"] = CameraType.GateAStaircase,
            ["GATE A CHECKPOINT"] = CameraType.GateACheckpoint,
            ["GATE A ELEVATORS"] = CameraType.GateAElevators,
            ["GATE A LOCKER EVAC"] = CameraType.GateALockerEvac,
            ["GATE A FIRE EXIT"] = CameraType.GateAFireExit,
            ["GATE A ROAD"] = CameraType.GateARoad,

            // GateB Surface
            ["GATE B CARGO DOCK"] = CameraType.GateBCargoDock,
            ["GATE B 1-B"] = CameraType.GateB1_B,
            ["GATE B UNLOAD AREA"] = CameraType.GateBUnloadArea,
            ["GATE B CONNECTOR"] = CameraType.GateBConnector,
            ["GATE B ELEVATOR"] = CameraType.GateBElevator,
            ["GATE B TUNNEL"] = CameraType.GateBTunnel,
            ["GATE B SANITATION"] = CameraType.GateBSanitation,
            ["SITE-02 ENTRANCE"] = CameraType.Site02Entrance,

            // Garage
            ["GARAGE INTERIOR"] = CameraType.GarageInterior,
            ["GARAGE UNDERPASS"] = CameraType.GarageUnderpass,
            ["GARAGE BACKDOOR"] = CameraType.GarageBackDoor,
            ["GARAGE ENTRANCE"] = CameraType.GarageEntrance,

            // CustomCamera
            ["EZ ARM CAMERA TOY"] = CameraType.EzArmCameraToy,
            ["EZ CAMERA TOY"] = CameraType.EzCameraToy,
            ["HCZ CAMERA TOY"] = CameraType.HczCameraToy,
            ["LCZ CAMERA TOY"] = CameraType.LczCameraToy,
            ["SZ CAMERA TOY"] = CameraType.SzCameraToy,
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="Camera"/> class.
        /// </summary>
        /// <param name="camera079">The base camera.</param>
        internal Camera(Scp079Camera camera079)
        {
            Base = camera079;
            Camera079ToCamera.Add(camera079, this);
            Type = GetCameraType();
            if (Base != null && Type is CameraType.Unknown)
            {
                if (Base.IsToy)
                {
                    // If NW gives a way to tell CameraType by game object, set Type here, otherwise we cant tell what CameraType is.
                }
                else
                {
                    Log.Warn($"[Camera] Add CameraType entry for: [Room: {Room?.Type ?? RoomType.Unknown} Name: {Name}]");
                }
            }
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Camera"/> which contains all the <see cref="Camera"/> instances.
        /// </summary>
        public static IReadOnlyCollection<Camera> List => Camera079ToCamera.Values;

        /// <summary>
        /// Gets a random <see cref="Camera"/>.
        /// </summary>
        /// <returns><see cref="Camera"/> object.</returns>
        public static Camera Random => List.GetRandomValue();

        /// <summary>
        /// Gets the base <see cref="Scp079Camera"/>.
        /// </summary>
        public Scp079Camera Base { get; }

        /// <summary>
        /// Gets the camera's <see cref="UnityEngine.GameObject"/>.
        /// </summary>
        public GameObject GameObject => Base.gameObject;

        /// <summary>
        /// Gets the camera's <see cref="UnityEngine.Transform"/>.
        /// </summary>
        public Transform Transform => Base.transform;

        /// <summary>
        /// Gets a value indicating whether the Camera is the Main of it's Room.
        /// </summary>
        public bool IsMain => Base.IsMain;

        /// <summary>
        /// Gets the camera's name.
        /// </summary>
        public string Name => Base.Label;

        /// <summary>
        /// Gets the camera's id.
        /// </summary>
        public ushort Id => Base.SyncId;

        /// <summary>
        /// Gets the camera's <see cref="Room"/>.
        /// </summary>
        public Room Room => field ??= Room.Get(Base.Room);

        /// <summary>
        /// Gets the camera's <see cref="ZoneType"/>.
        /// </summary>
        public ZoneType Zone => Room?.Zone ?? ZoneType.Unspecified;

        /// <summary>
        /// Gets the camera's <see cref="CameraType"/>.
        /// </summary>
        public CameraType Type { get; }

        /// <summary>
        /// Gets the camera's position.
        /// </summary>
        public Vector3 Position => Base.Position;

        /// <summary>
        /// Gets or sets the camera's rotation.
        /// </summary>
        public Quaternion Rotation
        {
            get => Base.CameraAnchor.rotation;
            set => Base.CameraAnchor.rotation = value;
        }

        /// <summary>
        /// Gets the value of the <see cref="Camera"/> zoom.
        /// </summary>
        public float Zoom => Base.ZoomAxis.CurrentZoom;

        /// <summary>
        /// Gets or sets a value indicating whether this camera is being used by SCP-079.
        /// </summary>
        public bool IsBeingUsed
        {
            get => Base.IsActive;
            set => Base.IsActive = value;
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Camera"/> which contains all the <see cref="Camera"/> instances given a <see cref="IEnumerable{T}"/> of <see cref="Scp079Camera"/>.
        /// </summary>
        /// <param name="cameras">The <see cref="IEnumerable{T}"/> of <see cref="Scp079Camera"/>.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Camera"/>.</returns>
        public static IEnumerable<Camera> Get(IEnumerable<Scp079Camera> cameras) => cameras.Select(Get);

        /// <summary>
        /// Gets the <see cref="Camera"/> belonging to the <see cref="Scp079Camera"/>, if any.
        /// </summary>
        /// <param name="camera079">The base <see cref="Scp079Camera"/>.</param>
        /// <returns>A <see cref="Camera"/> or <see langword="null"/> if not found.</returns>
        public static Camera Get(Scp079Camera camera079)
        {
            if (camera079 == null)
                return null;

            if (Camera079ToCamera.TryGetValue(camera079, out Camera camera))
                return camera;

            return new(camera079);
        }

        /// <summary>
        /// Gets the <see cref="Camera"/> belonging to the <see cref="UnityEngine.GameObject"/>, if any.
        /// </summary>
        /// <param name="gameObject">The base <see cref="UnityEngine.GameObject"/>.</param>
        /// <returns>A <see cref="Camera"/> or <see langword="null"/> if not found.</returns>
        public static Camera Get(GameObject gameObject) => !gameObject ? null : Get(gameObject.GetComponentInParent<Scp079Camera>(false));

        /// <summary>
        /// Gets the <see cref="Camera"/> near this <see cref="Generator"/>, if any.
        /// </summary>
        /// <param name="generator">The camera where gene <see cref="Generator"/>.</param>
        /// <returns>A <see cref="Camera"/> or <see langword="null"/> if not found.</returns>
        public static Camera Get(Generator generator) => generator == null ? null : Get(Scp079GeneratorNotification.GetGeneratorCamera(generator.Base));

        /// <summary>
        /// Gets the <see cref="Camera"/> the best camera nearest and same room <see cref="Vector3"/>, if any.
        /// </summary>
        /// <param name="position">The camera where gene <see cref="Vector3"/>.</param>
        /// <returns>A <see cref="Camera"/> or <see langword="null"/> if not found.</returns>
        public static Camera Get(Vector3 position) => Get(Scp079ScannerNotification.GetBestCamera(position));

        /// <summary>
        /// Gets a <see cref="Camera"/> given the specified <paramref name="cameraId"/>.
        /// </summary>
        /// <param name="cameraId">The camera id to be searched for.</param>
        /// <returns>The <see cref="Camera"/> with the given id or <see langword="null"/> if not found.</returns>
        public static Camera Get(ushort cameraId) => Scp079InteractableBase.TryGetInteractable(cameraId, out Scp079InteractableBase scp079) ? Get(scp079.gameObject) : null;

        /// <summary>
        /// Gets a <see cref="Camera"/> given the specified <paramref name="cameraId"/>.
        /// </summary>
        /// <param name="cameraId">The camera id to be searched for.</param>
        /// <returns>The <see cref="Camera"/> with the given id or <see langword="null"/> if not found.</returns>
        [Obsolete("use Ushort instead of Uint", true)]
        public static Camera Get(uint cameraId) => Get((ushort)cameraId);

        /// <summary>
        /// Gets a <see cref="Camera"/> given the specified <paramref name="cameraName"/>.
        /// </summary>
        /// <param name="cameraName">The name of the camera.</param>
        /// <returns>The <see cref="Camera"/> or <see langword="null"/> if not found.</returns>
        public static Camera Get(string cameraName) => List.FirstOrDefault(camera => camera.Name == cameraName);

        /// <summary>
        /// Gets a <see cref="Camera"/> given the specified <paramref name="cameraType"/>.
        /// </summary>
        /// <param name="cameraType">The <see cref="CameraType"/> to search for.</param>
        /// <returns>The <see cref="Camera"/> with the given <see cref="CameraType"/> or <see langword="null"/> if not found.</returns>
        public static Camera Get(CameraType cameraType) => List.FirstOrDefault(camera => camera.Type == cameraType);

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Camera"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satify.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Camera"/> which contains elements that satify the condition.</returns>
        public static IEnumerable<Camera> Get(Func<Camera, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Get a <see cref="IEnumerable{T}"/> of <see cref="Camera"/> which contains all the <see cref="Camera"/> instance given a <see cref="IEnumerable{T}"/> of <see cref="Scp079Camera"/>.
        /// </summary>
        /// <param name="cameras">the <see cref="IEnumerable{T}"/> of <see cref="Scp079Camera"/>.</param>
        /// <param name="result">return a <see cref="IEnumerable{T}"/> of <see cref="Camera"/>, it's can be valid, or <see langword="null"/>, depending if <see cref="Scp079Camera"/> it's null or not.</param>
        /// <returns>a bool result if return sequence contain valid element.</returns>
        public static bool TryGet(IEnumerable<Scp079Camera> cameras, out IEnumerable<Camera> result) => (result = Get(cameras)).Any();

        /// <summary>
        /// Gets the <see cref="Camera"/> belonging to the <see cref="Scp079Camera"/>, if any.
        /// </summary>
        /// <param name="camera">The base <see cref="Scp079Camera"/>.</param>
        /// <param name="result">The instance of <see cref="Camera"/> which <see cref="Scp079Camera"/> base.</param>
        /// <returns><see langword="true"/> if <see cref="Camera"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Camera"/> is <see langword="null"/>.</returns>
        public static bool TryGet(Scp079Camera camera, out Camera result) => (result = Get(camera)) != null;

        /// <summary>
        /// Gets the <see cref="Camera"/> belonging to the <see cref="Scp079Camera"/>, if any.
        /// </summary>
        /// <param name="gameObject">The <see cref="GameObject"/> of the camera.</param>
        /// <param name="result">The instance of <see cref="Camera"/> which <see cref="Scp079Camera"/> base.</param>
        /// <returns><see langword="true"/> if <see cref="Camera"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Camera"/> is <see langword="null"/>.</returns>
        public static bool TryGet(GameObject gameObject, out Camera result) => (result = Get(gameObject)) != null;

        /// <summary>
        /// Gets a <see cref="Camera"/> given the specified <paramref name="cameraId"/>.
        /// </summary>
        /// <param name="cameraId">The id camera to be shearch.</param>
        /// <param name="result">the result of <see cref="Camera"/>, if <paramref name="cameraId"/> is valid.</param>
        /// <returns><see langword="true"/> if <see cref="Camera"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Camera"/> is <see langword="null"/>.</returns>
        public static bool TryGet(ushort cameraId, out Camera result) => (result = Get(cameraId)) != null;

        /// <summary>
        /// Gets a <see cref="Camera"/> given the specified <paramref name="cameraId"/>.
        /// </summary>
        /// <param name="cameraId">The id camera to be shearch.</param>
        /// <param name="result">the result of <see cref="Camera"/>, if <paramref name="cameraId"/> is valid.</param>
        /// <returns><see langword="true"/> if <see cref="Camera"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Camera"/> is <see langword="null"/>.</returns>
        [Obsolete("use Ushort instead of Uint", true)]
        public static bool TryGet(uint cameraId, out Camera result) => (result = Get(cameraId)) != null;

        /// <summary>
        /// Gets a <see cref="Camera"/> given the specified <paramref name="cameraName"/>.
        /// </summary>
        /// <param name="cameraName">The name of the camera.</param>
        /// <param name="result">The <see cref="Camera"/>, if <paramref name="cameraName"/> is valid.</param>
        /// <returns><see langword="true"/> if <see cref="Camera"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Camera"/> is <see langword="null"/>.</returns>
        public static bool TryGet(string cameraName, out Camera result) => (result = Get(cameraName)) != null;

        /// <summary>
        /// Gets a <see cref="Camera"/> given the specified <paramref name="cameraType"/>.
        /// </summary>
        /// <param name="cameraType">The <see cref="CameraType"/> to search for.</param>
        /// <param name="result">The <see cref="Camera"/> with the given <see cref="CameraType"/>.</param>
        /// <returns><see langword="true"/> if <see cref="Camera"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Camera"/> is <see langword="null"/>.</returns>
        public static bool TryGet(CameraType cameraType, out Camera result) => (result = Get(cameraType)) != null;

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Camera"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satify.</param>
        /// <param name="result">A <see cref="IEnumerable{T}"/> of <see cref="Camera"/> which contains elements that satify the condition.</param>
        /// <returns><see langword="true"/> if <see cref="Camera"/> is not <see langword="null"/>, or <see langword="false"/> if <see cref="Camera"/> is <see langword="null"/>.</returns>
        public static bool TryGet(Func<Camera, bool> predicate, out IEnumerable<Camera> result) => (result = Get(predicate)).Any();

        /// <summary>
        /// Returns the Camera in a human-readable format.
        /// </summary>
        /// <returns>A string containing Camera-related data.</returns>
        public override string ToString() => $"({Type}) [{Room}] *{Name}* |{Id}| ={IsBeingUsed}=";

        private CameraType GetCameraType()
        {
            if (NameToCameraType.ContainsKey(Name))
                return NameToCameraType[Name];
            return Base.Room.Name switch
            {
                RoomName.Hcz049 => Name switch
                {
                    "173 STAIRS" => CameraType.Hcz173Stairs,
                    "173 CONT CHAMBER" => CameraType.Hcz173ContChamber,
                    _ => CameraType.Unknown,
                },
                RoomName.Lcz173 => Name switch
                {
                    "173 STAIRS" => CameraType.LczPtStairs,
                    "173 CONT CHAMBER" => CameraType.LczPtContChamber,
                    _ => CameraType.Unknown,
                },
                _ => CameraType.Unknown,
            };
        }
    }
}