using System.Linq;
using Vehicles;
using Verse;

namespace BillDoorsFramework
{
    internal class VehicleTurret_PowerDrain : VehicleTurret
    {
        ModExtension_TurretPowerDrain ext => this.def.GetModExtension<ModExtension_TurretPowerDrain>();
        CompVehicleCapacitor capacitor => vehicle.TryGetComp<CompVehicleCapacitor>();

        public VehicleTurret_PowerDrain()
        {
        }

        public VehicleTurret_PowerDrain(VehiclePawn vehicle)
        {
            this.vehicle = vehicle;
            vehicleDef = vehicle.VehicleDef;
        }

        public VehicleTurret_PowerDrain(VehiclePawn vehicle, VehicleTurret reference)
        {
            this.vehicle = vehicle;
            vehicleDef = vehicle.VehicleDef;

            uniqueID = Find.UniqueIDsManager.GetNextThingID();
            def = reference.def;

            gizmoLabel = reference.gizmoLabel;

            key = reference.key;

            targetPersists = reference.def.turretType == TurretType.Static ? false : reference.targetPersists;
            autoTargeting = reference.def.turretType == TurretType.Static ? false : reference.autoTargeting;
            manualTargeting = reference.def.turretType == TurretType.Static ? false : reference.manualTargeting;

            currentFireMode = 0;
            currentFireIcon = base.OverheatIcons.FirstOrDefault();
            ticksSinceLastShot = 0;
            burstsTillWarmup = 0;

            TurretRotation = reference.defaultAngleRotated;
        }

        public override bool TurretDisabled
        {
            get
            {
                if (capacitor != null && ext != null && capacitor.Power < ext.powerPerShot)
                {
                    return true;
                }
                return base.TurretDisabled;
            }
        }

        public override void PostTurretFire()
        {
            base.PostTurretFire();
            if (capacitor != null && ext != null)
            {
                capacitor.TryDrain(ext.powerPerShot);
            }
        }
    }

    internal class ModExtension_TurretPowerDrain : DefModExtension
    {
        public float powerPerShot = 0f;
    }
}