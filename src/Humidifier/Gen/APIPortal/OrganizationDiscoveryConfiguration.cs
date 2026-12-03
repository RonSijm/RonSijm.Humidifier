namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;
    using OrganizationDiscoveryConfigurationTypes;

    public class OrganizationDiscoveryConfiguration : Humidifier.Base.BaseResource, IHaveTags
    {
        public class Attributes
        {
            public static string DiscoveryConfigurationStatus =  "DiscoveryConfigurationStatus" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string Arn =  "Arn" ;
            public static string UpdatedAt =  "UpdatedAt" ;
        }

        public override string AWSTypeName { get => AWS.APIPortal.OrganizationDiscoveryConfiguration; }
        /// <summary>
        /// DiscoveryFeatures
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-organizationdiscoveryconfiguration.html#cfn-apiportal-organizationdiscoveryconfiguration-discoveryfeatures
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public dynamic DiscoveryFeatures { get; set; }

        /// <summary>
        /// DiscoverySources
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-organizationdiscoveryconfiguration.html#cfn-apiportal-organizationdiscoveryconfiguration-discoverysources
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public dynamic DiscoverySources { get; set; }
        /// <summary>
        /// DiscoveryFilters
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-organizationdiscoveryconfiguration.html#cfn-apiportal-organizationdiscoveryconfiguration-discoveryfilters
        /// Required: False
        /// UpdateType: Mutable
        /// Type: DiscoveryFilters
        /// </summary>
        public Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters DiscoveryFilters { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-organizationdiscoveryconfiguration.html#cfn-apiportal-organizationdiscoveryconfiguration-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }

    namespace OrganizationDiscoveryConfigurationTypes
    {
        public class DiscoveryFilters : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// InclusionFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-discoveryfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-discoveryfilters-inclusionfilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InclusionFilters
            /// </summary>
            public Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.InclusionFilters InclusionFilters { get; set; }
            /// <summary>
            /// ExclusionFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-discoveryfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-discoveryfilters-exclusionfilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ExclusionFilters
            /// </summary>
            public Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.ExclusionFilters ExclusionFilters { get; set; }
        }

        public class ExclusionFilters : Humidifier.Base.BaseSubResource, IHaveResourceArns, IHaveAccountIds
        {
            /// <summary>
            /// AccountIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-exclusionfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-exclusionfilters-accountids
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic AccountIds { get; set; }
            /// <summary>
            /// ResourceArns
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-exclusionfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-exclusionfilters-resourcearns
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic ResourceArns { get; set; }
            /// <summary>
            /// OrganizationalUnitIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-exclusionfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-exclusionfilters-organizationalunitids
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic OrganizationalUnitIds { get; set; }
        }

        public class InclusionFilters : Humidifier.Base.BaseSubResource, IHaveAccountIds
        {
            /// <summary>
            /// AccountIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-inclusionfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-inclusionfilters-accountids
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic AccountIds { get; set; }
            /// <summary>
            /// OrganizationalUnitIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-inclusionfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-inclusionfilters-organizationalunitids
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic OrganizationalUnitIds { get; set; }
        }
    }
}