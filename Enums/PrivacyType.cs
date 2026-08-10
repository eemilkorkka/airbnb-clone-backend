using System.Text.Json.Serialization;

namespace Airbnb.Enums
{
    public enum PrivacyType
    {
        [JsonStringEnumMemberName("An entire place")]
        AnEntirePlace,

        [JsonStringEnumMemberName("A room")]
        Room,

        [JsonStringEnumMemberName("A shared room in a hostel")]
        SharedRoomInAHostel
    }
}
