namespace Humidifier.S3Tables
{
    using global::System.Collections.Generic;
    using StorageLensTypes;

    public class StorageLens : Humidifier.Base.BaseResource, IHaveTags, IHaveS3TablesStorageLensTypesStorageLensScopeExclude, IHaveIsEnabled_Boolean, IHaveStorageLensConfigurationId, IHaveS3TablesStorageLensTypesStorageLensScopeInclude, IHaveS3TablesStorageLensTypesAwsOrgAwsOrg, IHaveStringListOfAdvancedMetricsCategories, IHaveS3TablesStorageLensTypesDataExportDataExport
    {
        public class Attributes
        {
            public static string StorageLensArn =  "StorageLensArn" ;
        }

        public override string AWSTypeName { get => AWS.S3Tables.StorageLens; }
        /// <summary>
        /// Exclude
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3tables-storagelens.html#cfn-s3tables-storagelens-exclude
        /// Required: False
        /// UpdateType: Mutable
        /// Type: StorageLensScope
        /// </summary>
        public Union<Humidifier.S3Tables.StorageLensTypes.StorageLensScope, BaseFunction>? Exclude { get; set; }

        /// <summary>
        /// IsEnabled
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3tables-storagelens.html#cfn-s3tables-storagelens-isenabled
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        [Required]
        public Union<bool, BaseFunction>? IsEnabled { get; set; }

        /// <summary>
        /// StorageLensConfigurationId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3tables-storagelens.html#cfn-s3tables-storagelens-storagelensconfigurationid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? StorageLensConfigurationId { get; set; }
        /// <summary>
        /// Include
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3tables-storagelens.html#cfn-s3tables-storagelens-include
        /// Required: False
        /// UpdateType: Mutable
        /// Type: StorageLensScope
        /// </summary>
        public Union<Humidifier.S3Tables.StorageLensTypes.StorageLensScope, BaseFunction>? Include { get; set; }
        /// <summary>
        /// AwsOrg
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3tables-storagelens.html#cfn-s3tables-storagelens-awsorg
        /// Required: False
        /// UpdateType: Mutable
        /// Type: AwsOrg
        /// </summary>
        public Union<Humidifier.S3Tables.StorageLensTypes.AwsOrg, BaseFunction>? AwsOrg { get; set; }

