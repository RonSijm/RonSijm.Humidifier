namespace Humidifier.AmplifyGen3
{
    using global::System.Collections.Generic;
    using IntegrationConfigurationTypes;

    public class IntegrationConfiguration : Humidifier.Base.BaseResource, IHaveTags, IHaveIntegrationName
    {
        public class Attributes
        {
            public static string IntegrationArn =  "IntegrationArn" ;
            public static string CreatedAt =  "CreatedAt" ;
        }

        public override string AWSTypeName { get => AWS.AmplifyGen3.IntegrationConfiguration; }

        /// <summary>
        /// IntegrationName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-integrationconfiguration.html#cfn-amplifygen3-integrationconfiguration-integrationname
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic IntegrationName { get; set; }
        /// <summary>
        /// EnvironmentVariables
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-integrationconfiguration.html#cfn-amplifygen3-integrationconfiguration-environmentvariables
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: EnvironmentVariable
        /// </summary>
        public List<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.EnvironmentVariable> EnvironmentVariables { get; set; }

        /// <summary>
        /// IntegrationTypeId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-integrationconfiguration.html#cfn-amplifygen3-integrationconfiguration-integrationtypeid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic IntegrationTypeId { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-integrationconfiguration.html#cfn-amplifygen3-integrationconfiguration-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        /// <summary>
        /// ResourceConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-integrationconfiguration.html#cfn-amplifygen3-integrationconfiguration-resourceconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ResourceConfiguration
        /// </summary>
        public Humidifier.AmplifyGen3.IntegrationConfigurationTypes.ResourceConfiguration ResourceConfiguration { get; set; }
    }

    namespace IntegrationConfigurationTypes
    {
        public class BedrockConfiguration : Humidifier.Base.BaseSubResource, IHaveModelId, IHaveRegionName
        {
            /// <summary>
            /// RegionName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-bedrockconfiguration.html#cfn-amplifygen3-integrationconfiguration-bedrockconfiguration-regionname
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic RegionName { get; set; }
            /// <summary>
            /// ModelId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-bedrockconfiguration.html#cfn-amplifygen3-integrationconfiguration-bedrockconfiguration-modelid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ModelId { get; set; }
        }

        public class CustomConfiguration : Humidifier.Base.BaseSubResource, IHaveResourceArn
        {
            /// <summary>
            /// ResourceArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-customconfiguration.html#cfn-amplifygen3-integrationconfiguration-customconfiguration-resourcearn
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ResourceArn { get; set; }
        }

        public class DsqlConfiguration : Humidifier.Base.BaseSubResource, IHaveClusterArn
        {
            /// <summary>
            /// ClusterArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-dsqlconfiguration.html#cfn-amplifygen3-integrationconfiguration-dsqlconfiguration-clusterarn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ClusterArn { get; set; }
            /// <summary>
            /// DatabaseUser
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-dsqlconfiguration.html#cfn-amplifygen3-integrationconfiguration-dsqlconfiguration-databaseuser
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DatabaseUser { get; set; }
        }

        public class EnvironmentVariable : Humidifier.Base.BaseSubResource, IHaveType, IHaveValue, IHaveKey
        {
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-environmentvariable.html#cfn-amplifygen3-integrationconfiguration-environmentvariable-type
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Type { get; set; }
            /// <summary>
            /// KeyOverride
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-environmentvariable.html#cfn-amplifygen3-integrationconfiguration-environmentvariable-keyoverride
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic KeyOverride { get; set; }
            /// <summary>
            /// Value
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-environmentvariable.html#cfn-amplifygen3-integrationconfiguration-environmentvariable-value
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Value { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-environmentvariable.html#cfn-amplifygen3-integrationconfiguration-environmentvariable-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Key { get; set; }
        }

        public class ResourceConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// S3
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-resourceconfiguration.html#cfn-amplifygen3-integrationconfiguration-resourceconfiguration-s3
            /// Required: False
            /// UpdateType: Immutable
            /// Type: S3Configuration
            /// </summary>
            public Humidifier.AmplifyGen3.IntegrationConfigurationTypes.S3Configuration S3 { get; set; }
            /// <summary>
            /// Dsql
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-resourceconfiguration.html#cfn-amplifygen3-integrationconfiguration-resourceconfiguration-dsql
            /// Required: False
            /// UpdateType: Immutable
            /// Type: DsqlConfiguration
            /// </summary>
            public Humidifier.AmplifyGen3.IntegrationConfigurationTypes.DsqlConfiguration Dsql { get; set; }
            /// <summary>
            /// Custom
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-resourceconfiguration.html#cfn-amplifygen3-integrationconfiguration-resourceconfiguration-custom
            /// Required: False
            /// UpdateType: Immutable
            /// Type: CustomConfiguration
            /// </summary>
            public Humidifier.AmplifyGen3.IntegrationConfigurationTypes.CustomConfiguration Custom { get; set; }
            /// <summary>
            /// Bedrock
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-resourceconfiguration.html#cfn-amplifygen3-integrationconfiguration-resourceconfiguration-bedrock
            /// Required: False
            /// UpdateType: Mutable
            /// Type: BedrockConfiguration
            /// </summary>
            public Humidifier.AmplifyGen3.IntegrationConfigurationTypes.BedrockConfiguration Bedrock { get; set; }
        }

        public class S3Configuration : Humidifier.Base.BaseSubResource, IHaveBucketArn
        {
            /// <summary>
            /// BucketArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-s3configuration.html#cfn-amplifygen3-integrationconfiguration-s3configuration-bucketarn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic BucketArn { get; set; }
        }
    }
}