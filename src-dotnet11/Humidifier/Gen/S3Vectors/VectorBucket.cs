namespace Humidifier.S3Vectors
{
    using global::System.Collections.Generic;
    using VectorBucketTypes;

    public class VectorBucket : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveVectorBucketName, IHaveS3VectorsVectorBucketTypesEncryptionConfigurationEncryptionConfiguration, IHaveS3VectorsVectorBucketTypesLoggingConfigurationLoggingConfiguration
    {
        public class Attributes
        {
            public static string VectorBucketArn =  "VectorBucketArn" ;
            public static string CreationTime =  "CreationTime" ;
        }

        public override string AWSTypeName { get => AWS.S3Vectors.VectorBucket; }
        public Union<string, BaseFunction>? VectorBucketName { get => GivenName; set => GivenName = value; }
        /// <summary>
        /// EncryptionConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3vectors-vectorbucket.html#cfn-s3vectors-vectorbucket-encryptionconfiguration
        /// Required: False
        /// UpdateType: Immutable
        /// Type: EncryptionConfiguration
        /// </summary>
        public Union<Humidifier.S3Vectors.VectorBucketTypes.EncryptionConfiguration, BaseFunction>? EncryptionConfiguration { get; set; }
        /// <summary>
        /// LoggingConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3vectors-vectorbucket.html#cfn-s3vectors-vectorbucket-loggingconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: LoggingConfiguration
        /// </summary>
        public Union<Humidifier.S3Vectors.VectorBucketTypes.LoggingConfiguration, BaseFunction>? LoggingConfiguration { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3vectors-vectorbucket.html#cfn-s3vectors-vectorbucket-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace VectorBucketTypes
    {
        public class EncryptionConfiguration : Humidifier.Base.BaseSubResource, IHaveKmsKeyArn, IHaveSseType
        {
            /// <summary>
            /// KmsKeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-encryptionconfiguration.html#cfn-s3vectors-vectorbucket-encryptionconfiguration-kmskeyarn
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? KmsKeyArn { get; set; }
            /// <summary>
            /// SseType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-encryptionconfiguration.html#cfn-s3vectors-vectorbucket-encryptionconfiguration-ssetype
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SseType { get; set; }
        }

        public class LoggingConfiguration : Humidifier.Base.BaseSubResource, IHaveTargetPrefix, IHaveS3VectorsVectorBucketTypesTargetObjectKeyFormatTargetObjectKeyFormat, IHaveTargetBucket
        {
            /// <summary>
            /// TargetPrefix
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-loggingconfiguration.html#cfn-s3vectors-vectorbucket-loggingconfiguration-targetprefix
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TargetPrefix { get; set; }
            /// <summary>
            /// TargetObjectKeyFormat
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-loggingconfiguration.html#cfn-s3vectors-vectorbucket-loggingconfiguration-targetobjectkeyformat
            /// Required: True
            /// UpdateType: Mutable
            /// Type: TargetObjectKeyFormat
            /// </summary>
            public Union<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat, BaseFunction>? TargetObjectKeyFormat { get; set; }
            /// <summary>
            /// TargetBucket
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-loggingconfiguration.html#cfn-s3vectors-vectorbucket-loggingconfiguration-targetbucket
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TargetBucket { get; set; }
        }

        public class PartitionedPrefix : Humidifier.Base.BaseSubResource, IHavePartitionDateSource
        {
            /// <summary>
            /// PartitionDateSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-partitionedprefix.html#cfn-s3vectors-vectorbucket-partitionedprefix-partitiondatesource
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? PartitionDateSource { get; set; }
        }

        public class TargetObjectKeyFormat : Humidifier.Base.BaseSubResource, IHaveS3VectorsVectorBucketTypesPartitionedPrefixPartitionedPrefix
        {
            /// <summary>
            /// PartitionedPrefix
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-targetobjectkeyformat.html#cfn-s3vectors-vectorbucket-targetobjectkeyformat-partitionedprefix
            /// Required: True
            /// UpdateType: Mutable
            /// Type: PartitionedPrefix
            /// </summary>
            public Union<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix, BaseFunction>? PartitionedPrefix { get; set; }
        }
    }
}