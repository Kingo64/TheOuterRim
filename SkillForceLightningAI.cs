using ThunderRoad.Skill.Spell;
using ThunderRoad.Skill;
using ThunderRoad;

namespace TOR {
    public class SkillForceLightningAI : AISkillData {
        public bool applyBurning;
        public float damageIntensity = 2f;
        public float range = 1f;

        public float originalOverlapRadius = 5f;

        public override void OnSpellLoad(SpellData spell, SpellCaster caster = null) {
            base.OnSpellLoad(spell, caster);
            if (spell is SpellCastLightning lightning) {
                lightning.AddModifier(this, Modifier.Intensity, damageIntensity);
                lightning.AddModifier(this, Modifier.Range, range);

                if (applyBurning) {
                    var status = Catalog.GetData<StatusData>("Burning");
                    lightning.AddStatus(this, status, 3);
                }
                if (caster?.mana) {
                    originalOverlapRadius = caster.mana.overlapRadius;
                    caster.mana.overlapRadius = lightning.aiCastMaxDistance + 1f;
                }
            }
        }

        public override void OnSpellUnload(SpellData spell, SpellCaster caster = null) {
            base.OnSpellUnload(spell, caster);
            if (caster?.mana) caster.mana.overlapRadius = originalOverlapRadius;
            if (spell is SpellCastLightning lightning) {
                lightning.RemoveModifiers(this);
                lightning.RemoveStatus(this);
            }
        }
    }
}
