namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;
    using OrganizationDiscoveryConfigurationTypes;

    public class OrganizationDiscoveryConfiguration : Humidifier.Base.BaseResource, IHaveTags, IHaveStringListOfDiscoveryFeatures, IHaveStringListOfDiscoverySources, IHaveAPIPortalOrganizationDiscoveryConfigurationTypesDiscoveryFiltersDiscoveryFilters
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
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? DiscoveryFeatures { get; set; }

        /// <summary>
        /// DiscoverySources
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-organizationdiscoveryconfiguration.html#cfn-apiportal-organizationdiscoveryconfiguration-discoverysources
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? DiscoverySources { get; set; }
        /// <summary>
        /// DiscoveryFilters
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-organizationdiscoveryconfiguration.html#cfn-apiportal-organizationdiscoveryconfiguration-discoveryfilters
        /// Required: False
        /// UpdateType: Mutable
        /// Type: DiscoveryFilters
        /// </summary>
        public Union<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters, BaseFunction>? DiscoveryFilters { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-organizationdiscoveryconfiguration.html#cfn-apiportal-organizationdiscoveryconfiguration-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace OrganizationDiscoveryConfigurationTypes
    {
        public class DiscoveryFilters : Humidifier.Base.BaseSubResource, IHaveAPIPortalOrganizationDiscoveryConfigurationTypesInclusionFiltersInclusionFilters, IHaveAPIPortalOrganizationDiscoveryConfigurationTypesExclusionFiltersExclusionFilters
        {
            /// <summary>
            /// InclusionFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-discoveryfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-discoveryfilters-inclusionfilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InclusionFilters
            /// </summary>
            public Union<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.InclusionFilters, BaseFunction>? InclusionFilters { get; set; }
            /// <summary>
            /// ExclusionFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-discoveryfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-discoveryfilters-exclusionfilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ExclusionFilters
            /// </summary>
            public Union<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.ExclusionFilters, BaseFunction>? ExclusionFilters { get; set; }
        }

        public class ExclusionFilters : Humidifier.Base.BaseSubResource, IHaveStringListOfAccountIds, IHaveStringListOfResourceArns, IHaveStringListOfOrganizationalUnitIds
        {
            /// <summary>
            /// AccountIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-exclusionfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-exclusionfilters-accountids
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? AccountIds { get; set; }
            /// <summary>
            /// ResourceArns
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-exclusionfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-exclusionfilters-resourcearns
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? ResourceArns { get; set; }
            /// <summary>
            /// OrganizationalUnitIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-exclusionfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-exclusionfilters-organizationalunitids
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? OrganizationalUnitIds { get; set; }
        }

        public class InclusionFilters : Humidifier.Base.BaseSubResource, IHaveStringListOfAccountIds, IHaveStringListOfOrganizationalUnitIds
        {
            /// <summary>
            /// AccountIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-inclusionfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-inclusionfilters-accountids
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? AccountIds { get; set; }
            /// <summary>
            /// OrganizationalUnitIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-organizationdiscoveryconfiguration-inclusionfilters.html#cfn-apiportal-organizationdiscoveryconfiguration-inclusionfilters-organizationalunitids
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? OrganizationalUnitIds { get; set; }
        }
    }
}