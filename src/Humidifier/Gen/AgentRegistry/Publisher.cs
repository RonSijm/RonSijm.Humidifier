namespace Humidifier.AgentRegistry
{
    using global::System.Collections.Generic;
    using PublisherTypes;

    public class Publisher : Humidifier.Base.BaseResource, IHaveTags
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string PublisherArn =  "PublisherArn" ;
            public static string UpdatedAt =  "UpdatedAt" ;
        }

        public override string AWSTypeName { get => AWS.AgentRegistry.Publisher; }

        /// <summary>
        /// Value
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-agentregistry-publisher.html#cfn-agentregistry-publisher-value
        /// Required: True
        /// UpdateType: Immutable
        /// Type: Identifier
        /// </summary>
        [Required]
        public Humidifier.AgentRegistry.PublisherTypes.Identifier Value { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-agentregistry-publisher.html#cfn-agentregistry-publisher-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }

    namespace PublisherTypes
    {
        public class Identifier : Humidifier.Base.BaseSubResource, IHaveDomain
        {
            /// <summary>
            /// Domain
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-agentregistry-publisher-identifier.html#cfn-agentregistry-publisher-identifier-domain
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Domain { get; set; }
        }
    }
}