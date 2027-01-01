namespace Humidifier.ObservabilityAdmin
{
    using global::System.Collections.Generic;
    using OrganizationCentralizationRuleTypes;

    public class OrganizationCentralizationRule : Humidifier.Base.BaseResource, IHaveTags, IHaveRuleName
    {
        public class Attributes
        {
            public static string RuleArn =  "RuleArn" ;
        }

        public override string AWSTypeName { get => AWS.ObservabilityAdmin.OrganizationCentralizationRule; }

        /// <summary>
        /// Rule
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-observabilityadmin-organizationcentralizationrule.html#cfn-observabilityadmin-organizationcentralizationrule-rule
        /// Required: True
        /// UpdateType: Mutable
        /// Type: CentralizationRule
        /// </summary>
        [Required]
        public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.CentralizationRule Rule { get; set; }

        /// <summary>
        /// RuleName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-observabilityadmin-organizationcentralizationrule.html#cfn-observabilityadmin-organizationcentralizationrule-rulename
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic RuleName { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-observabilityadmin-organizationcentralizationrule.html#cfn-observabilityadmin-organizationcentralizationrule-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }

    namespace OrganizationCentralizationRuleTypes
    {
        public class CentralizationRule : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Destination
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationrule.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationrule-destination
            /// Required: True
            /// UpdateType: Mutable
            /// Type: CentralizationRuleDestination
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.CentralizationRuleDestination Destination { get; set; }
            /// <summary>
            /// Source
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationrule.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationrule-source
            /// Required: True
            /// UpdateType: Mutable
            /// Type: CentralizationRuleSource
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.CentralizationRuleSource Source { get; set; }
        }

        public class CentralizationRuleDestination : Humidifier.Base.BaseSubResource, IHaveRegion, IHaveAccount
        {
            /// <summary>
            /// Account
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationruledestination.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationruledestination-account
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Account { get; set; }
            /// <summary>
            /// DestinationProfilesConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationruledestination.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationruledestination-destinationprofilesconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DestinationProfilesConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.DestinationProfilesConfiguration DestinationProfilesConfiguration { get; set; }
            /// <summary>
            /// DestinationLogsConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationruledestination.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationruledestination-destinationlogsconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DestinationLogsConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.DestinationLogsConfiguration DestinationLogsConfiguration { get; set; }
            /// <summary>
            /// Region
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationruledestination.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationruledestination-region
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Region { get; set; }
            /// <summary>
            /// DestinationMetricsConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationruledestination.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationruledestination-destinationmetricsconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DestinationMetricsConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.DestinationMetricsConfiguration DestinationMetricsConfiguration { get; set; }
        }

        public class CentralizationRuleSource : Humidifier.Base.BaseSubResource, IHaveScope, IHaveRegions
        {
            /// <summary>
            /// SourceProfilesConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationrulesource.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationrulesource-sourceprofilesconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SourceProfilesConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.SourceProfilesConfiguration SourceProfilesConfiguration { get; set; }
            /// <summary>
            /// Scope
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationrulesource.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationrulesource-scope
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Scope { get; set; }
            /// <summary>
            /// SourceMetricsConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationrulesource.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationrulesource-sourcemetricsconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SourceMetricsConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.SourceMetricsConfiguration SourceMetricsConfiguration { get; set; }
            /// <summary>
            /// SourceLogsConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationrulesource.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationrulesource-sourcelogsconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SourceLogsConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.SourceLogsConfiguration SourceLogsConfiguration { get; set; }
            /// <summary>
            /// Regions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-centralizationrulesource.html#cfn-observabilityadmin-organizationcentralizationrule-centralizationrulesource-regions
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Regions { get; set; }
        }

        public class DestinationLogsConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// LogGroupNameConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-destinationlogsconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-destinationlogsconfiguration-loggroupnameconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: LogGroupNameConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.LogGroupNameConfiguration LogGroupNameConfiguration { get; set; }
            /// <summary>
            /// LogsEncryptionConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-destinationlogsconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-destinationlogsconfiguration-logsencryptionconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: LogsEncryptionConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.LogsEncryptionConfiguration LogsEncryptionConfiguration { get; set; }
            /// <summary>
            /// TagPropagationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-destinationlogsconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-destinationlogsconfiguration-tagpropagationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TagPropagationConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.TagPropagationConfiguration TagPropagationConfiguration { get; set; }
            /// <summary>
            /// LogGroupDeletionProtection
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-destinationlogsconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-destinationlogsconfiguration-loggroupdeletionprotection
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic LogGroupDeletionProtection { get; set; }
            /// <summary>
            /// BackupConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-destinationlogsconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-destinationlogsconfiguration-backupconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: LogsBackupConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.LogsBackupConfiguration BackupConfiguration { get; set; }
        }

        public class DestinationMetricsConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// BackupConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-destinationmetricsconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-destinationmetricsconfiguration-backupconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MetricsBackupConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.MetricsBackupConfiguration BackupConfiguration { get; set; }
        }

        public class DestinationProfilesConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// BackupConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-destinationprofilesconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-destinationprofilesconfiguration-backupconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ProfilesBackupConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration BackupConfiguration { get; set; }
        }

        public class LogGroupNameConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// LogGroupNamePattern
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-loggroupnameconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-loggroupnameconfiguration-loggroupnamepattern
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic LogGroupNamePattern { get; set; }
        }

        public class LogsBackupConfiguration : Humidifier.Base.BaseSubResource, IHaveKmsKeyArn, IHaveRegion
        {
            /// <summary>
            /// KmsKeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-logsbackupconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-logsbackupconfiguration-kmskeyarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic KmsKeyArn { get; set; }
            /// <summary>
            /// Region
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-logsbackupconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-logsbackupconfiguration-region
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Region { get; set; }
        }

        public class LogsEncryptionConfiguration : Humidifier.Base.BaseSubResource, IHaveKmsKeyArn
        {
            /// <summary>
            /// KmsKeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-logsencryptionconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-logsencryptionconfiguration-kmskeyarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic KmsKeyArn { get; set; }
            /// <summary>
            /// EncryptionScope
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-logsencryptionconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-logsencryptionconfiguration-encryptionscope
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic EncryptionScope { get; set; }
            /// <summary>
            /// EncryptionStrategy
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-logsencryptionconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-logsencryptionconfiguration-encryptionstrategy
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic EncryptionStrategy { get; set; }
            /// <summary>
            /// EncryptionConflictResolutionStrategy
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-logsencryptionconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-logsencryptionconfiguration-encryptionconflictresolutionstrategy
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic EncryptionConflictResolutionStrategy { get; set; }
        }

        public class MetricsBackupConfiguration : Humidifier.Base.BaseSubResource, IHaveRegion
        {
            /// <summary>
            /// Region
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-metricsbackupconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-metricsbackupconfiguration-region
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Region { get; set; }
        }

        public class ProfilesBackupConfiguration : Humidifier.Base.BaseSubResource, IHaveRegion
        {
            /// <summary>
            /// Region
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-profilesbackupconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-profilesbackupconfiguration-region
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Region { get; set; }
        }

        public class SourceLogsConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// CentralizeWithDataProtection
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-sourcelogsconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-sourcelogsconfiguration-centralizewithdataprotection
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic CentralizeWithDataProtection { get; set; }
            /// <summary>
            /// EncryptedLogGroupStrategy
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-sourcelogsconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-sourcelogsconfiguration-encryptedloggroupstrategy
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic EncryptedLogGroupStrategy { get; set; }
            /// <summary>
            /// DataSourceSelectionCriteria
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-sourcelogsconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-sourcelogsconfiguration-datasourceselectioncriteria
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DataSourceSelectionCriteria { get; set; }
            /// <summary>
            /// LogGroupSelectionCriteria
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-sourcelogsconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-sourcelogsconfiguration-loggroupselectioncriteria
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic LogGroupSelectionCriteria { get; set; }
        }

        public class SourceMetricsConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// MetricsSelectionCriteria
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-sourcemetricsconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-sourcemetricsconfiguration-metricsselectioncriteria
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic MetricsSelectionCriteria { get; set; }
        }

        public class SourceProfilesConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ProfilesSelectionCriteria
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-sourceprofilesconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-sourceprofilesconfiguration-profilesselectioncriteria
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ProfilesSelectionCriteria { get; set; }
        }

        public class TagPropagationConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// TagConflictResolutionStrategy
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-tagpropagationconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-tagpropagationconfiguration-tagconflictresolutionstrategy
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TagConflictResolutionStrategy { get; set; }
            /// <summary>
            /// DestinationRoleArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-organizationcentralizationrule-tagpropagationconfiguration.html#cfn-observabilityadmin-organizationcentralizationrule-tagpropagationconfiguration-destinationrolearn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DestinationRoleArn { get; set; }
        }
    }
}