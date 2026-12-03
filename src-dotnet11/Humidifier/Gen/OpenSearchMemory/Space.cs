namespace Humidifier.OpenSearchMemory
{
    using global::System.Collections.Generic;
    using SpaceTypes;

    public class Space : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveExtractionModelId, IHaveOpenSearchMemorySpaceTypesEncryptionConfigurationEncryptionConfiguration, IHaveListOfOpenSearchMemorySpaceTypesMemoryStrategyMemoryStrategies, IHaveEventExpiryDays_Integer, IHaveMemoryExpiryDays_Integer, IHaveName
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
        public Union<string, BaseFunction>? ExtractionModelId { get; set; }
        /// <summary>
        /// EncryptionConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchmemory-space.html#cfn-opensearchmemory-space-encryptionconfiguration
        /// Required: False
        /// UpdateType: Immutable
        /// Type: EncryptionConfiguration
        /// </summary>
        public Union<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration, BaseFunction>? EncryptionConfiguration { get; set; }
        /// <summary>
        /// MemoryStrategies
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchmemory-space.html#cfn-opensearchmemory-space-memorystrategies
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: MemoryStrategy
        /// </summary>
        public Union<IReadOnlyList<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy>, IReadOnlyList<Union<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy, BaseFunction>>, BaseFunction>? MemoryStrategies { get; set; }
        /// <summary>
        /// EventExpiryDays
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchmemory-space.html#cfn-opensearchmemory-space-eventexpirydays
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? EventExpiryDays { get; set; }
        /// <summary>
        /// MemoryExpiryDays
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchmemory-space.html#cfn-opensearchmemory-space-memoryexpirydays
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? MemoryExpiryDays { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchmemory-space.html#cfn-opensearchmemory-space-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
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
            public Union<string, BaseFunction>? KmsKeyArn { get; set; }
        }

        public class MemoryStrategy : Humidifier.Base.BaseSubResource, IHaveType, IHaveDescription, IHaveOpenSearchMemorySpaceTypesMemoryStrategyConfigurationConfiguration, IHaveName
        {
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategy.html#cfn-opensearchmemory-space-memorystrategy-type
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Type { get; set; }
            /// <summary>
            /// Description
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategy.html#cfn-opensearchmemory-space-memorystrategy-description
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Description { get; set; }
            /// <summary>
            /// Configuration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategy.html#cfn-opensearchmemory-space-memorystrategy-configuration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MemoryStrategyConfiguration
            /// </summary>
            public Union<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration, BaseFunction>? Configuration { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategy.html#cfn-opensearchmemory-space-memorystrategy-name
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Name { get; set; }
        }

        public class MemoryStrategyConfiguration : Humidifier.Base.BaseSubResource, IHaveConsolidationEnabled_Boolean, IHaveExtractionPrompt, IHaveExtractionSeedTopK_Integer, IHaveExtractEveryNTokens_Integer, IHaveExtractionSeedRecentN_Integer, IHaveExtractEveryNMessages_Integer, IHaveIdleTimeoutSeconds_Integer
        {
            /// <summary>
            /// ConsolidationEnabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-consolidationenabled
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? ConsolidationEnabled { get; set; }
            /// <summary>
            /// ExtractionPrompt
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-extractionprompt
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ExtractionPrompt { get; set; }
            /// <summary>
            /// ExtractionSeedTopK
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-extractionseedtopk
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? ExtractionSeedTopK { get; set; }
            /// <summary>
            /// ExtractEveryNTokens
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-extracteveryntokens
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? ExtractEveryNTokens { get; set; }
            /// <summary>
            /// ExtractionSeedRecentN
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-extractionseedrecentn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? ExtractionSeedRecentN { get; set; }
            /// <summary>
            /// ExtractEveryNMessages
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-extracteverynmessages
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? ExtractEveryNMessages { get; set; }
            /// <summary>
            /// IdleTimeoutSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-opensearchmemory-space-memorystrategyconfiguration.html#cfn-opensearchmemory-space-memorystrategyconfiguration-idletimeoutseconds
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? IdleTimeoutSeconds { get; set; }
        }
    }
}