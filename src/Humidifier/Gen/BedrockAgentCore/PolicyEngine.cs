namespace Humidifier.BedrockAgentCore
{
    using global::System.Collections.Generic;
    using PolicyEngineTypes;

    public class PolicyEngine : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveDescription, IHaveEncryptionKeyArn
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
        public dynamic Description { get; set; }
        /// <summary>
        /// EncryptionKeyArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-bedrockagentcore-policyengine.html#cfn-bedrockagentcore-policyengine-encryptionkeyarn
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic EncryptionKeyArn { get; set; }
        /// <summary>
        /// PolicyInformationProviderConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-bedrockagentcore-policyengine.html#cfn-bedrockagentcore-policyengine-policyinformationproviderconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: Map
        /// ItemType: PolicyInformationProviderConfiguration
        /// </summary>
        public Dictionary<string, Humidifier.BedrockAgentCore.PolicyEngineTypes.PolicyInformationProviderConfiguration> PolicyInformationProviderConfiguration { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-bedrockagentcore-policyengine.html#cfn-bedrockagentcore-policyengine-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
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
            public dynamic Arn { get; set; }
        }

        public class PolicyInformationProviderConfiguration : Humidifier.Base.BaseSubResource, IHaveUrl, IHaveSettings
        {
            /// <summary>
            /// CredentialProvider
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-policyengine-policyinformationproviderconfiguration.html#cfn-bedrockagentcore-policyengine-policyinformationproviderconfiguration-credentialprovider
            /// Required: True
            /// UpdateType: Mutable
            /// Type: PolicyInformationProviderCredentialProvider
            /// </summary>
            public Humidifier.BedrockAgentCore.PolicyEngineTypes.PolicyInformationProviderCredentialProvider CredentialProvider { get; set; }
            /// <summary>
            /// Url
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-policyengine-policyinformationproviderconfiguration.html#cfn-bedrockagentcore-policyengine-policyinformationproviderconfiguration-url
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Url { get; set; }
            /// <summary>
            /// Settings
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-policyengine-policyinformationproviderconfiguration.html#cfn-bedrockagentcore-policyengine-policyinformationproviderconfiguration-settings
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Map
            /// PrimitiveItemType: Json
            /// </summary>
            public dynamic Settings { get; set; }
        }

        public class PolicyInformationProviderCredentialProvider : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ApiKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-policyengine-policyinformationprovidercredentialprovider.html#cfn-bedrockagentcore-policyengine-policyinformationprovidercredentialprovider-apikey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ApiKeyCredentialProvider
            /// </summary>
            public Humidifier.BedrockAgentCore.PolicyEngineTypes.ApiKeyCredentialProvider ApiKey { get; set; }
            /// <summary>
            /// Iam
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-policyengine-policyinformationprovidercredentialprovider.html#cfn-bedrockagentcore-policyengine-policyinformationprovidercredentialprovider-iam
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic Iam { get; set; }
        }
    }
}