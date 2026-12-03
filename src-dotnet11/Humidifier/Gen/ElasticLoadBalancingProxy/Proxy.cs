namespace Humidifier.ElasticLoadBalancingProxy
{
    using global::System.Collections.Generic;
    using ProxyTypes;

    public class Proxy : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveStringListOfSecurityGroups, IHaveType, IHaveStringListOfSubnets, IHaveElasticLoadBalancingProxyProxyTypesConfigurationArchiveConfigurationArchive, IHaveElasticLoadBalancingProxyProxyTypesIpAddressingConfigurationIpAddressingConfiguration, IHaveListOfElasticLoadBalancingProxyProxyTypesAttributeAttributes_, IHaveProxyVersion, IHaveElasticLoadBalancingProxyProxyTypesConfigurationFileConfigurationFile, IHaveCustomerKmsKeyArn, IHaveRoleArn, IHaveName
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string DnsName =  "DnsName" ;
            public static string VpcId =  "VpcId" ;
            public static string AvailabilityZones =  "AvailabilityZones" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string Arn =  "Arn" ;
            public static string ConfigurationMetadata =  "ConfigurationMetadata" ;
        }

        public override string AWSTypeName { get => AWS.ElasticLoadBalancingProxy.Proxy; }

        /// <summary>
        /// SecurityGroups
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-securitygroups
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? SecurityGroups { get; set; }

        /// <summary>
        /// Type
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-type
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? Type { get; set; }

        /// <summary>
        /// Subnets
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-subnets
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Subnets { get; set; }
        /// <summary>
        /// ConfigurationArchive
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-configurationarchive
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ConfigurationArchive
        /// </summary>
        public Union<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationArchive, BaseFunction>? ConfigurationArchive { get; set; }

        /// <summary>
        /// IpAddressingConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-ipaddressingconfiguration
        /// Required: True
        /// UpdateType: Immutable
        /// Type: IpAddressingConfiguration
        /// </summary>
        [Required]
        public Union<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.IpAddressingConfiguration, BaseFunction>? IpAddressingConfiguration { get; set; }
        /// <summary>
        /// Attributes_
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-attributes
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Attribute
        /// </summary>
        public Union<IReadOnlyList<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.Attribute>, IReadOnlyList<Union<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.Attribute, BaseFunction>>, BaseFunction>? Attributes_ { get; set; }

        /// <summary>
        /// ProxyVersion
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-proxyversion
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ProxyVersion { get; set; }
        /// <summary>
        /// ConfigurationFile
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-configurationfile
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ConfigurationFile
        /// </summary>
        public Union<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationFile, BaseFunction>? ConfigurationFile { get; set; }
        /// <summary>
        /// CustomerKmsKeyArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-customerkmskeyarn
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? CustomerKmsKeyArn { get; set; }

        /// <summary>
        /// RoleArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-rolearn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? RoleArn { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace ProxyTypes
    {
        public class Attribute : Humidifier.Base.BaseSubResource, IHaveValue, IHaveKey
        {
            /// <summary>
            /// Value
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-attribute.html#cfn-elasticloadbalancingproxy-proxy-attribute-value
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Value { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-attribute.html#cfn-elasticloadbalancingproxy-proxy-attribute-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
        }

        public class ConfigurationArchive : Humidifier.Base.BaseSubResource, IHaveConfigurationBytes
        {
            /// <summary>
            /// ConfigurationBytes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationarchive.html#cfn-elasticloadbalancingproxy-proxy-configurationarchive-configurationbytes
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ConfigurationBytes { get; set; }
        }

        public class ConfigurationFile : Humidifier.Base.BaseSubResource, IHaveConfigurationBytes
        {
            /// <summary>
            /// ConfigurationBytes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationfile.html#cfn-elasticloadbalancingproxy-proxy-configurationfile-configurationbytes
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ConfigurationBytes { get; set; }
        }

        public class ConfigurationMetadata : Humidifier.Base.BaseSubResource, IHaveConfigArchiveLastUpdatedAt, IHaveConfigFileHash, IHaveConfigArchiveHash, IHaveConfigFileLastUpdatedAt
        {
            /// <summary>
            /// ConfigArchiveLastUpdatedAt
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationmetadata.html#cfn-elasticloadbalancingproxy-proxy-configurationmetadata-configarchivelastupdatedat
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ConfigArchiveLastUpdatedAt { get; set; }
            /// <summary>
            /// ConfigFileHash
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationmetadata.html#cfn-elasticloadbalancingproxy-proxy-configurationmetadata-configfilehash
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ConfigFileHash { get; set; }
            /// <summary>
            /// ConfigArchiveHash
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationmetadata.html#cfn-elasticloadbalancingproxy-proxy-configurationmetadata-configarchivehash
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ConfigArchiveHash { get; set; }
            /// <summary>
            /// ConfigFileLastUpdatedAt
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationmetadata.html#cfn-elasticloadbalancingproxy-proxy-configurationmetadata-configfilelastupdatedat
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ConfigFileLastUpdatedAt { get; set; }
        }

        public class IpAddressingConfiguration : Humidifier.Base.BaseSubResource, IHaveIpv6Addressability, IHaveIpv4Addressability
        {
            /// <summary>
            /// Ipv6Addressability
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-ipaddressingconfiguration.html#cfn-elasticloadbalancingproxy-proxy-ipaddressingconfiguration-ipv6addressability
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Ipv6Addressability { get; set; }
            /// <summary>
            /// Ipv4Addressability
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-ipaddressingconfiguration.html#cfn-elasticloadbalancingproxy-proxy-ipaddressingconfiguration-ipv4addressability
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Ipv4Addressability { get; set; }
        }

        public class SubnetAndZone : Humidifier.Base.BaseSubResource, IHaveZoneName, IHaveZoneId, IHaveSubnetId
        {
            /// <summary>
            /// ZoneName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-subnetandzone.html#cfn-elasticloadbalancingproxy-proxy-subnetandzone-zonename
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ZoneName { get; set; }
            /// <summary>
            /// ZoneId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-subnetandzone.html#cfn-elasticloadbalancingproxy-proxy-subnetandzone-zoneid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ZoneId { get; set; }
            /// <summary>
            /// SubnetId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-subnetandzone.html#cfn-elasticloadbalancingproxy-proxy-subnetandzone-subnetid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SubnetId { get; set; }
        }
    }
}