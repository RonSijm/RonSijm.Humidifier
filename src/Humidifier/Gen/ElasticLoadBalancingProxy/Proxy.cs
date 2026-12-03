namespace Humidifier.ElasticLoadBalancingProxy
{
    using global::System.Collections.Generic;
    using ProxyTypes;

    public class Proxy : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveType, IHaveRoleArn, IHaveSubnets, IHaveSecurityGroups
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
        public dynamic SecurityGroups { get; set; }

        /// <summary>
        /// Type
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-type
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic Type { get; set; }

        /// <summary>
        /// Subnets
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-subnets
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public dynamic Subnets { get; set; }
        /// <summary>
        /// ConfigurationArchive
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-configurationarchive
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ConfigurationArchive
        /// </summary>
        public Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationArchive ConfigurationArchive { get; set; }

        /// <summary>
        /// IpAddressingConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-ipaddressingconfiguration
        /// Required: True
        /// UpdateType: Immutable
        /// Type: IpAddressingConfiguration
        /// </summary>
        [Required]
        public Humidifier.ElasticLoadBalancingProxy.ProxyTypes.IpAddressingConfiguration IpAddressingConfiguration { get; set; }
        /// <summary>
        /// Attributes_
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-attributes
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Attribute
        /// </summary>
        public List<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.Attribute> Attributes_ { get; set; }

        /// <summary>
        /// ProxyVersion
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-proxyversion
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic ProxyVersion { get; set; }
        /// <summary>
        /// ConfigurationFile
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-configurationfile
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ConfigurationFile
        /// </summary>
        public Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationFile ConfigurationFile { get; set; }
        /// <summary>
        /// CustomerKmsKeyArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-customerkmskeyarn
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic CustomerKmsKeyArn { get; set; }

        /// <summary>
        /// RoleArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-rolearn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic RoleArn { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-elasticloadbalancingproxy-proxy.html#cfn-elasticloadbalancingproxy-proxy-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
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
            public dynamic Value { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-attribute.html#cfn-elasticloadbalancingproxy-proxy-attribute-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Key { get; set; }
        }

        public class ConfigurationArchive : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ConfigurationBytes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationarchive.html#cfn-elasticloadbalancingproxy-proxy-configurationarchive-configurationbytes
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ConfigurationBytes { get; set; }
        }

        public class ConfigurationFile : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ConfigurationBytes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationfile.html#cfn-elasticloadbalancingproxy-proxy-configurationfile-configurationbytes
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ConfigurationBytes { get; set; }
        }

        public class ConfigurationMetadata : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ConfigArchiveLastUpdatedAt
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationmetadata.html#cfn-elasticloadbalancingproxy-proxy-configurationmetadata-configarchivelastupdatedat
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ConfigArchiveLastUpdatedAt { get; set; }
            /// <summary>
            /// ConfigFileHash
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationmetadata.html#cfn-elasticloadbalancingproxy-proxy-configurationmetadata-configfilehash
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ConfigFileHash { get; set; }
            /// <summary>
            /// ConfigArchiveHash
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationmetadata.html#cfn-elasticloadbalancingproxy-proxy-configurationmetadata-configarchivehash
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ConfigArchiveHash { get; set; }
            /// <summary>
            /// ConfigFileLastUpdatedAt
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-configurationmetadata.html#cfn-elasticloadbalancingproxy-proxy-configurationmetadata-configfilelastupdatedat
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ConfigFileLastUpdatedAt { get; set; }
        }

        public class IpAddressingConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Ipv6Addressability
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-ipaddressingconfiguration.html#cfn-elasticloadbalancingproxy-proxy-ipaddressingconfiguration-ipv6addressability
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Ipv6Addressability { get; set; }
            /// <summary>
            /// Ipv4Addressability
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-ipaddressingconfiguration.html#cfn-elasticloadbalancingproxy-proxy-ipaddressingconfiguration-ipv4addressability
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Ipv4Addressability { get; set; }
        }

        public class SubnetAndZone : Humidifier.Base.BaseSubResource, IHaveSubnetId
        {
            /// <summary>
            /// ZoneName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-subnetandzone.html#cfn-elasticloadbalancingproxy-proxy-subnetandzone-zonename
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ZoneName { get; set; }
            /// <summary>
            /// ZoneId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-subnetandzone.html#cfn-elasticloadbalancingproxy-proxy-subnetandzone-zoneid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ZoneId { get; set; }
            /// <summary>
            /// SubnetId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-elasticloadbalancingproxy-proxy-subnetandzone.html#cfn-elasticloadbalancingproxy-proxy-subnetandzone-subnetid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SubnetId { get; set; }
        }
    }
}