using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace RiskyFixes.Fixes.Survivors.Commando
{
    public class FixSabotage : FixBase<FixSabotage>
    {
        public override string ConfigCategoryString => "Survivors - Commando";

        public override string ConfigOptionName => "(Client-Side) Sabotage Attack Speed Fix";
        public override string ConfigDescriptionString => "Fixes Sabotage losing projectiles at high attack speeds.";

        public override bool StopLoadOnConfigDisable => true;

        protected override void ApplyChanges()
        {
            IL.EntityStates.Commando.CommandoWeapon.Sabotage.FixedUpdate += Sabotage_FixedUpdate;
        }

        private void Sabotage_FixedUpdate(MonoMod.Cil.ILContext il)
        {
            ILCursor c = new ILCursor(il);

            if (c.TryGotoNext(MoveType.After, x => x.MatchCall<EntityStates.EntityState>("get_isAuthority")))
            {
                c.Emit(OpCodes.Ldarg_0);
                c.EmitDelegate<Func<bool, EntityStates.Commando.CommandoWeapon.Sabotage, bool>>((isAuthority, self) =>
                {
                    if (isAuthority)
                    {
                        if (self.projectilesFired < self.projectileCount)
                        {
                            return false;
                        }
                    }
                    return isAuthority;
                });
            }
        }
    }
}
