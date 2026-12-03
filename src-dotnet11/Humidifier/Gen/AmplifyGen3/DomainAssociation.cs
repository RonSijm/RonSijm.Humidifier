namespace Humidifier.AmplifyGen3
{
    using global::System.Collections.Generic;
    using DomainAssociationTypes;

    public class DomainAssociation : Humidifier.Base.BaseResource, IHaveTags, IHaveDnsManagementType, IHaveDomainName, IHaveAmplifyGen3DomainAssociationTypesRoutingRouting, IHaveAppName
    {
        public class Attributes
        {
            public static string CreatedAt =  "CreatedAt" ;
            public static string DomainAssociationArn =  "DomainAssociationArn" ;
        }

        public override string AWSTypeName { get => AWS.AmplifyGen3.DomainAssociation; }

        /// <summary>
        /// DnsManagementType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-domainassociation.html#cfn-amplifygen3-domainassociation-dnsmanagementtype
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? DnsManagementType { get; set; }

        /// <summary>
        /// DomainName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-domainassociation.html#cfn-amplifygen3-domainassociation-domainname
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? DomainName { get; set; }

        /// <summary>
        /// Routing
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-domainassociation.html#cfn-amplifygen3-domainassociation-routing
        /// Required: True
        /// UpdateType: Mutable
        /// Type: Routing
        /// </summary>
        [Required]
        public Union<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing, BaseFunction>? Routing { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-domainassociation.html#cfn-amplifygen3-domainassociation-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }

        /// <summary>
        /// AppName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-domainassociation.html#cfn-amplifygen3-domainassociation-appname
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? AppName { get; set; }
    }

    namespace DomainAssociationTypes
    {
        public class AliasRouting : Humidifier.Base.BaseSubResource, IHaveAliasArn
        {
            /// <summary>
            /// AliasArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-domainassociation-aliasrouting.html#cfn-amplifygen3-domainassociation-aliasrouting-aliasarn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AliasArn { get; set; }
        }

        public class RedirectRouting : Humidifier.Base.BaseSubResource, IHaveTargetUrl, IHaveStatusCode
        {
            /// <summary>
            /// TargetUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-domainassociation-redirectrouting.html#cfn-amplifygen3-domainassociation-redirectrouting-targeturl
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TargetUrl { get; set; }
            /// <summary>
            /// StatusCode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-domainassociation-redirectrouting.html#cfn-amplifygen3-domainassociation-redirectrouting-statuscode
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? StatusCode { get; set; }
        }

        public class Routing : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3DomainAssociationTypesAliasRoutingAlias, IHaveAmplifyGen3DomainAssociationTypesRedirectRoutingRedirect
        {
            /// <summary>
            /// Alias
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-domainassociation-routing.html#cfn-amplifygen3-domainassociation-routing-alias
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AliasRouting
            /// </summary>
            public Union<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting, BaseFunction>? Alias { get; set; }
            /// <summary>
            /// Redirect
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-domainassociation-routing.html#cfn-amplifygen3-domainassociation-routing-redirect
            /// Required: False
            /// UpdateType: Mutable
            /// Type: RedirectRouting
            /// </summary>
            public Union<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting, BaseFunction>? Redirect { get; set; }
        }
    }
}