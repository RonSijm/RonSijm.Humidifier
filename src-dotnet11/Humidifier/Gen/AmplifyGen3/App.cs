namespace Humidifier.AmplifyGen3
{
    using global::System.Collections.Generic;
    using AppTypes;

    public class App : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveAmplifyGen3AppTypesAppBackendBackend, IHaveAmplifyGen3AppTypesPrescribedEnvironmentProductionEnvironment, IHaveAmplifyGen3AppTypesAppWebWeb, IHaveAmplifyGen3AppTypesAppSourceConfigSourceConfig, IHaveAmplifyGen3AppTypesPrescribedEnvironmentPreviewEnvironment, IHaveAppName
    {
        public class Attributes
        {
            public static string AppArn =  "AppArn" ;
            public static string CreatedAt =  "CreatedAt" ;
        }

        public override string AWSTypeName { get => AWS.AmplifyGen3.App; }
        /// <summary>
        /// Backend
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-app.html#cfn-amplifygen3-app-backend
        /// Required: False
        /// UpdateType: Mutable
        /// Type: AppBackend
        /// </summary>
        public Union<Humidifier.AmplifyGen3.AppTypes.AppBackend, BaseFunction>? Backend { get; set; }

        /// <summary>
        /// ProductionEnvironment
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-app.html#cfn-amplifygen3-app-productionenvironment
        /// Required: True
        /// UpdateType: Mutable
        /// Type: PrescribedEnvironment
        /// </summary>
        [Required]
        public Union<Humidifier.AmplifyGen3.AppTypes.PrescribedEnvironment, BaseFunction>? ProductionEnvironment { get; set; }
        /// <summary>
        /// Web
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-app.html#cfn-amplifygen3-app-web
        /// Required: False
        /// UpdateType: Mutable
        /// Type: AppWeb
        /// </summary>
        public Union<Humidifier.AmplifyGen3.AppTypes.AppWeb, BaseFunction>? Web { get; set; }
        /// <summary>
        /// SourceConfig
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-app.html#cfn-amplifygen3-app-sourceconfig
        /// Required: False
        /// UpdateType: Mutable
        /// Type: AppSourceConfig
        /// </summary>
        public Union<Humidifier.AmplifyGen3.AppTypes.AppSourceConfig, BaseFunction>? SourceConfig { get; set; }

        /// <summary>
        /// PreviewEnvironment
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-app.html#cfn-amplifygen3-app-previewenvironment
        /// Required: True
        /// UpdateType: Mutable
        /// Type: PrescribedEnvironment
        /// </summary>
        [Required]
        public Union<Humidifier.AmplifyGen3.AppTypes.PrescribedEnvironment, BaseFunction>? PreviewEnvironment { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-app.html#cfn-amplifygen3-app-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? AppName { get => GivenName; set => GivenName = value; }
    }

    namespace AppTypes
    {
        public class AccessLogCloudWatchLogsConfig : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveLogGroupArn, IHaveSamplingRate_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-accesslogcloudwatchlogsconfig.html#cfn-amplifygen3-app-accesslogcloudwatchlogsconfig-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// LogGroupArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-accesslogcloudwatchlogsconfig.html#cfn-amplifygen3-app-accesslogcloudwatchlogsconfig-loggrouparn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? LogGroupArn { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-accesslogcloudwatchlogsconfig.html#cfn-amplifygen3-app-accesslogcloudwatchlogsconfig-samplingrate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? SamplingRate { get; set; }
        }

        public class AccessLogConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3AppTypesAccessLogS3ConfigS3Config, IHaveAmplifyGen3AppTypesAccessLogCloudWatchLogsConfigCloudWatchLogsConfig
        {
            /// <summary>
            /// S3Config
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-accesslogconfig.html#cfn-amplifygen3-app-accesslogconfig-s3config
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AccessLogS3Config
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config, BaseFunction>? S3Config { get; set; }
            /// <summary>
            /// CloudWatchLogsConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-accesslogconfig.html#cfn-amplifygen3-app-accesslogconfig-cloudwatchlogsconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AccessLogCloudWatchLogsConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig, BaseFunction>? CloudWatchLogsConfig { get; set; }
        }

        public class AccessLogS3Config : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveBucketArn, IHaveSamplingRate_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-accesslogs3config.html#cfn-amplifygen3-app-accesslogs3config-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// BucketArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-accesslogs3config.html#cfn-amplifygen3-app-accesslogs3config-bucketarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BucketArn { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-accesslogs3config.html#cfn-amplifygen3-app-accesslogs3config-samplingrate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? SamplingRate { get; set; }
        }

        public class AppBackend : Humidifier.Base.BaseSubResource, IHaveMigrationsDirectory
        {
            /// <summary>
            /// MigrationsDirectory
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-appbackend.html#cfn-amplifygen3-app-appbackend-migrationsdirectory
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MigrationsDirectory { get; set; }
        }

        public class AppSourceConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3AppTypesGitLabSourceGitLabSource, IHaveAmplifyGen3AppTypesGitHubSourceGitHubSource
        {
            /// <summary>
            /// GitLabSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-appsourceconfig.html#cfn-amplifygen3-app-appsourceconfig-gitlabsource
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GitLabSource
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.GitLabSource, BaseFunction>? GitLabSource { get; set; }
            /// <summary>
            /// GitHubSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-appsourceconfig.html#cfn-amplifygen3-app-appsourceconfig-githubsource
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GitHubSource
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.GitHubSource, BaseFunction>? GitHubSource { get; set; }
        }

        public class AppWeb : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3AppTypesBuildConfigBuildConfig
        {
            /// <summary>
            /// BuildConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-appweb.html#cfn-amplifygen3-app-appweb-buildconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: BuildConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.BuildConfig, BaseFunction>? BuildConfig { get; set; }
        }

        public class BuildConfig : Humidifier.Base.BaseSubResource, IHaveOutputDirectory, IHaveInstallCommand, IHaveBuildCommand, IHaveRootDirectory
        {
            /// <summary>
            /// OutputDirectory
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-buildconfig.html#cfn-amplifygen3-app-buildconfig-outputdirectory
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? OutputDirectory { get; set; }
            /// <summary>
            /// InstallCommand
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-buildconfig.html#cfn-amplifygen3-app-buildconfig-installcommand
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? InstallCommand { get; set; }
            /// <summary>
            /// BuildCommand
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-buildconfig.html#cfn-amplifygen3-app-buildconfig-buildcommand
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BuildCommand { get; set; }
            /// <summary>
            /// RootDirectory
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-buildconfig.html#cfn-amplifygen3-app-buildconfig-rootdirectory
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RootDirectory { get; set; }
        }

        public class DatabaseCloudWatchLogsConfig : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveLogGroupArn, IHaveSamplingRate_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-databasecloudwatchlogsconfig.html#cfn-amplifygen3-app-databasecloudwatchlogsconfig-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// LogGroupArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-databasecloudwatchlogsconfig.html#cfn-amplifygen3-app-databasecloudwatchlogsconfig-loggrouparn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? LogGroupArn { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-databasecloudwatchlogsconfig.html#cfn-amplifygen3-app-databasecloudwatchlogsconfig-samplingrate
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
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-databaseconfig.html#cfn-amplifygen3-app-databaseconfig-maxbackendcapacityunits
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? MaxBackendCapacityUnits { get; set; }
            /// <summary>
            /// BackupRetentionDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-databaseconfig.html#cfn-amplifygen3-app-databaseconfig-backupretentiondays
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? BackupRetentionDays { get; set; }
        }

        public class DatabaseLogConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3AppTypesDatabaseS3ConfigS3Config, IHaveAmplifyGen3AppTypesDatabaseCloudWatchLogsConfigCloudWatchLogsConfig
        {
            /// <summary>
            /// S3Config
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-databaselogconfig.html#cfn-amplifygen3-app-databaselogconfig-s3config
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DatabaseS3Config
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config, BaseFunction>? S3Config { get; set; }
            /// <summary>
            /// CloudWatchLogsConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-databaselogconfig.html#cfn-amplifygen3-app-databaselogconfig-cloudwatchlogsconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DatabaseCloudWatchLogsConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig, BaseFunction>? CloudWatchLogsConfig { get; set; }
        }

        public class DatabaseS3Config : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveBucketArn, IHaveSamplingRate_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-databases3config.html#cfn-amplifygen3-app-databases3config-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// BucketArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-databases3config.html#cfn-amplifygen3-app-databases3config-bucketarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BucketArn { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-databases3config.html#cfn-amplifygen3-app-databases3config-samplingrate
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
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentaliasconfig.html#cfn-amplifygen3-app-environmentaliasconfig-routingmode
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RoutingMode { get; set; }
        }

        public class EnvironmentBackend : Humidifier.Base.BaseSubResource, IHaveAuth_Json, IHaveAmplifyGen3AppTypesDatabaseConfigDatabase, IHaveAmplifyGen3AppTypesDatabaseLogConfigDatabaseLogConfig
        {
            /// <summary>
            /// Auth
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentbackend.html#cfn-amplifygen3-app-environmentbackend-auth
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? Auth { get; set; }
            /// <summary>
            /// Database
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentbackend.html#cfn-amplifygen3-app-environmentbackend-database
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DatabaseConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig, BaseFunction>? Database { get; set; }
            /// <summary>
            /// DatabaseLogConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentbackend.html#cfn-amplifygen3-app-environmentbackend-databaselogconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DatabaseLogConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig, BaseFunction>? DatabaseLogConfig { get; set; }
        }

        public class EnvironmentSourceConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3AppTypesGitSourceGitSource
        {
            /// <summary>
            /// GitSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentsourceconfig.html#cfn-amplifygen3-app-environmentsourceconfig-gitsource
            /// Required: True
            /// UpdateType: Mutable
            /// Type: GitSource
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.GitSource, BaseFunction>? GitSource { get; set; }
        }

        public class EnvironmentVariable : Humidifier.Base.BaseSubResource, IHaveComment, IHaveType, IHaveScope, IHaveValue, IHaveKey
        {
            /// <summary>
            /// Comment
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentvariable.html#cfn-amplifygen3-app-environmentvariable-comment
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Comment { get; set; }
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentvariable.html#cfn-amplifygen3-app-environmentvariable-type
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Type { get; set; }
            /// <summary>
            /// Scope
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentvariable.html#cfn-amplifygen3-app-environmentvariable-scope
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Scope { get; set; }
            /// <summary>
            /// Value
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentvariable.html#cfn-amplifygen3-app-environmentvariable-value
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Value { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentvariable.html#cfn-amplifygen3-app-environmentvariable-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
        }

        public class EnvironmentWeb : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3AppTypesAccessLogConfigAccessLogConfig, IHaveAmplifyGen3AppTypesSkewProtectionConfigSkewProtectionConfig, IHaveAmplifyGen3AppTypesEnvironmentAliasConfigEnvironmentAliasConfig
        {
            /// <summary>
            /// AccessLogConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentweb.html#cfn-amplifygen3-app-environmentweb-accesslogconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AccessLogConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.AccessLogConfig, BaseFunction>? AccessLogConfig { get; set; }
            /// <summary>
            /// SkewProtectionConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentweb.html#cfn-amplifygen3-app-environmentweb-skewprotectionconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SkewProtectionConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.SkewProtectionConfig, BaseFunction>? SkewProtectionConfig { get; set; }
            /// <summary>
            /// EnvironmentAliasConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-environmentweb.html#cfn-amplifygen3-app-environmentweb-environmentaliasconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: EnvironmentAliasConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.EnvironmentAliasConfig, BaseFunction>? EnvironmentAliasConfig { get; set; }
        }

        public class GitHubSource : Humidifier.Base.BaseSubResource, IHaveProductionBranch, IHaveRepositoryUrl
        {
            /// <summary>
            /// ProductionBranch
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-githubsource.html#cfn-amplifygen3-app-githubsource-productionbranch
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ProductionBranch { get; set; }
            /// <summary>
            /// RepositoryUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-githubsource.html#cfn-amplifygen3-app-githubsource-repositoryurl
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RepositoryUrl { get; set; }
        }

        public class GitLabSource : Humidifier.Base.BaseSubResource, IHaveOwner, IHaveProductionBranch, IHaveRepositoryUrl
        {
            /// <summary>
            /// Owner
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-gitlabsource.html#cfn-amplifygen3-app-gitlabsource-owner
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Owner { get; set; }
            /// <summary>
            /// ProductionBranch
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-gitlabsource.html#cfn-amplifygen3-app-gitlabsource-productionbranch
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ProductionBranch { get; set; }
            /// <summary>
            /// RepositoryUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-gitlabsource.html#cfn-amplifygen3-app-gitlabsource-repositoryurl
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RepositoryUrl { get; set; }
        }

        public class GitSource : Humidifier.Base.BaseSubResource, IHaveStringListOfBranchMatchPatterns, IHaveStringListOfDeploymentTriggerEvents
        {
            /// <summary>
            /// BranchMatchPatterns
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-gitsource.html#cfn-amplifygen3-app-gitsource-branchmatchpatterns
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? BranchMatchPatterns { get; set; }
            /// <summary>
            /// DeploymentTriggerEvents
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-gitsource.html#cfn-amplifygen3-app-gitsource-deploymenttriggerevents
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? DeploymentTriggerEvents { get; set; }
        }

        public class GradualRolloutConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3AppTypesPresetConfigPresetConfig
        {
            /// <summary>
            /// PresetConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-gradualrolloutconfig.html#cfn-amplifygen3-app-gradualrolloutconfig-presetconfig
            /// Required: True
            /// UpdateType: Mutable
            /// Type: PresetConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.PresetConfig, BaseFunction>? PresetConfig { get; set; }
        }

        public class NetworkConfig : Humidifier.Base.BaseSubResource, IHaveBuildNetworkConnectorArn, IHaveComputeNetworkConnectorArn
        {
            /// <summary>
            /// BuildNetworkConnectorArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-networkconfig.html#cfn-amplifygen3-app-networkconfig-buildnetworkconnectorarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BuildNetworkConnectorArn { get; set; }
            /// <summary>
            /// ComputeNetworkConnectorArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-networkconfig.html#cfn-amplifygen3-app-networkconfig-computenetworkconnectorarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ComputeNetworkConnectorArn { get; set; }
        }

        public class PrescribedEnvironment : Humidifier.Base.BaseSubResource, IHaveEnvironmentRoleArn, IHaveEnvironmentRolePermissionMode, IHaveAmplifyGen3AppTypesEnvironmentBackendBackend, IHaveEnvironmentArn, IHaveListOfAmplifyGen3AppTypesEnvironmentVariableEnvironmentVariables, IHaveEnvironmentName, IHaveAmplifyGen3AppTypesGradualRolloutConfigGradualRolloutConfig, IHaveAmplifyGen3AppTypesEnvironmentWebWeb, IHaveAmplifyGen3AppTypesEnvironmentSourceConfigSourceConfig, IHaveCreatedAt, IHaveAmplifyGen3AppTypesNetworkConfigNetworkConfig, IHaveListOfAmplifyGen3AppTypesWafLogConfigWafLogConfigs
        {
            /// <summary>
            /// EnvironmentRoleArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-environmentrolearn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? EnvironmentRoleArn { get; set; }
            /// <summary>
            /// EnvironmentRolePermissionMode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-environmentrolepermissionmode
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? EnvironmentRolePermissionMode { get; set; }
            /// <summary>
            /// Backend
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-backend
            /// Required: False
            /// UpdateType: Mutable
            /// Type: EnvironmentBackend
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.EnvironmentBackend, BaseFunction>? Backend { get; set; }
            /// <summary>
            /// EnvironmentArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-environmentarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? EnvironmentArn { get; set; }
            /// <summary>
            /// EnvironmentVariables
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-environmentvariables
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: EnvironmentVariable
            /// </summary>
            public Union<IReadOnlyList<Humidifier.AmplifyGen3.AppTypes.EnvironmentVariable>, IReadOnlyList<Union<Humidifier.AmplifyGen3.AppTypes.EnvironmentVariable, BaseFunction>>, BaseFunction>? EnvironmentVariables { get; set; }
            /// <summary>
            /// EnvironmentName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-environmentname
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? EnvironmentName { get; set; }
            /// <summary>
            /// GradualRolloutConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-gradualrolloutconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GradualRolloutConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.GradualRolloutConfig, BaseFunction>? GradualRolloutConfig { get; set; }
            /// <summary>
            /// Web
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-web
            /// Required: False
            /// UpdateType: Mutable
            /// Type: EnvironmentWeb
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.EnvironmentWeb, BaseFunction>? Web { get; set; }
            /// <summary>
            /// SourceConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-sourceconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: EnvironmentSourceConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.EnvironmentSourceConfig, BaseFunction>? SourceConfig { get; set; }
            /// <summary>
            /// CreatedAt
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-createdat
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CreatedAt { get; set; }
            /// <summary>
            /// NetworkConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-networkconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: NetworkConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.NetworkConfig, BaseFunction>? NetworkConfig { get; set; }
            /// <summary>
            /// WafLogConfigs
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-prescribedenvironment.html#cfn-amplifygen3-app-prescribedenvironment-waflogconfigs
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: WafLogConfig
            /// </summary>
            public Union<IReadOnlyList<Humidifier.AmplifyGen3.AppTypes.WafLogConfig>, IReadOnlyList<Union<Humidifier.AmplifyGen3.AppTypes.WafLogConfig, BaseFunction>>, BaseFunction>? WafLogConfigs { get; set; }
        }

        public class PresetConfig : Humidifier.Base.BaseSubResource, IHavePreset
        {
            /// <summary>
            /// Preset
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-presetconfig.html#cfn-amplifygen3-app-presetconfig-preset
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
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-skewprotectionconfig.html#cfn-amplifygen3-app-skewprotectionconfig-status
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// CookieMaxAgeSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-skewprotectionconfig.html#cfn-amplifygen3-app-skewprotectionconfig-cookiemaxageseconds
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
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-wafcloudwatchlogsconfig.html#cfn-amplifygen3-app-wafcloudwatchlogsconfig-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// Scope
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-wafcloudwatchlogsconfig.html#cfn-amplifygen3-app-wafcloudwatchlogsconfig-scope
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Scope { get; set; }
            /// <summary>
            /// LogGroupArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-wafcloudwatchlogsconfig.html#cfn-amplifygen3-app-wafcloudwatchlogsconfig-loggrouparn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? LogGroupArn { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-wafcloudwatchlogsconfig.html#cfn-amplifygen3-app-wafcloudwatchlogsconfig-samplingrate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? SamplingRate { get; set; }
        }

        public class WafLogConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3AppTypesWafS3ConfigS3Config, IHaveAmplifyGen3AppTypesWafCloudWatchLogsConfigCloudWatchLogsConfig
        {
            /// <summary>
            /// S3Config
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-waflogconfig.html#cfn-amplifygen3-app-waflogconfig-s3config
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WafS3Config
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.WafS3Config, BaseFunction>? S3Config { get; set; }
            /// <summary>
            /// CloudWatchLogsConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-waflogconfig.html#cfn-amplifygen3-app-waflogconfig-cloudwatchlogsconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WafCloudWatchLogsConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AppTypes.WafCloudWatchLogsConfig, BaseFunction>? CloudWatchLogsConfig { get; set; }
        }

        public class WafS3Config : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveBucketArn, IHaveScope, IHaveSamplingRate_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-wafs3config.html#cfn-amplifygen3-app-wafs3config-status
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// BucketArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-wafs3config.html#cfn-amplifygen3-app-wafs3config-bucketarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BucketArn { get; set; }
            /// <summary>
            /// Scope
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-wafs3config.html#cfn-amplifygen3-app-wafs3config-scope
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Scope { get; set; }
            /// <summary>
            /// SamplingRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-app-wafs3config.html#cfn-amplifygen3-app-wafs3config-samplingrate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? SamplingRate { get; set; }
        }
    }
}