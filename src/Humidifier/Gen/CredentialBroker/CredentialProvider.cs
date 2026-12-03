namespace Humidifier.CredentialBroker
{
    using global::System.Collections.Generic;
    using CredentialProviderTypes;

    public class CredentialProvider : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags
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
        public Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput ProviderConfigurationInput { get; set; }

        /// <summary>
        /// CredentialProviderPoolIdentifier
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-credentialbroker-credentialprovider.html#cfn-credentialbroker-credentialprovider-credentialproviderpoolidentifier
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic CredentialProviderPoolIdentifier { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-credentialbroker-credentialprovider.html#cfn-credentialbroker-credentialprovider-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace CredentialProviderTypes
    {
        public class ApiKeyCredentialProviderConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ApiKeySecretInput
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeycredentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-apikeycredentialproviderconfigurationinput-apikeysecretinput
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ApiKeySecretInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput ApiKeySecretInput { get; set; }
        }

        public class ApiKeyCredentialProviderConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ApiKeySecretOutput
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeycredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-apikeycredentialproviderconfigurationoutput-apikeysecretoutput
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ApiKeySecretOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretOutput ApiKeySecretOutput { get; set; }
        }

        public class ApiKeySecretInput : Humidifier.Base.BaseSubResource, IHaveApiKey
        {
            /// <summary>
            /// ApiKeySecretReference
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeysecretinput.html#cfn-credentialbroker-credentialprovider-apikeysecretinput-apikeysecretreference
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretReference
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference ApiKeySecretReference { get; set; }
            /// <summary>
            /// ApiKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeysecretinput.html#cfn-credentialbroker-credentialprovider-apikeysecretinput-apikey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ApiKey { get; set; }
        }

        public class ApiKeySecretOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ApiKeySecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeysecretoutput.html#cfn-credentialbroker-credentialprovider-apikeysecretoutput-apikeysecretsource
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ApiKeySecretSource { get; set; }
            /// <summary>
            /// ApiKeySecretJsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeysecretoutput.html#cfn-credentialbroker-credentialprovider-apikeysecretoutput-apikeysecretjsonkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ApiKeySecretJsonKey { get; set; }
            /// <summary>
            /// ApiKeySecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-apikeysecretoutput.html#cfn-credentialbroker-credentialprovider-apikeysecretoutput-apikeysecretarn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ApiKeySecretArn { get; set; }
        }

        public class AtlassianOAuthConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-atlassianoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-atlassianoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }
        }

        public class AtlassianOAuthConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-atlassianoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-atlassianoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-atlassianoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-atlassianoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery OauthDiscovery { get; set; }
        }

        public class AuthorizationServerMetadata : Humidifier.Base.BaseSubResource, IHaveIssuer, IHaveAuthorizationEndpoint, IHaveTokenEndpoint
        {
            /// <summary>
            /// TokenEndpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-authorizationservermetadata.html#cfn-credentialbroker-credentialprovider-authorizationservermetadata-tokenendpoint
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TokenEndpoint { get; set; }
            /// <summary>
            /// Issuer
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-authorizationservermetadata.html#cfn-credentialbroker-credentialprovider-authorizationservermetadata-issuer
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Issuer { get; set; }
            /// <summary>
            /// AuthorizationEndpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-authorizationservermetadata.html#cfn-credentialbroker-credentialprovider-authorizationservermetadata-authorizationendpoint
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic AuthorizationEndpoint { get; set; }
        }

        public class ClientAuthenticationConfigurationInput : Humidifier.Base.BaseSubResource, IHaveClientId
        {
            /// <summary>
            /// ClientAuthenticationMethod
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationinput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationinput-clientauthenticationmethod
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ClientAuthenticationMethod { get; set; }
            /// <summary>
            /// ClientId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationinput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationinput-clientid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ClientId { get; set; }
            /// <summary>
            /// ClientSecret
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationinput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationinput-clientsecret
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientSecretInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput ClientSecret { get; set; }
        }

        public class ClientAuthenticationConfigurationOutput : Humidifier.Base.BaseSubResource, IHaveClientId
        {
            /// <summary>
            /// ClientSecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput-clientsecretarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ClientSecretArn { get; set; }
            /// <summary>
            /// ClientAuthenticationMethod
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput-clientauthenticationmethod
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ClientAuthenticationMethod { get; set; }
            /// <summary>
            /// ClientId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput-clientid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ClientId { get; set; }
            /// <summary>
            /// ClientSecretSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput-clientsecretsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ClientSecretSource { get; set; }
            /// <summary>
            /// ClientSecretJsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput.html#cfn-credentialbroker-credentialprovider-clientauthenticationconfigurationoutput-clientsecretjsonkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ClientSecretJsonKey { get; set; }
        }

        public class ClientSecretInput : Humidifier.Base.BaseSubResource, IHaveClientSecret
        {
            /// <summary>
            /// ClientSecret
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientsecretinput.html#cfn-credentialbroker-credentialprovider-clientsecretinput-clientsecret
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ClientSecret { get; set; }
            /// <summary>
            /// ClientSecretReference
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-clientsecretinput.html#cfn-credentialbroker-credentialprovider-clientsecretinput-clientsecretreference
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretReference
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference ClientSecretReference { get; set; }
        }

        public class CognitoOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveUserPoolId
        {
            /// <summary>
            /// UserPoolId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationinput-userpoolid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic UserPoolId { get; set; }
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationinput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationInput OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// CognitoRegion
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationinput-cognitoregion
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic CognitoRegion { get; set; }
        }

        public class CognitoOAuthConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationoutput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationOutput OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-cognitooauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-cognitooauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery OauthDiscovery { get; set; }
        }

        public class CredentialProviderConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ApiKeyConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-credentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-credentialproviderconfigurationinput-apikeyconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ApiKeyCredentialProviderConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeyCredentialProviderConfigurationInput ApiKeyConfiguration { get; set; }
            /// <summary>
            /// OauthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-credentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-credentialproviderconfigurationinput-oauthconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthCredentialProviderConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthCredentialProviderConfigurationInput OauthConfiguration { get; set; }
        }

        public class CredentialProviderConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ApiKeyConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-credentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-credentialproviderconfigurationoutput-apikeyconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ApiKeyCredentialProviderConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeyCredentialProviderConfigurationOutput ApiKeyConfiguration { get; set; }
            /// <summary>
            /// OauthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-credentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-credentialproviderconfigurationoutput-oauthconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthCredentialProviderConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthCredentialProviderConfigurationOutput OauthConfiguration { get; set; }
        }

        public class CustomOAuthConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationinput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationInput OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationinput-oauthdiscovery
            /// Required: True
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery OauthDiscovery { get; set; }
        }

        public class CustomOAuthConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationoutput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationOutput OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-customoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-customoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery OauthDiscovery { get; set; }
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
            public dynamic KmsKeyIdentifier { get; set; }
        }

        public class EncryptionConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ServiceManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-encryptionconfiguration.html#cfn-credentialbroker-credentialprovider-encryptionconfiguration-servicemanaged
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic ServiceManaged { get; set; }
            /// <summary>
            /// CustomerManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-encryptionconfiguration.html#cfn-credentialbroker-credentialprovider-encryptionconfiguration-customermanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomerManagedEncryption
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption CustomerManaged { get; set; }
        }

        public class GithubOAuthConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-githuboauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-githuboauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }
        }

        public class GithubOAuthConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-githuboauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-githuboauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-githuboauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-githuboauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery OauthDiscovery { get; set; }
        }

        public class GoogleOAuthConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-googleoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-googleoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }
        }

        public class GoogleOAuthConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-googleoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-googleoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-googleoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-googleoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery OauthDiscovery { get; set; }
        }

        public class LinkedinOAuthConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-linkedinoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-linkedinoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }
        }

        public class LinkedinOAuthConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-linkedinoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-linkedinoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-linkedinoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-linkedinoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery OauthDiscovery { get; set; }
        }

        public class MicrosoftOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveTenantId
        {
            /// <summary>
            /// TenantId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationinput-tenantid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TenantId { get; set; }
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationinput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationInput OnBehalfOfTokenExchangeConfiguration { get; set; }
        }

        public class MicrosoftOAuthConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationOutput OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-microsoftoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery OauthDiscovery { get; set; }
        }

        public class OAuthCredentialProviderConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// AllowedGrantTypes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput-allowedgranttypes
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic AllowedGrantTypes { get; set; }
            /// <summary>
            /// ProviderEncryptionConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput-providerencryptionconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ProviderEncryptionConfiguration
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ProviderEncryptionConfiguration ProviderEncryptionConfiguration { get; set; }
            /// <summary>
            /// VendorConfigurationInput
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput-vendorconfigurationinput
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthVendorConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthVendorConfigurationInput VendorConfigurationInput { get; set; }
            /// <summary>
            /// AllowedSessionBindingUrls
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationinput-allowedsessionbindingurls
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic AllowedSessionBindingUrls { get; set; }
        }

        public class OAuthCredentialProviderConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// IdentityCenterApplicationArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-identitycenterapplicationarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic IdentityCenterApplicationArn { get; set; }
            /// <summary>
            /// VendorConfigurationOutput
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-vendorconfigurationoutput
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthVendorConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthVendorConfigurationOutput VendorConfigurationOutput { get; set; }
            /// <summary>
            /// EncryptionConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-encryptionconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: EncryptionConfiguration
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.EncryptionConfiguration EncryptionConfiguration { get; set; }
            /// <summary>
            /// CallbackUrls
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-callbackurls
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic CallbackUrls { get; set; }
            /// <summary>
            /// EncryptionSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-encryptionsource
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic EncryptionSource { get; set; }
            /// <summary>
            /// AllowedGrantTypes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-allowedgranttypes
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic AllowedGrantTypes { get; set; }
            /// <summary>
            /// AllowedSessionBindingUrls
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-allowedsessionbindingurls
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic AllowedSessionBindingUrls { get; set; }
            /// <summary>
            /// IdcInstanceArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthcredentialproviderconfigurationoutput-idcinstancearn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic IdcInstanceArn { get; set; }
        }

        public class OAuthDiscovery : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// DiscoveryUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthdiscovery.html#cfn-credentialbroker-credentialprovider-oauthdiscovery-discoveryurl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DiscoveryUrl { get; set; }
            /// <summary>
            /// AuthorizationServerMetadata
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthdiscovery.html#cfn-credentialbroker-credentialprovider-oauthdiscovery-authorizationservermetadata
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AuthorizationServerMetadata
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata AuthorizationServerMetadata { get; set; }
        }

        public class OAuthVendorConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// GoogleConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-googleconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GoogleOAuthConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.GoogleOAuthConfigurationInput GoogleConfiguration { get; set; }
            /// <summary>
            /// MicrosoftConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-microsoftconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MicrosoftOAuthConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.MicrosoftOAuthConfigurationInput MicrosoftConfiguration { get; set; }
            /// <summary>
            /// GithubConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-githubconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GithubOAuthConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.GithubOAuthConfigurationInput GithubConfiguration { get; set; }
            /// <summary>
            /// SalesforceConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-salesforceconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SalesforceOAuthConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.SalesforceOAuthConfigurationInput SalesforceConfiguration { get; set; }
            /// <summary>
            /// OktaConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-oktaconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OktaOAuthConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OktaOAuthConfigurationInput OktaConfiguration { get; set; }
            /// <summary>
            /// CustomConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-customconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomOAuthConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.CustomOAuthConfigurationInput CustomConfiguration { get; set; }
            /// <summary>
            /// CognitoConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-cognitoconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CognitoOAuthConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.CognitoOAuthConfigurationInput CognitoConfiguration { get; set; }
            /// <summary>
            /// SlackConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-slackconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SlackOAuthConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.SlackOAuthConfigurationInput SlackConfiguration { get; set; }
            /// <summary>
            /// AtlassianConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-atlassianconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AtlassianOAuthConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.AtlassianOAuthConfigurationInput AtlassianConfiguration { get; set; }
            /// <summary>
            /// LinkedinConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationinput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationinput-linkedinconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: LinkedinOAuthConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.LinkedinOAuthConfigurationInput LinkedinConfiguration { get; set; }
        }

        public class OAuthVendorConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// GoogleConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-googleconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GoogleOAuthConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.GoogleOAuthConfigurationOutput GoogleConfiguration { get; set; }
            /// <summary>
            /// MicrosoftConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-microsoftconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MicrosoftOAuthConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.MicrosoftOAuthConfigurationOutput MicrosoftConfiguration { get; set; }
            /// <summary>
            /// GithubConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-githubconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GithubOAuthConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.GithubOAuthConfigurationOutput GithubConfiguration { get; set; }
            /// <summary>
            /// SalesforceConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-salesforceconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SalesforceOAuthConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.SalesforceOAuthConfigurationOutput SalesforceConfiguration { get; set; }
            /// <summary>
            /// OktaConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-oktaconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OktaOAuthConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OktaOAuthConfigurationOutput OktaConfiguration { get; set; }
            /// <summary>
            /// CustomConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-customconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomOAuthConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.CustomOAuthConfigurationOutput CustomConfiguration { get; set; }
            /// <summary>
            /// CognitoConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-cognitoconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CognitoOAuthConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.CognitoOAuthConfigurationOutput CognitoConfiguration { get; set; }
            /// <summary>
            /// SlackConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-slackconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SlackOAuthConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.SlackOAuthConfigurationOutput SlackConfiguration { get; set; }
            /// <summary>
            /// AtlassianConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-atlassianconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AtlassianOAuthConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.AtlassianOAuthConfigurationOutput AtlassianConfiguration { get; set; }
            /// <summary>
            /// LinkedinConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oauthvendorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oauthvendorconfigurationoutput-linkedinconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: LinkedinOAuthConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.LinkedinOAuthConfigurationOutput LinkedinConfiguration { get; set; }
        }

        public class OktaOAuthConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationinput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationInput OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OktaDomain
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationinput-oktadomain
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic OktaDomain { get; set; }
        }

        public class OktaOAuthConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationoutput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationOutput OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-oktaoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-oktaoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery OauthDiscovery { get; set; }
        }

        public class OnBehalfOfTokenExchangeConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// TokenExchangeRequesterConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput-tokenexchangerequesterconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TokenExchangeRequesterConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeRequesterConfigurationInput TokenExchangeRequesterConfiguration { get; set; }
            /// <summary>
            /// SubjectTokenSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput-subjecttokensource
            /// Required: True
            /// UpdateType: Mutable
            /// Type: SubjectTokenSourceConfiguration
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.SubjectTokenSourceConfiguration SubjectTokenSource { get; set; }
            /// <summary>
            /// TokenExchangeActorConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationinput-tokenexchangeactorconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TokenExchangeActorConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeActorConfigurationInput TokenExchangeActorConfiguration { get; set; }
        }

        public class OnBehalfOfTokenExchangeConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// TokenExchangeRequesterConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput-tokenexchangerequesterconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TokenExchangeRequesterConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeRequesterConfigurationOutput TokenExchangeRequesterConfiguration { get; set; }
            /// <summary>
            /// SubjectTokenSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput-subjecttokensource
            /// Required: True
            /// UpdateType: Mutable
            /// Type: SubjectTokenSourceConfiguration
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.SubjectTokenSourceConfiguration SubjectTokenSource { get; set; }
            /// <summary>
            /// TokenExchangeActorConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput.html#cfn-credentialbroker-credentialprovider-onbehalfoftokenexchangeconfigurationoutput-tokenexchangeactorconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TokenExchangeActorConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeActorConfigurationOutput TokenExchangeActorConfiguration { get; set; }
        }

        public class ProviderEncryptionConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// InheritFromPool
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-providerencryptionconfiguration.html#cfn-credentialbroker-credentialprovider-providerencryptionconfiguration-inheritfrompool
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic InheritFromPool { get; set; }
            /// <summary>
            /// CustomerManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-providerencryptionconfiguration.html#cfn-credentialbroker-credentialprovider-providerencryptionconfiguration-customermanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomerManagedEncryption
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption CustomerManaged { get; set; }
        }

        public class SalesforceOAuthConfigurationInput : Humidifier.Base.BaseSubResource, IHaveInstanceUrl
        {
            /// <summary>
            /// InstanceUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationinput-instanceurl
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic InstanceUrl { get; set; }
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationinput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationInput OnBehalfOfTokenExchangeConfiguration { get; set; }
        }

        public class SalesforceOAuthConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OnBehalfOfTokenExchangeConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput-onbehalfoftokenexchangeconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnBehalfOfTokenExchangeConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OnBehalfOfTokenExchangeConfigurationOutput OnBehalfOfTokenExchangeConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-salesforceoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery OauthDiscovery { get; set; }
        }

        public class SecretReference : Humidifier.Base.BaseSubResource, IHaveSecretId
        {
            /// <summary>
            /// JsonKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-secretreference.html#cfn-credentialbroker-credentialprovider-secretreference-jsonkey
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic JsonKey { get; set; }
            /// <summary>
            /// SecretId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-secretreference.html#cfn-credentialbroker-credentialprovider-secretreference-secretid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SecretId { get; set; }
        }

        public class SlackOAuthConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-slackoauthconfigurationinput.html#cfn-credentialbroker-credentialprovider-slackoauthconfigurationinput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }
        }

        public class SlackOAuthConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-slackoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-slackoauthconfigurationoutput-clientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput ClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// OauthDiscovery
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-slackoauthconfigurationoutput.html#cfn-credentialbroker-credentialprovider-slackoauthconfigurationoutput-oauthdiscovery
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OAuthDiscovery
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery OauthDiscovery { get; set; }
        }

        public class SubjectTokenSourceConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// IamIdentityCenter
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-subjecttokensourceconfiguration.html#cfn-credentialbroker-credentialprovider-subjecttokensourceconfiguration-iamidentitycenter
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic IamIdentityCenter { get; set; }
            /// <summary>
            /// CredentialProviderSelf
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-subjecttokensourceconfiguration.html#cfn-credentialbroker-credentialprovider-subjecttokensourceconfiguration-credentialproviderself
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic CredentialProviderSelf { get; set; }
            /// <summary>
            /// CredentialProvider
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-subjecttokensourceconfiguration.html#cfn-credentialbroker-credentialprovider-subjecttokensourceconfiguration-credentialprovider
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic CredentialProvider { get; set; }
        }

        public class TokenExchangeActorConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ActorTokenContent
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangeactorconfigurationinput.html#cfn-credentialbroker-credentialprovider-tokenexchangeactorconfigurationinput-actortokencontent
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ActorTokenContent { get; set; }
            /// <summary>
            /// ActorTokenScopes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangeactorconfigurationinput.html#cfn-credentialbroker-credentialprovider-tokenexchangeactorconfigurationinput-actortokenscopes
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic ActorTokenScopes { get; set; }
        }

        public class TokenExchangeActorConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ActorTokenContent
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangeactorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-tokenexchangeactorconfigurationoutput-actortokencontent
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ActorTokenContent { get; set; }
            /// <summary>
            /// ActorTokenScopes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangeactorconfigurationoutput.html#cfn-credentialbroker-credentialprovider-tokenexchangeactorconfigurationoutput-actortokenscopes
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic ActorTokenScopes { get; set; }
        }

        public class TokenExchangeRequesterConfigurationInput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// RequesterClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationinput.html#cfn-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationinput-requesterclientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationInput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput RequesterClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// NoClient
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationinput.html#cfn-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationinput-noclient
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic NoClient { get; set; }
        }

        public class TokenExchangeRequesterConfigurationOutput : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// RequesterClientAuthenticationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationoutput.html#cfn-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationoutput-requesterclientauthenticationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ClientAuthenticationConfigurationOutput
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationOutput RequesterClientAuthenticationConfiguration { get; set; }
            /// <summary>
            /// NoClient
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationoutput.html#cfn-credentialbroker-credentialprovider-tokenexchangerequesterconfigurationoutput-noclient
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic NoClient { get; set; }
        }
    }
}