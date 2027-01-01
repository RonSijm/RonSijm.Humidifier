namespace Humidifier.S3Vectors
{
    using global::System.Collections.Generic;
    using VectorBucketTypes;

    public class VectorBucket : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags
    {
        public class Attributes
        {
            public static string VectorBucketArn =  "VectorBucketArn" ;
            public static string CreationTime =  "CreationTime" ;
        }

        public override string AWSTypeName { get => AWS.S3Vectors.VectorBucket; }
        public dynamic VectorBucketName { get => GivenName; set => GivenName = value; }
        /// <summary>
        /// EncryptionConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3vectors-vectorbucket.html#cfn-s3vectors-vectorbucket-encryptionconfiguration
        /// Required: False
        /// UpdateType: Immutable
        /// Type: EncryptionConfiguration
        /// </summary>
        public Humidifier.S3Vectors.VectorBucketTypes.EncryptionConfiguration EncryptionConfiguration { get; set; }
        /// <summary>
        /// LoggingConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3vectors-vectorbucket.html#cfn-s3vectors-vectorbucket-loggingconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: LoggingConfiguration
        /// </summary>
        public Humidifier.S3Vectors.VectorBucketTypes.LoggingConfiguration LoggingConfiguration { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-s3vectors-vectorbucket.html#cfn-s3vectors-vectorbucket-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }

    namespace VectorBucketTypes
    {
        public class EncryptionConfiguration : Humidifier.Base.BaseSubResource, IHaveKmsKeyArn
        {
            /// <summary>
            /// KmsKeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-encryptionconfiguration.html#cfn-s3vectors-vectorbucket-encryptionconfiguration-kmskeyarn
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic KmsKeyArn { get; set; }
            /// <summary>
            /// SseType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-encryptionconfiguration.html#cfn-s3vectors-vectorbucket-encryptionconfiguration-ssetype
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SseType { get; set; }
        }

        public class LoggingConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// TargetPrefix
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-loggingconfiguration.html#cfn-s3vectors-vectorbucket-loggingconfiguration-targetprefix
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TargetPrefix { get; set; }
            /// <summary>
            /// TargetObjectKeyFormat
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-loggingconfiguration.html#cfn-s3vectors-vectorbucket-loggingconfiguration-targetobjectkeyformat
            /// Required: True
            /// UpdateType: Mutable
            /// Type: TargetObjectKeyFormat
            /// </summary>
            public Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat TargetObjectKeyFormat { get; set; }
            /// <summary>
            /// TargetBucket
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-loggingconfiguration.html#cfn-s3vectors-vectorbucket-loggingconfiguration-targetbucket
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TargetBucket { get; set; }
        }

        public class PartitionedPrefix : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// PartitionDateSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-partitionedprefix.html#cfn-s3vectors-vectorbucket-partitionedprefix-partitiondatesource
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic PartitionDateSource { get; set; }
        }

        public class TargetObjectKeyFormat : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// PartitionedPrefix
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-s3vectors-vectorbucket-targetobjectkeyformat.html#cfn-s3vectors-vectorbucket-targetobjectkeyformat-partitionedprefix
            /// Required: True
            /// UpdateType: Mutable
            /// Type: PartitionedPrefix
            /// </summary>
            public Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix PartitionedPrefix { get; set; }
        }
    }
}