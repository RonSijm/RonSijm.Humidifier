namespace Humidifier.BackupExternal
{
    using global::System.Collections.Generic;
    using ResourceProviderTypes;

    public class ResourceProvider : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveBackupExternalResourceProviderTypesResourceTargetConfigurationsTargetConfiguration, IHaveApplianceArn, IHaveSecretConfigurationArn, IHaveProviderType, IHaveAutoDeleteNotFoundTargetsAfterDays_Integer, IHaveStringListOfTargetTagKeysToSync, IHaveTagListOfTargetTagsOnCreate, IHaveName, IHaveBackupExternalResourceProviderTypesResourceProviderConfigurationProviderConfiguration
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string AgentUpgradeStatusMessage =  "AgentUpgradeStatusMessage" ;
            public static string LastSyncStartedAt =  "LastSyncStartedAt" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string AgentVersionCurrent =  "AgentVersionCurrent" ;
            public static string AgentUpgradeStatus =  "AgentUpgradeStatus" ;
            public static string Arn =  "Arn" ;
            public static string LastSyncCompletedAt =  "LastSyncCompletedAt" ;
            public static string UpdatedAt =  "UpdatedAt" ;
            public static string AgentComplianceStatus =  "AgentComplianceStatus" ;
            public static string StatusMessage =  "StatusMessage" ;
            public static string AgentVersionLatest =  "AgentVersionLatest" ;
        }

        public override string AWSTypeName { get => AWS.BackupExternal.ResourceProvider; }

        /// <summary>
        /// TargetConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourceprovider.html#cfn-backupexternal-resourceprovider-targetconfiguration
        /// Required: True
        /// UpdateType: Mutable
        /// Type: ResourceTargetConfigurations
        /// </summary>
        [Required]
        public Union<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations, BaseFunction>? TargetConfiguration { get; set; }

        /// <summary>
        /// ApplianceArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourceprovider.html#cfn-backupexternal-resourceprovider-appliancearn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ApplianceArn { get; set; }
        /// <summary>
        /// SecretConfigurationArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourceprovider.html#cfn-backupexternal-resourceprovider-secretconfigurationarn
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? SecretConfigurationArn { get; set; }

        /// <summary>
        /// ProviderType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourceprovider.html#cfn-backupexternal-resourceprovider-providertype
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ProviderType { get; set; }
        /// <summary>
        /// AutoDeleteNotFoundTargetsAfterDays
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourceprovider.html#cfn-backupexternal-resourceprovider-autodeletenotfoundtargetsafterdays
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? AutoDeleteNotFoundTargetsAfterDays { get; set; }
        /// <summary>
        /// TargetTagKeysToSync
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourceprovider.html#cfn-backupexternal-resourceprovider-targettagkeystosync
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? TargetTagKeysToSync { get; set; }
        /// <summary>
        /// TargetTagsOnCreate
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourceprovider.html#cfn-backupexternal-resourceprovider-targettagsoncreate
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? TargetTagsOnCreate { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourceprovider.html#cfn-backupexternal-resourceprovider-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }

        /// <summary>
        /// ProviderConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourceprovider.html#cfn-backupexternal-resourceprovider-providerconfiguration
        /// Required: True
        /// UpdateType: Mutable
        /// Type: ResourceProviderConfiguration
        /// </summary>
        [Required]
        public Union<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration, BaseFunction>? ProviderConfiguration { get; set; }
    }

    namespace ResourceProviderTypes
    {
        public class MssqlDatabaseTargetConfiguration : Humidifier.Base.BaseSubResource, IHaveLogBackupFrequencyInMinutes_Integer, IHaveFullBackupAfterScheduleExpression, IHaveIsCopyOnlyFull_Boolean, IHaveBackupStreamCount_Integer, IHaveFullBackupAfterDays_Integer
        {
            /// <summary>
            /// LogBackupFrequencyInMinutes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-mssqldatabasetargetconfiguration.html#cfn-backupexternal-resourceprovider-mssqldatabasetargetconfiguration-logbackupfrequencyinminutes
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? LogBackupFrequencyInMinutes { get; set; }
            /// <summary>
            /// FullBackupAfterScheduleExpression
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-mssqldatabasetargetconfiguration.html#cfn-backupexternal-resourceprovider-mssqldatabasetargetconfiguration-fullbackupafterscheduleexpression
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? FullBackupAfterScheduleExpression { get; set; }
            /// <summary>
            /// IsCopyOnlyFull
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-mssqldatabasetargetconfiguration.html#cfn-backupexternal-resourceprovider-mssqldatabasetargetconfiguration-iscopyonlyfull
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? IsCopyOnlyFull { get; set; }
            /// <summary>
            /// BackupStreamCount
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-mssqldatabasetargetconfiguration.html#cfn-backupexternal-resourceprovider-mssqldatabasetargetconfiguration-backupstreamcount
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? BackupStreamCount { get; set; }
            /// <summary>
            /// FullBackupAfterDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-mssqldatabasetargetconfiguration.html#cfn-backupexternal-resourceprovider-mssqldatabasetargetconfiguration-fullbackupafterdays
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? FullBackupAfterDays { get; set; }
        }

        public class MssqlServerConfiguration : Humidifier.Base.BaseSubResource, IHaveEndpoint
        {
            /// <summary>
            /// Endpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-mssqlserverconfiguration.html#cfn-backupexternal-resourceprovider-mssqlserverconfiguration-endpoint
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Endpoint { get; set; }
        }

        public class NasFilesystemTargetConfiguration : Humidifier.Base.BaseSubResource, IHaveAllowUnencryptedDataTransfer_Boolean
        {
            /// <summary>
            /// AllowUnencryptedDataTransfer
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-nasfilesystemtargetconfiguration.html#cfn-backupexternal-resourceprovider-nasfilesystemtargetconfiguration-allowunencrypteddatatransfer
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? AllowUnencryptedDataTransfer { get; set; }
        }

        public class NasShareConfiguration : Humidifier.Base.BaseSubResource, IHaveSharePath, IHaveProtocol
        {
            /// <summary>
            /// SharePath
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-nasshareconfiguration.html#cfn-backupexternal-resourceprovider-nasshareconfiguration-sharepath
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SharePath { get; set; }
            /// <summary>
            /// Protocol
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-nasshareconfiguration.html#cfn-backupexternal-resourceprovider-nasshareconfiguration-protocol
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Protocol { get; set; }
        }

        public class OracledbClusterConfiguration : Humidifier.Base.BaseSubResource, IHaveAlternativeEndpoint, IHaveEndpoint
        {
            /// <summary>
            /// AlternativeEndpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-oracledbclusterconfiguration.html#cfn-backupexternal-resourceprovider-oracledbclusterconfiguration-alternativeendpoint
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AlternativeEndpoint { get; set; }
            /// <summary>
            /// Endpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-oracledbclusterconfiguration.html#cfn-backupexternal-resourceprovider-oracledbclusterconfiguration-endpoint
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Endpoint { get; set; }
        }

        public class OracledbDatabaseTargetConfiguration : Humidifier.Base.BaseSubResource, IHaveLogBackupFrequencyInMinutes_Integer, IHaveLogRetentionOnHostInHours_Integer, IHaveFullBackupAfterScheduleExpression, IHaveBackupNodeHostName, IHaveFullBackupAfterDays_Integer, IHaveBackupChannelCount_Integer
        {
            /// <summary>
            /// LogBackupFrequencyInMinutes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration-logbackupfrequencyinminutes
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? LogBackupFrequencyInMinutes { get; set; }
            /// <summary>
            /// LogRetentionOnHostInHours
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration-logretentiononhostinhours
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? LogRetentionOnHostInHours { get; set; }
            /// <summary>
            /// FullBackupAfterScheduleExpression
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration-fullbackupafterscheduleexpression
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? FullBackupAfterScheduleExpression { get; set; }
            /// <summary>
            /// BackupNodeHostName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration-backupnodehostname
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BackupNodeHostName { get; set; }
            /// <summary>
            /// FullBackupAfterDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration-fullbackupafterdays
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? FullBackupAfterDays { get; set; }
            /// <summary>
            /// BackupChannelCount
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourceprovider-oracledbdatabasetargetconfiguration-backupchannelcount
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? BackupChannelCount { get; set; }
        }

        public class OracledbServerConfiguration : Humidifier.Base.BaseSubResource, IHaveEndpoint
        {
            /// <summary>
            /// Endpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-oracledbserverconfiguration.html#cfn-backupexternal-resourceprovider-oracledbserverconfiguration-endpoint
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Endpoint { get; set; }
        }

        public class PostBackupScript : Humidifier.Base.BaseSubResource, IHaveScriptPath, IHaveScriptParams, IHaveTimeoutInMinutes_Integer
        {
            /// <summary>
            /// ScriptPath
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-postbackupscript.html#cfn-backupexternal-resourceprovider-postbackupscript-scriptpath
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ScriptPath { get; set; }
            /// <summary>
            /// ScriptParams
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-postbackupscript.html#cfn-backupexternal-resourceprovider-postbackupscript-scriptparams
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ScriptParams { get; set; }
            /// <summary>
            /// TimeoutInMinutes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-postbackupscript.html#cfn-backupexternal-resourceprovider-postbackupscript-timeoutinminutes
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? TimeoutInMinutes { get; set; }
        }

        public class PreBackupScript : Humidifier.Base.BaseSubResource, IHaveScriptPath, IHaveScriptParams, IHaveContinueBackupOnScriptFailure_Boolean, IHaveTimeoutInMinutes_Integer
        {
            /// <summary>
            /// ScriptPath
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-prebackupscript.html#cfn-backupexternal-resourceprovider-prebackupscript-scriptpath
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ScriptPath { get; set; }
            /// <summary>
            /// ScriptParams
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-prebackupscript.html#cfn-backupexternal-resourceprovider-prebackupscript-scriptparams
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ScriptParams { get; set; }
            /// <summary>
            /// ContinueBackupOnScriptFailure
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-prebackupscript.html#cfn-backupexternal-resourceprovider-prebackupscript-continuebackuponscriptfailure
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? ContinueBackupOnScriptFailure { get; set; }
            /// <summary>
            /// TimeoutInMinutes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-prebackupscript.html#cfn-backupexternal-resourceprovider-prebackupscript-timeoutinminutes
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? TimeoutInMinutes { get; set; }
        }

        public class ResourceProviderConfiguration : Humidifier.Base.BaseSubResource, IHaveBackupExternalResourceProviderTypesVmwareVcenterConfigurationVmwareVcenter, IHaveBackupExternalResourceProviderTypesVmwareEsxiConfigurationVmwareEsxi, IHaveBackupExternalResourceProviderTypesOracledbClusterConfigurationOracledbCluster, IHaveBackupExternalResourceProviderTypesNasShareConfigurationNasShare, IHaveBackupExternalResourceProviderTypesMssqlServerConfigurationMssqlServer, IHaveBackupExternalResourceProviderTypesOracledbServerConfigurationOracledbServer, IHaveBackupExternalResourceProviderTypesServerHostConfigurationServerHost
        {
            /// <summary>
            /// VmwareVcenter
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourceproviderconfiguration.html#cfn-backupexternal-resourceprovider-resourceproviderconfiguration-vmwarevcenter
            /// Required: False
            /// UpdateType: Mutable
            /// Type: VmwareVcenterConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.VmwareVcenterConfiguration, BaseFunction>? VmwareVcenter { get; set; }
            /// <summary>
            /// VmwareEsxi
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourceproviderconfiguration.html#cfn-backupexternal-resourceprovider-resourceproviderconfiguration-vmwareesxi
            /// Required: False
            /// UpdateType: Mutable
            /// Type: VmwareEsxiConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.VmwareEsxiConfiguration, BaseFunction>? VmwareEsxi { get; set; }
            /// <summary>
            /// OracledbCluster
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourceproviderconfiguration.html#cfn-backupexternal-resourceprovider-resourceproviderconfiguration-oracledbcluster
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OracledbClusterConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.OracledbClusterConfiguration, BaseFunction>? OracledbCluster { get; set; }
            /// <summary>
            /// NasShare
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourceproviderconfiguration.html#cfn-backupexternal-resourceprovider-resourceproviderconfiguration-nasshare
            /// Required: False
            /// UpdateType: Immutable
            /// Type: NasShareConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.NasShareConfiguration, BaseFunction>? NasShare { get; set; }
            /// <summary>
            /// MssqlServer
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourceproviderconfiguration.html#cfn-backupexternal-resourceprovider-resourceproviderconfiguration-mssqlserver
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MssqlServerConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.MssqlServerConfiguration, BaseFunction>? MssqlServer { get; set; }
            /// <summary>
            /// OracledbServer
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourceproviderconfiguration.html#cfn-backupexternal-resourceprovider-resourceproviderconfiguration-oracledbserver
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OracledbServerConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.OracledbServerConfiguration, BaseFunction>? OracledbServer { get; set; }
            /// <summary>
            /// ServerHost
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourceproviderconfiguration.html#cfn-backupexternal-resourceprovider-resourceproviderconfiguration-serverhost
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ServerHostConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.ServerHostConfiguration, BaseFunction>? ServerHost { get; set; }
        }

        public class ResourceTargetConfigurations : Humidifier.Base.BaseSubResource, IHaveBackupExternalResourceProviderTypesVmwareVmTargetConfigurationVmwareVm, IHaveBackupExternalResourceProviderTypesNasFilesystemTargetConfigurationNasFilesystem, IHaveBackupExternalResourceProviderTypesOracledbDatabaseTargetConfigurationOracledbDatabase, IHaveBackupExternalResourceProviderTypesServerFilesystemTargetConfigurationServerFilesystem, IHaveBackupExternalResourceProviderTypesMssqlDatabaseTargetConfigurationMssqlDatabase
        {
            /// <summary>
            /// VmwareVm
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourcetargetconfigurations.html#cfn-backupexternal-resourceprovider-resourcetargetconfigurations-vmwarevm
            /// Required: False
            /// UpdateType: Mutable
            /// Type: VmwareVmTargetConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.VmwareVmTargetConfiguration, BaseFunction>? VmwareVm { get; set; }
            /// <summary>
            /// NasFilesystem
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourcetargetconfigurations.html#cfn-backupexternal-resourceprovider-resourcetargetconfigurations-nasfilesystem
            /// Required: False
            /// UpdateType: Mutable
            /// Type: NasFilesystemTargetConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.NasFilesystemTargetConfiguration, BaseFunction>? NasFilesystem { get; set; }
            /// <summary>
            /// OracledbDatabase
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourcetargetconfigurations.html#cfn-backupexternal-resourceprovider-resourcetargetconfigurations-oracledbdatabase
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OracledbDatabaseTargetConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.OracledbDatabaseTargetConfiguration, BaseFunction>? OracledbDatabase { get; set; }
            /// <summary>
            /// ServerFilesystem
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourcetargetconfigurations.html#cfn-backupexternal-resourceprovider-resourcetargetconfigurations-serverfilesystem
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ServerFilesystemTargetConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.ServerFilesystemTargetConfiguration, BaseFunction>? ServerFilesystem { get; set; }
            /// <summary>
            /// MssqlDatabase
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-resourcetargetconfigurations.html#cfn-backupexternal-resourceprovider-resourcetargetconfigurations-mssqldatabase
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MssqlDatabaseTargetConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.MssqlDatabaseTargetConfiguration, BaseFunction>? MssqlDatabase { get; set; }
        }

        public class ServerFilesystemTargetConfiguration : Humidifier.Base.BaseSubResource, IHaveBackupConsistency, IHaveBackupExternalResourceProviderTypesPostBackupScriptPostBackupScript, IHaveBackupExternalResourceProviderTypesPreBackupScriptPreBackupScript
        {
            /// <summary>
            /// BackupConsistency
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-serverfilesystemtargetconfiguration.html#cfn-backupexternal-resourceprovider-serverfilesystemtargetconfiguration-backupconsistency
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BackupConsistency { get; set; }
            /// <summary>
            /// PostBackupScript
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-serverfilesystemtargetconfiguration.html#cfn-backupexternal-resourceprovider-serverfilesystemtargetconfiguration-postbackupscript
            /// Required: False
            /// UpdateType: Mutable
            /// Type: PostBackupScript
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.PostBackupScript, BaseFunction>? PostBackupScript { get; set; }
            /// <summary>
            /// PreBackupScript
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-serverfilesystemtargetconfiguration.html#cfn-backupexternal-resourceprovider-serverfilesystemtargetconfiguration-prebackupscript
            /// Required: False
            /// UpdateType: Mutable
            /// Type: PreBackupScript
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceProviderTypes.PreBackupScript, BaseFunction>? PreBackupScript { get; set; }
        }

        public class ServerHostConfiguration : Humidifier.Base.BaseSubResource, IHaveEndpoint
        {
            /// <summary>
            /// Endpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-serverhostconfiguration.html#cfn-backupexternal-resourceprovider-serverhostconfiguration-endpoint
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Endpoint { get; set; }
        }

        public class VmwareEsxiConfiguration : Humidifier.Base.BaseSubResource, IHaveEndpoint, IHaveMinFreeDatastoreSpaceForBackupGB_Double, IHaveMinFreeDatastoreSpaceForBackupPercentage_Double, IHaveMaxConcurrentStreamsPerDatastore_Integer
        {
            /// <summary>
            /// Endpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-vmwareesxiconfiguration.html#cfn-backupexternal-resourceprovider-vmwareesxiconfiguration-endpoint
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Endpoint { get; set; }
            /// <summary>
            /// MinFreeDatastoreSpaceForBackupGB
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-vmwareesxiconfiguration.html#cfn-backupexternal-resourceprovider-vmwareesxiconfiguration-minfreedatastorespaceforbackupgb
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Double
            /// </summary>
            public Union<double, BaseFunction>? MinFreeDatastoreSpaceForBackupGB { get; set; }
            /// <summary>
            /// MinFreeDatastoreSpaceForBackupPercentage
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-vmwareesxiconfiguration.html#cfn-backupexternal-resourceprovider-vmwareesxiconfiguration-minfreedatastorespaceforbackuppercentage
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Double
            /// </summary>
            public Union<double, BaseFunction>? MinFreeDatastoreSpaceForBackupPercentage { get; set; }
            /// <summary>
            /// MaxConcurrentStreamsPerDatastore
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-vmwareesxiconfiguration.html#cfn-backupexternal-resourceprovider-vmwareesxiconfiguration-maxconcurrentstreamsperdatastore
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? MaxConcurrentStreamsPerDatastore { get; set; }
        }

        public class VmwareVcenterConfiguration : Humidifier.Base.BaseSubResource, IHaveEndpoint, IHaveMinFreeDatastoreSpaceForBackupGB_Double, IHaveMaxConcurrentVmBackups_Integer, IHaveMinFreeDatastoreSpaceForBackupPercentage_Double, IHaveMaxConcurrentStreamsPerDatastore_Integer
        {
            /// <summary>
            /// Endpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-vmwarevcenterconfiguration.html#cfn-backupexternal-resourceprovider-vmwarevcenterconfiguration-endpoint
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Endpoint { get; set; }
            /// <summary>
            /// MinFreeDatastoreSpaceForBackupGB
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-vmwarevcenterconfiguration.html#cfn-backupexternal-resourceprovider-vmwarevcenterconfiguration-minfreedatastorespaceforbackupgb
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Double
            /// </summary>
            public Union<double, BaseFunction>? MinFreeDatastoreSpaceForBackupGB { get; set; }
            /// <summary>
            /// MaxConcurrentVmBackups
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-vmwarevcenterconfiguration.html#cfn-backupexternal-resourceprovider-vmwarevcenterconfiguration-maxconcurrentvmbackups
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? MaxConcurrentVmBackups { get; set; }
            /// <summary>
            /// MinFreeDatastoreSpaceForBackupPercentage
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-vmwarevcenterconfiguration.html#cfn-backupexternal-resourceprovider-vmwarevcenterconfiguration-minfreedatastorespaceforbackuppercentage
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Double
            /// </summary>
            public Union<double, BaseFunction>? MinFreeDatastoreSpaceForBackupPercentage { get; set; }
            /// <summary>
            /// MaxConcurrentStreamsPerDatastore
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-vmwarevcenterconfiguration.html#cfn-backupexternal-resourceprovider-vmwarevcenterconfiguration-maxconcurrentstreamsperdatastore
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? MaxConcurrentStreamsPerDatastore { get; set; }
        }

        public class VmwareVmTargetConfiguration : Humidifier.Base.BaseSubResource, IHaveBackupConsistency
        {
            /// <summary>
            /// BackupConsistency
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourceprovider-vmwarevmtargetconfiguration.html#cfn-backupexternal-resourceprovider-vmwarevmtargetconfiguration-backupconsistency
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BackupConsistency { get; set; }
        }
    }
}