using System.Runtime.Serialization;

namespace Airbnb.Enums
{
    public enum Structure
    {
        [EnumMember(Value = "House")]
        House,

        [EnumMember(Value = "Apartment")]
        Apartment,

        [EnumMember(Value = "Barn")]
        Barn,

        [EnumMember(Value = "Bed & breakfast")]
        BedAndBreakfast,

        [EnumMember(Value = "Boat")]
        Boat,

        [EnumMember(Value = "Cabin")]
        Cabin,

        [EnumMember(Value = "Castle")]
        Castle,

        [EnumMember(Value = "Camper/RV")]
        CamperOrRV,

        [EnumMember(Value = "Hotel")]
        Hotel,

        [EnumMember(Value = "Farm")]
        Farm,

        [EnumMember(Value = "Tent")]
        Tent,

        [EnumMember(Value = "Windmill")]
        Windmill
    }
}
