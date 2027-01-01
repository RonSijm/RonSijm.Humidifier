namespace Humidifier.NetworkFirewall
{
    using global::System.Collections.Generic;
    using ContainerAssociationTypes;

    public class ContainerAssociation : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveType, IHaveContainerAssociationName, IHaveDescription, IHaveListOfNetworkFirewallContainerAssociationTypesContainerMonitoringConfigurationContainerMonitoringConfigurations
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string ResolvedCidrCount =  "ResolvedCidrCount" ;
            public static string ContainerAssociationArn =  "ContainerAssociationArn" ;
        }

        public override string AWSTypeName { get => AWS.NetworkFirewall.ContainerAssociation; }

        /// <summary>
        /// Type
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkfirewall-containerassociation.html#cfn-networkfirewall-containerassociation-type
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? Type { get; set; }
        public Union<string, BaseFunction>? ContainerAssociationName { get => GivenName; set => GivenName = value; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkfirewall-containerassociation.html#cfn-networkfirewall-containerassociation-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }

        /// <summary>
        /// ContainerMonitoringConfigurations
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkfirewall-containerassociation.html#cfn-networkfirewall-containerassociation-containermonitoringconfigurations
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: ContainerMonitoringConfiguration
        /// </summary>
        [Required]
        public Union<IReadOnlyList<Humidifier.NetworkFirewall.ContainerAssociationTypes.ContainerMonitoringConfiguration>, IReadOnlyList<Union<Humidifier.NetworkFirewall.ContainerAssociationTypes.ContainerMonitoringConfiguration, BaseFunction>>, BaseFunction>? ContainerMonitoringConfigurations { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkfirewall-containerassociation.html#cfn-networkfirewall-containerassociation-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace ContainerAssociationTypes
    {
        public class ContainerAttribute : Humidifier.Base.BaseSubResource, IHaveValue, IHaveKey
        {
            /// <summary>
            /// Value
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-networkfirewall-containerassociation-containerattribute.html#cfn-networkfirewall-containerassociation-containerattribute-value
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Value { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-networkfirewall-containerassociation-containerattribute.html#cfn-networkfirewall-containerassociation-containerattribute-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
        }

        public class ContainerAttributeFilterGroup : Humidifier.Base.BaseSubResource, IHaveListOfNetworkFirewallContainerAssociationTypesContainerAttributePredicateAttributeFilters
        {
            /// <summary>
            /// AttributeFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-networkfirewall-containerassociation-containerattributefiltergroup.html#cfn-networkfirewall-containerassociation-containerattributefiltergroup-attributefilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: ContainerAttributePredicate
            /// </summary>
            public Union<IReadOnlyList<Humidifier.NetworkFirewall.ContainerAssociationTypes.ContainerAttributePredicate>, IReadOnlyList<Union<Humidifier.NetworkFirewall.ContainerAssociationTypes.ContainerAttributePredicate, BaseFunction>>, BaseFunction>? AttributeFilters { get; set; }
        }

        public class ContainerAttributePredicate : Humidifier.Base.BaseSubResource, IHaveValue, IHaveNegated_Boolean, IHaveKey
        {
            /// <summary>
            /// Value
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-networkfirewall-containerassociation-containerattributepredicate.html#cfn-networkfirewall-containerassociation-containerattributepredicate-value
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Value { get; set; }
            /// <summary>
            /// Negated
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-networkfirewall-containerassociation-containerattributepredicate.html#cfn-networkfirewall-containerassociation-containerattributepredicate-negated
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? Negated { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-networkfirewall-containerassociation-containerattributepredicate.html#cfn-networkfirewall-containerassociation-containerattributepredicate-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
        }

        public class ContainerMonitoringConfiguration : Humidifier.Base.BaseSubResource, IHaveClusterArn, IHaveListOfNetworkFirewallContainerAssociationTypesContainerAttributeAttributeFilters, IHaveListOfNetworkFirewallContainerAssociationTypesContainerAttributeFilterGroupAttributeFilterGroups
        {
            /// <summary>
            /// ClusterArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-networkfirewall-containerassociation-containermonitoringconfiguration.html#cfn-networkfirewall-containerassociation-containermonitoringconfiguration-clusterarn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClusterArn { get; set; }
            /// <summary>
            /// AttributeFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-networkfirewall-containerassociation-containermonitoringconfiguration.html#cfn-networkfirewall-containerassociation-containermonitoringconfiguration-attributefilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: ContainerAttribute
            /// </summary>
            public Union<IReadOnlyList<Humidifier.NetworkFirewall.ContainerAssociationTypes.ContainerAttribute>, IReadOnlyList<Union<Humidifier.NetworkFirewall.ContainerAssociationTypes.ContainerAttribute, BaseFunction>>, BaseFunction>? AttributeFilters { get; set; }
            /// <summary>
            /// AttributeFilterGroups
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-networkfirewall-containerassociation-containermonitoringconfiguration.html#cfn-networkfirewall-containerassociation-containermonitoringconfiguration-attributefiltergroups
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: ContainerAttributeFilterGroup
            /// </summary>
            public Union<IReadOnlyList<Humidifier.NetworkFirewall.ContainerAssociationTypes.ContainerAttributeFilterGroup>, IReadOnlyList<Union<Humidifier.NetworkFirewall.ContainerAssociationTypes.ContainerAttributeFilterGroup, BaseFunction>>, BaseFunction>? AttributeFilterGroups { get; set; }
        }
    }
}