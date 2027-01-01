namespace Humidifier.DSQL
{
    using global::System.Collections.Generic;
    using StreamTypes;

    public class Stream : Humidifier.Base.BaseResource, IHaveTags, IHaveFormat, IHaveOrdering, IHaveDSQLStreamTypesTargetDefinitionTargetDefinition, IHaveClusterIdentifier
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string CreationTime =  "CreationTime" ;
            public static string Arn =  "Arn" ;
            public static string StreamIdentifier =  "StreamIdentifier" ;
        }

        public override string AWSTypeName { get => AWS.DSQL.Stream; }

        /// <summary>
        /// Format
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-stream.html#cfn-dsql-stream-format
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? Format { get; set; }

        /// <summary>
        /// Ordering
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-stream.html#cfn-dsql-stream-ordering
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? Ordering { get; set; }

        /// <summary>
        /// TargetDefinition
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-stream.html#cfn-dsql-stream-targetdefinition
        /// Required: True
        /// UpdateType: Immutable
        /// Type: TargetDefinition
        /// </summary>
        [Required]
        public Union<Humidifier.DSQL.StreamTypes.TargetDefinition, BaseFunction>? TargetDefinition { get; set; }

        /// <summary>
        /// ClusterIdentifier
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-stream.html#cfn-dsql-stream-clusteridentifier
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ClusterIdentifier { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dsql-stream.html#cfn-dsql-stream-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace StreamTypes
    {
        public class KinesisTargetDefinition : Humidifier.Base.BaseSubResource, IHaveStreamArn, IHaveRoleArn
        {
            /// <summary>
            /// StreamArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-stream-kinesistargetdefinition.html#cfn-dsql-stream-kinesistargetdefinition-streamarn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? StreamArn { get; set; }
            /// <summary>
            /// RoleArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-stream-kinesistargetdefinition.html#cfn-dsql-stream-kinesistargetdefinition-rolearn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RoleArn { get; set; }
        }

        public class TargetDefinition : Humidifier.Base.BaseSubResource, IHaveDSQLStreamTypesKinesisTargetDefinitionKinesis
        {
            /// <summary>
            /// Kinesis
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-dsql-stream-targetdefinition.html#cfn-dsql-stream-targetdefinition-kinesis
            /// Required: True
            /// UpdateType: Immutable
            /// Type: KinesisTargetDefinition
            /// </summary>
            public Union<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition, BaseFunction>? Kinesis { get; set; }
        }
    }
}