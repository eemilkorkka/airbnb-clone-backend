using System.Text.Json.Serialization;

namespace Airbnb.Enums
{
    public enum Structure
    {
        [JsonStringEnumMemberName("House")]
        House,

        [JsonStringEnumMemberName("Apartment")]
        Apartment,

        [JsonStringEnumMemberName("Barn")]
        Barn,

        [JsonStringEnumMemberName("Bed & breakfast")]
        BedAndBreakfast,

        [JsonStringEnumMemberName("Boat")]
        Boat,

        [JsonStringEnumMemberName("Cabin")]
        Cabin,

        [JsonStringEnumMemberName("Castle")]
        Castle,

        [JsonStringEnumMemberName("Camper/RV")]
        CamperOrRV,

        [JsonStringEnumMemberName("Hotel")]
        Hotel,

        [JsonStringEnumMemberName("Farm")]
        Farm,

        [JsonStringEnumMemberName("Tent")]
        Tent,

        [JsonStringEnumMemberName("Windmill")]
        Windmill
    }
}
