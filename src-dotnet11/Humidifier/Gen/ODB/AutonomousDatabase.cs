namespace Humidifier.ODB
{
    using global::System.Collections.Generic;
    using AutonomousDatabaseTypes;

    public class AutonomousDatabase : Humidifier.Base.BaseResource, IHaveTags, IHaveDataStorageSizeInGBs_Integer, IHaveODBAutonomousDatabaseTypesLongTermBackupScheduleLongTermBackupSchedule, IHaveAdminPasswordSource, IHaveBackupRetentionPeriodInDays_Integer, IHaveDatabaseEdition, IHaveStringListOfAllowlistedIps, IHavePermissionLevel, IHaveIsBackupRetentionLocked_Boolean, IHaveStringListOfStandbyAllowlistedIps, IHaveSource, IHaveDataStorageSizeInTBs_Integer, IHaveLocalAdgAutoFailoverMaxDataLossLimit_Integer, IHaveResourcePoolLeaderId, IHaveListOfODBAutonomousDatabaseTypesDatabaseToolDbToolsDetails, IHaveDbVersion, IHaveODBAutonomousDatabaseTypesEncryptionKeyConfigurationEncryptionKeyConfiguration, IHaveIsMtlsConnectionRequired_Boolean, IHaveListOfODBAutonomousDatabaseTypesScheduledOperationDetailsScheduledOperations, IHaveDbWorkload, IHaveDisplayName, IHaveListOfODBAutonomousDatabaseTypesCustomerContactCustomerContactsToSendToOCI, IHaveDbName, IHavePrivateEndpointLabel, IHaveCharacterSet, IHaveEncryptionKeyProvider, IHaveNcharacterSet, IHaveLicenseModel, IHaveCpuCoreCount_Integer, IHaveByolComputeCountLimit_Double, IHaveStandbyAllowlistedIpsSource, IHaveODBAutonomousDatabaseTypesResourcePoolSummaryResourcePoolSummary, IHaveIsAutoScalingEnabled_Boolean, IHaveODBAutonomousDatabaseTypesAdminPasswordSourceConfigurationAdminPasswordSourceConfiguration, IHaveAutonomousMaintenanceScheduleType, IHaveOpenMode, IHaveComputeCount_Double, IHavePrivateEndpointIp, IHaveOdbNetworkId, IHaveODBAutonomousDatabaseTypesSourceConfigurationSourceConfiguration, IHaveIsLocalDataGuardEnabled_Boolean, IHaveIsAutoScalingForStorageEnabled_Boolean
    {
        public class Attributes
        {
            public static string IsRefreshableClone =  "IsRefreshableClone" ;
            public static string DatabaseType =  "DatabaseType" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string OdbNetworkArn =  "OdbNetworkArn" ;
            public static string ConnectionStringDetails =  "ConnectionStringDetails" ;
            public static string UsedDataStorageSizeInGBs =  "UsedDataStorageSizeInGBs" ;
            public static string InMemoryAreaInGBs =  "InMemoryAreaInGBs" ;
            public static string AutonomousDatabaseId =  "AutonomousDatabaseId" ;
            public static string PrivateEndpoint =  "PrivateEndpoint" ;
            public static string Status =  "Status" ;
            public static string UsedDataStorageSizeInTBs =  "UsedDataStorageSizeInTBs" ;
            public static string AvailabilityZoneId =  "AvailabilityZoneId" ;
            public static string AvailabilityZone =  "AvailabilityZone" ;
            public static string Ocid =  "Ocid" ;
            public static string OperationsInsightsStatus =  "OperationsInsightsStatus" ;
            public static string Role =  "Role" ;
            public static string StandbyDb =  "StandbyDb" ;
            public static string ComputeModel =  "ComputeModel" ;
            public static string FailedDataRecoveryInSeconds =  "FailedDataRecoveryInSeconds" ;
            public static string OciUrl =  "OciUrl" ;
            public static string RefreshableMode =  "RefreshableMode" ;
            public static string AllocatedStorageSizeInTBs =  "AllocatedStorageSizeInTBs" ;
            public static string TotalBackupStorageSizeInGBs =  "TotalBackupStorageSizeInGBs" ;
            public static string ActualUsedDataStorageSizeInTBs =  "ActualUsedDataStorageSizeInTBs" ;
            public static string OciResourceAnchorName =  "OciResourceAnchorName" ;
            public static string ServiceConsoleUrl =  "ServiceConsoleUrl" ;
            public static string DatabaseManagementStatus =  "DatabaseManagementStatus" ;
            public static string IsRemoteDataGuardEnabled =  "IsRemoteDataGuardEnabled" ;
            public static string StatusReason =  "StatusReason" ;
            public static string PercentProgress =  "PercentProgress" ;
            public static string NetServicesArchitecture =  "NetServicesArchitecture" ;
            public static string AutonomousDatabaseArn =  "AutonomousDatabaseArn" ;
            public static string MemoryPerOracleComputeUnitInGBs =  "MemoryPerOracleComputeUnitInGBs" ;
            public static string ApexDetails =  "ApexDetails" ;
            public static string DataSafeStatus =  "DataSafeStatus" ;
            public static string PeerDbIds =  "PeerDbIds" ;
            public static string RemoteDisasterRecoveryConfiguration =  "RemoteDisasterRecoveryConfiguration" ;
            public static string RefreshableStatus =  "RefreshableStatus" ;
            public static string ConnectionUrls =  "ConnectionUrls" ;
            public static string LocalDisasterRecoveryType =  "LocalDisasterRecoveryType" ;
        }

        public override string AWSTypeName { get => AWS.ODB.AutonomousDatabase; }
        /// <summary>
        /// DataStorageSizeInGBs
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-datastoragesizeingbs
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? DataStorageSizeInGBs { get; set; }
        /// <summary>
        /// LongTermBackupSchedule
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-longtermbackupschedule
        /// Required: False
        /// UpdateType: Mutable
        /// Type: LongTermBackupSchedule
        /// </summary>
        public Union<Humidifier.ODB.AutonomousDatabaseTypes.LongTermBackupSchedule, BaseFunction>? LongTermBackupSchedule { get; set; }
        /// <summary>
        /// AdminPasswordSource
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-adminpasswordsource
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? AdminPasswordSource { get; set; }
        /// <summary>
        /// BackupRetentionPeriodInDays
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-backupretentionperiodindays
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? BackupRetentionPeriodInDays { get; set; }
        /// <summary>
        /// DatabaseEdition
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-databaseedition
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? DatabaseEdition { get; set; }
        /// <summary>
        /// AllowlistedIps
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-allowlistedips
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? AllowlistedIps { get; set; }
        /// <summary>
        /// PermissionLevel
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-permissionlevel
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? PermissionLevel { get; set; }
        /// <summary>
        /// IsBackupRetentionLocked
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-isbackupretentionlocked
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public Union<bool, BaseFunction>? IsBackupRetentionLocked { get; set; }
        /// <summary>
        /// StandbyAllowlistedIps
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-standbyallowlistedips
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? StandbyAllowlistedIps { get; set; }
        /// <summary>
        /// Source
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-source
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Source { get; set; }
        /// <summary>
        /// DataStorageSizeInTBs
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-datastoragesizeintbs
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? DataStorageSizeInTBs { get; set; }
        /// <summary>
        /// LocalAdgAutoFailoverMaxDataLossLimit
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-localadgautofailovermaxdatalosslimit
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? LocalAdgAutoFailoverMaxDataLossLimit { get; set; }
        /// <summary>
        /// ResourcePoolLeaderId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-resourcepoolleaderid
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? ResourcePoolLeaderId { get; set; }
        /// <summary>
        /// DbToolsDetails
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-dbtoolsdetails
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: DatabaseTool
        /// </summary>
        public Union<IReadOnlyList<Humidifier.ODB.AutonomousDatabaseTypes.DatabaseTool>, IReadOnlyList<Union<Humidifier.ODB.AutonomousDatabaseTypes.DatabaseTool, BaseFunction>>, BaseFunction>? DbToolsDetails { get; set; }
        /// <summary>
        /// DbVersion
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-dbversion
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? DbVersion { get; set; }
        /// <summary>
        /// EncryptionKeyConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-encryptionkeyconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: EncryptionKeyConfiguration
        /// </summary>
        public Union<Humidifier.ODB.AutonomousDatabaseTypes.EncryptionKeyConfiguration, BaseFunction>? EncryptionKeyConfiguration { get; set; }
        /// <summary>
        /// IsMtlsConnectionRequired
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-ismtlsconnectionrequired
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public Union<bool, BaseFunction>? IsMtlsConnectionRequired { get; set; }
        /// <summary>
        /// ScheduledOperations
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-scheduledoperations
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: ScheduledOperationDetails
        /// </summary>
        public Union<IReadOnlyList<Humidifier.ODB.AutonomousDatabaseTypes.ScheduledOperationDetails>, IReadOnlyList<Union<Humidifier.ODB.AutonomousDatabaseTypes.ScheduledOperationDetails, BaseFunction>>, BaseFunction>? ScheduledOperations { get; set; }
        /// <summary>
        /// DbWorkload
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-dbworkload
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? DbWorkload { get; set; }
        /// <summary>
        /// DisplayName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-displayname
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? DisplayName { get; set; }
        /// <summary>
        /// CustomerContactsToSendToOCI
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-customercontactstosendtooci
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: CustomerContact
        /// </summary>
        public Union<IReadOnlyList<Humidifier.ODB.AutonomousDatabaseTypes.CustomerContact>, IReadOnlyList<Union<Humidifier.ODB.AutonomousDatabaseTypes.CustomerContact, BaseFunction>>, BaseFunction>? CustomerContactsToSendToOCI { get; set; }
        /// <summary>
        /// DbName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-dbname
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? DbName { get; set; }
        /// <summary>
        /// PrivateEndpointLabel
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-privateendpointlabel
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? PrivateEndpointLabel { get; set; }
        /// <summary>
        /// CharacterSet
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-characterset
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? CharacterSet { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        /// <summary>
        /// EncryptionKeyProvider
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-encryptionkeyprovider
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? EncryptionKeyProvider { get; set; }
        /// <summary>
        /// NcharacterSet
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-ncharacterset
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? NcharacterSet { get; set; }
        /// <summary>
        /// LicenseModel
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-licensemodel
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? LicenseModel { get; set; }
        /// <summary>
        /// CpuCoreCount
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-cpucorecount
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? CpuCoreCount { get; set; }
        /// <summary>
        /// ByolComputeCountLimit
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-byolcomputecountlimit
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Double
        /// </summary>
        public Union<double, BaseFunction>? ByolComputeCountLimit { get; set; }
        /// <summary>
        /// StandbyAllowlistedIpsSource
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-standbyallowlistedipssource
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? StandbyAllowlistedIpsSource { get; set; }
        /// <summary>
        /// ResourcePoolSummary
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-resourcepoolsummary
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ResourcePoolSummary
        /// </summary>
        public Union<Humidifier.ODB.AutonomousDatabaseTypes.ResourcePoolSummary, BaseFunction>? ResourcePoolSummary { get; set; }
        /// <summary>
        /// IsAutoScalingEnabled
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-isautoscalingenabled
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public Union<bool, BaseFunction>? IsAutoScalingEnabled { get; set; }
        /// <summary>
        /// AdminPasswordSourceConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-adminpasswordsourceconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: AdminPasswordSourceConfiguration
        /// </summary>
        public Union<Humidifier.ODB.AutonomousDatabaseTypes.AdminPasswordSourceConfiguration, BaseFunction>? AdminPasswordSourceConfiguration { get; set; }
        /// <summary>
        /// AutonomousMaintenanceScheduleType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-autonomousmaintenancescheduletype
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? AutonomousMaintenanceScheduleType { get; set; }
        /// <summary>
        /// OpenMode
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-openmode
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? OpenMode { get; set; }
        /// <summary>
        /// ComputeCount
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-computecount
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Double
        /// </summary>
        public Union<double, BaseFunction>? ComputeCount { get; set; }
        /// <summary>
        /// PrivateEndpointIp
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-privateendpointip
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? PrivateEndpointIp { get; set; }
        /// <summary>
        /// OdbNetworkId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-odbnetworkid
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? OdbNetworkId { get; set; }
        /// <summary>
        /// SourceConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-sourceconfiguration
        /// Required: False
        /// UpdateType: Immutable
        /// Type: SourceConfiguration
        /// </summary>
        public Union<Humidifier.ODB.AutonomousDatabaseTypes.SourceConfiguration, BaseFunction>? SourceConfiguration { get; set; }
        /// <summary>
        /// IsLocalDataGuardEnabled
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-islocaldataguardenabled
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public Union<bool, BaseFunction>? IsLocalDataGuardEnabled { get; set; }
        /// <summary>
        /// IsAutoScalingForStorageEnabled
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabase.html#cfn-odb-autonomousdatabase-isautoscalingforstorageenabled
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public Union<bool, BaseFunction>? IsAutoScalingForStorageEnabled { get; set; }
    }

    namespace AutonomousDatabaseTypes
    {
        public class AdminPasswordSourceConfiguration : Humidifier.Base.BaseSubResource, IHaveSecretArn, IHaveExternalIdType, IHaveIamRoleArn
        {
            /// <summary>
            /// SecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-adminpasswordsourceconfiguration.html#cfn-odb-autonomousdatabase-adminpasswordsourceconfiguration-secretarn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SecretArn { get; set; }
            /// <summary>
            /// ExternalIdType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-adminpasswordsourceconfiguration.html#cfn-odb-autonomousdatabase-adminpasswordsourceconfiguration-externalidtype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ExternalIdType { get; set; }
            /// <summary>
            /// IamRoleArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-adminpasswordsourceconfiguration.html#cfn-odb-autonomousdatabase-adminpasswordsourceconfiguration-iamrolearn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? IamRoleArn { get; set; }
        }

        public class AutonomousDatabaseApex : Humidifier.Base.BaseSubResource, IHaveOrdsVersion, IHaveApexVersion
        {
            /// <summary>
            /// OrdsVersion
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseapex.html#cfn-odb-autonomousdatabase-autonomousdatabaseapex-ordsversion
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? OrdsVersion { get; set; }
            /// <summary>
            /// ApexVersion
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseapex.html#cfn-odb-autonomousdatabase-autonomousdatabaseapex-apexversion
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApexVersion { get; set; }
        }

        public class AutonomousDatabaseConnectionStrings : Humidifier.Base.BaseSubResource, IHaveHigh, IHaveLow, IHaveMedium, IHaveDedicated
        {
            /// <summary>
            /// High
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseconnectionstrings.html#cfn-odb-autonomousdatabase-autonomousdatabaseconnectionstrings-high
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? High { get; set; }
            /// <summary>
            /// Low
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseconnectionstrings.html#cfn-odb-autonomousdatabase-autonomousdatabaseconnectionstrings-low
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Low { get; set; }
            /// <summary>
            /// Medium
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseconnectionstrings.html#cfn-odb-autonomousdatabase-autonomousdatabaseconnectionstrings-medium
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Medium { get; set; }
            /// <summary>
            /// Dedicated
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseconnectionstrings.html#cfn-odb-autonomousdatabase-autonomousdatabaseconnectionstrings-dedicated
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Dedicated { get; set; }
        }

        public class AutonomousDatabaseConnectionUrls : Humidifier.Base.BaseSubResource, IHaveMongoDbUrl, IHaveMachineLearningNotebookUrl, IHaveOrdsUrl, IHaveApexUrl, IHaveGraphStudioUrl, IHaveSqlDevWebUrl
        {
            /// <summary>
            /// MongoDbUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseconnectionurls.html#cfn-odb-autonomousdatabase-autonomousdatabaseconnectionurls-mongodburl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MongoDbUrl { get; set; }
            /// <summary>
            /// MachineLearningNotebookUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseconnectionurls.html#cfn-odb-autonomousdatabase-autonomousdatabaseconnectionurls-machinelearningnotebookurl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MachineLearningNotebookUrl { get; set; }
            /// <summary>
            /// OrdsUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseconnectionurls.html#cfn-odb-autonomousdatabase-autonomousdatabaseconnectionurls-ordsurl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? OrdsUrl { get; set; }
            /// <summary>
            /// ApexUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseconnectionurls.html#cfn-odb-autonomousdatabase-autonomousdatabaseconnectionurls-apexurl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApexUrl { get; set; }
            /// <summary>
            /// GraphStudioUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseconnectionurls.html#cfn-odb-autonomousdatabase-autonomousdatabaseconnectionurls-graphstudiourl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? GraphStudioUrl { get; set; }
            /// <summary>
            /// SqlDevWebUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-autonomousdatabaseconnectionurls.html#cfn-odb-autonomousdatabase-autonomousdatabaseconnectionurls-sqldevweburl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SqlDevWebUrl { get; set; }
        }

        public class AwsEncryptionKeyConfiguration : Humidifier.Base.BaseSubResource, IHaveKmsKeyId, IHaveExternalIdType, IHaveIamRoleArn
        {
            /// <summary>
            /// KmsKeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-awsencryptionkeyconfiguration.html#cfn-odb-autonomousdatabase-awsencryptionkeyconfiguration-kmskeyid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? KmsKeyId { get; set; }
            /// <summary>
            /// ExternalIdType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-awsencryptionkeyconfiguration.html#cfn-odb-autonomousdatabase-awsencryptionkeyconfiguration-externalidtype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ExternalIdType { get; set; }
            /// <summary>
            /// IamRoleArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-awsencryptionkeyconfiguration.html#cfn-odb-autonomousdatabase-awsencryptionkeyconfiguration-iamrolearn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? IamRoleArn { get; set; }
        }

        public class CloneToRefreshableConfiguration : Humidifier.Base.BaseSubResource, IHaveSourceAutonomousDatabaseId, IHaveTimeOfAutoRefreshStart, IHaveRefreshableMode, IHaveAutoRefreshFrequencyInSeconds_Integer, IHaveOpenMode, IHaveAutoRefreshPointLagInSeconds_Integer, IHaveCloneType
        {
            /// <summary>
            /// SourceAutonomousDatabaseId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-clonetorefreshableconfiguration.html#cfn-odb-autonomousdatabase-clonetorefreshableconfiguration-sourceautonomousdatabaseid
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourceAutonomousDatabaseId { get; set; }
            /// <summary>
            /// TimeOfAutoRefreshStart
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-clonetorefreshableconfiguration.html#cfn-odb-autonomousdatabase-clonetorefreshableconfiguration-timeofautorefreshstart
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TimeOfAutoRefreshStart { get; set; }
            /// <summary>
            /// RefreshableMode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-clonetorefreshableconfiguration.html#cfn-odb-autonomousdatabase-clonetorefreshableconfiguration-refreshablemode
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RefreshableMode { get; set; }
            /// <summary>
            /// AutoRefreshFrequencyInSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-clonetorefreshableconfiguration.html#cfn-odb-autonomousdatabase-clonetorefreshableconfiguration-autorefreshfrequencyinseconds
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? AutoRefreshFrequencyInSeconds { get; set; }
            /// <summary>
            /// OpenMode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-clonetorefreshableconfiguration.html#cfn-odb-autonomousdatabase-clonetorefreshableconfiguration-openmode
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? OpenMode { get; set; }
            /// <summary>
            /// AutoRefreshPointLagInSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-clonetorefreshableconfiguration.html#cfn-odb-autonomousdatabase-clonetorefreshableconfiguration-autorefreshpointlaginseconds
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? AutoRefreshPointLagInSeconds { get; set; }
            /// <summary>
            /// CloneType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-clonetorefreshableconfiguration.html#cfn-odb-autonomousdatabase-clonetorefreshableconfiguration-clonetype
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CloneType { get; set; }
        }

        public class CrossRegionDataGuardConfiguration : Humidifier.Base.BaseSubResource, IHaveSourceAutonomousDatabaseArn
        {
            /// <summary>
            /// SourceAutonomousDatabaseArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-crossregiondataguardconfiguration.html#cfn-odb-autonomousdatabase-crossregiondataguardconfiguration-sourceautonomousdatabasearn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourceAutonomousDatabaseArn { get; set; }
        }

        public class CrossRegionDisasterRecoveryConfiguration : Humidifier.Base.BaseSubResource, IHaveRemoteDisasterRecoveryType, IHaveIsReplicateAutomaticBackups_Boolean, IHaveSourceAutonomousDatabaseArn
        {
            /// <summary>
            /// RemoteDisasterRecoveryType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-crossregiondisasterrecoveryconfiguration.html#cfn-odb-autonomousdatabase-crossregiondisasterrecoveryconfiguration-remotedisasterrecoverytype
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RemoteDisasterRecoveryType { get; set; }
            /// <summary>
            /// IsReplicateAutomaticBackups
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-crossregiondisasterrecoveryconfiguration.html#cfn-odb-autonomousdatabase-crossregiondisasterrecoveryconfiguration-isreplicateautomaticbackups
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? IsReplicateAutomaticBackups { get; set; }
            /// <summary>
            /// SourceAutonomousDatabaseArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-crossregiondisasterrecoveryconfiguration.html#cfn-odb-autonomousdatabase-crossregiondisasterrecoveryconfiguration-sourceautonomousdatabasearn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourceAutonomousDatabaseArn { get; set; }
        }

        public class CustomerContact : Humidifier.Base.BaseSubResource, IHaveEmail
        {
            /// <summary>
            /// Email
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-customercontact.html#cfn-odb-autonomousdatabase-customercontact-email
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Email { get; set; }
        }

        public class DatabaseCloneConfiguration : Humidifier.Base.BaseSubResource, IHaveSourceAutonomousDatabaseId, IHaveCloneType
        {
            /// <summary>
            /// SourceAutonomousDatabaseId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-databasecloneconfiguration.html#cfn-odb-autonomousdatabase-databasecloneconfiguration-sourceautonomousdatabaseid
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourceAutonomousDatabaseId { get; set; }
            /// <summary>
            /// CloneType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-databasecloneconfiguration.html#cfn-odb-autonomousdatabase-databasecloneconfiguration-clonetype
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CloneType { get; set; }
        }

        public class DatabaseStandbySummary : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveStatusReason, IHaveLagTimeInSeconds_Integer
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-databasestandbysummary.html#cfn-odb-autonomousdatabase-databasestandbysummary-status
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Status { get; set; }
            /// <summary>
            /// StatusReason
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-databasestandbysummary.html#cfn-odb-autonomousdatabase-databasestandbysummary-statusreason
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? StatusReason { get; set; }
            /// <summary>
            /// LagTimeInSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-databasestandbysummary.html#cfn-odb-autonomousdatabase-databasestandbysummary-lagtimeinseconds
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? LagTimeInSeconds { get; set; }
        }

        public class DatabaseTool : Humidifier.Base.BaseSubResource, IHaveMaxIdleTimeInMinutes_Integer, IHaveIsEnabled_Boolean, IHaveName, IHaveComputeCount_Double
        {
            /// <summary>
            /// MaxIdleTimeInMinutes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-databasetool.html#cfn-odb-autonomousdatabase-databasetool-maxidletimeinminutes
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? MaxIdleTimeInMinutes { get; set; }
            /// <summary>
            /// IsEnabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-databasetool.html#cfn-odb-autonomousdatabase-databasetool-isenabled
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? IsEnabled { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-databasetool.html#cfn-odb-autonomousdatabase-databasetool-name
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Name { get; set; }
            /// <summary>
            /// ComputeCount
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-databasetool.html#cfn-odb-autonomousdatabase-databasetool-computecount
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Double
            /// </summary>
            public Union<double, BaseFunction>? ComputeCount { get; set; }
        }

        public class DisasterRecoveryConfiguration : Humidifier.Base.BaseSubResource, IHaveIsSnapshotStandby_Boolean, IHaveIsReplicateAutomaticBackups_Boolean, IHaveDisasterRecoveryType
        {
            /// <summary>
            /// IsSnapshotStandby
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-disasterrecoveryconfiguration.html#cfn-odb-autonomousdatabase-disasterrecoveryconfiguration-issnapshotstandby
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? IsSnapshotStandby { get; set; }
            /// <summary>
            /// IsReplicateAutomaticBackups
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-disasterrecoveryconfiguration.html#cfn-odb-autonomousdatabase-disasterrecoveryconfiguration-isreplicateautomaticbackups
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? IsReplicateAutomaticBackups { get; set; }
            /// <summary>
            /// DisasterRecoveryType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-disasterrecoveryconfiguration.html#cfn-odb-autonomousdatabase-disasterrecoveryconfiguration-disasterrecoverytype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DisasterRecoveryType { get; set; }
        }

        public class EncryptionKeyConfiguration : Humidifier.Base.BaseSubResource, IHaveODBAutonomousDatabaseTypesAwsEncryptionKeyConfigurationAwsEncryptionKey
        {
            /// <summary>
            /// AwsEncryptionKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-encryptionkeyconfiguration.html#cfn-odb-autonomousdatabase-encryptionkeyconfiguration-awsencryptionkey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AwsEncryptionKeyConfiguration
            /// </summary>
            public Union<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration, BaseFunction>? AwsEncryptionKey { get; set; }
        }

        public class LongTermBackupSchedule : Humidifier.Base.BaseSubResource, IHaveRepeatCadence, IHaveRetentionPeriodInDays_Integer, IHaveIsDisabled_Boolean, IHaveTimeOfBackup
        {
            /// <summary>
            /// RepeatCadence
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-longtermbackupschedule.html#cfn-odb-autonomousdatabase-longtermbackupschedule-repeatcadence
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RepeatCadence { get; set; }
            /// <summary>
            /// RetentionPeriodInDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-longtermbackupschedule.html#cfn-odb-autonomousdatabase-longtermbackupschedule-retentionperiodindays
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? RetentionPeriodInDays { get; set; }
            /// <summary>
            /// IsDisabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-longtermbackupschedule.html#cfn-odb-autonomousdatabase-longtermbackupschedule-isdisabled
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? IsDisabled { get; set; }
            /// <summary>
            /// TimeOfBackup
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-longtermbackupschedule.html#cfn-odb-autonomousdatabase-longtermbackupschedule-timeofbackup
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TimeOfBackup { get; set; }
        }

        public class PointInTimeRestoreConfiguration : Humidifier.Base.BaseSubResource, IHaveUseLatestAvailableBackupTimestamp_Boolean, IHaveSourceAutonomousDatabaseId, IHaveTimestamp, IHaveIntegerListOfCloneTableSpaceList, IHaveCloneType
        {
            /// <summary>
            /// UseLatestAvailableBackupTimestamp
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-pointintimerestoreconfiguration.html#cfn-odb-autonomousdatabase-pointintimerestoreconfiguration-uselatestavailablebackuptimestamp
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? UseLatestAvailableBackupTimestamp { get; set; }
            /// <summary>
            /// SourceAutonomousDatabaseId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-pointintimerestoreconfiguration.html#cfn-odb-autonomousdatabase-pointintimerestoreconfiguration-sourceautonomousdatabaseid
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourceAutonomousDatabaseId { get; set; }
            /// <summary>
            /// Timestamp
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-pointintimerestoreconfiguration.html#cfn-odb-autonomousdatabase-pointintimerestoreconfiguration-timestamp
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Timestamp { get; set; }
            /// <summary>
            /// CloneTableSpaceList
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-pointintimerestoreconfiguration.html#cfn-odb-autonomousdatabase-pointintimerestoreconfiguration-clonetablespacelist
            /// Required: False
            /// UpdateType: Immutable
            /// Type: List
            /// PrimitiveItemType: Integer
            /// </summary>
            public Union<IReadOnlyList<int>, IReadOnlyList<Union<int, BaseFunction>>, BaseFunction>? CloneTableSpaceList { get; set; }
            /// <summary>
            /// CloneType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-pointintimerestoreconfiguration.html#cfn-odb-autonomousdatabase-pointintimerestoreconfiguration-clonetype
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CloneType { get; set; }
        }

        public class ResourcePoolSummary : Humidifier.Base.BaseSubResource, IHaveIsDisabled_Boolean, IHavePoolSize_Integer
        {
            /// <summary>
            /// IsDisabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-resourcepoolsummary.html#cfn-odb-autonomousdatabase-resourcepoolsummary-isdisabled
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? IsDisabled { get; set; }
            /// <summary>
            /// PoolSize
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-resourcepoolsummary.html#cfn-odb-autonomousdatabase-resourcepoolsummary-poolsize
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? PoolSize { get; set; }
        }

        public class RestoreFromBackupConfiguration : Humidifier.Base.BaseSubResource, IHaveAutonomousDatabaseBackupId, IHaveIntegerListOfCloneTableSpaceList, IHaveCloneType
        {
            /// <summary>
            /// AutonomousDatabaseBackupId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-restorefrombackupconfiguration.html#cfn-odb-autonomousdatabase-restorefrombackupconfiguration-autonomousdatabasebackupid
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AutonomousDatabaseBackupId { get; set; }
            /// <summary>
            /// CloneTableSpaceList
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-restorefrombackupconfiguration.html#cfn-odb-autonomousdatabase-restorefrombackupconfiguration-clonetablespacelist
            /// Required: False
            /// UpdateType: Immutable
            /// Type: List
            /// PrimitiveItemType: Integer
            /// </summary>
            public Union<IReadOnlyList<int>, IReadOnlyList<Union<int, BaseFunction>>, BaseFunction>? CloneTableSpaceList { get; set; }
            /// <summary>
            /// CloneType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-restorefrombackupconfiguration.html#cfn-odb-autonomousdatabase-restorefrombackupconfiguration-clonetype
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CloneType { get; set; }
        }

        public class ScheduledOperationDetails : Humidifier.Base.BaseSubResource, IHaveDayOfWeek, IHaveScheduledStopTime, IHaveScheduledStartTime
        {
            /// <summary>
            /// DayOfWeek
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-scheduledoperationdetails.html#cfn-odb-autonomousdatabase-scheduledoperationdetails-dayofweek
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DayOfWeek { get; set; }
            /// <summary>
            /// ScheduledStopTime
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-scheduledoperationdetails.html#cfn-odb-autonomousdatabase-scheduledoperationdetails-scheduledstoptime
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ScheduledStopTime { get; set; }
            /// <summary>
            /// ScheduledStartTime
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-scheduledoperationdetails.html#cfn-odb-autonomousdatabase-scheduledoperationdetails-scheduledstarttime
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ScheduledStartTime { get; set; }
        }

        public class SourceConfiguration : Humidifier.Base.BaseSubResource, IHaveODBAutonomousDatabaseTypesRestoreFromBackupConfigurationRestoreFromBackup, IHaveODBAutonomousDatabaseTypesCrossRegionDataGuardConfigurationCrossRegionDataGuard, IHaveODBAutonomousDatabaseTypesCrossRegionDisasterRecoveryConfigurationCrossRegionDisasterRecovery, IHaveODBAutonomousDatabaseTypesDatabaseCloneConfigurationDatabaseClone, IHaveODBAutonomousDatabaseTypesPointInTimeRestoreConfigurationPointInTimeRestore, IHaveODBAutonomousDatabaseTypesCloneToRefreshableConfigurationCloneToRefreshable
        {
            /// <summary>
            /// RestoreFromBackup
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-sourceconfiguration.html#cfn-odb-autonomousdatabase-sourceconfiguration-restorefrombackup
            /// Required: False
            /// UpdateType: Immutable
            /// Type: RestoreFromBackupConfiguration
            /// </summary>
            public Union<Humidifier.ODB.AutonomousDatabaseTypes.RestoreFromBackupConfiguration, BaseFunction>? RestoreFromBackup { get; set; }
            /// <summary>
            /// CrossRegionDataGuard
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-sourceconfiguration.html#cfn-odb-autonomousdatabase-sourceconfiguration-crossregiondataguard
            /// Required: False
            /// UpdateType: Immutable
            /// Type: CrossRegionDataGuardConfiguration
            /// </summary>
            public Union<Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDataGuardConfiguration, BaseFunction>? CrossRegionDataGuard { get; set; }
            /// <summary>
            /// CrossRegionDisasterRecovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-sourceconfiguration.html#cfn-odb-autonomousdatabase-sourceconfiguration-crossregiondisasterrecovery
            /// Required: False
            /// UpdateType: Immutable
            /// Type: CrossRegionDisasterRecoveryConfiguration
            /// </summary>
            public Union<Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDisasterRecoveryConfiguration, BaseFunction>? CrossRegionDisasterRecovery { get; set; }
            /// <summary>
            /// DatabaseClone
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-sourceconfiguration.html#cfn-odb-autonomousdatabase-sourceconfiguration-databaseclone
            /// Required: False
            /// UpdateType: Immutable
            /// Type: DatabaseCloneConfiguration
            /// </summary>
            public Union<Humidifier.ODB.AutonomousDatabaseTypes.DatabaseCloneConfiguration, BaseFunction>? DatabaseClone { get; set; }
            /// <summary>
            /// PointInTimeRestore
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-sourceconfiguration.html#cfn-odb-autonomousdatabase-sourceconfiguration-pointintimerestore
            /// Required: False
            /// UpdateType: Immutable
            /// Type: PointInTimeRestoreConfiguration
            /// </summary>
            public Union<Humidifier.ODB.AutonomousDatabaseTypes.PointInTimeRestoreConfiguration, BaseFunction>? PointInTimeRestore { get; set; }
            /// <summary>
            /// CloneToRefreshable
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-odb-autonomousdatabase-sourceconfiguration.html#cfn-odb-autonomousdatabase-sourceconfiguration-clonetorefreshable
            /// Required: False
            /// UpdateType: Immutable
            /// Type: CloneToRefreshableConfiguration
            /// </summary>
            public Union<Humidifier.ODB.AutonomousDatabaseTypes.CloneToRefreshableConfiguration, BaseFunction>? CloneToRefreshable { get; set; }
        }
    }
}