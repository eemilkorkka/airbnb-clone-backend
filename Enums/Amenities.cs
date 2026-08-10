using System.Text.Json.Serialization;

namespace Airbnb.Enums
{
    public enum Amenities
    {
        [JsonStringEnumMemberName("Wifi")]
        Wifi,

        [JsonStringEnumMemberName("TV")]
        TV,

        [JsonStringEnumMemberName("Kitchen")]
        Kitchen,

        [JsonStringEnumMemberName("Washer")]
        Washer,

        [JsonStringEnumMemberName("Free parking on premises")]
        FreeParkingOnPremises,

        [JsonStringEnumMemberName("Paid parking on premises")]
        PaidParkingOnPremises,

        [JsonStringEnumMemberName("Air conditioning")]
        AirConditioning,

        [JsonStringEnumMemberName("Dedicated workspace")]
        DedicatedWorkspace,

        [JsonStringEnumMemberName("Smoke alarm")]
        SmokeAlarm,

        [JsonStringEnumMemberName("First aid kit")]
        FirstAidKit,

        [JsonStringEnumMemberName("Fire extinguisher")]
        FireExtinguisher,

        [JsonStringEnumMemberName("Carbon monoxide alarm")]
        CarbonMonoxideAlarm
    }
}
