namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;

    public class DiscoveryConfiguration : Humidifier.Base.BaseResource, IHaveTags, IHaveStringListOfDiscoveryFeatures, IHaveStringListOfDiscoverySources, IHaveStringListOfExcludedResources
    {
        public class Attributes
        {
            public static string DiscoveryConfigurationStatus =  "DiscoveryConfigurationStatus" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string Arn =  "Arn" ;
            public static string UpdatedAt =  "UpdatedAt" ;
        }

        public override string AWSTypeName { get => AWS.APIPortal.DiscoveryConfiguration; }
        /// <summary>
        /// DiscoveryFeatures
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-discoveryconfiguration.html#cfn-apiportal-discoveryconfiguration-discoveryfeatures
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? DiscoveryFeatures { get; set; }

        /// <summary>
        /// DiscoverySources
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-discoveryconfiguration.html#cfn-apiportal-discoveryconfiguration-discoverysources
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? DiscoverySources { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-discoveryconfiguration.html#cfn-apiportal-discoveryconfiguration-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        /// <summary>
        /// ExcludedResources
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-discoveryconfiguration.html#cfn-apiportal-discoveryconfiguration-excludedresources
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? ExcludedResources { get; set; }
    }
}