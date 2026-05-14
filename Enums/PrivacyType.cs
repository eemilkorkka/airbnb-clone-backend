using System.Runtime.Serialization;

namespace Airbnb.Enums
{
    public enum PrivacyType
    {
        [EnumMember(Value = "An entire place")]
        AnEntirePlace,

        [EnumMember(Value = "A room")]
        Room,

        [EnumMember(Value = "A shared room in a hostel")]
        SharedRoomInAHostel
    }
}
