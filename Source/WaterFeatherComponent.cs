using Celeste;
using Celeste.Mod;
using Microsoft.Xna.Framework;
using Monocle;
using System;

namespace Celeste.Mod.MakurikuMagicForest {
    public class WaterFeatherComponent : Component {
        private Player player;
        private bool wasInWater = false;
        private const float ImpulseMultiplier = 2.0f; // Можно настроить силу импульса

        public WaterFeatherComponent(Player player) : base(true, false) {
            this.player = player;
        }

        public override void Update() {
            base.Update();
            bool inWater = player.InWater;
            if (inWater && !wasInWater) {
                // Вход в воду: включаем Feather
                player.StateMachine.State = Player.StStarFly;
                player.dreamDashTimer = float.MaxValue; //TODO: заменить на таймер полета
            }
            if (!inWater && wasInWater) {
                // Выход из воды: выключаем Feather и даём импульс
                if (player.StateMachine.State == Player.StStarFly) {
                    player.StateMachine.State = Player.StNormal;
                    Vector2 impulse = player.Speed.SafeNormalize() * 320f * ImpulseMultiplier;
                    player.Speed += impulse;
                }
            }
            wasInWater = inWater;
        }
    }
}
