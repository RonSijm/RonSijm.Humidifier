namespace Humidifier.BackupExternal
{
    using global::System.Collections.Generic;
    using ResourceTargetTypes;

    public class ResourceTarget : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveBackupExternalResourceTargetTypesResourceTargetConfigurationTargetConfiguration, IHaveTargetConfigurationSource, IHaveArn, IHaveName
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string LastSyncedAt =  "LastSyncedAt" ;
            public static string ExternalIdentifier =  "ExternalIdentifier" ;
            public static string ProviderArn =  "ProviderArn" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string TargetType =  "TargetType" ;
            public static string ExternalName =  "ExternalName" ;
            public static string ProviderType =  "ProviderType" ;
            public static string UpdatedAt =  "UpdatedAt" ;
            public static string StatusMessage =  "StatusMessage" ;
        }

        public override string AWSTypeName { get => AWS.BackupExternal.ResourceTarget; }
        /// <summary>
        /// TargetConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourcetarget.html#cfn-backupexternal-resourcetarget-targetconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ResourceTargetConfiguration
        /// </summary>
        public Union<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration, BaseFunction>? TargetConfiguration { get; set; }
        /// <summary>
        /// TargetConfigurationSource
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourcetarget.html#cfn-backupexternal-resourcetarget-targetconfigurationsource
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? TargetConfigurationSource { get; set; }

        /// <summary>
        /// Arn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourcetarget.html#cfn-backupexternal-resourcetarget-arn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? Arn { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-resourcetarget.html#cfn-backupexternal-resourcetarget-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace ResourceTargetTypes
    {
        public class MssqlDatabaseTargetConfiguration : Humidifier.Base.BaseSubResource, IHaveLogBackupFrequencyInMinutes_Integer, IHaveFullBackupAfterScheduleExpression, IHaveIsCopyOnlyFull_Boolean, IHaveBackupStreamCount_Integer, IHaveFullBackupAfterDays_Integer
        {
            /// <summary>
            /// LogBackupFrequencyInMinutes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-mssqldatabasetargetconfiguration.html#cfn-backupexternal-resourcetarget-mssqldatabasetargetconfiguration-logbackupfrequencyinminutes
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? LogBackupFrequencyInMinutes { get; set; }
            /// <summary>
            /// FullBackupAfterScheduleExpression
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-mssqldatabasetargetconfiguration.html#cfn-backupexternal-resourcetarget-mssqldatabasetargetconfiguration-fullbackupafterscheduleexpression
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? FullBackupAfterScheduleExpression { get; set; }
            /// <summary>
            /// IsCopyOnlyFull
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-mssqldatabasetargetconfiguration.html#cfn-backupexternal-resourcetarget-mssqldatabasetargetconfiguration-iscopyonlyfull
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? IsCopyOnlyFull { get; set; }
            /// <summary>
            /// BackupStreamCount
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-mssqldatabasetargetconfiguration.html#cfn-backupexternal-resourcetarget-mssqldatabasetargetconfiguration-backupstreamcount
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? BackupStreamCount { get; set; }
            /// <summary>
            /// FullBackupAfterDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-mssqldatabasetargetconfiguration.html#cfn-backupexternal-resourcetarget-mssqldatabasetargetconfiguration-fullbackupafterdays
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? FullBackupAfterDays { get; set; }
        }

        public class NasFilesystemTargetConfiguration : Humidifier.Base.BaseSubResource, IHaveAllowUnencryptedDataTransfer_Boolean
        {
            /// <summary>
            /// AllowUnencryptedDataTransfer
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-nasfilesystemtargetconfiguration.html#cfn-backupexternal-resourcetarget-nasfilesystemtargetconfiguration-allowunencrypteddatatransfer
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? AllowUnencryptedDataTransfer { get; set; }
        }

        public class OracledbDatabaseTargetConfiguration : Humidifier.Base.BaseSubResource, IHaveLogBackupFrequencyInMinutes_Integer, IHaveLogRetentionOnHostInHours_Integer, IHaveFullBackupAfterScheduleExpression, IHaveBackupNodeHostName, IHaveFullBackupAfterDays_Integer, IHaveBackupChannelCount_Integer
        {
            /// <summary>
            /// LogBackupFrequencyInMinutes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration-logbackupfrequencyinminutes
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? LogBackupFrequencyInMinutes { get; set; }
            /// <summary>
            /// LogRetentionOnHostInHours
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration-logretentiononhostinhours
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? LogRetentionOnHostInHours { get; set; }
            /// <summary>
            /// FullBackupAfterScheduleExpression
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration-fullbackupafterscheduleexpression
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? FullBackupAfterScheduleExpression { get; set; }
            /// <summary>
            /// BackupNodeHostName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration-backupnodehostname
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BackupNodeHostName { get; set; }
            /// <summary>
            /// FullBackupAfterDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration-fullbackupafterdays
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? FullBackupAfterDays { get; set; }
            /// <summary>
            /// BackupChannelCount
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration.html#cfn-backupexternal-resourcetarget-oracledbdatabasetargetconfiguration-backupchannelcount
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? BackupChannelCount { get; set; }
        }

        public class PostBackupScript : Humidifier.Base.BaseSubResource, IHaveScriptPath, IHaveScriptParams, IHaveTimeoutInMinutes_Integer
        {
            /// <summary>
            /// ScriptPath
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-postbackupscript.html#cfn-backupexternal-resourcetarget-postbackupscript-scriptpath
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ScriptPath { get; set; }
            /// <summary>
            /// ScriptParams
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-postbackupscript.html#cfn-backupexternal-resourcetarget-postbackupscript-scriptparams
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ScriptParams { get; set; }
            /// <summary>
            /// TimeoutInMinutes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-postbackupscript.html#cfn-backupexternal-resourcetarget-postbackupscript-timeoutinminutes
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
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-prebackupscript.html#cfn-backupexternal-resourcetarget-prebackupscript-scriptpath
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ScriptPath { get; set; }
            /// <summary>
            /// ScriptParams
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-prebackupscript.html#cfn-backupexternal-resourcetarget-prebackupscript-scriptparams
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ScriptParams { get; set; }
            /// <summary>
            /// ContinueBackupOnScriptFailure
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-prebackupscript.html#cfn-backupexternal-resourcetarget-prebackupscript-continuebackuponscriptfailure
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? ContinueBackupOnScriptFailure { get; set; }
            /// <summary>
            /// TimeoutInMinutes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-prebackupscript.html#cfn-backupexternal-resourcetarget-prebackupscript-timeoutinminutes
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? TimeoutInMinutes { get; set; }
        }

        public class ResourceTargetConfiguration : Humidifier.Base.BaseSubResource, IHaveBackupExternalResourceTargetTypesVmwareVmTargetConfigurationVmwareVm, IHaveBackupExternalResourceTargetTypesNasFilesystemTargetConfigurationNasFilesystem, IHaveBackupExternalResourceTargetTypesOracledbDatabaseTargetConfigurationOracledbDatabase, IHaveBackupExternalResourceTargetTypesServerFilesystemTargetConfigurationServerFilesystem, IHaveBackupExternalResourceTargetTypesMssqlDatabaseTargetConfigurationMssqlDatabase
        {
            /// <summary>
            /// VmwareVm
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-resourcetargetconfiguration.html#cfn-backupexternal-resourcetarget-resourcetargetconfiguration-vmwarevm
            /// Required: False
            /// UpdateType: Mutable
            /// Type: VmwareVmTargetConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceTargetTypes.VmwareVmTargetConfiguration, BaseFunction>? VmwareVm { get; set; }
            /// <summary>
            /// NasFilesystem
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-resourcetargetconfiguration.html#cfn-backupexternal-resourcetarget-resourcetargetconfiguration-nasfilesystem
            /// Required: False
            /// UpdateType: Mutable
            /// Type: NasFilesystemTargetConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceTargetTypes.NasFilesystemTargetConfiguration, BaseFunction>? NasFilesystem { get; set; }
            /// <summary>
            /// OracledbDatabase
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-resourcetargetconfiguration.html#cfn-backupexternal-resourcetarget-resourcetargetconfiguration-oracledbdatabase
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OracledbDatabaseTargetConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceTargetTypes.OracledbDatabaseTargetConfiguration, BaseFunction>? OracledbDatabase { get; set; }
            /// <summary>
            /// ServerFilesystem
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-resourcetargetconfiguration.html#cfn-backupexternal-resourcetarget-resourcetargetconfiguration-serverfilesystem
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ServerFilesystemTargetConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceTargetTypes.ServerFilesystemTargetConfiguration, BaseFunction>? ServerFilesystem { get; set; }
            /// <summary>
            /// MssqlDatabase
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-resourcetargetconfiguration.html#cfn-backupexternal-resourcetarget-resourcetargetconfiguration-mssqldatabase
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MssqlDatabaseTargetConfiguration
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceTargetTypes.MssqlDatabaseTargetConfiguration, BaseFunction>? MssqlDatabase { get; set; }
        }

        public class ServerFilesystemTargetConfiguration : Humidifier.Base.BaseSubResource, IHaveBackupConsistency, IHaveBackupExternalResourceTargetTypesPostBackupScriptPostBackupScript, IHaveBackupExternalResourceTargetTypesPreBackupScriptPreBackupScript
        {
            /// <summary>
            /// BackupConsistency
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-serverfilesystemtargetconfiguration.html#cfn-backupexternal-resourcetarget-serverfilesystemtargetconfiguration-backupconsistency
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BackupConsistency { get; set; }
            /// <summary>
            /// PostBackupScript
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-serverfilesystemtargetconfiguration.html#cfn-backupexternal-resourcetarget-serverfilesystemtargetconfiguration-postbackupscript
            /// Required: False
            /// UpdateType: Mutable
            /// Type: PostBackupScript
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceTargetTypes.PostBackupScript, BaseFunction>? PostBackupScript { get; set; }
            /// <summary>
            /// PreBackupScript
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-serverfilesystemtargetconfiguration.html#cfn-backupexternal-resourcetarget-serverfilesystemtargetconfiguration-prebackupscript
            /// Required: False
            /// UpdateType: Mutable
            /// Type: PreBackupScript
            /// </summary>
            public Union<Humidifier.BackupExternal.ResourceTargetTypes.PreBackupScript, BaseFunction>? PreBackupScript { get; set; }
        }

        public class VmwareVmTargetConfiguration : Humidifier.Base.BaseSubResource, IHaveBackupConsistency
        {
            /// <summary>
            /// BackupConsistency
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-backupexternal-resourcetarget-vmwarevmtargetconfiguration.html#cfn-backupexternal-resourcetarget-vmwarevmtargetconfiguration-backupconsistency
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BackupConsistency { get; set; }
        }
    }
}