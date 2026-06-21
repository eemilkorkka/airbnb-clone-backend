using System.Runtime.Serialization;

namespace Airbnb.Enums
{
    public enum Amenities
    {
        [EnumMember(Value = "Wifi")]
        Wifi,

        [EnumMember(Value = "TV")]
        TV,

        [EnumMember(Value = "Kitchen")]
        Kitchen,

        [EnumMember(Value = "Washer")]
        Washer,

        [EnumMember(Value = "Free parking on premises")]
        FreeParkingOnPremises,

        [EnumMember(Value = "Paid parking on premises")]
        PaidParkingOnPremises,

        [EnumMember(Value = "Air conditioning")]
        AirConditioning,

        [EnumMember(Value = "Dedicated workspace")]
        DedicatedWorkspace,

        [EnumMember(Value = "Smoke alarm")]
        SmokeAlarm,

        [EnumMember(Value = "First aid kit")]
        FirstAidKit,

        [EnumMember(Value = "Fire extinguisher")]
        FireExtinguisher,

        [EnumMember(Value = "Carbon monoxide alarm")]
        CarbonMonoxideAlarm
    }
}
