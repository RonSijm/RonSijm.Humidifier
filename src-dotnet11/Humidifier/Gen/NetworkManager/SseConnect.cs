namespace Humidifier.NetworkManager
{
    using global::System.Collections.Generic;
    using SseConnectTypes;

    public class SseConnect : Humidifier.Base.BaseResource, IHaveTags, IHaveSseLicenseModel, IHaveDescription, IHaveListOfNetworkManagerSseConnectTypesSseRegionSseRegions, IHaveSseVendor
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
        public Union<string, BaseFunction>? SseLicenseModel { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnect.html#cfn-networkmanager-sseconnect-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }

        /// <summary>
        /// SseRegions
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnect.html#cfn-networkmanager-sseconnect-sseregions
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: SseRegion
        /// </summary>
        [Required]
        public Union<IReadOnlyList<Humidifier.NetworkManager.SseConnectTypes.SseRegion>, IReadOnlyList<Union<Humidifier.NetworkManager.SseConnectTypes.SseRegion, BaseFunction>>, BaseFunction>? SseRegions { get; set; }

        /// <summary>
        /// SseVendor
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnect.html#cfn-networkmanager-sseconnect-ssevendor
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? SseVendor { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnect.html#cfn-networkmanager-sseconnect-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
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
            public Union<string, BaseFunction>? RegionName { get; set; }
        }
    }
}