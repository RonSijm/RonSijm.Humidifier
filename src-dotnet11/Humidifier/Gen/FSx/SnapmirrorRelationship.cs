namespace Humidifier.FSx
{
    using global::System.Collections.Generic;
    using SnapmirrorRelationshipTypes;

    public class SnapmirrorRelationship : Humidifier.Base.BaseResource, IHaveTags, IHaveFSxSnapmirrorRelationshipTypesDestinationDestination, IHaveTransferSchedule, IHaveFSxSnapmirrorRelationshipTypesSourceSource, IHaveThrottleInKbps_Long, IHavePolicyId
    {
        public class Attributes
        {
            public static string ResourceARN =  "ResourceARN" ;
            public static string LagTimeInMinutes =  "LagTimeInMinutes" ;
            public static string SnapmirrorRelationshipId =  "SnapmirrorRelationshipId" ;
            public static string State =  "State" ;
            public static string Lifecycle =  "Lifecycle" ;
            public static string FileSystemId =  "FileSystemId" ;
            public static string UUID =  "UUID" ;
            public static string Healthy =  "Healthy" ;
        }

        public override string AWSTypeName { get => AWS.FSx.SnapmirrorRelationship; }

        /// <summary>
        /// Destination
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorrelationship.html#cfn-fsx-snapmirrorrelationship-destination
        /// Required: True
        /// UpdateType: Immutable
        /// Type: Destination
        /// </summary>
        [Required]
        public Union<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination, BaseFunction>? Destination { get; set; }
        /// <summary>
        /// TransferSchedule
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorrelationship.html#cfn-fsx-snapmirrorrelationship-transferschedule
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? TransferSchedule { get; set; }

        /// <summary>
        /// Source
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorrelationship.html#cfn-fsx-snapmirrorrelationship-source
        /// Required: True
        /// UpdateType: Immutable
        /// Type: Source
        /// </summary>
        [Required]
        public Union<Humidifier.FSx.SnapmirrorRelationshipTypes.Source, BaseFunction>? Source { get; set; }
        /// <summary>
        /// ThrottleInKbps
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorrelationship.html#cfn-fsx-snapmirrorrelationship-throttleinkbps
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Long
        /// </summary>
        public Union<long, BaseFunction>? ThrottleInKbps { get; set; }
        /// <summary>
        /// PolicyId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorrelationship.html#cfn-fsx-snapmirrorrelationship-policyid
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? PolicyId { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-snapmirrorrelationship.html#cfn-fsx-snapmirrorrelationship-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace SnapmirrorRelationshipTypes
    {
        public class Destination : Humidifier.Base.BaseSubResource, IHavePath, IHaveVolumeId
        {
            /// <summary>
            /// Path
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapmirrorrelationship-destination.html#cfn-fsx-snapmirrorrelationship-destination-path
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Path { get; set; }
            /// <summary>
            /// VolumeId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapmirrorrelationship-destination.html#cfn-fsx-snapmirrorrelationship-destination-volumeid
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? VolumeId { get; set; }
        }

        public class Source : Humidifier.Base.BaseSubResource, IHavePath
        {
            /// <summary>
            /// Path
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-snapmirrorrelationship-source.html#cfn-fsx-snapmirrorrelationship-source-path
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Path { get; set; }
        }
    }
}