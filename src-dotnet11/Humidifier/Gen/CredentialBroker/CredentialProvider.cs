namespace Humidifier.CredentialBroker
{
    using global::System.Collections.Generic;
    using CredentialProviderTypes;

    public class CredentialProvider : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveCredentialBrokerCredentialProviderTypesCredentialProviderConfigurationInputProviderConfigurationInput, IHaveCredentialProviderPoolIdentifier, IHaveName
    {
        public class Attributes
        {
            public static string CreatedAt =  "CreatedAt" ;
            public static string Status =  "Status" ;
            public static string ProviderType =  "ProviderType" ;
            public static string UpdatedAt =  "UpdatedAt" ;
            public static string ProviderConfiguration =  "ProviderConfiguration" ;
            public static string CredentialProviderIdentifier =  "CredentialProviderIdentifier" ;
            public static string CredentialProviderArn =  "CredentialProviderArn" ;
        }

        public override string AWSTypeName { get => AWS.CredentialBroker.CredentialProvider; }

        /// <summary>
        /// ProviderConfigurationInput
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-credentialbroker-credentialprovider.html#cfn-credentialbroker-credentialprovider-providerconfigurationinput
        /// Required: True
        /// UpdateType: Mutable
        /// Type: CredentialProviderConfigurationInput
        /// </summary>
        [Required]
        public Union<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput, BaseFunction>? ProviderConfigurationInput { get; set; }

        /// <summary>
        /// CredentialProviderPoolIdentifier
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-credentialbroker-credentialprovider.html#cfn-credentialbroker-credentialprovider-credentialproviderpoolidentifier
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? CredentialProviderPoolIdentifier { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-credentialbroker-credentialprovider.html#cfn-credentialbroker-credentialprovider-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace CredentialProviderTypes
    {
        public class ApiKeyCredentialProviderConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesApiKeySecretInputApiKeySecretInput
        {
            /// <summary>
            /// ApiKeySecretInput
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeycredentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-apikeycredentialproviderconfigurationinput-apikeysecretinput
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ApiKeySecretInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput, BaseFunction>? ApiKeySecretInput { get; set; }
        }

        public class ApiKeyCredentialProviderConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesApiKeySecretOutputApiKeySecretOutput
        {
            /// <summary>
            /// ApiKeySecretOutput
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeycredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-apikeycredentialproviderconfigurationoutput-apikeysecretoutput
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ApiKeySecretOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretOutput, BaseFunction>? ApiKeySecretOutput { get; set; }
        }

        public class ApiKeySecretInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesSecretReferenceApiKeySecretReference, IHaveApiKey
        {
            /// <summary>
            /// ApiKeySecretReference
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeysecretinput.html#cfn-credentialbroker-credentialprovider-apikeysecretinput-apikeysecretreference
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretReference
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference, BaseFunction>? ApiKeySecretReference { get; set; }
            /// <summary>
            /// ApiKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeysecretinput.html#cfn-credentialbroker-credentialprovider-apikeysecretinput-apikey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiKey { get; set; }
        }

        public class ApiKeySecretOutput : Humidifier.Base.BaseSubResource, IHaveApiKeySecretSource, IHaveApiKeySecretJsonKey, IHaveApiKeySecretArn
        {
            /// <summary>
            /// ApiKeySecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeysecretoutput.html#cfn-credentialbroker-credentialprovider-apikeysecretoutput-apikeysecretsource
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiKeySecretSource { get; set; }
            /// <summary>
            /// ApiKeySecretJsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeysecretoutput.html#cfn-credentialbroker-credentialprovider-apikeysecretoutput-apikeysecretjsonkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiKeySecretJsonKey { get; set; }
            /// <summary>
            /// ApiKeySecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeysecretoutput.html#cfn-credentialbroker-credentialprovider-apikeysecretoutput-apikeysecretarn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiKeySecretArn { get; set; }
        }

        public class AtlassianOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationInputClientAuthenticationConfiguration
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-atlassianoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-atlassianoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
        }

        public class AtlassianOAuthConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationOutputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthDiscoveryOauthDiscovery
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-atlassianoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-atlassianoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-atlassianoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-atlassianoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery, BaseFunction>? OauthDiscovery { get; set; }
        }

        public class AuthorizationServerMetadata : Humidifier.Base.BaseSubResource, IHaveTokenEndpoint, IHaveIssuer, IHaveAuthorizationEndpoint
        {
            /// <summary>
            /// TokenEndpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-authorizationservermetadata.html#cfn-credentialbroker-credentialprovider-authorizationservermetadata-tokenendpoint
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TokenEndpoint { get; set; }
            /// <summary>
            /// Issuer
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-authorizationservermetadata.html#cfn-credentialbroker-credentialprovider-authorizationservermetadata-issuer
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Issuer { get; set; }
            /// <summary>
            /// AuthorizationEndpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-authorizationservermetadata.html#cfn-credentialbroker-credentialprovider-authorizationservermetadata-authorizationendpoint
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AuthorizationEndpoint { get; set; }
        }

        public class ClientAuthenticationConfigurationInput : Humidifier.Base.BaseSubResource, IHaveClientAuthenticationMethod, IHaveClientId, IHaveCredentialBrokerCredentialProviderTypesClientSecretInputClientSecret
        {
            /// <summary>
            /// ClientAuthenticationMethod
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationinput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationinput-clientauthenticationmethod
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientAuthenticationMethod { get; set; }
            /// <summary>
            /// ClientId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationinput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationinput-clientid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientId { get; set; }
            /// <summary>
            /// ClientSecret
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationinput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationinput-clientsecret
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientSecretInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput, BaseFunction>? ClientSecret { get; set; }
        }

        public class ClientAuthenticationConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveClientSecretArn, IHaveClientAuthenticationMethod, IHaveClientId, IHaveClientSecretSource, IHaveClientSecretJsonKey
        {
            /// <summary>
            /// ClientSecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput-clientsecretarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientSecretArn { get; set; }
            /// <summary>
            /// ClientAuthenticationMethod
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput-clientauthenticationmethod
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientAuthenticationMethod { get; set; }
            /// <summary>
            /// ClientId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput-clientid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientId { get; set; }
            /// <summary>
            /// ClientSecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput-clientsecretsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientSecretSource { get; set; }
            /// <summary>
            /// ClientSecretJsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput-clientsecretjsonkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientSecretJsonKey { get; set; }
        }

        public class ClientSecretInput : Humidifier.Base.BaseSubResource, IHaveClientSecret, IHaveCredentialBrokerCredentialProviderTypesSecretReferenceClientSecretReference
        {
            /// <summary>
            /// ClientSecret
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientsecretinput.html#cfn-credentialbroker-credentialprovider-clientsecretinput-clientsecret
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientSecret { get; set; }
            /// <summary>
            /// ClientSecretReference
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientsecretinput.html#cfn-credentialbroker-credentialprovider-clientsecretinput-clientsecretreference
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretReference
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference, BaseFunction>? ClientSecretReference { get; set; }
        }

        public class CognitoOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveUserPoolId, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationInputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOnBehalfOfTokenExchangeConfigurationInputOnBehalfOfTokenExchangeConfiguration, IHaveCognitoRegion
        {
            /// <summary>
            /// UserPoolId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationinput-userpoolid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? UserPoolId { get; set; }
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationinput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationInput, BaseFunction>? OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// CognitoRegion
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationinput-cognitoregion
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CognitoRegion { get; set; }
        }

        public class CognitoOAuthConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationOutputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOnBehalfOfTokenExchangeConfigurationOutputOnBehalfOfTokenExchangeConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthDiscoveryOauthDiscovery
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationoutput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationOutput, BaseFunction>? OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery, BaseFunction>? OauthDiscovery { get; set; }
        }

        public class CredentialProviderConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesApiKeyCredentialProviderConfigurationInputApiKeyConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthCredentialProviderConfigurationInputOauthConfiguration
        {
            /// <summary>
            /// ApiKeyConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-credentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-credentialproviderconfigurationinput-apikeyconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ApiKeyCredentialProviderConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeyCredentialProviderConfigurationInput, BaseFunction>? ApiKeyConfiguration { get; set; }
            /// <summary>
            /// OauthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-credentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-credentialproviderconfigurationinput-oauthconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthCredentialProviderConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthCredentialProviderConfigurationInput, BaseFunction>? OauthConfiguration { get; set; }
        }

        public class CredentialProviderConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesApiKeyCredentialProviderConfigurationOutputApiKeyConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthCredentialProviderConfigurationOutputOauthConfiguration
        {
            /// <summary>
            /// ApiKeyConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-credentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-credentialproviderconfigurationoutput-apikeyconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ApiKeyCredentialProviderConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeyCredentialProviderConfigurationOutput, BaseFunction>? ApiKeyConfiguration { get; set; }
            /// <summary>
            /// OauthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-credentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-credentialproviderconfigurationoutput-oauthconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthCredentialProviderConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthCredentialProviderConfigurationOutput, BaseFunction>? OauthConfiguration { get; set; }
        }

        public class CustomOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationInputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOnBehalfOfTokenExchangeConfigurationInputOnBehalfOfTokenExchangeConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthDiscoveryOauthDiscovery
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationinput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationInput, BaseFunction>? OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationinput-oauthdiscovery
            /// Required: True
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery, BaseFunction>? OauthDiscovery { get; set; }
        }

        public class CustomOAuthConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationOutputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOnBehalfOfTokenExchangeConfigurationOutputOnBehalfOfTokenExchangeConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthDiscoveryOauthDiscovery
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationoutput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationOutput, BaseFunction>? OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery, BaseFunction>? OauthDiscovery { get; set; }
        }

        public class CustomerManagedEncryption : Humidifier.Base.BaseSubResource, IHaveKmsKeyIdentifier
        {
            /// <summary>
            /// KmsKeyIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customermanagedencryption.html#cfn-credentialbroker-credentialprovider-customermanagedencryption-kmskeyidentifier
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? KmsKeyIdentifier { get; set; }
        }

        public class EncryptionConfiguration : Humidifier.Base.BaseSubResource, IHaveServiceManaged_Json, IHaveCredentialBrokerCredentialProviderTypesCustomerManagedEncryptionCustomerManaged
        {
            /// <summary>
            /// ServiceManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-encryptionconfiguration.html#cfn-credentialbroker-credentialprovider-encryptionconfiguration-servicemanaged
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? ServiceManaged { get; set; }
            /// <summary>
            /// CustomerManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-encryptionconfiguration.html#cfn-credentialbroker-credentialprovider-encryptionconfiguration-customermanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomerManagedEncryption
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption, BaseFunction>? CustomerManaged { get; set; }
        }

        public class GithubOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationInputClientAuthenticationConfiguration
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-githuboauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-githuboauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
        }

        public class GithubOAuthConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationOutputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthDiscoveryOauthDiscovery
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-githuboauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-githuboauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-githuboauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-githuboauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery, BaseFunction>? OauthDiscovery { get; set; }
        }

        public class GoogleOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationInputClientAuthenticationConfiguration
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-googleoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-googleoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
        }

        public class GoogleOAuthConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationOutputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthDiscoveryOauthDiscovery
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-googleoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-googleoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-googleoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-googleoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery, BaseFunction>? OauthDiscovery { get; set; }
        }

        public class LinkedinOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationInputClientAuthenticationConfiguration
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-linkedinoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-linkedinoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
        }

        public class LinkedinOAuthConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationOutputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthDiscoveryOauthDiscovery
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-linkedinoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-linkedinoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-linkedinoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-linkedinoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery, BaseFunction>? OauthDiscovery { get; set; }
        }

        public class MicrosoftOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveTenantId, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationInputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOnBehalfOfTokenExchangeConfigurationInputOnBehalfOfTokenExchangeConfiguration
        {
            /// <summary>
            /// TenantId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationinput-tenantid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TenantId { get; set; }
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationinput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationInput, BaseFunction>? OnBehalfOfTokenExchangeConfiguration { get; set; }
        }

        public class MicrosoftOAuthConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationOutputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOnBehalfOfTokenExchangeConfigurationOutputOnBehalfOfTokenExchangeConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthDiscoveryOauthDiscovery
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationOutput, BaseFunction>? OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery, BaseFunction>? OauthDiscovery { get; set; }
        }

        public class OAuthCredentialProviderConfigurationInput : Humidifier.Base.BaseSubResource, IHaveStringListOfAllowedGrantTypes, IHaveCredentialBrokerCredentialProviderTypesProviderEncryptionConfigurationProviderEncryptionConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthVendorConfigurationInputVendorConfigurationInput, IHaveStringListOfAllowedSessionBindingUrls
        {
            /// <summary>
            /// AllowedGrantTypes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput-allowedgranttypes
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? AllowedGrantTypes { get; set; }
            /// <summary>
            /// ProviderEncryptionConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput-providerencryptionconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ProviderEncryptionConfiguration
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ProviderEncryptionConfiguration, BaseFunction>? ProviderEncryptionConfiguration { get; set; }
            /// <summary>
            /// VendorConfigurationInput
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput-vendorconfigurationinput
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthVendorConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthVendorConfigurationInput, BaseFunction>? VendorConfigurationInput { get; set; }
            /// <summary>
            /// AllowedSessionBindingUrls
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput-allowedsessionbindingurls
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? AllowedSessionBindingUrls { get; set; }
        }

        public class OAuthCredentialProviderConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveIdentityCenterApplicationArn, IHaveCredentialBrokerCredentialProviderTypesOAuthVendorConfigurationOutputVendorConfigurationOutput, IHaveCredentialBrokerCredentialProviderTypesEncryptionConfigurationEncryptionConfiguration, IHaveStringListOfCallbackUrls, IHaveEncryptionSource, IHaveStringListOfAllowedGrantTypes, IHaveStringListOfAllowedSessionBindingUrls, IHaveIdcInstanceArn
        {
            /// <summary>
            /// IdentityCenterApplicationArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-identitycenterapplicationarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? IdentityCenterApplicationArn { get; set; }
            /// <summary>
            /// VendorConfigurationOutput
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-vendorconfigurationoutput
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthVendorConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthVendorConfigurationOutput, BaseFunction>? VendorConfigurationOutput { get; set; }
            /// <summary>
            /// EncryptionConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-encryptionconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: EncryptionConfiguration
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.EncryptionConfiguration, BaseFunction>? EncryptionConfiguration { get; set; }
            /// <summary>
            /// CallbackUrls
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-callbackurls
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? CallbackUrls { get; set; }
            /// <summary>
            /// EncryptionSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-encryptionsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? EncryptionSource { get; set; }
            /// <summary>
            /// AllowedGrantTypes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-allowedgranttypes
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? AllowedGrantTypes { get; set; }
            /// <summary>
            /// AllowedSessionBindingUrls
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-allowedsessionbindingurls
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? AllowedSessionBindingUrls { get; set; }
            /// <summary>
            /// IdcInstanceArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-idcinstancearn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? IdcInstanceArn { get; set; }
        }

        public class OAuthDiscovery : Humidifier.Base.BaseSubResource, IHaveDiscoveryUrl, IHaveCredentialBrokerCredentialProviderTypesAuthorizationServerMetadataAuthorizationServerMetadata
        {
            /// <summary>
            /// DiscoveryUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthdiscovery.html#cfn-credentialbroker-credentialprovider-oauthdiscovery-discoveryurl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DiscoveryUrl { get; set; }
            /// <summary>
            /// AuthorizationServerMetadata
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthdiscovery.html#cfn-credentialbroker-credentialprovider-oauthdiscovery-authorizationservermetadata
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AuthorizationServerMetadata
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata, BaseFunction>? AuthorizationServerMetadata { get; set; }
        }

        public class OAuthVendorConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesGoogleOAuthConfigurationInputGoogleConfiguration, IHaveCredentialBrokerCredentialProviderTypesMicrosoftOAuthConfigurationInputMicrosoftConfiguration, IHaveCredentialBrokerCredentialProviderTypesGithubOAuthConfigurationInputGithubConfiguration, IHaveCredentialBrokerCredentialProviderTypesSalesforceOAuthConfigurationInputSalesforceConfiguration, IHaveCredentialBrokerCredentialProviderTypesOktaOAuthConfigurationInputOktaConfiguration, IHaveCredentialBrokerCredentialProviderTypesCustomOAuthConfigurationInputCustomConfiguration, IHaveCredentialBrokerCredentialProviderTypesCognitoOAuthConfigurationInputCognitoConfiguration, IHaveCredentialBrokerCredentialProviderTypesSlackOAuthConfigurationInputSlackConfiguration, IHaveCredentialBrokerCredentialProviderTypesAtlassianOAuthConfigurationInputAtlassianConfiguration, IHaveCredentialBrokerCredentialProviderTypesLinkedinOAuthConfigurationInputLinkedinConfiguration
        {
            /// <summary>
            /// GoogleConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-googleconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GoogleOAuthConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.GoogleOAuthConfigurationInput, BaseFunction>? GoogleConfiguration { get; set; }
            /// <summary>
            /// MicrosoftConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-microsoftconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MicrosoftOAuthConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.MicrosoftOAuthConfigurationInput, BaseFunction>? MicrosoftConfiguration { get; set; }
            /// <summary>
            /// GithubConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-githubconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GithubOAuthConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.GithubOAuthConfigurationInput, BaseFunction>? GithubConfiguration { get; set; }
            /// <summary>
            /// SalesforceConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-salesforceconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SalesforceOAuthConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.SalesforceOAuthConfigurationInput, BaseFunction>? SalesforceConfiguration { get; set; }
            /// <summary>
            /// OktaConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-oktaconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OktaOAuthConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OktaOAuthConfigurationInput, BaseFunction>? OktaConfiguration { get; set; }
            /// <summary>
            /// CustomConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-customconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomOAuthConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.CustomOAuthConfigurationInput, BaseFunction>? CustomConfiguration { get; set; }
            /// <summary>
            /// CognitoConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-cognitoconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CognitoOAuthConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.CognitoOAuthConfigurationInput, BaseFunction>? CognitoConfiguration { get; set; }
            /// <summary>
            /// SlackConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-slackconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SlackOAuthConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.SlackOAuthConfigurationInput, BaseFunction>? SlackConfiguration { get; set; }
            /// <summary>
            /// AtlassianConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-atlassianconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AtlassianOAuthConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.AtlassianOAuthConfigurationInput, BaseFunction>? AtlassianConfiguration { get; set; }
            /// <summary>
            /// LinkedinConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-linkedinconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: LinkedinOAuthConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.LinkedinOAuthConfigurationInput, BaseFunction>? LinkedinConfiguration { get; set; }
        }

        public class OAuthVendorConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesGoogleOAuthConfigurationOutputGoogleConfiguration, IHaveCredentialBrokerCredentialProviderTypesMicrosoftOAuthConfigurationOutputMicrosoftConfiguration, IHaveCredentialBrokerCredentialProviderTypesGithubOAuthConfigurationOutputGithubConfiguration, IHaveCredentialBrokerCredentialProviderTypesSalesforceOAuthConfigurationOutputSalesforceConfiguration, IHaveCredentialBrokerCredentialProviderTypesOktaOAuthConfigurationOutputOktaConfiguration, IHaveCredentialBrokerCredentialProviderTypesCustomOAuthConfigurationOutputCustomConfiguration, IHaveCredentialBrokerCredentialProviderTypesCognitoOAuthConfigurationOutputCognitoConfiguration, IHaveCredentialBrokerCredentialProviderTypesSlackOAuthConfigurationOutputSlackConfiguration, IHaveCredentialBrokerCredentialProviderTypesAtlassianOAuthConfigurationOutputAtlassianConfiguration, IHaveCredentialBrokerCredentialProviderTypesLinkedinOAuthConfigurationOutputLinkedinConfiguration
        {
            /// <summary>
            /// GoogleConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-googleconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GoogleOAuthConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.GoogleOAuthConfigurationOutput, BaseFunction>? GoogleConfiguration { get; set; }
            /// <summary>
            /// MicrosoftConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-microsoftconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MicrosoftOAuthConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.MicrosoftOAuthConfigurationOutput, BaseFunction>? MicrosoftConfiguration { get; set; }
            /// <summary>
            /// GithubConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-githubconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GithubOAuthConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.GithubOAuthConfigurationOutput, BaseFunction>? GithubConfiguration { get; set; }
            /// <summary>
            /// SalesforceConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-salesforceconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SalesforceOAuthConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.SalesforceOAuthConfigurationOutput, BaseFunction>? SalesforceConfiguration { get; set; }
            /// <summary>
            /// OktaConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-oktaconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OktaOAuthConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OktaOAuthConfigurationOutput, BaseFunction>? OktaConfiguration { get; set; }
            /// <summary>
            /// CustomConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-customconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomOAuthConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.CustomOAuthConfigurationOutput, BaseFunction>? CustomConfiguration { get; set; }
            /// <summary>
            /// CognitoConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-cognitoconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CognitoOAuthConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.CognitoOAuthConfigurationOutput, BaseFunction>? CognitoConfiguration { get; set; }
            /// <summary>
            /// SlackConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-slackconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SlackOAuthConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.SlackOAuthConfigurationOutput, BaseFunction>? SlackConfiguration { get; set; }
            /// <summary>
            /// AtlassianConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-atlassianconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AtlassianOAuthConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.AtlassianOAuthConfigurationOutput, BaseFunction>? AtlassianConfiguration { get; set; }
            /// <summary>
            /// LinkedinConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-linkedinconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: LinkedinOAuthConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.LinkedinOAuthConfigurationOutput, BaseFunction>? LinkedinConfiguration { get; set; }
        }

        public class OktaOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationInputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOnBehalfOfTokenExchangeConfigurationInputOnBehalfOfTokenExchangeConfiguration, IHaveOktaDomain
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationinput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationInput, BaseFunction>? OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OktaDomain
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationinput-oktadomain
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? OktaDomain { get; set; }
        }

        public class OktaOAuthConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationOutputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOnBehalfOfTokenExchangeConfigurationOutputOnBehalfOfTokenExchangeConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthDiscoveryOauthDiscovery
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationoutput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationOutput, BaseFunction>? OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery, BaseFunction>? OauthDiscovery { get; set; }
        }

        public class OnBehalfOfTokenExchangeConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesTokenExchangeRequesterConfigurationInputTokenExchangeRequesterConfiguration, IHaveCredentialBrokerCredentialProviderTypesSubjectTokenSourceConfigurationSubjectTokenSource, IHaveCredentialBrokerCredentialProviderTypesTokenExchangeActorConfigurationInputTokenExchangeActorConfiguration
        {
            /// <summary>
            /// TokenExchangeRequesterConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput-tokenexchangerequesterconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TokenExchangeRequesterConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeRequesterConfigurationInput, BaseFunction>? TokenExchangeRequesterConfiguration { get; set; }
            /// <summary>
            /// SubjectTokenSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput-subjecttokensource
            /// Required: True
            /// UpdateType: Mutable
            /// Type: SubjectTokenSourceConfiguration
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.SubjectTokenSourceConfiguration, BaseFunction>? SubjectTokenSource { get; set; }
            /// <summary>
            /// TokenExchangeActorConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput-tokenexchangeactorconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TokenExchangeActorConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeActorConfigurationInput, BaseFunction>? TokenExchangeActorConfiguration { get; set; }
        }

        public class OnBehalfOfTokenExchangeConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesTokenExchangeRequesterConfigurationOutputTokenExchangeRequesterConfiguration, IHaveCredentialBrokerCredentialProviderTypesSubjectTokenSourceConfigurationSubjectTokenSource, IHaveCredentialBrokerCredentialProviderTypesTokenExchangeActorConfigurationOutputTokenExchangeActorConfiguration
        {
            /// <summary>
            /// TokenExchangeRequesterConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput-tokenexchangerequesterconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TokenExchangeRequesterConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeRequesterConfigurationOutput, BaseFunction>? TokenExchangeRequesterConfiguration { get; set; }
            /// <summary>
            /// SubjectTokenSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput-subjecttokensource
            /// Required: True
            /// UpdateType: Mutable
            /// Type: SubjectTokenSourceConfiguration
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.SubjectTokenSourceConfiguration, BaseFunction>? SubjectTokenSource { get; set; }
            /// <summary>
            /// TokenExchangeActorConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput-tokenexchangeactorconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TokenExchangeActorConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeActorConfigurationOutput, BaseFunction>? TokenExchangeActorConfiguration { get; set; }
        }

        public class ProviderEncryptionConfiguration : Humidifier.Base.BaseSubResource, IHaveInheritFromPool_Json, IHaveCredentialBrokerCredentialProviderTypesCustomerManagedEncryptionCustomerManaged
        {
            /// <summary>
            /// InheritFromPool
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-providerencryptionconfiguration.html#cfn-credentialbroker-credentialprovider-providerencryptionconfiguration-inheritfrompool
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? InheritFromPool { get; set; }
            /// <summary>
            /// CustomerManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-providerencryptionconfiguration.html#cfn-credentialbroker-credentialprovider-providerencryptionconfiguration-customermanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomerManagedEncryption
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption, BaseFunction>? CustomerManaged { get; set; }
        }

        public class SalesforceOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveInstanceUrl, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationInputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOnBehalfOfTokenExchangeConfigurationInputOnBehalfOfTokenExchangeConfiguration
        {
            /// <summary>
            /// InstanceUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationinput-instanceurl
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? InstanceUrl { get; set; }
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationinput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationInput, BaseFunction>? OnBehalfOfTokenExchangeConfiguration { get; set; }
        }

        public class SalesforceOAuthConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationOutputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOnBehalfOfTokenExchangeConfigurationOutputOnBehalfOfTokenExchangeConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthDiscoveryOauthDiscovery
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationOutput, BaseFunction>? OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery, BaseFunction>? OauthDiscovery { get; set; }
        }

        public class SecretReference : Humidifier.Base.BaseSubResource, IHaveJsonKey, IHaveSecretId
        {
            /// <summary>
            /// JsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-secretreference.html#cfn-credentialbroker-credentialprovider-secretreference-jsonkey
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? JsonKey { get; set; }
            /// <summary>
            /// SecretId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-secretreference.html#cfn-credentialbroker-credentialprovider-secretreference-secretid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SecretId { get; set; }
        }

        public class SlackOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationInputClientAuthenticationConfiguration
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-slackoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-slackoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
        }

        public class SlackOAuthConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationOutputClientAuthenticationConfiguration, IHaveCredentialBrokerCredentialProviderTypesOAuthDiscoveryOauthDiscovery
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-slackoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-slackoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput, BaseFunction>? ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-slackoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-slackoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery, BaseFunction>? OauthDiscovery { get; set; }
        }

        public class SubjectTokenSourceConfiguration : Humidifier.Base.BaseSubResource, IHaveIamIdentityCenter_Json, IHaveCredentialProviderSelf_Json, IHaveCredentialProvider
        {
            /// <summary>
            /// IamIdentityCenter
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-subjecttokensourceconfiguration.html#cfn-credentialbroker-credentialprovider-subjecttokensourceconfiguration-iamidentitycenter
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? IamIdentityCenter { get; set; }
            /// <summary>
            /// CredentialProviderSelf
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-subjecttokensourceconfiguration.html#cfn-credentialbroker-credentialprovider-subjecttokensourceconfiguration-credentialproviderself
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? CredentialProviderSelf { get; set; }
            /// <summary>
            /// CredentialProvider
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-subjecttokensourceconfiguration.html#cfn-credentialbroker-credentialprovider-subjecttokensourceconfiguration-credentialprovider
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CredentialProvider { get; set; }
        }

        public class TokenExchangeActorConfigurationInput : Humidifier.Base.BaseSubResource, IHaveActorTokenContent, IHaveStringListOfActorTokenScopes
        {
            /// <summary>
            /// ActorTokenContent
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangeactorconfigurationinput.html#cfn-credentialbroker-credentialprovider-tokenexchangeactorconfigurationinput-actortokencontent
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ActorTokenContent { get; set; }
            /// <summary>
            /// ActorTokenScopes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangeactorconfigurationinput.html#cfn-credentialbroker-credentialprovider-tokenexchangeactorconfigurationinput-actortokenscopes
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? ActorTokenScopes { get; set; }
        }

        public class TokenExchangeActorConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveActorTokenContent, IHaveStringListOfActorTokenScopes
        {
            /// <summary>
            /// ActorTokenContent
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangeactorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-tokenexchangeactorconfigurationoutput-actortokencontent
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ActorTokenContent { get; set; }
            /// <summary>
            /// ActorTokenScopes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangeactorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-tokenexchangeactorconfigurationoutput-actortokenscopes
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? ActorTokenScopes { get; set; }
        }

        public class TokenExchangeRequesterConfigurationInput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationInputRequesterClientAuthenticationConfiguration, IHaveNoClient_Json
        {
            /// <summary>
            /// RequesterClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationinput.html#cfn-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationinput-requesterclientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput, BaseFunction>? RequesterClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// NoClient
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationinput.html#cfn-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationinput-noclient
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? NoClient { get; set; }
        }

        public class TokenExchangeRequesterConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveCredentialBrokerCredentialProviderTypesClientAuthenticationConfigurationOutputRequesterClientAuthenticationConfiguration, IHaveNoClient_Json
        {
            /// <summary>
            /// RequesterClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationoutput.html#cfn-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationoutput-requesterclientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput, BaseFunction>? RequesterClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// NoClient
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationoutput.html#cfn-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationoutput-noclient
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? NoClient { get; set; }
        }
    }
}