namespace Humidifier.DSQL
{
    using global::System.Collections.Generic;
    using ClusterTypes;

    public class Cluster : Humidifier.Base.BaseResource, IHaveTags, IHaveListOfDSQLClusterTypesMetricGroupMetricGroups, IHaveRecoveryPeriodInDays_Integer, IHavePolicyDocument, IHaveKmsEncryptionKey, IHaveDeletionProtectionEnabled_Boolean, IHaveDSQLClusterTypesSourceSource, IHaveDSQLClusterTypesMultiRegionPropertiesMultiRegionProperties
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
        public Union<IReadOnlyList<Humidifier.DSQL.ClusterTypes.MetricGroup>, IReadOnlyList<Union<Humidifier.DSQL.ClusterTypes.MetricGroup, BaseFunction>>, BaseFunction>? MetricGroups { get; set; }
        /// <summary>
        /// RecoveryPeriodInDays
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-recoveryperiodindays
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? RecoveryPeriodInDays { get; set; }
        /// <summary>
        /// PolicyDocument
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-policydocument
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? PolicyDocument { get; set; }
        /// <summary>
        /// KmsEncryptionKey
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-kmsencryptionkey
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? KmsEncryptionKey { get; set; }
        /// <summary>
        /// DeletionProtectionEnabled
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-deletionprotectionenabled
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public Union<bool, BaseFunction>? DeletionProtectionEnabled { get; set; }
        /// <summary>
        /// Source
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-source
        /// Required: False
        /// UpdateType: Immutable
        /// Type: Source
        /// </summary>
        public Union<Humidifier.DSQL.ClusterTypes.Source, BaseFunction>? Source { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        /// <summary>
        /// MultiRegionProperties
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-cluster.html#cfn-dsql-cluster-multiregionproperties
        /// Required: False
        /// UpdateType: Mutable
        /// Type: MultiRegionProperties
        /// </summary>
        public Union<Humidifier.DSQL.ClusterTypes.MultiRegionProperties, BaseFunction>? MultiRegionProperties { get; set; }
    }

    namespace ClusterTypes
    {
        public class EncryptionDetails : Humidifier.Base.BaseSubResource, IHaveEncryptionType, IHaveEncryptionStatus, IHaveKmsKeyArn
        {
            /// <summary>
            /// EncryptionType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-encryptiondetails.html#cfn-dsql-cluster-encryptiondetails-encryptiontype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? EncryptionType { get; set; }
            /// <summary>
            /// EncryptionStatus
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-encryptiondetails.html#cfn-dsql-cluster-encryptiondetails-encryptionstatus
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? EncryptionStatus { get; set; }
            /// <summary>
            /// KmsKeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-encryptiondetails.html#cfn-dsql-cluster-encryptiondetails-kmskeyarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? KmsKeyArn { get; set; }
        }

        public class MetricGroup : Humidifier.Base.BaseSubResource, IHaveMetricGroup_
        {
            /// <summary>
            /// MetricGroup_
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-metricgroup.html#cfn-dsql-cluster-metricgroup-metricgroup
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MetricGroup_ { get; set; }
        }

        public class MultiRegionProperties : Humidifier.Base.BaseSubResource, IHaveStringListOfClusters, IHaveWitnessRegion, IHaveMultiRegionEnabled_Boolean
        {
            /// <summary>
            /// Clusters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-multiregionproperties.html#cfn-dsql-cluster-multiregionproperties-clusters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Clusters { get; set; }
            /// <summary>
            /// WitnessRegion
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-multiregionproperties.html#cfn-dsql-cluster-multiregionproperties-witnessregion
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? WitnessRegion { get; set; }
            /// <summary>
            /// MultiRegionEnabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-multiregionproperties.html#cfn-dsql-cluster-multiregionproperties-multiregionenabled
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? MultiRegionEnabled { get; set; }
        }

        public class PointInTimeSource : Humidifier.Base.BaseSubResource, IHaveDSQLClusterTypesPointInTimeTargetTarget, IHaveSourceClusterIdentifier
        {
            /// <summary>
            /// Target
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-pointintimesource.html#cfn-dsql-cluster-pointintimesource-target
            /// Required: True
            /// UpdateType: Immutable
            /// Type: PointInTimeTarget
            /// </summary>
            public Union<Humidifier.DSQL.ClusterTypes.PointInTimeTarget, BaseFunction>? Target { get; set; }
            /// <summary>
            /// SourceClusterIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-pointintimesource.html#cfn-dsql-cluster-pointintimesource-sourceclusteridentifier
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourceClusterIdentifier { get; set; }
        }

        public class PointInTimeTarget : Humidifier.Base.BaseSubResource, IHaveTimestamp, IHaveDSQLClusterTypesTimespecTimespec
        {
            /// <summary>
            /// Timestamp
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-pointintimetarget.html#cfn-dsql-cluster-pointintimetarget-timestamp
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Timestamp { get; set; }
            /// <summary>
            /// Timespec
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-pointintimetarget.html#cfn-dsql-cluster-pointintimetarget-timespec
            /// Required: False
            /// UpdateType: Immutable
            /// Type: Timespec
            /// </summary>
            public Union<Humidifier.DSQL.ClusterTypes.Timespec, BaseFunction>? Timespec { get; set; }
        }

        public class Source : Humidifier.Base.BaseSubResource, IHaveDSQLClusterTypesPointInTimeSourcePointInTime
        {
            /// <summary>
            /// PointInTime
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-source.html#cfn-dsql-cluster-source-pointintime
            /// Required: True
            /// UpdateType: Immutable
            /// Type: PointInTimeSource
            /// </summary>
            public Union<Humidifier.DSQL.ClusterTypes.PointInTimeSource, BaseFunction>? PointInTime { get; set; }
        }

        public class Timespec : Humidifier.Base.BaseSubResource, IHaveNanoseconds_Integer, IHaveSeconds_Long
        {
            /// <summary>
            /// Nanoseconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-timespec.html#cfn-dsql-cluster-timespec-nanoseconds
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? Nanoseconds { get; set; }
            /// <summary>
            /// Seconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-cluster-timespec.html#cfn-dsql-cluster-timespec-seconds
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: Long
            /// </summary>
            public Union<long, BaseFunction>? Seconds { get; set; }
        }
    }
}