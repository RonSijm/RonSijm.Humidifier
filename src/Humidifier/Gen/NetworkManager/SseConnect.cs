namespace Humidifier.NetworkManager
{
    using global::System.Collections.Generic;
    using SseConnectTypes;

    public class SseConnect : Humidifier.Base.BaseResource, IHaveTags, IHaveDescription
    {
        public class Attributes
        {
            public static string SseConnectArn =  "SseConnectArn" ;
            public static string PartnerLinkStatus =  "PartnerLinkStatus" ;
            public static string State =  "State" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string SseConnectId =  "SseConnectId" ;
            public static string Arn =  "Arn" ;
        }

        public override string AWSTypeName { get => AWS.NetworkManager.SseConnect; }
        /// <summary>
        /// SseLicenseModel
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnect.html#cfn-networkmanager-sseconnect-sselicensemodel
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic SseLicenseModel { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnect.html#cfn-networkmanager-sseconnect-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Description { get; set; }

        /// <summary>
        /// SseRegions
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnect.html#cfn-networkmanager-sseconnect-sseregions
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: SseRegion
        /// </summary>
        [Required]
        public List<Humidifier.NetworkManager.SseConnectTypes.SseRegion> SseRegions { get; set; }

        /// <summary>
        /// SseVendor
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnect.html#cfn-networkmanager-sseconnect-ssevendor
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic SseVendor { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnect.html#cfn-networkmanager-sseconnect-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }

    namespace SseConnectTypes
    {
        public class SseRegion : Humidifier.Base.BaseSubResource, IHaveRegionName
        {
            /// <summary>
            /// RegionName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-networkmanager-sseconnect-sseregion.html#cfn-networkmanager-sseconnect-sseregion-regionname
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic RegionName { get; set; }
        }
    }
}