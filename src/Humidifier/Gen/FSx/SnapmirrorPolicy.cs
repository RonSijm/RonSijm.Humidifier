namespace Humidifier.FSx
{
    using global::System.Collections.Generic;
    using SnapmirrorPolicyTypes;

    public class SnapmirrorPolicy : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveFileSystemId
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
        public dynamic StorageVirtualMachineId { get; set; }
        /// <summary>
        /// SnapshotCopyMode
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-snapshotcopymode
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic SnapshotCopyMode { get; set; }
        /// <summary>
        /// FileSystemId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-filesystemid
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic FileSystemId { get; set; }
        /// <summary>
        /// TransferSchedule
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-transferschedule
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic TransferSchedule { get; set; }
        /// <summary>
        /// RetentionRules
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-retentionrules
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: RetentionRule
        /// </summary>
        public List<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> RetentionRules { get; set; }
        /// <summary>
        /// ThrottleInKbps
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-throttleinkbps
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Long
        /// </summary>
        public dynamic ThrottleInKbps { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
        /// <summary>
        /// NetworkCompressionEnabled
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorpolicy.html#cfn-fsx-snapmirrorpolicy-networkcompressionenabled
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public dynamic NetworkCompressionEnabled { get; set; }
    }

    namespace SnapmirrorPolicyTypes
    {
        public class RetentionRule : Humidifier.Base.BaseSubResource, IHaveLabel, IHaveCount
        {
            /// <summary>
            /// CreationSchedule
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapmirrorpolicy-retentionrule.html#cfn-fsx-snapmirrorpolicy-retentionrule-creationschedule
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic CreationSchedule { get; set; }
            /// <summary>
            /// Label
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapmirrorpolicy-retentionrule.html#cfn-fsx-snapmirrorpolicy-retentionrule-label
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Label { get; set; }
            /// <summary>
            /// Count
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapmirrorpolicy-retentionrule.html#cfn-fsx-snapmirrorpolicy-retentionrule-count
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Count { get; set; }
        }
    }
}