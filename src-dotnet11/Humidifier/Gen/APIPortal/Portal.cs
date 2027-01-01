namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;
    using PortalTypes;

    public class Portal : Humidifier.Base.BaseResource, IHaveTags, IHaveAPIPortalPortalTypesAuthorizationAuthorization, IHaveStringListOfIncludedProductArns, IHaveLogoUri, IHaveRumAppMonitorName, IHaveAPIPortalPortalTypesPortalContentPortalContent, IHaveAPIPortalPortalTypesEndpointConfigurationEndpointConfiguration
    {
        public class Attributes
        {
            public static string PortalId =  "PortalId" ;
            public static string UpdatedAt =  "UpdatedAt" ;
            public static string PublishedAt =  "PublishedAt" ;
            public static string StatusException =  "StatusException" ;
            public static string PublishDescription =  "PublishDescription" ;
            public static string PortalArn =  "PortalArn" ;
            public static string PublishStatus =  "PublishStatus" ;
        }

        public override string AWSTypeName { get => AWS.APIPortal.Portal; }

        /// <summary>
        /// Authorization
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-authorization
        /// Required: True
        /// UpdateType: Mutable
        /// Type: Authorization
        /// </summary>
        [Required]
        public Union<Humidifier.APIPortal.PortalTypes.Authorization, BaseFunction>? Authorization { get; set; }
        /// <summary>
        /// IncludedProductArns
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-includedproductarns
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? IncludedProductArns { get; set; }
        /// <summary>
        /// LogoUri
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-logouri
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? LogoUri { get; set; }
        /// <summary>
        /// RumAppMonitorName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-rumappmonitorname
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? RumAppMonitorName { get; set; }

        /// <summary>
        /// PortalContent
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-portalcontent
        /// Required: True
        /// UpdateType: Mutable
        /// Type: PortalContent
        /// </summary>
        [Required]
        public Union<Humidifier.APIPortal.PortalTypes.PortalContent, BaseFunction>? PortalContent { get; set; }

        /// <summary>
        /// EndpointConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-endpointconfiguration
        /// Required: True
        /// UpdateType: Mutable
        /// Type: EndpointConfiguration
        /// </summary>
        [Required]
        public Union<Humidifier.APIPortal.PortalTypes.EndpointConfiguration, BaseFunction>? EndpointConfiguration { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace PortalTypes
    {
        public class ACMManaged : Humidifier.Base.BaseSubResource, IHaveDomainName, IHaveCertificateArn
        {
            /// <summary>
            /// DomainName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-acmmanaged.html#cfn-apiportal-portal-acmmanaged-domainname
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DomainName { get; set; }
            /// <summary>
            /// CertificateArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-acmmanaged.html#cfn-apiportal-portal-acmmanaged-certificatearn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CertificateArn { get; set; }
        }

        public class Authorization : Humidifier.Base.BaseSubResource, IHaveAPIPortalPortalTypesAuthorizationConfigAuthorizationConfig, IHaveFineGrainedAccessControl
        {
            /// <summary>
            /// AuthorizationConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-authorization.html#cfn-apiportal-portal-authorization-authorizationconfig
            /// Required: True
            /// UpdateType: Mutable
            /// Type: AuthorizationConfig
            /// </summary>
            public Union<Humidifier.APIPortal.PortalTypes.AuthorizationConfig, BaseFunction>? AuthorizationConfig { get; set; }
            /// <summary>
            /// FineGrainedAccessControl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-authorization.html#cfn-apiportal-portal-authorization-finegrainedaccesscontrol
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? FineGrainedAccessControl { get; set; }
        }

        public class AuthorizationConfig : Humidifier.Base.BaseSubResource, IHaveAPIPortalPortalTypesCognitoConfigCognitoConfig, IHaveNone_Json
        {
            /// <summary>
            /// CognitoConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-authorizationconfig.html#cfn-apiportal-portal-authorizationconfig-cognitoconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CognitoConfig
            /// </summary>
            public Union<Humidifier.APIPortal.PortalTypes.CognitoConfig, BaseFunction>? CognitoConfig { get; set; }
            /// <summary>
            /// None
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-authorizationconfig.html#cfn-apiportal-portal-authorizationconfig-none
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? None { get; set; }
        }

        public class CognitoConfig : Humidifier.Base.BaseSubResource, IHaveUserPoolDomain, IHaveAppClientId, IHaveIdentityPoolId, IHaveUserPoolArn
        {
            /// <summary>
            /// UserPoolDomain
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-cognitoconfig.html#cfn-apiportal-portal-cognitoconfig-userpooldomain
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? UserPoolDomain { get; set; }
            /// <summary>
            /// AppClientId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-cognitoconfig.html#cfn-apiportal-portal-cognitoconfig-appclientid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AppClientId { get; set; }
            /// <summary>
            /// IdentityPoolId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-cognitoconfig.html#cfn-apiportal-portal-cognitoconfig-identitypoolid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? IdentityPoolId { get; set; }
            /// <summary>
            /// UserPoolArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-cognitoconfig.html#cfn-apiportal-portal-cognitoconfig-userpoolarn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? UserPoolArn { get; set; }
        }

        public class CustomColors : Humidifier.Base.BaseSubResource, IHaveAccentColor, IHaveHeaderColor, IHaveNavigationColor, IHaveErrorValidationColor, IHaveTextColor, IHaveBackgroundColor
        {
            /// <summary>
            /// AccentColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-accentcolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AccentColor { get; set; }
            /// <summary>
            /// HeaderColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-headercolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? HeaderColor { get; set; }
            /// <summary>
            /// NavigationColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-navigationcolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? NavigationColor { get; set; }
            /// <summary>
            /// ErrorValidationColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-errorvalidationcolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ErrorValidationColor { get; set; }
            /// <summary>
            /// TextColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-textcolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TextColor { get; set; }
            /// <summary>
            /// BackgroundColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-backgroundcolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BackgroundColor { get; set; }
        }

        public class EndpointConfiguration : Humidifier.Base.BaseSubResource, IHaveDomainName, IHavePortalDomainHostedZoneId, IHaveNone_Json, IHavePortalDefaultDomainName, IHaveAPIPortalPortalTypesACMManagedACMManaged, IHaveCertificateArn
        {
            /// <summary>
            /// DomainName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-domainname
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DomainName { get; set; }
            /// <summary>
            /// PortalDomainHostedZoneId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-portaldomainhostedzoneid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? PortalDomainHostedZoneId { get; set; }
            /// <summary>
            /// None
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-none
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? None { get; set; }
            /// <summary>
            /// PortalDefaultDomainName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-portaldefaultdomainname
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? PortalDefaultDomainName { get; set; }
            /// <summary>
            /// ACMManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-acmmanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ACMManaged
            /// </summary>
            public Union<Humidifier.APIPortal.PortalTypes.ACMManaged, BaseFunction>? ACMManaged { get; set; }
            /// <summary>
            /// CertificateArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-certificatearn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CertificateArn { get; set; }
        }

        public class PortalContent : Humidifier.Base.BaseSubResource, IHaveDescription, IHaveDisplayName, IHaveAPIPortalPortalTypesPortalThemeTheme
        {
            /// <summary>
            /// Description
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-portalcontent.html#cfn-apiportal-portal-portalcontent-description
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Description { get; set; }
            /// <summary>
            /// DisplayName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-portalcontent.html#cfn-apiportal-portal-portalcontent-displayname
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DisplayName { get; set; }
            /// <summary>
            /// Theme
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-portalcontent.html#cfn-apiportal-portal-portalcontent-theme
            /// Required: True
            /// UpdateType: Mutable
            /// Type: PortalTheme
            /// </summary>
            public Union<Humidifier.APIPortal.PortalTypes.PortalTheme, BaseFunction>? Theme { get; set; }
        }

        public class PortalTheme : Humidifier.Base.BaseSubResource, IHaveAPIPortalPortalTypesCustomColorsCustomColors, IHaveLogoUploadedAt
        {
            /// <summary>
            /// CustomColors
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-portaltheme.html#cfn-apiportal-portal-portaltheme-customcolors
            /// Required: True
            /// UpdateType: Mutable
            /// Type: CustomColors
            /// </summary>
            public Union<Humidifier.APIPortal.PortalTypes.CustomColors, BaseFunction>? CustomColors { get; set; }
            /// <summary>
            /// LogoUploadedAt
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-portaltheme.html#cfn-apiportal-portal-portaltheme-logouploadedat
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? LogoUploadedAt { get; set; }
        }

        public class StatusException : Humidifier.Base.BaseSubResource, IHaveMessage, IHaveException
        {
            /// <summary>
            /// Message
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-statusexception.html#cfn-apiportal-portal-statusexception-message
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Message { get; set; }
            /// <summary>
            /// Exception
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-statusexception.html#cfn-apiportal-portal-statusexception-exception
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Exception { get; set; }
        }
    }
}