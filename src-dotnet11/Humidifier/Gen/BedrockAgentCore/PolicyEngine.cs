namespace Humidifier.BedrockAgentCore
{
    using global::System.Collections.Generic;
    using PolicyEngineTypes;

    public class PolicyEngine : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveDescription, IHaveEncryptionKeyArn, IHaveMapOfBedrockAgentCorePolicyEngineTypesPolicyInformationProviderConfigurationPolicyInformationProviderConfiguration, IHaveName
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string StatusReasons =  "StatusReasons" ;
            public static string PolicyEngineId =  "PolicyEngineId" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string PolicyEngineArn =  "PolicyEngineArn" ;
            public static string UpdatedAt =  "UpdatedAt" ;
        }

        public override string AWSTypeName { get => AWS.BedrockAgentCore.PolicyEngine; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-bedrockagentcore-policyengine.html#cfn-bedrockagentcore-policyengine-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }
        /// <summary>
        /// EncryptionKeyArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-bedrockagentcore-policyengine.html#cfn-bedrockagentcore-policyengine-encryptionkeyarn
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? EncryptionKeyArn { get; set; }
        /// <summary>
        /// PolicyInformationProviderConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-bedrockagentcore-policyengine.html#cfn-bedrockagentcore-policyengine-policyinformationproviderconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: Map
        /// ItemType: PolicyInformationProviderConfiguration
        /// </summary>
        public Union<IReadOnlyDictionary<string, Humidifier.BedrockAgentCore.PolicyEngineTypes.PolicyInformationProviderConfiguration>, IReadOnlyDictionary<string, Union<Humidifier.BedrockAgentCore.PolicyEngineTypes.PolicyInformationProviderConfiguration, BaseFunction>>, BaseFunction>? PolicyInformationProviderConfiguration { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-bedrockagentcore-policyengine.html#cfn-bedrockagentcore-policyengine-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace PolicyEngineTypes
    {
        public class ApiKeyCredentialProvider : Humidifier.Base.BaseSubResource, IHaveArn
        {
            /// <summary>
            /// Arn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-policyengine-apikeycredentialprovider.html#cfn-bedrockagentcore-policyengine-apikeycredentialprovider-arn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Arn { get; set; }
        }

        public class PolicyInformationProviderConfiguration : Humidifier.Base.BaseSubResource, IHaveBedrockAgentCorePolicyEngineTypesPolicyInformationProviderCredentialProviderCredentialProvider, IHaveUrl, IHaveJsonDictionaryOfSettings
        {
            /// <summary>
            /// CredentialProvider
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-policyengine-policyinformationproviderconfiguration.html#cfn-bedrockagentcore-policyengine-policyinformationproviderconfiguration-credentialprovider
            /// Required: True
            /// UpdateType: Mutable
            /// Type: PolicyInformationProviderCredentialProvider
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PolicyEngineTypes.PolicyInformationProviderCredentialProvider, BaseFunction>? CredentialProvider { get; set; }
            /// <summary>
            /// Url
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-policyengine-policyinformationproviderconfiguration.html#cfn-bedrockagentcore-policyengine-policyinformationproviderconfiguration-url
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Url { get; set; }
            /// <summary>
            /// Settings
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-policyengine-policyinformationproviderconfiguration.html#cfn-bedrockagentcore-policyengine-policyinformationproviderconfiguration-settings
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Map
            /// PrimitiveItemType: Json
            /// </summary>
            public Union<IReadOnlyDictionary<string, object>, IReadOnlyDictionary<string, Union<object, BaseFunction>>, BaseFunction>? Settings { get; set; }
        }

        public class PolicyInformationProviderCredentialProvider : Humidifier.Base.BaseSubResource, IHaveBedrockAgentCorePolicyEngineTypesApiKeyCredentialProviderApiKey, IHaveIam_Json
        {
            /// <summary>
            /// ApiKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-policyengine-policyinformationprovidercredentialprovider.html#cfn-bedrockagentcore-policyengine-policyinformationprovidercredentialprovider-apikey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ApiKeyCredentialProvider
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PolicyEngineTypes.ApiKeyCredentialProvider, BaseFunction>? ApiKey { get; set; }
            /// <summary>
            /// Iam
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-policyengine-policyinformationprovidercredentialprovider.html#cfn-bedrockagentcore-policyengine-policyinformationprovidercredentialprovider-iam
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? Iam { get; set; }
        }
    }
}