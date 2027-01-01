namespace Humidifier.BackupExternal
{
    using global::System.Collections.Generic;
    using ApplianceTypes;

    public class Appliance : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveApplianceName, IHaveEnvironmentType, IHaveApplianceIamRoleArn, IHaveNodeFaultTolerance_Integer, IHaveBackupExternalApplianceTypesNetworkConfigurationNetworkConfiguration
    {
        public class Attributes
        {
            public static string SoftwareVersion =  "SoftwareVersion" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string ApplianceArn =  "ApplianceArn" ;
            public static string HealthStatus =  "HealthStatus" ;
            public static string ApplianceManagementStatus =  "ApplianceManagementStatus" ;
            public static string PatchedAt =  "PatchedAt" ;
            public static string ApplianceId =  "ApplianceId" ;
            public static string ApplianceOperationMode =  "ApplianceOperationMode" ;
        }

        public override string AWSTypeName { get => AWS.BackupExternal.Appliance; }
        public Union<string, BaseFunction>? ApplianceName { get => GivenName; set => GivenName = value; }

        /// <summary>
        /// EnvironmentType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-appliance.html#cfn-backupexternal-appliance-environmenttype
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? EnvironmentType { get; set; }

        /// <summary>
        /// ApplianceIamRoleArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-appliance.html#cfn-backupexternal-appliance-applianceiamrolearn
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ApplianceIamRoleArn { get; set; }

        /// <summary>
        /// NodeFaultTolerance
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-appliance.html#cfn-backupexternal-appliance-nodefaulttolerance
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: Integer
        /// </summary>
        [Required]
        public Union<int, BaseFunction>? NodeFaultTolerance { get; set; }

        /// <summary>
        /// NetworkConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-appliance.html#cfn-backupexternal-appliance-networkconfiguration
        /// Required: True
        /// UpdateType: Mutable
        /// Type: NetworkConfiguration
        /// </summary>
        [Required]
        public Union<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration, BaseFunction>? NetworkConfiguration { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-appliance.html#cfn-backupexternal-appliance-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace ApplianceTypes
    {
        public class NetworkConfiguration : Humidifier.Base.BaseSubResource, IHaveStringListOfNtpServers, IHaveDomainName, IHaveSubnetGateway, IHaveStringListOfSearchDomains, IHaveStringListOfDnsServers, IHaveSubnetMask
        {
            /// <summary>
            /// NtpServers
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-appliance-networkconfiguration.html#cfn-backupexternal-appliance-networkconfiguration-ntpservers
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? NtpServers { get; set; }
            /// <summary>
            /// DomainName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-appliance-networkconfiguration.html#cfn-backupexternal-appliance-networkconfiguration-domainname
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DomainName { get; set; }
            /// <summary>
            /// SubnetGateway
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-appliance-networkconfiguration.html#cfn-backupexternal-appliance-networkconfiguration-subnetgateway
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SubnetGateway { get; set; }
            /// <summary>
            /// SearchDomains
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-appliance-networkconfiguration.html#cfn-backupexternal-appliance-networkconfiguration-searchdomains
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? SearchDomains { get; set; }
            /// <summary>
            /// DnsServers
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-appliance-networkconfiguration.html#cfn-backupexternal-appliance-networkconfiguration-dnsservers
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? DnsServers { get; set; }
            /// <summary>
            /// SubnetMask
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-appliance-networkconfiguration.html#cfn-backupexternal-appliance-networkconfiguration-subnetmask
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SubnetMask { get; set; }
        }
    }
}