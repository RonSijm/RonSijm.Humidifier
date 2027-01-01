namespace Humidifier.DSQL
{
    using global::System.Collections.Generic;
    using ClusterTypes;

    public class Cluster : Humidifier.Base.BaseResource, IHaveTags, IHavePolicyDocument, IHaveDeletionProtectionEnabled
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string PolicyVersion =  "PolicyVersion" ;
            public static string ResourceArn =  "ResourceArn" ;
            public static string Identifier =  "Identifier" ;
            public static string VpcEndpointServiceName =  "VpcEndpointServiceName" ;
            public static string VpcEndpoint =  "VpcEndpoint" ;
            public static string Endpoint =  "Endpoint" ;
            public static string EncryptionDetails =  "EncryptionDetails" ;
            public static string CreationTime =  "CreationTime" ;
        }

        public override string AWSTypeName { get => AWS.DSQL.Cluster; }
        /// <summary>
        /// MetricGroups
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-metricgroups
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: MetricGroup
        /// </summary>
        public List<Humidifier.DSQL.ClusterTypes.MetricGroup> MetricGroups { get; set; }
        /// <summary>
        /// RecoveryPeriodInDays
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-recoveryperiodindays
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public dynamic RecoveryPeriodInDays { get; set; }
        /// <summary>
        /// PolicyDocument
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-policydocument
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic PolicyDocument { get; set; }
        /// <summary>
        /// KmsEncryptionKey
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-kmsencryptionkey
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic KmsEncryptionKey { get; set; }
        /// <summary>
        /// DeletionProtectionEnabled
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-deletionprotectionenabled
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public dynamic DeletionProtectionEnabled { get; set; }
        /// <summary>
        /// Source
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-source
        /// Required: False
        /// UpdateType: Immutable
        /// Type: Source
        /// </summary>
        public Humidifier.DSQL.ClusterTypes.Source Source { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        /// <summary>
        /// MultiRegionProperties
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-multiregionproperties
        /// Required: False
        /// UpdateType: Mutable
        /// Type: MultiRegionProperties
        /// </summary>
        public Humidifier.DSQL.ClusterTypes.MultiRegionProperties MultiRegionProperties { get; set; }
    }

    namespace ClusterTypes
    {
        public class EncryptionDetails : Humidifier.Base.BaseSubResource, IHaveKmsKeyArn, IHaveEncryptionType
        {
            /// <summary>
            /// EncryptionType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-encryptiondetails.html#cfn-dsql-cluster-encryptiondetails-encryptiontype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic EncryptionType { get; set; }
            /// <summary>
            /// EncryptionStatus
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-encryptiondetails.html#cfn-dsql-cluster-encryptiondetails-encryptionstatus
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic EncryptionStatus { get; set; }
            /// <summary>
            /// KmsKeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-encryptiondetails.html#cfn-dsql-cluster-encryptiondetails-kmskeyarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic KmsKeyArn { get; set; }
        }

        public class MetricGroup : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// MetricGroup_
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-metricgroup.html#cfn-dsql-cluster-metricgroup-metricgroup
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic MetricGroup_ { get; set; }
        }

        public class MultiRegionProperties : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Clusters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-multiregionproperties.html#cfn-dsql-cluster-multiregionproperties-clusters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Clusters { get; set; }
            /// <summary>
            /// WitnessRegion
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-multiregionproperties.html#cfn-dsql-cluster-multiregionproperties-witnessregion
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic WitnessRegion { get; set; }
            /// <summary>
            /// MultiRegionEnabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-multiregionproperties.html#cfn-dsql-cluster-multiregionproperties-multiregionenabled
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic MultiRegionEnabled { get; set; }
        }

        public class PointInTimeSource : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Target
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-pointintimesource.html#cfn-dsql-cluster-pointintimesource-target
            /// Required: True
            /// UpdateType: Immutable
            /// Type: PointInTimeTarget
            /// </summary>
            public Humidifier.DSQL.ClusterTypes.PointInTimeTarget Target { get; set; }
            /// <summary>
            /// SourceClusterIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-pointintimesource.html#cfn-dsql-cluster-pointintimesource-sourceclusteridentifier
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SourceClusterIdentifier { get; set; }
        }

        public class PointInTimeTarget : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Timestamp
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-pointintimetarget.html#cfn-dsql-cluster-pointintimetarget-timestamp
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Timestamp { get; set; }
            /// <summary>
            /// Timespec
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-pointintimetarget.html#cfn-dsql-cluster-pointintimetarget-timespec
            /// Required: False
            /// UpdateType: Immutable
            /// Type: Timespec
            /// </summary>
            public Humidifier.DSQL.ClusterTypes.Timespec Timespec { get; set; }
        }

        public class Source : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// PointInTime
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-source.html#cfn-dsql-cluster-source-pointintime
            /// Required: True
            /// UpdateType: Immutable
            /// Type: PointInTimeSource
            /// </summary>
            public Humidifier.DSQL.ClusterTypes.PointInTimeSource PointInTime { get; set; }
        }

        public class Timespec : Humidifier.Base.BaseSubResource, IHaveSeconds
        {
            /// <summary>
            /// Nanoseconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-timespec.html#cfn-dsql-cluster-timespec-nanoseconds
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Nanoseconds { get; set; }
            /// <summary>
            /// Seconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-timespec.html#cfn-dsql-cluster-timespec-seconds
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: Long
            /// </summary>
            public dynamic Seconds { get; set; }
        }
    }
}