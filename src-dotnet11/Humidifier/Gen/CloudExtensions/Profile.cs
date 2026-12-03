namespace Humidifier.CloudExtensions
{
    using global::System.Collections.Generic;
    using ProfileTypes;

    public class Profile : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveDescription, IHaveName, IHaveCloudExtensionsProfileTypesExtensionDefaultsExtensionDefaults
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
        public Union<string, BaseFunction>? Description { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profile.html#cfn-cloudextensions-profile-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
        /// <summary>
        /// ExtensionDefaults
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profile.html#cfn-cloudextensions-profile-extensiondefaults
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ExtensionDefaults
        /// </summary>
        public Union<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults, BaseFunction>? ExtensionDefaults { get; set; }
    }

    namespace ProfileTypes
    {
        public class Authentication : Humidifier.Base.BaseSubResource, IHaveRuntimeCredentials_Json, IHaveCloudExtensionsProfileTypesExtensionKeyExtensionKey, IHaveNone_Boolean
        {
            /// <summary>
            /// RuntimeCredentials
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-authentication.html#cfn-cloudextensions-profile-authentication-runtimecredentials
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? RuntimeCredentials { get; set; }
            /// <summary>
            /// ExtensionKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-authentication.html#cfn-cloudextensions-profile-authentication-extensionkey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ExtensionKey
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey, BaseFunction>? ExtensionKey { get; set; }
            /// <summary>
            /// None
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-authentication.html#cfn-cloudextensions-profile-authentication-none
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? None { get; set; }
        }

        public class ExtensionDefaults : Humidifier.Base.BaseSubResource, IHaveCloudExtensionsProfileTypesInterfaceDefaultsInterfaceDefaults, IHaveExecutionRole
        {
            /// <summary>
            /// InterfaceDefaults
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-extensiondefaults.html#cfn-cloudextensions-profile-extensiondefaults-interfacedefaults
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InterfaceDefaults
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults, BaseFunction>? InterfaceDefaults { get; set; }
            /// <summary>
            /// ExecutionRole
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-extensiondefaults.html#cfn-cloudextensions-profile-extensiondefaults-executionrole
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ExecutionRole { get; set; }
        }

        public class ExtensionKey : Humidifier.Base.BaseSubResource, IHaveCloudExtensionsProfileTypesSecretKeySecretKey, IHaveAccessKeyId
        {
            /// <summary>
            /// SecretKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-extensionkey.html#cfn-cloudextensions-profile-extensionkey-secretkey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretKey
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileTypes.SecretKey, BaseFunction>? SecretKey { get; set; }
            /// <summary>
            /// AccessKeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-extensionkey.html#cfn-cloudextensions-profile-extensionkey-accesskeyid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AccessKeyId { get; set; }
        }

        public class Http : Humidifier.Base.BaseSubResource, IHaveCloudExtensionsProfileTypesAuthenticationAuthentication
        {
            /// <summary>
            /// Authentication
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-http.html#cfn-cloudextensions-profile-http-authentication
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Authentication
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileTypes.Authentication, BaseFunction>? Authentication { get; set; }
        }

        public class InterfaceDefaults : Humidifier.Base.BaseSubResource, IHaveCloudExtensionsProfileTypesHttpHttp
        {
            /// <summary>
            /// Http
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-interfacedefaults.html#cfn-cloudextensions-profile-interfacedefaults-http
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Http
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileTypes.Http, BaseFunction>? Http { get; set; }
        }

        public class SecretKey : Humidifier.Base.BaseSubResource, IHaveReference, IHaveLiteral
        {
            /// <summary>
            /// Reference
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-secretkey.html#cfn-cloudextensions-profile-secretkey-reference
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Reference { get; set; }
            /// <summary>
            /// Literal
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profile-secretkey.html#cfn-cloudextensions-profile-secretkey-literal
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Literal { get; set; }
        }
    }
}