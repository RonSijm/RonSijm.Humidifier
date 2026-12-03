namespace Humidifier.BedrockAgentCore
{
    using global::System.Collections.Generic;
    using PaymentCredentialProviderTypes;

    public class PaymentCredentialProvider : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveCredentialProviderVendor, IHaveBedrockAgentCorePaymentCredentialProviderTypesPaymentProviderConfigurationInputProviderConfigurationInput, IHaveName
    {
        public class Attributes
        {
            public static string CredentialProviderArn =  "CredentialProviderArn" ;
            public static string CreatedTime =  "CreatedTime" ;
            public static string LastUpdatedTime =  "LastUpdatedTime" ;
            public static string ProviderConfigurationOutput =  "ProviderConfigurationOutput" ;
        }

        public override string AWSTypeName { get => AWS.BedrockAgentCore.PaymentCredentialProvider; }

        /// <summary>
        /// CredentialProviderVendor
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-bedrockagentcore-paymentcredentialprovider.html#cfn-bedrockagentcore-paymentcredentialprovider-credentialprovidervendor
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? CredentialProviderVendor { get; set; }
        /// <summary>
        /// ProviderConfigurationInput
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-bedrockagentcore-paymentcredentialprovider.html#cfn-bedrockagentcore-paymentcredentialprovider-providerconfigurationinput
        /// Required: False
        /// UpdateType: Mutable
        /// Type: PaymentProviderConfigurationInput
        /// </summary>
        public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.PaymentProviderConfigurationInput, BaseFunction>? ProviderConfigurationInput { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-bedrockagentcore-paymentcredentialprovider.html#cfn-bedrockagentcore-paymentcredentialprovider-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace PaymentCredentialProviderTypes
    {
        public class AmazonPayConfigurationInput : Humidifier.Base.BaseSubResource, IHaveStoreId, IHaveAuthorizationToken, IHaveAmazonPayRegion, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretReferenceAuthorizationTokenConfig, IHaveEnvironment, IHaveMerchantId, IHaveAuthorizationTokenSource
        {
            /// <summary>
            /// StoreId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput-storeid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? StoreId { get; set; }
            /// <summary>
            /// AuthorizationToken
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput-authorizationtoken
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AuthorizationToken { get; set; }
            /// <summary>
            /// AmazonPayRegion
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput-amazonpayregion
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AmazonPayRegion { get; set; }
            /// <summary>
            /// AuthorizationTokenConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput-authorizationtokenconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretReference
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference, BaseFunction>? AuthorizationTokenConfig { get; set; }
            /// <summary>
            /// Environment
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput-environment
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Environment { get; set; }
            /// <summary>
            /// MerchantId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput-merchantid
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MerchantId { get; set; }
            /// <summary>
            /// AuthorizationTokenSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationinput-authorizationtokensource
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AuthorizationTokenSource { get; set; }
        }

        public class AmazonPayConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveStoreId, IHaveAmazonPayRegion, IHaveAuthorizationTokenJsonKey, IHaveEnvironment, IHaveMerchantId, IHaveAuthorizationTokenSource, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretInfoAuthorizationTokenArn
        {
            /// <summary>
            /// StoreId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput-storeid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? StoreId { get; set; }
            /// <summary>
            /// AmazonPayRegion
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput-amazonpayregion
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AmazonPayRegion { get; set; }
            /// <summary>
            /// AuthorizationTokenJsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput-authorizationtokenjsonkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AuthorizationTokenJsonKey { get; set; }
            /// <summary>
            /// Environment
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput-environment
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Environment { get; set; }
            /// <summary>
            /// MerchantId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput-merchantid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MerchantId { get; set; }
            /// <summary>
            /// AuthorizationTokenSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput-authorizationtokensource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AuthorizationTokenSource { get; set; }
            /// <summary>
            /// AuthorizationTokenArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-amazonpayconfigurationoutput-authorizationtokenarn
            /// Required: True
            /// UpdateType: Mutable
            /// Type: SecretInfo
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretInfo, BaseFunction>? AuthorizationTokenArn { get; set; }
        }

        public class CoinbaseCdpConfigurationInput : Humidifier.Base.BaseSubResource, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretReferenceApiKeySecretConfig, IHaveWalletSecret, IHaveApiKeyId, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretReferenceWalletSecretConfig, IHaveApiKeySecretSource, IHaveWalletSecretSource, IHaveApiKeySecret
        {
            /// <summary>
            /// ApiKeySecretConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput-apikeysecretconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretReference
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference, BaseFunction>? ApiKeySecretConfig { get; set; }
            /// <summary>
            /// WalletSecret
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput-walletsecret
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? WalletSecret { get; set; }
            /// <summary>
            /// ApiKeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput-apikeyid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiKeyId { get; set; }
            /// <summary>
            /// WalletSecretConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput-walletsecretconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretReference
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference, BaseFunction>? WalletSecretConfig { get; set; }
            /// <summary>
            /// ApiKeySecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput-apikeysecretsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiKeySecretSource { get; set; }
            /// <summary>
            /// WalletSecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput-walletsecretsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? WalletSecretSource { get; set; }
            /// <summary>
            /// ApiKeySecret
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationinput-apikeysecret
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiKeySecret { get; set; }
        }

        public class CoinbaseCdpConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveApiKeyId, IHaveWalletSecretJsonKey, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretInfoWalletSecretArn, IHaveApiKeySecretSource, IHaveApiKeySecretJsonKey, IHaveWalletSecretSource, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretInfoApiKeySecretArn
        {
            /// <summary>
            /// ApiKeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput-apikeyid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiKeyId { get; set; }
            /// <summary>
            /// WalletSecretJsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput-walletsecretjsonkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? WalletSecretJsonKey { get; set; }
            /// <summary>
            /// WalletSecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput-walletsecretarn
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretInfo
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretInfo, BaseFunction>? WalletSecretArn { get; set; }
            /// <summary>
            /// ApiKeySecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput-apikeysecretsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiKeySecretSource { get; set; }
            /// <summary>
            /// ApiKeySecretJsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput-apikeysecretjsonkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiKeySecretJsonKey { get; set; }
            /// <summary>
            /// WalletSecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput-walletsecretsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? WalletSecretSource { get; set; }
            /// <summary>
            /// ApiKeySecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-coinbasecdpconfigurationoutput-apikeysecretarn
            /// Required: True
            /// UpdateType: Mutable
            /// Type: SecretInfo
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretInfo, BaseFunction>? ApiKeySecretArn { get; set; }
        }

        public class PayPalConfigurationInput : Humidifier.Base.BaseSubResource, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretReferenceClientSecretConfig, IHaveClientSecret, IHaveClientId, IHaveEnvironment, IHaveClientSecretSource
        {
            /// <summary>
            /// ClientSecretConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paypalconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-paypalconfigurationinput-clientsecretconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretReference
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference, BaseFunction>? ClientSecretConfig { get; set; }
            /// <summary>
            /// ClientSecret
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paypalconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-paypalconfigurationinput-clientsecret
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientSecret { get; set; }
            /// <summary>
            /// ClientId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paypalconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-paypalconfigurationinput-clientid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientId { get; set; }
            /// <summary>
            /// Environment
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paypalconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-paypalconfigurationinput-environment
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Environment { get; set; }
            /// <summary>
            /// ClientSecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paypalconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-paypalconfigurationinput-clientsecretsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientSecretSource { get; set; }
        }

        public class PayPalConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveClientSecretJsonKey, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretInfoClientSecretArn, IHaveClientId, IHaveEnvironment, IHaveClientSecretSource
        {
            /// <summary>
            /// ClientSecretJsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paypalconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-paypalconfigurationoutput-clientsecretjsonkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientSecretJsonKey { get; set; }
            /// <summary>
            /// ClientSecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paypalconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-paypalconfigurationoutput-clientsecretarn
            /// Required: True
            /// UpdateType: Mutable
            /// Type: SecretInfo
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretInfo, BaseFunction>? ClientSecretArn { get; set; }
            /// <summary>
            /// ClientId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paypalconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-paypalconfigurationoutput-clientid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientId { get; set; }
            /// <summary>
            /// Environment
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paypalconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-paypalconfigurationoutput-environment
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Environment { get; set; }
            /// <summary>
            /// ClientSecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paypalconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-paypalconfigurationoutput-clientsecretsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientSecretSource { get; set; }
        }

        public class PaymentProviderConfigurationInput : Humidifier.Base.BaseSubResource, IHaveBedrockAgentCorePaymentCredentialProviderTypesCoinbaseCdpConfigurationInputCoinbaseCdpConfiguration, IHaveBedrockAgentCorePaymentCredentialProviderTypesAmazonPayConfigurationInputAmazonPayConfiguration, IHaveBedrockAgentCorePaymentCredentialProviderTypesPayPalConfigurationInputPayPalConfiguration, IHaveBedrockAgentCorePaymentCredentialProviderTypesStripeConfigurationInputStripeConfiguration, IHaveBedrockAgentCorePaymentCredentialProviderTypesStripePrivyConfigurationInputStripePrivyConfiguration
        {
            /// <summary>
            /// CoinbaseCdpConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationinput-coinbasecdpconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CoinbaseCdpConfigurationInput
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.CoinbaseCdpConfigurationInput, BaseFunction>? CoinbaseCdpConfiguration { get; set; }
            /// <summary>
            /// AmazonPayConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationinput-amazonpayconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AmazonPayConfigurationInput
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.AmazonPayConfigurationInput, BaseFunction>? AmazonPayConfiguration { get; set; }
            /// <summary>
            /// PayPalConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationinput-paypalconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: PayPalConfigurationInput
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.PayPalConfigurationInput, BaseFunction>? PayPalConfiguration { get; set; }
            /// <summary>
            /// StripeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationinput-stripeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: StripeConfigurationInput
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.StripeConfigurationInput, BaseFunction>? StripeConfiguration { get; set; }
            /// <summary>
            /// StripePrivyConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationinput-stripeprivyconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: StripePrivyConfigurationInput
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.StripePrivyConfigurationInput, BaseFunction>? StripePrivyConfiguration { get; set; }
        }

        public class PaymentProviderConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveBedrockAgentCorePaymentCredentialProviderTypesCoinbaseCdpConfigurationOutputCoinbaseCdpConfiguration, IHaveBedrockAgentCorePaymentCredentialProviderTypesAmazonPayConfigurationOutputAmazonPayConfiguration, IHaveBedrockAgentCorePaymentCredentialProviderTypesPayPalConfigurationOutputPayPalConfiguration, IHaveBedrockAgentCorePaymentCredentialProviderTypesStripeConfigurationOutputStripeConfiguration, IHaveBedrockAgentCorePaymentCredentialProviderTypesStripePrivyConfigurationOutputStripePrivyConfiguration
        {
            /// <summary>
            /// CoinbaseCdpConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationoutput-coinbasecdpconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CoinbaseCdpConfigurationOutput
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.CoinbaseCdpConfigurationOutput, BaseFunction>? CoinbaseCdpConfiguration { get; set; }
            /// <summary>
            /// AmazonPayConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationoutput-amazonpayconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AmazonPayConfigurationOutput
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.AmazonPayConfigurationOutput, BaseFunction>? AmazonPayConfiguration { get; set; }
            /// <summary>
            /// PayPalConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationoutput-paypalconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: PayPalConfigurationOutput
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.PayPalConfigurationOutput, BaseFunction>? PayPalConfiguration { get; set; }
            /// <summary>
            /// StripeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationoutput-stripeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: StripeConfigurationOutput
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.StripeConfigurationOutput, BaseFunction>? StripeConfiguration { get; set; }
            /// <summary>
            /// StripePrivyConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-paymentproviderconfigurationoutput-stripeprivyconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: StripePrivyConfigurationOutput
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.StripePrivyConfigurationOutput, BaseFunction>? StripePrivyConfiguration { get; set; }
        }

        public class SecretInfo : Humidifier.Base.BaseSubResource, IHaveSecretArn
        {
            /// <summary>
            /// SecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-secretinfo.html#cfn-bedrockagentcore-paymentcredentialprovider-secretinfo-secretarn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SecretArn { get; set; }
        }

        public class SecretReference : Humidifier.Base.BaseSubResource, IHaveJsonKey, IHaveSecretId
        {
            /// <summary>
            /// JsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-secretreference.html#cfn-bedrockagentcore-paymentcredentialprovider-secretreference-jsonkey
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? JsonKey { get; set; }
            /// <summary>
            /// SecretId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-secretreference.html#cfn-bedrockagentcore-paymentcredentialprovider-secretreference-secretid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SecretId { get; set; }
        }

        public class StripeConfigurationInput : Humidifier.Base.BaseSubResource, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretReferenceRestrictedKeyConfig, IHaveRestrictedKeySource, IHaveRestrictedKey, IHavePublishableKey
        {
            /// <summary>
            /// RestrictedKeyConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeconfigurationinput-restrictedkeyconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretReference
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference, BaseFunction>? RestrictedKeyConfig { get; set; }
            /// <summary>
            /// RestrictedKeySource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeconfigurationinput-restrictedkeysource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RestrictedKeySource { get; set; }
            /// <summary>
            /// RestrictedKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeconfigurationinput-restrictedkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RestrictedKey { get; set; }
            /// <summary>
            /// PublishableKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeconfigurationinput-publishablekey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? PublishableKey { get; set; }
        }

        public class StripeConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveRestrictedKeySource, IHavePublishableKey, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretInfoRestrictedKeyArn, IHaveRestrictedKeyJsonKey
        {
            /// <summary>
            /// RestrictedKeySource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeconfigurationoutput-restrictedkeysource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RestrictedKeySource { get; set; }
            /// <summary>
            /// PublishableKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeconfigurationoutput-publishablekey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? PublishableKey { get; set; }
            /// <summary>
            /// RestrictedKeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeconfigurationoutput-restrictedkeyarn
            /// Required: True
            /// UpdateType: Mutable
            /// Type: SecretInfo
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretInfo, BaseFunction>? RestrictedKeyArn { get; set; }
            /// <summary>
            /// RestrictedKeyJsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeconfigurationoutput-restrictedkeyjsonkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RestrictedKeyJsonKey { get; set; }
        }

        public class StripePrivyConfigurationInput : Humidifier.Base.BaseSubResource, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretReferenceAppSecretConfig, IHaveAuthorizationId, IHaveAuthorizationPrivateKey, IHaveAuthorizationPrivateKeySource, IHaveAppId, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretReferenceAuthorizationPrivateKeyConfig, IHaveAppSecret, IHaveAppSecretSource
        {
            /// <summary>
            /// AppSecretConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput-appsecretconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretReference
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference, BaseFunction>? AppSecretConfig { get; set; }
            /// <summary>
            /// AuthorizationId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput-authorizationid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AuthorizationId { get; set; }
            /// <summary>
            /// AuthorizationPrivateKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput-authorizationprivatekey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AuthorizationPrivateKey { get; set; }
            /// <summary>
            /// AuthorizationPrivateKeySource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput-authorizationprivatekeysource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AuthorizationPrivateKeySource { get; set; }
            /// <summary>
            /// AppId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput-appid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AppId { get; set; }
            /// <summary>
            /// AuthorizationPrivateKeyConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput-authorizationprivatekeyconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretReference
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference, BaseFunction>? AuthorizationPrivateKeyConfig { get; set; }
            /// <summary>
            /// AppSecret
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput-appsecret
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AppSecret { get; set; }
            /// <summary>
            /// AppSecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationinput-appsecretsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AppSecretSource { get; set; }
        }

        public class StripePrivyConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveAuthorizationId, IHaveAuthorizationPrivateKeySource, IHaveAppId, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretInfoAuthorizationPrivateKeyArn, IHaveBedrockAgentCorePaymentCredentialProviderTypesSecretInfoAppSecretArn, IHaveAuthorizationPrivateKeyJsonKey, IHaveAppSecretJsonKey, IHaveAppSecretSource
        {
            /// <summary>
            /// AuthorizationId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput-authorizationid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AuthorizationId { get; set; }
            /// <summary>
            /// AuthorizationPrivateKeySource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput-authorizationprivatekeysource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AuthorizationPrivateKeySource { get; set; }
            /// <summary>
            /// AppId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput-appid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AppId { get; set; }
            /// <summary>
            /// AuthorizationPrivateKeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput-authorizationprivatekeyarn
            /// Required: True
            /// UpdateType: Mutable
            /// Type: SecretInfo
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretInfo, BaseFunction>? AuthorizationPrivateKeyArn { get; set; }
            /// <summary>
            /// AppSecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput-appsecretarn
            /// Required: True
            /// UpdateType: Mutable
            /// Type: SecretInfo
            /// </summary>
            public Union<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretInfo, BaseFunction>? AppSecretArn { get; set; }
            /// <summary>
            /// AuthorizationPrivateKeyJsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput-authorizationprivatekeyjsonkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AuthorizationPrivateKeyJsonKey { get; set; }
            /// <summary>
            /// AppSecretJsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput-appsecretjsonkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AppSecretJsonKey { get; set; }
            /// <summary>
            /// AppSecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput.html#cfn-bedrockagentcore-paymentcredentialprovider-stripeprivyconfigurationoutput-appsecretsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AppSecretSource { get; set; }
        }
    }
}