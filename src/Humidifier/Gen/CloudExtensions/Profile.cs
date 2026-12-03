namespace Humidifier.CloudExtensions
{
    using global::System.Collections.Generic;
    using ProfileTypes;

    public class Profile : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveDescription
    {
        public class Attributes
        {
            public static string Id =  "Id" ;
            public static string Arn =  "Arn" ;
            public static string EntryCount =  "EntryCount" ;
        }

        public override string AWSTypeName { get => AWS.CloudExtensions.Profile; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profile.html#cfn-cloudextensions-profile-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Description { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profile.html#cfn-cloudextensions-profile-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
        /// <summary>
        /// ExtensionDefaults
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profile.html#cfn-cloudextensions-profile-extensiondefaults
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ExtensionDefaults
        /// </summary>
        public Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults ExtensionDefaults { get; set; }
    }

    namespace ProfileTypes
    {
        public class Authentication : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// RuntimeCredentials
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-authentication.html#cfn-cloudextensions-profile-authentication-runtimecredentials
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic RuntimeCredentials { get; set; }
            /// <summary>
            /// ExtensionKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-authentication.html#cfn-cloudextensions-profile-authentication-extensionkey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ExtensionKey
            /// </summary>
            public Humidifier.CloudExtensions.ProfileTypes.ExtensionKey ExtensionKey { get; set; }
            /// <summary>
            /// None
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-authentication.html#cfn-cloudextensions-profile-authentication-none
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic None { get; set; }
        }

        public class ExtensionDefaults : Humidifier.Base.BaseSubResource, IHaveExecutionRole
        {
            /// <summary>
            /// InterfaceDefaults
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-extensiondefaults.html#cfn-cloudextensions-profile-extensiondefaults-interfacedefaults
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InterfaceDefaults
            /// </summary>
            public Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults InterfaceDefaults { get; set; }
            /// <summary>
            /// ExecutionRole
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-extensiondefaults.html#cfn-cloudextensions-profile-extensiondefaults-executionrole
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ExecutionRole { get; set; }
        }

        public class ExtensionKey : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// SecretKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-extensionkey.html#cfn-cloudextensions-profile-extensionkey-secretkey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretKey
            /// </summary>
            public Humidifier.CloudExtensions.ProfileTypes.SecretKey SecretKey { get; set; }
            /// <summary>
            /// AccessKeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-extensionkey.html#cfn-cloudextensions-profile-extensionkey-accesskeyid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic AccessKeyId { get; set; }
        }

        public class Http : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Authentication
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-http.html#cfn-cloudextensions-profile-http-authentication
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Authentication
            /// </summary>
            public Humidifier.CloudExtensions.ProfileTypes.Authentication Authentication { get; set; }
        }

        public class InterfaceDefaults : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Http
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-interfacedefaults.html#cfn-cloudextensions-profile-interfacedefaults-http
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Http
            /// </summary>
            public Humidifier.CloudExtensions.ProfileTypes.Http Http { get; set; }
        }

        public class SecretKey : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Reference
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-secretkey.html#cfn-cloudextensions-profile-secretkey-reference
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Reference { get; set; }
            /// <summary>
            /// Literal
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-secretkey.html#cfn-cloudextensions-profile-secretkey-literal
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Literal { get; set; }
        }
    }
}