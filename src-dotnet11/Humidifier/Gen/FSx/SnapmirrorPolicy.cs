namespace Humidifier.FSx
{
    using global::System.Collections.Generic;
    using SnapmirrorPolicyTypes;

    public class SnapmirrorPolicy : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveStorageVirtualMachineId, IHaveSnapshotCopyMode, IHaveFileSystemId, IHaveTransferSchedule, IHaveListOfFSxSnapmirrorPolicyTypesRetentionRuleRetentionRules, IHaveThrottleInKbps_Long, IHaveName, IHaveNetworkCompressionEnabled_Boolean
    {
        public class Attributes
        {
            public static string ResourceARN =  "ResourceARN" ;
            public static string SnapmirrorPolicyId =  "SnapmirrorPolicyId" ;
            public static string Scope =  "Scope" ;
            public static string Lifecycle =  "Lifecycle" ;
            public static string UUID =  "UUID" ;
        }

        public override string AWSTypeName { get => AWS.FSx.SnapmirrorPolicy; }
        /// <summary>
        /// StorageVirtualMachineId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-storagevirtualmachineid
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? StorageVirtualMachineId { get; set; }
        /// <summary>
        /// SnapshotCopyMode
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-snapshotcopymode
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? SnapshotCopyMode { get; set; }
        /// <summary>
        /// FileSystemId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-filesystemid
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? FileSystemId { get; set; }
        /// <summary>
        /// TransferSchedule
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-transferschedule
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? TransferSchedule { get; set; }
        /// <summary>
        /// RetentionRules
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-retentionrules
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: RetentionRule
        /// </summary>
        public Union<IReadOnlyList<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule>, IReadOnlyList<Union<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule, BaseFunction>>, BaseFunction>? RetentionRules { get; set; }
        /// <summary>
        /// ThrottleInKbps
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-throttleinkbps
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Long
        /// </summary>
        public Union<long, BaseFunction>? ThrottleInKbps { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
        /// <summary>
        /// NetworkCompressionEnabled
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-networkcompressionenabled
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public Union<bool, BaseFunction>? NetworkCompressionEnabled { get; set; }
    }

    namespace SnapmirrorPolicyTypes
    {
        public class RetentionRule : Humidifier.Base.BaseSubResource, IHaveCreationSchedule, IHaveLabel, IHaveCount_Integer
        {
            /// <summary>
            /// CreationSchedule
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapmirrorpolicy-retentionrule.html#cfn-fsx-snapmirrorpolicy-retentionrule-creationschedule
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CreationSchedule { get; set; }
            /// <summary>
            /// Label
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapmirrorpolicy-retentionrule.html#cfn-fsx-snapmirrorpolicy-retentionrule-label
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Label { get; set; }
            /// <summary>
            /// Count
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapmirrorpolicy-retentionrule.html#cfn-fsx-snapmirrorpolicy-retentionrule-count
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? Count { get; set; }
        }
    }
}