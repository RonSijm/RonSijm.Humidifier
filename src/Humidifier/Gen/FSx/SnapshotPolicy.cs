namespace Humidifier.FSx
{
    using global::System.Collections.Generic;
    using SnapshotPolicyTypes;

    public class SnapshotPolicy : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveEnabled, IHaveFileSystemId
    {
        public class Attributes
        {
            public static string ResourceARN =  "ResourceARN" ;
            public static string SnapshotPolicyId =  "SnapshotPolicyId" ;
            public static string Scope =  "Scope" ;
            public static string Lifecycle =  "Lifecycle" ;
            public static string UUID =  "UUID" ;
        }

        public override string AWSTypeName { get => AWS.FSx.SnapshotPolicy; }

        /// <summary>
        /// Schedules
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapshotpolicy.html#cfn-fsx-snapshotpolicy-schedules
        /// Required: True
        /// UpdateType: Immutable
        /// Type: List
        /// ItemType: SnapshotPolicySchedule
        /// </summary>
        [Required]
        public List<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> Schedules { get; set; }
        /// <summary>
        /// StorageVirtualMachineId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapshotpolicy.html#cfn-fsx-snapshotpolicy-storagevirtualmachineid
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic StorageVirtualMachineId { get; set; }
        /// <summary>
        /// FileSystemId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapshotpolicy.html#cfn-fsx-snapshotpolicy-filesystemid
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic FileSystemId { get; set; }
        /// <summary>
        /// Enabled
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapshotpolicy.html#cfn-fsx-snapshotpolicy-enabled
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public dynamic Enabled { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapshotpolicy.html#cfn-fsx-snapshotpolicy-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace SnapshotPolicyTypes
    {
        public class SnapshotPolicyRetentionPeriod : Humidifier.Base.BaseSubResource, IHaveType, IHaveValue
        {
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyretentionperiod.html#cfn-fsx-snapshotpolicy-snapshotpolicyretentionperiod-type
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Type { get; set; }
            /// <summary>
            /// Value
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyretentionperiod.html#cfn-fsx-snapshotpolicy-snapshotpolicyretentionperiod-value
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Value { get; set; }
        }

        public class SnapshotPolicySchedule : Humidifier.Base.BaseSubResource, IHaveName, IHavePrefix, IHaveCount
        {
            /// <summary>
            /// Count
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyschedule.html#cfn-fsx-snapshotpolicy-snapshotpolicyschedule-count
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Count { get; set; }
            /// <summary>
            /// Prefix
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyschedule.html#cfn-fsx-snapshotpolicy-snapshotpolicyschedule-prefix
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Prefix { get; set; }
            /// <summary>
            /// RetentionPeriod
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyschedule.html#cfn-fsx-snapshotpolicy-snapshotpolicyschedule-retentionperiod
            /// Required: False
            /// UpdateType: Immutable
            /// Type: SnapshotPolicyRetentionPeriod
            /// </summary>
            public Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod RetentionPeriod { get; set; }
            /// <summary>
            /// SnapmirrorLabel
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyschedule.html#cfn-fsx-snapshotpolicy-snapshotpolicyschedule-snapmirrorlabel
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SnapmirrorLabel { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyschedule.html#cfn-fsx-snapshotpolicy-snapshotpolicyschedule-name
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Name { get; set; }
        }
    }
}