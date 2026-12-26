using Robust.Shared.GameStates;
using Robust.Shared.Player;
using Robust.Shared.Serialization; // LuaM

namespace Content.Shared._RMC14.Weapons.Ranged.Prediction;

[RegisterComponent, NetworkedComponent] // LuaM
public sealed partial class PredictedProjectileServerComponent : Component
{
    public ICommonSession? Shooter;

    // LuaM-start
    [DataField]
    public int ClientId;

    [DataField]
    public EntityUid? ClientEnt;
    // LuaM-end

    [DataField]
    public bool Hit;

    // LuaM-start
    // Keep the generated state's wire name and fields for existing clients and replays.
    [Serializable, NetSerializable]
    public sealed class PredictedProjectileServerComponent_AutoState : IComponentState
    {
        public int ClientId;
        public NetEntity? ClientEnt;
    }
    // LuaM-end
}

