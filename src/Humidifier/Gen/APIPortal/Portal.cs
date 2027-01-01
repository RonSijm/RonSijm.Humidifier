namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;
    using PortalTypes;

    public class Portal : Humidifier.Base.BaseResource, IHaveTags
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
        public Humidifier.APIPortal.PortalTypes.Authorization Authorization { get; set; }
        /// <summary>
        /// IncludedProductArns
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-includedproductarns
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public dynamic IncludedProductArns { get; set; }
        /// <summary>
        /// LogoUri
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-logouri
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic LogoUri { get; set; }
        /// <summary>
        /// RumAppMonitorName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-rumappmonitorname
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic RumAppMonitorName { get; set; }

        /// <summary>
        /// PortalContent
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-portalcontent
        /// Required: True
        /// UpdateType: Mutable
        /// Type: PortalContent
        /// </summary>
        [Required]
        public Humidifier.APIPortal.PortalTypes.PortalContent PortalContent { get; set; }

        /// <summary>
        /// EndpointConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-endpointconfiguration
        /// Required: True
        /// UpdateType: Mutable
        /// Type: EndpointConfiguration
        /// </summary>
        [Required]
        public Humidifier.APIPortal.PortalTypes.EndpointConfiguration EndpointConfiguration { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portal.html#cfn-apiportal-portal-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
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
            public dynamic DomainName { get; set; }
            /// <summary>
            /// CertificateArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-acmmanaged.html#cfn-apiportal-portal-acmmanaged-certificatearn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic CertificateArn { get; set; }
        }

        public class Authorization : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// AuthorizationConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-authorization.html#cfn-apiportal-portal-authorization-authorizationconfig
            /// Required: True
            /// UpdateType: Mutable
            /// Type: AuthorizationConfig
            /// </summary>
            public Humidifier.APIPortal.PortalTypes.AuthorizationConfig AuthorizationConfig { get; set; }
            /// <summary>
            /// FineGrainedAccessControl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-authorization.html#cfn-apiportal-portal-authorization-finegrainedaccesscontrol
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic FineGrainedAccessControl { get; set; }
        }

        public class AuthorizationConfig : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// CognitoConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-authorizationconfig.html#cfn-apiportal-portal-authorizationconfig-cognitoconfig
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CognitoConfig
            /// </summary>
            public Humidifier.APIPortal.PortalTypes.CognitoConfig CognitoConfig { get; set; }
            /// <summary>
            /// None
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-authorizationconfig.html#cfn-apiportal-portal-authorizationconfig-none
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic None { get; set; }
        }

        public class CognitoConfig : Humidifier.Base.BaseSubResource, IHaveIdentityPoolId, IHaveUserPoolArn, IHaveUserPoolDomain
        {
            /// <summary>
            /// UserPoolDomain
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-cognitoconfig.html#cfn-apiportal-portal-cognitoconfig-userpooldomain
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic UserPoolDomain { get; set; }
            /// <summary>
            /// AppClientId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-cognitoconfig.html#cfn-apiportal-portal-cognitoconfig-appclientid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic AppClientId { get; set; }
            /// <summary>
            /// IdentityPoolId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-cognitoconfig.html#cfn-apiportal-portal-cognitoconfig-identitypoolid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic IdentityPoolId { get; set; }
            /// <summary>
            /// UserPoolArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-cognitoconfig.html#cfn-apiportal-portal-cognitoconfig-userpoolarn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic UserPoolArn { get; set; }
        }

        public class CustomColors : Humidifier.Base.BaseSubResource, IHaveBackgroundColor, IHaveTextColor
        {
            /// <summary>
            /// AccentColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-accentcolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic AccentColor { get; set; }
            /// <summary>
            /// HeaderColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-headercolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic HeaderColor { get; set; }
            /// <summary>
            /// NavigationColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-navigationcolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic NavigationColor { get; set; }
            /// <summary>
            /// ErrorValidationColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-errorvalidationcolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ErrorValidationColor { get; set; }
            /// <summary>
            /// TextColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-textcolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TextColor { get; set; }
            /// <summary>
            /// BackgroundColor
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-customcolors.html#cfn-apiportal-portal-customcolors-backgroundcolor
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic BackgroundColor { get; set; }
        }

        public class EndpointConfiguration : Humidifier.Base.BaseSubResource, IHaveDomainName, IHaveCertificateArn
        {
            /// <summary>
            /// DomainName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-domainname
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DomainName { get; set; }
            /// <summary>
            /// PortalDomainHostedZoneId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-portaldomainhostedzoneid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic PortalDomainHostedZoneId { get; set; }
            /// <summary>
            /// None
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-none
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic None { get; set; }
            /// <summary>
            /// PortalDefaultDomainName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-portaldefaultdomainname
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic PortalDefaultDomainName { get; set; }
            /// <summary>
            /// ACMManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-acmmanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ACMManaged
            /// </summary>
            public Humidifier.APIPortal.PortalTypes.ACMManaged ACMManaged { get; set; }
            /// <summary>
            /// CertificateArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-endpointconfiguration.html#cfn-apiportal-portal-endpointconfiguration-certificatearn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic CertificateArn { get; set; }
        }

        public class PortalContent : Humidifier.Base.BaseSubResource, IHaveDescription, IHaveDisplayName
        {
            /// <summary>
            /// Description
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-portalcontent.html#cfn-apiportal-portal-portalcontent-description
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Description { get; set; }
            /// <summary>
            /// DisplayName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-portalcontent.html#cfn-apiportal-portal-portalcontent-displayname
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DisplayName { get; set; }
            /// <summary>
            /// Theme
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-portalcontent.html#cfn-apiportal-portal-portalcontent-theme
            /// Required: True
            /// UpdateType: Mutable
            /// Type: PortalTheme
            /// </summary>
            public Humidifier.APIPortal.PortalTypes.PortalTheme Theme { get; set; }
        }

        public class PortalTheme : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// CustomColors
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-portaltheme.html#cfn-apiportal-portal-portaltheme-customcolors
            /// Required: True
            /// UpdateType: Mutable
            /// Type: CustomColors
            /// </summary>
            public Humidifier.APIPortal.PortalTypes.CustomColors CustomColors { get; set; }
            /// <summary>
            /// LogoUploadedAt
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-portaltheme.html#cfn-apiportal-portal-portaltheme-logouploadedat
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic LogoUploadedAt { get; set; }
        }

        public class StatusException : Humidifier.Base.BaseSubResource, IHaveMessage
        {
            /// <summary>
            /// Message
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-statusexception.html#cfn-apiportal-portal-statusexception-message
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Message { get; set; }
            /// <summary>
            /// Exception
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-portal-statusexception.html#cfn-apiportal-portal-statusexception-exception
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Exception { get; set; }
        }
    }
}