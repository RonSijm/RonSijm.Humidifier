namespace Humidifier.AmplifyGen3
{
    using global::System.Collections.Generic;
    using IntegrationConfigurationTypes;

    public class IntegrationConfiguration : Humidifier.Base.BaseResource, IHaveTags, IHaveIntegrationName, IHaveListOfAmplifyGen3IntegrationConfigurationTypesEnvironmentVariableEnvironmentVariables, IHaveIntegrationTypeId, IHaveAmplifyGen3IntegrationConfigurationTypesResourceConfigurationResourceConfiguration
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
        public Union<string, BaseFunction>? IntegrationName { get; set; }
        /// <summary>
        /// EnvironmentVariables
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-integrationconfiguration.html#cfn-amplifygen3-integrationconfiguration-environmentvariables
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: EnvironmentVariable
        /// </summary>
        public Union<IReadOnlyList<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.EnvironmentVariable>, IReadOnlyList<Union<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.EnvironmentVariable, BaseFunction>>, BaseFunction>? EnvironmentVariables { get; set; }

        /// <summary>
        /// IntegrationTypeId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-integrationconfiguration.html#cfn-amplifygen3-integrationconfiguration-integrationtypeid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? IntegrationTypeId { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-integrationconfiguration.html#cfn-amplifygen3-integrationconfiguration-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        /// <summary>
        /// ResourceConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-integrationconfiguration.html#cfn-amplifygen3-integrationconfiguration-resourceconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ResourceConfiguration
        /// </summary>
        public Union<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.ResourceConfiguration, BaseFunction>? ResourceConfiguration { get; set; }
    }

    namespace IntegrationConfigurationTypes
    {
        public class BedrockConfiguration : Humidifier.Base.BaseSubResource, IHaveRegionName, IHaveModelId
        {
            /// <summary>
            /// RegionName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-bedrockconfiguration.html#cfn-amplifygen3-integrationconfiguration-bedrockconfiguration-regionname
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RegionName { get; set; }
            /// <summary>
            /// ModelId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-bedrockconfiguration.html#cfn-amplifygen3-integrationconfiguration-bedrockconfiguration-modelid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ModelId { get; set; }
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
            public Union<string, BaseFunction>? ResourceArn { get; set; }
        }

        public class DsqlConfiguration : Humidifier.Base.BaseSubResource, IHaveClusterArn, IHaveDatabaseUser
        {
            /// <summary>
            /// ClusterArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-dsqlconfiguration.html#cfn-amplifygen3-integrationconfiguration-dsqlconfiguration-clusterarn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClusterArn { get; set; }
            /// <summary>
            /// DatabaseUser
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-dsqlconfiguration.html#cfn-amplifygen3-integrationconfiguration-dsqlconfiguration-databaseuser
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DatabaseUser { get; set; }
        }

        public class EnvironmentVariable : Humidifier.Base.BaseSubResource, IHaveType, IHaveKeyOverride, IHaveValue, IHaveKey
        {
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-environmentvariable.html#cfn-amplifygen3-integrationconfiguration-environmentvariable-type
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Type { get; set; }
            /// <summary>
            /// KeyOverride
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-environmentvariable.html#cfn-amplifygen3-integrationconfiguration-environmentvariable-keyoverride
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? KeyOverride { get; set; }
            /// <summary>
            /// Value
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-environmentvariable.html#cfn-amplifygen3-integrationconfiguration-environmentvariable-value
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Value { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-environmentvariable.html#cfn-amplifygen3-integrationconfiguration-environmentvariable-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
        }

        public class ResourceConfiguration : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3IntegrationConfigurationTypesS3ConfigurationS3, IHaveAmplifyGen3IntegrationConfigurationTypesDsqlConfigurationDsql, IHaveAmplifyGen3IntegrationConfigurationTypesCustomConfigurationCustom, IHaveAmplifyGen3IntegrationConfigurationTypesBedrockConfigurationBedrock
        {
            /// <summary>
            /// S3
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-resourceconfiguration.html#cfn-amplifygen3-integrationconfiguration-resourceconfiguration-s3
            /// Required: False
            /// UpdateType: Immutable
            /// Type: S3Configuration
            /// </summary>
            public Union<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.S3Configuration, BaseFunction>? S3 { get; set; }
            /// <summary>
            /// Dsql
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-resourceconfiguration.html#cfn-amplifygen3-integrationconfiguration-resourceconfiguration-dsql
            /// Required: False
            /// UpdateType: Immutable
            /// Type: DsqlConfiguration
            /// </summary>
            public Union<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.DsqlConfiguration, BaseFunction>? Dsql { get; set; }
            /// <summary>
            /// Custom
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-resourceconfiguration.html#cfn-amplifygen3-integrationconfiguration-resourceconfiguration-custom
            /// Required: False
            /// UpdateType: Immutable
            /// Type: CustomConfiguration
            /// </summary>
            public Union<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.CustomConfiguration, BaseFunction>? Custom { get; set; }
            /// <summary>
            /// Bedrock
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-integrationconfiguration-resourceconfiguration.html#cfn-amplifygen3-integrationconfiguration-resourceconfiguration-bedrock
            /// Required: False
            /// UpdateType: Mutable
            /// Type: BedrockConfiguration
            /// </summary>
            public Union<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.BedrockConfiguration, BaseFunction>? Bedrock { get; set; }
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
            public Union<string, BaseFunction>? BucketArn { get; set; }
        }
    }
}