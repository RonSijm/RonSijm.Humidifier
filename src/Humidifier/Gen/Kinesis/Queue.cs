namespace Humidifier.Kinesis
{
    using global::System.Collections.Generic;
    using QueueTypes;

    public class Queue : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveQueueName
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
        public List<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> StreamConfigurationList { get; set; }
        public dynamic QueueName { get => GivenName; set => GivenName = value; }
        /// <summary>
        /// QueueAttributes
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-kinesis-queue.html#cfn-kinesis-queue-queueattributes
        /// Required: False
        /// UpdateType: Mutable
        /// Type: QueueAttributes
        /// </summary>
        public Humidifier.Kinesis.QueueTypes.QueueAttributes QueueAttributes { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-kinesis-queue.html#cfn-kinesis-queue-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }

    namespace QueueTypes
    {
        public class DeadLetterConfiguration : Humidifier.Base.BaseSubResource, IHaveTargetType
        {
            /// <summary>
            /// MaxReceiveCount
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-deadletterconfiguration.html#cfn-kinesis-queue-deadletterconfiguration-maxreceivecount
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic MaxReceiveCount { get; set; }
            /// <summary>
            /// TargetType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-deadletterconfiguration.html#cfn-kinesis-queue-deadletterconfiguration-targettype
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TargetType { get; set; }
        }

        public class QueueAttributes : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// VisibilityTimeoutSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queueattributes.html#cfn-kinesis-queue-queueattributes-visibilitytimeoutseconds
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic VisibilityTimeoutSeconds { get; set; }
            /// <summary>
            /// DeadLetterConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queueattributes.html#cfn-kinesis-queue-queueattributes-deadletterconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DeadLetterConfiguration
            /// </summary>
            public Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration DeadLetterConfiguration { get; set; }
        }

        public class QueueStartingPosition : Humidifier.Base.BaseSubResource, IHaveType
        {
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queuestartingposition.html#cfn-kinesis-queue-queuestartingposition-type
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Type { get; set; }
            /// <summary>
            /// Timestamp
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queuestartingposition.html#cfn-kinesis-queue-queuestartingposition-timestamp
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Timestamp { get; set; }
        }

        public class QueueStreamConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// StartingPosition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queuestreamconfiguration.html#cfn-kinesis-queue-queuestreamconfiguration-startingposition
            /// Required: False
            /// UpdateType: Immutable
            /// Type: QueueStartingPosition
            /// </summary>
            public Humidifier.Kinesis.QueueTypes.QueueStartingPosition StartingPosition { get; set; }
            /// <summary>
            /// StreamARN
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-kinesis-queue-queuestreamconfiguration.html#cfn-kinesis-queue-queuestreamconfiguration-streamarn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic StreamARN { get; set; }
        }
    }
}