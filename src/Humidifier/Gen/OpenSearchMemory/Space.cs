namespace Humidifier.OpenSearchMemory
{
    using global::System.Collections.Generic;
    using SpaceTypes;

    public class Space : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string SpaceId =  "SpaceId" ;
            public static string Arn =  "Arn" ;
        }

        public override string AWSTypeName { get => AWS.OpenSearchMemory.Space; }
        /// <summary>
        /// ExtractionModelId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchmemory-space.html#cfn-opensearchmemory-space-extractionmodelid
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic ExtractionModelId { get; set; }
        /// <summary>
        /// EncryptionConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchmemory-space.html#cfn-opensearchmemory-space-encryptionconfiguration
        /// Required: False
        /// UpdateType: Immutable
        /// Type: EncryptionConfiguration
        /// </summary>
        public Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration EncryptionConfiguration { get; set; }
        /// <summary>
        /// MemoryStrategies
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchmemory-space.html#cfn-opensearchmemory-space-memorystrategies
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: MemoryStrategy
        /// </summary>
        public List<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> MemoryStrategies { get; set; }
        /// <summary>
        /// EventExpiryDays
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchmemory-space.html#cfn-opensearchmemory-space-eventexpirydays
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public dynamic EventExpiryDays { get; set; }
        /// <summary>
        /// MemoryExpiryDays
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchmemory-space.html#cfn-opensearchmemory-space-memoryexpirydays
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public dynamic MemoryExpiryDays { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchmemory-space.html#cfn-opensearchmemory-space-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace SpaceTypes
    {
        public class EncryptionConfiguration : Humidifier.Base.BaseSubResource, IHaveKmsKeyArn
        {
            /// <summary>
            /// KmsKeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-encryptionconfiguration.html#cfn-opensearchmemory-space-encryptionconfiguration-kmskeyarn
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic KmsKeyArn { get; set; }
        }

        public class MemoryStrategy : Humidifier.Base.BaseSubResource, IHaveName, IHaveDescription, IHaveType
        {
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategy.html#cfn-opensearchmemory-space-memorystrategy-type
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Type { get; set; }
            /// <summary>
            /// Description
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategy.html#cfn-opensearchmemory-space-memorystrategy-description
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Description { get; set; }
            /// <summary>
            /// Configuration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategy.html#cfn-opensearchmemory-space-memorystrategy-configuration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MemoryStrategyConfiguration
            /// </summary>
            public Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration Configuration { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategy.html#cfn-opensearchmemory-space-memorystrategy-name
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Name { get; set; }
        }

        public class MemoryStrategyConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ConsolidationEnabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-consolidationenabled
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic ConsolidationEnabled { get; set; }
            /// <summary>
            /// ExtractionPrompt
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-extractionprompt
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ExtractionPrompt { get; set; }
            /// <summary>
            /// ExtractionSeedTopK
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-extractionseedtopk
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic ExtractionSeedTopK { get; set; }
            /// <summary>
            /// ExtractEveryNTokens
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-extracteveryntokens
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic ExtractEveryNTokens { get; set; }
            /// <summary>
            /// ExtractionSeedRecentN
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-extractionseedrecentn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic ExtractionSeedRecentN { get; set; }
            /// <summary>
            /// ExtractEveryNMessages
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-extracteverynmessages
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic ExtractEveryNMessages { get; set; }
            /// <summary>
            /// IdleTimeoutSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-idletimeoutseconds
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic IdleTimeoutSeconds { get; set; }
        }
    }
}