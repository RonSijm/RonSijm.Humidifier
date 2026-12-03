namespace Humidifier.Kinesis
{
    using global::System.Collections.Generic;
    using QueueTypes;

    public class Queue : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveListOfKinesisQueueTypesQueueStreamConfigurationStreamConfigurationList, IHaveQueueName, IHaveKinesisQueueTypesQueueAttributesQueueAttributes
    {
        public class Attributes
        {
            public static string QueueCreationTimestamp =  "QueueCreationTimestamp" ;
            public static string QueueARN =  "QueueARN" ;
            public static string QueueStatus =  "QueueStatus" ;
        }

        public override string AWSTypeName { get => AWS.Kinesis.Queue; }

        /// <summary>
        /// StreamConfigurationList
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-kinesis-queue.html#cfn-kinesis-queue-streamconfigurationlist
        /// Required: True
        /// UpdateType: Immutable
        /// Type: List
        /// ItemType: QueueStreamConfiguration
        /// </summary>
        [Required]
        public Union<IReadOnlyList<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration>, IReadOnlyList<Union<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration, BaseFunction>>, BaseFunction>? StreamConfigurationList { get; set; }
        public Union<string, BaseFunction>? QueueName { get => GivenName; set => GivenName = value; }
        /// <summary>
        /// QueueAttributes
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-kinesis-queue.html#cfn-kinesis-queue-queueattributes
        /// Required: False
        /// UpdateType: Mutable
        /// Type: QueueAttributes
        /// </summary>
        public Union<Humidifier.Kinesis.QueueTypes.QueueAttributes, BaseFunction>? QueueAttributes { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-kinesis-queue.html#cfn-kinesis-queue-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace QueueTypes
    {
        public class DeadLetterConfiguration : Humidifier.Base.BaseSubResource, IHaveMaxReceiveCount_Integer, IHaveTargetType
        {
            /// <summary>
            /// MaxReceiveCount
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-deadletterconfiguration.html#cfn-kinesis-queue-deadletterconfiguration-maxreceivecount
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? MaxReceiveCount { get; set; }
            /// <summary>
            /// TargetType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-deadletterconfiguration.html#cfn-kinesis-queue-deadletterconfiguration-targettype
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TargetType { get; set; }
        }

        public class QueueAttributes : Humidifier.Base.BaseSubResource, IHaveVisibilityTimeoutSeconds_Integer, IHaveKinesisQueueTypesDeadLetterConfigurationDeadLetterConfiguration
        {
            /// <summary>
            /// VisibilityTimeoutSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queueattributes.html#cfn-kinesis-queue-queueattributes-visibilitytimeoutseconds
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? VisibilityTimeoutSeconds { get; set; }
            /// <summary>
            /// DeadLetterConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queueattributes.html#cfn-kinesis-queue-queueattributes-deadletterconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DeadLetterConfiguration
            /// </summary>
            public Union<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration, BaseFunction>? DeadLetterConfiguration { get; set; }
        }

        public class QueueStartingPosition : Humidifier.Base.BaseSubResource, IHaveType, IHaveTimestamp
        {
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queuestartingposition.html#cfn-kinesis-queue-queuestartingposition-type
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Type { get; set; }
            /// <summary>
            /// Timestamp
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queuestartingposition.html#cfn-kinesis-queue-queuestartingposition-timestamp
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Timestamp { get; set; }
        }

        public class QueueStreamConfiguration : Humidifier.Base.BaseSubResource, IHaveKinesisQueueTypesQueueStartingPositionStartingPosition, IHaveStreamARN
        {
            /// <summary>
            /// StartingPosition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queuestreamconfiguration.html#cfn-kinesis-queue-queuestreamconfiguration-startingposition
            /// Required: False
            /// UpdateType: Immutable
            /// Type: QueueStartingPosition
            /// </summary>
            public Union<Humidifier.Kinesis.QueueTypes.QueueStartingPosition, BaseFunction>? StartingPosition { get; set; }
            /// <summary>
            /// StreamARN
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queuestreamconfiguration.html#cfn-kinesis-queue-queuestreamconfiguration-streamarn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? StreamARN { get; set; }
        }
    }
}