        /// <summary>
        /// AdvancedMetricsCategories
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3tables-storagelens.html#cfn-s3tables-storagelens-advancedmetricscategories
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? AdvancedMetricsCategories { get; set; }
        /// <summary>
        /// DataExport
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3tables-storagelens.html#cfn-s3tables-storagelens-dataexport
        /// Required: False
        /// UpdateType: Mutable
        /// Type: DataExport
        /// </summary>
        public Union<Humidifier.S3Tables.StorageLensTypes.DataExport, BaseFunction>? DataExport { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3tables-storagelens.html#cfn-s3tables-storagelens-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace StorageLensTypes
    {
        public class AwsOrg : Humidifier.Base.BaseSubResource, IHaveArn
        {
            /// <summary>
            /// Arn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-awsorg.html#cfn-s3tables-storagelens-awsorg-arn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Arn { get; set; }
        }

        public class CloudWatchMetrics : Humidifier.Base.BaseSubResource, IHaveIsEnabled_Boolean
        {
            /// <summary>
            /// IsEnabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-cloudwatchmetrics.html#cfn-s3tables-storagelens-cloudwatchmetrics-isenabled
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? IsEnabled { get; set; }
        }

        public class DataExport : Humidifier.Base.BaseSubResource, IHaveS3TablesStorageLensTypesStorageLensTableDestinationStorageLensTableDestination, IHaveS3TablesStorageLensTypesS3BucketDestinationS3BucketDestination, IHaveS3TablesStorageLensTypesCloudWatchMetricsCloudWatchMetrics
        {
            /// <summary>
            /// StorageLensTableDestination
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-dataexport.html#cfn-s3tables-storagelens-dataexport-storagelenstabledestination
            /// Required: False
            /// UpdateType: Mutable
            /// Type: StorageLensTableDestination
            /// </summary>
            public Union<Humidifier.S3Tables.StorageLensTypes.StorageLensTableDestination, BaseFunction>? StorageLensTableDestination { get; set; }
            /// <summary>
            /// S3BucketDestination
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-dataexport.html#cfn-s3tables-storagelens-dataexport-s3bucketdestination
            /// Required: False
            /// UpdateType: Mutable
            /// Type: S3BucketDestination
            /// </summary>
            public Union<Humidifier.S3Tables.StorageLensTypes.S3BucketDestination, BaseFunction>? S3BucketDestination { get; set; }
            /// <summary>
            /// CloudWatchMetrics
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-dataexport.html#cfn-s3tables-storagelens-dataexport-cloudwatchmetrics
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CloudWatchMetrics
            /// </summary>
            public Union<Humidifier.S3Tables.StorageLensTypes.CloudWatchMetrics, BaseFunction>? CloudWatchMetrics { get; set; }
        }

        public class EncryptionConfiguration : Humidifier.Base.BaseSubResource, IHaveKMSKeyArn, IHaveSSEAlgorithm
        {
            /// <summary>
            /// KMSKeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-encryptionconfiguration.html#cfn-s3tables-storagelens-encryptionconfiguration-kmskeyarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? KMSKeyArn { get; set; }
            /// <summary>
            /// SSEAlgorithm
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-encryptionconfiguration.html#cfn-s3tables-storagelens-encryptionconfiguration-ssealgorithm
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SSEAlgorithm { get; set; }
        }

        public class S3BucketDestination : Humidifier.Base.BaseSubResource, IHaveOutputSchemaVersion, IHaveFormat, IHaveAccountId, IHavePrefix, IHaveS3TablesStorageLensTypesEncryptionConfigurationEncryption, IHaveArn
        {
            /// <summary>
            /// OutputSchemaVersion
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-s3bucketdestination.html#cfn-s3tables-storagelens-s3bucketdestination-outputschemaversion
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? OutputSchemaVersion { get; set; }
            /// <summary>
            /// Format
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-s3bucketdestination.html#cfn-s3tables-storagelens-s3bucketdestination-format
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Format { get; set; }
            /// <summary>
            /// AccountId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-s3bucketdestination.html#cfn-s3tables-storagelens-s3bucketdestination-accountid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AccountId { get; set; }
            /// <summary>
            /// Prefix
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-s3bucketdestination.html#cfn-s3tables-storagelens-s3bucketdestination-prefix
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Prefix { get; set; }
            /// <summary>
            /// Encryption
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-s3bucketdestination.html#cfn-s3tables-storagelens-s3bucketdestination-encryption
            /// Required: False
            /// UpdateType: Mutable
            /// Type: EncryptionConfiguration
            /// </summary>
            public Union<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration, BaseFunction>? Encryption { get; set; }
            /// <summary>
            /// Arn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-s3bucketdestination.html#cfn-s3tables-storagelens-s3bucketdestination-arn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Arn { get; set; }
        }

        public class StorageLensScope : Humidifier.Base.BaseSubResource, IHaveStringListOfRegions, IHaveStringListOfTableBuckets
        {
            /// <summary>
            /// Regions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-storagelensscope.html#cfn-s3tables-storagelens-storagelensscope-regions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Regions { get; set; }
            /// <summary>
            /// TableBuckets
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-storagelensscope.html#cfn-s3tables-storagelens-storagelensscope-tablebuckets
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? TableBuckets { get; set; }
        }

        public class StorageLensTableDestination : Humidifier.Base.BaseSubResource, IHaveIsEnabled_Boolean, IHaveS3TablesStorageLensTypesEncryptionConfigurationEncryption
        {
            /// <summary>
            /// IsEnabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-storagelenstabledestination.html#cfn-s3tables-storagelens-storagelenstabledestination-isenabled
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? IsEnabled { get; set; }
            /// <summary>
            /// Encryption
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3tables-storagelens-storagelenstabledestination.html#cfn-s3tables-storagelens-storagelenstabledestination-encryption
            /// Required: False
            /// UpdateType: Mutable
            /// Type: EncryptionConfiguration
            /// </summary>
            public Union<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration, BaseFunction>? Encryption { get; set; }
        }
    }
}