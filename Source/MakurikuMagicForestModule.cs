using System;

namespace Celeste.Mod.MakurikuMagicForest;

public class MakurikuMagicForestModule : EverestModule {
    public static MakurikuMagicForestModule Instance { get; private set; }

    public override Type SettingsType => typeof(MakurikuMagicForestModuleSettings);
    public static MakurikuMagicForestModuleSettings Settings => (MakurikuMagicForestModuleSettings) Instance._Settings;

    public override Type SessionType => typeof(MakurikuMagicForestModuleSession);
    public static MakurikuMagicForestModuleSession Session => (MakurikuMagicForestModuleSession) Instance._Session;

    public override Type SaveDataType => typeof(MakurikuMagicForestModuleSaveData);
    public static MakurikuMagicForestModuleSaveData SaveData => (MakurikuMagicForestModuleSaveData) Instance._SaveData;

    public MakurikuMagicForestModule() {
        Instance = this;
#if DEBUG
        // debug builds use verbose logging
        Logger.SetLogLevel(nameof(MakurikuMagicForestModule), LogLevel.Verbose);
#else
        // release builds use info logging to reduce spam in log files
        Logger.SetLogLevel(nameof(MakurikuMagicForestModule), LogLevel.Info);
#endif
    }

    public override void Load() {
        // TODO: apply any hooks that should always be active
        On.Celeste.Player.Added += Player_Added_WaterFeather;
    }

    public override void Unload() {
        // TODO: unapply any hooks applied in Load()
        On.Celeste.Player.Added -= Player_Added_WaterFeather;
    }

    private void Player_Added_WaterFeather(On.Celeste.Player.orig_Added orig, Player self, Scene scene) {
        orig(self, scene);
        if (!self.Components.Has<WaterFeatherComponent>()) {
            self.Add(new WaterFeatherComponent(self));
        }
    }
}