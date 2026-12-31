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

        public VehicleTurret_PowerDrain(VehiclePawn vehicle, VehicleTurret reference) : base(vehicle, reference)
        {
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

        public override void FireTurret()
        {
            if (capacitor == null || ext == null || capacitor.Power >= ext.powerPerShot)
            {
                base.FireTurret();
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