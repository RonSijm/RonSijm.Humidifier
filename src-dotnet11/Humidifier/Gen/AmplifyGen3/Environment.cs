namespace Humidifier.AmplifyGen3
{
    using global::System.Collections.Generic;
    using EnvironmentTypes;

    public class Environment : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveEnvironmentRoleArn, IHaveEnvironmentRolePermissionMode, IHaveAmplifyGen3EnvironmentTypesEnvironmentBackendBackend, IHaveListOfAmplifyGen3EnvironmentTypesEnvironmentVariableEnvironmentVariables, IHaveEnvironmentName, IHaveAmplifyGen3EnvironmentTypesGradualRolloutConfigGradualRolloutConfig, IHaveAmplifyGen3EnvironmentTypesEnvironmentWebWeb, IHaveAmplifyGen3EnvironmentTypesEnvironmentSourceConfigSourceConfig, IHaveAmplifyGen3EnvironmentTypesNetworkConfigNetworkConfig, IHaveListOfAmplifyGen3EnvironmentTypesWafLogConfigWafLogConfigs, IHaveAppName
    {
        public class Attributes
        {
            public static string Type =  "Type" ;
            public static string EnvironmentArn =  "EnvironmentArn" ;
            public static string CreatedAt =  "CreatedAt" ;
        }

        public override string AWSTypeName { get => AWS.AmplifyGen3.Environment; }

        /// <summary>
        /// EnvironmentRoleArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-environment.html#cfn-amplifygen3-environment-environmentrolearn
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? EnvironmentRoleArn { get; set; }
        /// <summary>
        /// EnvironmentRolePermissionMode
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-environment.html#cfn-amplifygen3-environment-environmentrolepermissionmode
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? EnvironmentRolePermissionMode { get; set; }
        /// <summary>
        /// Backend
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-environment.html#cfn-amplifygen3-environment-backend
        /// Required: False
        /// UpdateType: Mutable
        /// Type: EnvironmentBackend
        /// </summary>
        public Union<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentBackend, BaseFunction>? Backend { get; set; }
        /// <summary>
        /// EnvironmentVariables
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-environment.html#cfn-amplifygen3-environment-environmentvariables
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: EnvironmentVariable
        /// </summary>
        public Union<IReadOnlyList<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentVariable>, IReadOnlyList<Union<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentVariable, BaseFunction>>, BaseFunction>? EnvironmentVariables { get; set; }
        public Union<string, BaseFunction>? EnvironmentName { get => GivenName; set => GivenName = value; }
        /// <summary>
        /// GradualRolloutConfig
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-environment.html#cfn-amplifygen3-environment-gradualrolloutconfig
        /// Required: False
        /// UpdateType: Mutable
        /// Type: GradualRolloutConfig
        /// </summary>
        public Union<Humidifier.AmplifyGen3.EnvironmentTypes.GradualRolloutConfig, BaseFunction>? GradualRolloutConfig { get; set; }
        /// <summary>
        /// Web
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-environment.html#cfn-amplifygen3-environment-web
        /// Required: False
        /// UpdateType: Mutable
        /// Type: EnvironmentWeb
        /// </summary>
        public Union<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentWeb, BaseFunction>? Web { get; set; }
        /// <summary>
        /// SourceConfig
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-environment.html#cfn-amplifygen3-environment-sourceconfig
        /// Required: False
        /// UpdateType: Mutable
        /// Type: EnvironmentSourceConfig
        /// </summary>
        public Union<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentSourceConfig, BaseFunction>? SourceConfig { get; set; }
        /// <summary>
        /// NetworkConfig
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-environment.html#cfn-amplifygen3-environment-networkconfig
        /// Required: False
        /// UpdateType: Mutable
        /// Type: NetworkConfig
        /// </summary>
        public Union<Humidifier.AmplifyGen3.EnvironmentTypes.NetworkConfig, BaseFunction>? NetworkConfig { get; set; }
        /// <summary>
        /// WafLogConfigs
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-environment.html#cfn-amplifygen3-environment-waflogconfigs
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: WafLogConfig
        /// </summary>
        public Union<IReadOnlyList<Humidifier.AmplifyGen3.EnvironmentTypes.WafLogConfig>, IReadOnlyList<Union<Humidifier.AmplifyGen3.EnvironmentTypes.WafLogConfig, BaseFunction>>, BaseFunction>? WafLogConfigs { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-environment.html#cfn-amplifygen3-environment-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }

        /// <summary>
        /// AppName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-environment.html#cfn-amplifygen3-environment-appname
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? AppName { get; set; }
    }

    namespace EnvironmentTypes
    {
        public class AccessLogCloudWatchLogsConfig : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveLogGroupArn, IHaveSamplingRate_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-accesslogcloudwatchlogsconfig.html#cfn-amplifygen3-environment-accesslogcloudwatchlogsconfig-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// LogGroupArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-accesslogcloudwatchlogsconfig.html#cfn-amplifygen3-environment-accesslogcloudwatchlogsconfig-loggrouparn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? LogGroupArn { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-accesslogcloudwatchlogsconfig.html#cfn-amplifygen3-environment-accesslogcloudwatchlogsconfig-samplingrate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? SamplingRate { get; set; }
        }

        public class AccessLogConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3EnvironmentTypesAccessLogS3ConfigS3Config, IHaveAmplifyGen3EnvironmentTypesAccessLogCloudWatchLogsConfigCloudWatchLogsConfig
        {
            /// <summary>
            /// S3Config
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-accesslogconfig.html#cfn-amplifygen3-environment-accesslogconfig-s3config
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AccessLogS3Config
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config, BaseFunction>? S3Config { get; set; }
            /// <summary>
            /// CloudWatchLogsConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-accesslogconfig.html#cfn-amplifygen3-environment-accesslogconfig-cloudwatchlogsconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AccessLogCloudWatchLogsConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig, BaseFunction>? CloudWatchLogsConfig { get; set; }
        }

        public class AccessLogS3Config : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveBucketArn, IHaveSamplingRate_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-accesslogs3config.html#cfn-amplifygen3-environment-accesslogs3config-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// BucketArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-accesslogs3config.html#cfn-amplifygen3-environment-accesslogs3config-bucketarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BucketArn { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-accesslogs3config.html#cfn-amplifygen3-environment-accesslogs3config-samplingrate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? SamplingRate { get; set; }
        }

        public class DatabaseCloudWatchLogsConfig : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveLogGroupArn, IHaveSamplingRate_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-databasecloudwatchlogsconfig.html#cfn-amplifygen3-environment-databasecloudwatchlogsconfig-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// LogGroupArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-databasecloudwatchlogsconfig.html#cfn-amplifygen3-environment-databasecloudwatchlogsconfig-loggrouparn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? LogGroupArn { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-databasecloudwatchlogsconfig.html#cfn-amplifygen3-environment-databasecloudwatchlogsconfig-samplingrate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? SamplingRate { get; set; }
        }

        public class DatabaseConfig : Humidifier.Base.BaseSubResource, IHaveMaxBackendCapacityUnits_Integer, IHaveBackupRetentionDays_Integer
        {
            /// <summary>
            /// MaxBackendCapacityUnits
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-databaseconfig.html#cfn-amplifygen3-environment-databaseconfig-maxbackendcapacityunits
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? MaxBackendCapacityUnits { get; set; }
            /// <summary>
            /// BackupRetentionDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-databaseconfig.html#cfn-amplifygen3-environment-databaseconfig-backupretentiondays
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? BackupRetentionDays { get; set; }
        }

        public class DatabaseLogConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3EnvironmentTypesDatabaseS3ConfigS3Config, IHaveAmplifyGen3EnvironmentTypesDatabaseCloudWatchLogsConfigCloudWatchLogsConfig
        {
            /// <summary>
            /// S3Config
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-databaselogconfig.html#cfn-amplifygen3-environment-databaselogconfig-s3config
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DatabaseS3Config
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config, BaseFunction>? S3Config { get; set; }
            /// <summary>
            /// CloudWatchLogsConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-databaselogconfig.html#cfn-amplifygen3-environment-databaselogconfig-cloudwatchlogsconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DatabaseCloudWatchLogsConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig, BaseFunction>? CloudWatchLogsConfig { get; set; }
        }

        public class DatabaseS3Config : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveBucketArn, IHaveSamplingRate_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-databases3config.html#cfn-amplifygen3-environment-databases3config-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// BucketArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-databases3config.html#cfn-amplifygen3-environment-databases3config-bucketarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BucketArn { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-databases3config.html#cfn-amplifygen3-environment-databases3config-samplingrate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? SamplingRate { get; set; }
        }

        public class EnvironmentAliasConfig : Humidifier.Base.BaseSubResource, IHaveRoutingMode
        {
            /// <summary>
            /// RoutingMode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentaliasconfig.html#cfn-amplifygen3-environment-environmentaliasconfig-routingmode
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RoutingMode { get; set; }
        }

        public class EnvironmentBackend : Humidifier.Base.BaseSubResource, IHaveAuth_Json, IHaveAmplifyGen3EnvironmentTypesDatabaseConfigDatabase, IHaveAmplifyGen3EnvironmentTypesDatabaseLogConfigDatabaseLogConfig
        {
            /// <summary>
            /// Auth
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentbackend.html#cfn-amplifygen3-environment-environmentbackend-auth
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? Auth { get; set; }
            /// <summary>
            /// Database
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentbackend.html#cfn-amplifygen3-environment-environmentbackend-database
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DatabaseConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig, BaseFunction>? Database { get; set; }
            /// <summary>
            /// DatabaseLogConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentbackend.html#cfn-amplifygen3-environment-environmentbackend-databaselogconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DatabaseLogConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig, BaseFunction>? DatabaseLogConfig { get; set; }
        }

        public class EnvironmentSourceConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3EnvironmentTypesGitSourceGitSource
        {
            /// <summary>
            /// GitSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentsourceconfig.html#cfn-amplifygen3-environment-environmentsourceconfig-gitsource
            /// Required: True
            /// UpdateType: Mutable
            /// Type: GitSource
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource, BaseFunction>? GitSource { get; set; }
        }

        public class EnvironmentVariable : Humidifier.Base.BaseSubResource, IHaveComment, IHaveType, IHaveScope, IHaveValue, IHaveKey
        {
            /// <summary>
            /// Comment
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentvariable.html#cfn-amplifygen3-environment-environmentvariable-comment
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Comment { get; set; }
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentvariable.html#cfn-amplifygen3-environment-environmentvariable-type
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Type { get; set; }
            /// <summary>
            /// Scope
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentvariable.html#cfn-amplifygen3-environment-environmentvariable-scope
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Scope { get; set; }
            /// <summary>
            /// Value
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentvariable.html#cfn-amplifygen3-environment-environmentvariable-value
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Value { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentvariable.html#cfn-amplifygen3-environment-environmentvariable-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
        }

        public class EnvironmentWeb : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3EnvironmentTypesAccessLogConfigAccessLogConfig, IHaveAmplifyGen3EnvironmentTypesSkewProtectionConfigSkewProtectionConfig, IHaveAmplifyGen3EnvironmentTypesEnvironmentAliasConfigEnvironmentAliasConfig
        {
            /// <summary>
            /// AccessLogConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentweb.html#cfn-amplifygen3-environment-environmentweb-accesslogconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AccessLogConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogConfig, BaseFunction>? AccessLogConfig { get; set; }
            /// <summary>
            /// SkewProtectionConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentweb.html#cfn-amplifygen3-environment-environmentweb-skewprotectionconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SkewProtectionConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.SkewProtectionConfig, BaseFunction>? SkewProtectionConfig { get; set; }
            /// <summary>
            /// EnvironmentAliasConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-environmentweb.html#cfn-amplifygen3-environment-environmentweb-environmentaliasconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: EnvironmentAliasConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentAliasConfig, BaseFunction>? EnvironmentAliasConfig { get; set; }
        }

        public class GitSource : Humidifier.Base.BaseSubResource, IHaveStringListOfBranchMatchPatterns, IHaveStringListOfDeploymentTriggerEvents
        {
            /// <summary>
            /// BranchMatchPatterns
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-gitsource.html#cfn-amplifygen3-environment-gitsource-branchmatchpatterns
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? BranchMatchPatterns { get; set; }
            /// <summary>
            /// DeploymentTriggerEvents
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-gitsource.html#cfn-amplifygen3-environment-gitsource-deploymenttriggerevents
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? DeploymentTriggerEvents { get; set; }
        }

        public class GradualRolloutConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3EnvironmentTypesPresetConfigPresetConfig
        {
            /// <summary>
            /// PresetConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-gradualrolloutconfig.html#cfn-amplifygen3-environment-gradualrolloutconfig-presetconfig
            /// Required: True
            /// UpdateType: Mutable
            /// Type: PresetConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig, BaseFunction>? PresetConfig { get; set; }
        }

        public class NetworkConfig : Humidifier.Base.BaseSubResource, IHaveBuildNetworkConnectorArn, IHaveComputeNetworkConnectorArn
        {
            /// <summary>
            /// BuildNetworkConnectorArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-networkconfig.html#cfn-amplifygen3-environment-networkconfig-buildnetworkconnectorarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BuildNetworkConnectorArn { get; set; }
            /// <summary>
            /// ComputeNetworkConnectorArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-networkconfig.html#cfn-amplifygen3-environment-networkconfig-computenetworkconnectorarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ComputeNetworkConnectorArn { get; set; }
        }

        public class PresetConfig : Humidifier.Base.BaseSubResource, IHavePreset
        {
            /// <summary>
            /// Preset
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-presetconfig.html#cfn-amplifygen3-environment-presetconfig-preset
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Preset { get; set; }
        }

        public class SkewProtectionConfig : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveCookieMaxAgeSeconds_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-skewprotectionconfig.html#cfn-amplifygen3-environment-skewprotectionconfig-status
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// CookieMaxAgeSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-skewprotectionconfig.html#cfn-amplifygen3-environment-skewprotectionconfig-cookiemaxageseconds
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? CookieMaxAgeSeconds { get; set; }
        }

        public class WafCloudWatchLogsConfig : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveScope, IHaveLogGroupArn, IHaveSamplingRate_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-wafcloudwatchlogsconfig.html#cfn-amplifygen3-environment-wafcloudwatchlogsconfig-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// Scope
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-wafcloudwatchlogsconfig.html#cfn-amplifygen3-environment-wafcloudwatchlogsconfig-scope
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Scope { get; set; }
            /// <summary>
            /// LogGroupArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-wafcloudwatchlogsconfig.html#cfn-amplifygen3-environment-wafcloudwatchlogsconfig-loggrouparn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? LogGroupArn { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-wafcloudwatchlogsconfig.html#cfn-amplifygen3-environment-wafcloudwatchlogsconfig-samplingrate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? SamplingRate { get; set; }
        }

        public class WafLogConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3EnvironmentTypesWafS3ConfigS3Config, IHaveAmplifyGen3EnvironmentTypesWafCloudWatchLogsConfigCloudWatchLogsConfig
        {
            /// <summary>
            /// S3Config
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-waflogconfig.html#cfn-amplifygen3-environment-waflogconfig-s3config
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WafS3Config
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config, BaseFunction>? S3Config { get; set; }
            /// <summary>
            /// CloudWatchLogsConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-waflogconfig.html#cfn-amplifygen3-environment-waflogconfig-cloudwatchlogsconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WafCloudWatchLogsConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig, BaseFunction>? CloudWatchLogsConfig { get; set; }
        }

        public class WafS3Config : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveBucketArn, IHaveScope, IHaveSamplingRate_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-wafs3config.html#cfn-amplifygen3-environment-wafs3config-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// BucketArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-wafs3config.html#cfn-amplifygen3-environment-wafs3config-bucketarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BucketArn { get; set; }
            /// <summary>
            /// Scope
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-wafs3config.html#cfn-amplifygen3-environment-wafs3config-scope
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Scope { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-environment-wafs3config.html#cfn-amplifygen3-environment-wafs3config-samplingrate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? SamplingRate { get; set; }
        }
    }
}