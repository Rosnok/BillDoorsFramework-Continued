using SmashTools;
using Vehicles;
using Verse;
using Verse.Noise;

namespace BillDoorsFramework
{
    internal class VehicleTurret_Custom : VehicleTurret
    {
        public string turretComponentKey;

        public VehicleTurret_Custom()
        {
        }

        public VehicleTurret_Custom(VehiclePawn vehicle)
        {
            this.vehicle = vehicle;
            vehicleDef = vehicle.VehicleDef;
        }

        public VehicleTurret_Custom(VehiclePawn vehicle, VehicleTurret_Custom reference) : base(vehicle, reference)
        {
            turretComponentKey = reference.turretComponentKey;
        }
    }

    internal class ModExtension_TurretCustom : DefModExtension
    {
        public LinearCurve turnSpeedCurve = null;

        public LinearCurve rotateSpeedCurve = null;
    }
}
