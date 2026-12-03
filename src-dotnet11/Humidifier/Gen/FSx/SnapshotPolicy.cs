namespace Humidifier.FSx
{
    using global::System.Collections.Generic;
    using SnapshotPolicyTypes;

    public class SnapshotPolicy : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveListOfFSxSnapshotPolicyTypesSnapshotPolicyScheduleSchedules, IHaveStorageVirtualMachineId, IHaveFileSystemId, IHaveEnabled_Boolean, IHaveName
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
        public Union<IReadOnlyList<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule>, IReadOnlyList<Union<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule, BaseFunction>>, BaseFunction>? Schedules { get; set; }
        /// <summary>
        /// StorageVirtualMachineId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapshotpolicy.html#cfn-fsx-snapshotpolicy-storagevirtualmachineid
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? StorageVirtualMachineId { get; set; }
        /// <summary>
        /// FileSystemId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapshotpolicy.html#cfn-fsx-snapshotpolicy-filesystemid
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? FileSystemId { get; set; }
        /// <summary>
        /// Enabled
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapshotpolicy.html#cfn-fsx-snapshotpolicy-enabled
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public Union<bool, BaseFunction>? Enabled { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapshotpolicy.html#cfn-fsx-snapshotpolicy-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace SnapshotPolicyTypes
    {
        public class SnapshotPolicyRetentionPeriod : Humidifier.Base.BaseSubResource, IHaveType, IHaveValue_Integer
        {
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyretentionperiod.html#cfn-fsx-snapshotpolicy-snapshotpolicyretentionperiod-type
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Type { get; set; }
            /// <summary>
            /// Value
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyretentionperiod.html#cfn-fsx-snapshotpolicy-snapshotpolicyretentionperiod-value
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? Value { get; set; }
        }

        public class SnapshotPolicySchedule : Humidifier.Base.BaseSubResource, IHaveCount_Integer, IHavePrefix, IHaveFSxSnapshotPolicyTypesSnapshotPolicyRetentionPeriodRetentionPeriod, IHaveSnapmirrorLabel, IHaveName
        {
            /// <summary>
            /// Count
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyschedule.html#cfn-fsx-snapshotpolicy-snapshotpolicyschedule-count
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? Count { get; set; }
            /// <summary>
            /// Prefix
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyschedule.html#cfn-fsx-snapshotpolicy-snapshotpolicyschedule-prefix
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Prefix { get; set; }
            /// <summary>
            /// RetentionPeriod
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyschedule.html#cfn-fsx-snapshotpolicy-snapshotpolicyschedule-retentionperiod
            /// Required: False
            /// UpdateType: Immutable
            /// Type: SnapshotPolicyRetentionPeriod
            /// </summary>
            public Union<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod, BaseFunction>? RetentionPeriod { get; set; }
            /// <summary>
            /// SnapmirrorLabel
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyschedule.html#cfn-fsx-snapshotpolicy-snapshotpolicyschedule-snapmirrorlabel
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SnapmirrorLabel { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapshotpolicy-snapshotpolicyschedule.html#cfn-fsx-snapshotpolicy-snapshotpolicyschedule-name
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Name { get; set; }
        }
    }
}