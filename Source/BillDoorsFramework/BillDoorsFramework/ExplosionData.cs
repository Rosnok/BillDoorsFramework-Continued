using System.Collections.Generic;
using Verse;

namespace BillDoorsFramework
{
    public class ExplosionData
    {
        public float explosiveRadius = 1.9f;

        public DamageDef explosiveDamageType;

        public int damageAmountBase = -1;

        public float armorPenetrationBase = -1f;

        public ThingDef postExplosionSpawnThingDef;

        public float postExplosionSpawnChance;

        public int postExplosionSpawnThingCount = 1;

        public bool applyDamageToExplosionCellsNeighbors = true;

        public ThingDef preExplosionSpawnThingDef;

        public float preExplosionSpawnChance;

        public int preExplosionSpawnThingCount = 1;

        public float chanceToStartFire;

        public bool damageFalloff;

        public GasType? postExplosionGasType;

        public bool doVisualEffects = true;

        public bool doSoundEffects = true;

        public float propagationSpeed = 1f;

        public EffecterDef explosionEffect;

        public SoundDef explosionSound;

        public void Detonate(Map map, IntVec3 cell, Thing instigator, List<Thing> ignoredThings = null)
        {
            if (explosionEffect != null)
            {
                Effecter effecter = explosionEffect.Spawn();
                effecter.Trigger(new TargetInfo(cell, map), new TargetInfo(cell, map));
                effecter.Cleanup();
            }
            GenExplosion.DoExplosion(center: cell, map: map, radius: explosiveRadius, damType: explosiveDamageType, instigator: instigator, damAmount: damageAmountBase, armorPenetration: armorPenetrationBase, explosionSound: explosionSound, weapon: null, projectile: null, intendedTarget: null,
    postExplosionSpawnThingDef: postExplosionSpawnThingDef,
    postExplosionSpawnChance: postExplosionSpawnChance,
    postExplosionSpawnThingCount: postExplosionSpawnThingCount,
    postExplosionGasType: postExplosionGasType,
    postExplosionGasRadiusOverride: null,
    postExplosionGasAmount: 255,
    applyDamageToExplosionCellsNeighbors: applyDamageToExplosionCellsNeighbors,
    preExplosionSpawnThingDef: preExplosionSpawnThingDef,
    preExplosionSpawnChance: preExplosionSpawnChance,
    preExplosionSpawnThingCount: preExplosionSpawnThingCount,
    chanceToStartFire: chanceToStartFire,
    damageFalloff: damageFalloff,
    direction: null,
    ignoredThings: ignoredThings,
    affectedAngle: null,
    doVisualEffects: doVisualEffects,
    propagationSpeed: propagationSpeed,
    excludeRadius: 0f,
    doSoundEffects: doSoundEffects,
    postExplosionSpawnThingDefWater: null,
    screenShakeFactor: 1f
);
        }
    }
}
