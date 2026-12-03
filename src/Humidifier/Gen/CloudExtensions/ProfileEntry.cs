namespace Humidifier.CloudExtensions
{
    using global::System.Collections.Generic;
    using ProfileEntryTypes;

    public class ProfileEntry : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveDescription, IHaveExecutionRole, IHaveProfileId, IHaveSettings
    {
        public class Attributes
        {
            public static string ResolvedVersion =  "ResolvedVersion" ;
            public static string Inherited =  "Inherited" ;
            public static string ExtensionDisplayName =  "ExtensionDisplayName" ;
            public static string EffectiveSettings =  "EffectiveSettings" ;
            public static string Approved =  "Approved" ;
            public static string ProfileName =  "ProfileName" ;
            public static string LatestVersion =  "LatestVersion" ;
            public static string Id =  "Id" ;
            public static string Arn =  "Arn" ;
        }

        public override string AWSTypeName { get => AWS.CloudExtensions.ProfileEntry; }

        /// <summary>
        /// ProfileId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-profileid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic ProfileId { get; set; }
        /// <summary>
        /// Interfaces
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-interfaces
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Interface
        /// </summary>
        public List<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> Interfaces { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Description { get; set; }
        /// <summary>
        /// VersionPolicy
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-versionpolicy
        /// Required: False
        /// UpdateType: Mutable
        /// Type: VersionPolicy
        /// </summary>
        public Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy VersionPolicy { get; set; }

        /// <summary>
        /// ExtensionId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-extensionid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic ExtensionId { get; set; }
        /// <summary>
        /// ExecutionRole
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-executionrole
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic ExecutionRole { get; set; }
        /// <summary>
        /// Settings
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-settings
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Json
        /// </summary>
        public dynamic Settings { get; set; }
        /// <summary>
        /// Approve
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-approve
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public dynamic Approve { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace ProfileEntryTypes
    {
        public class Authentication : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// RuntimeCredentials
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-authentication.html#cfn-cloudextensions-profileentry-authentication-runtimecredentials
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic RuntimeCredentials { get; set; }
            /// <summary>
            /// ExtensionKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-authentication.html#cfn-cloudextensions-profileentry-authentication-extensionkey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ExtensionKey
            /// </summary>
            public Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey ExtensionKey { get; set; }
            /// <summary>
            /// None
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-authentication.html#cfn-cloudextensions-profileentry-authentication-none
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic None { get; set; }
        }

        public class Aws : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Services
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-aws.html#cfn-cloudextensions-profileentry-aws-services
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic Services { get; set; }
        }

        public class CapabilityDefinition : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Exec
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-capabilitydefinition.html#cfn-cloudextensions-profileentry-capabilitydefinition-exec
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Exec
            /// </summary>
            public Humidifier.CloudExtensions.ProfileEntryTypes.Exec Exec { get; set; }
            /// <summary>
            /// Filesystem
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-capabilitydefinition.html#cfn-cloudextensions-profileentry-capabilitydefinition-filesystem
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Filesystem
            /// </summary>
            public Humidifier.CloudExtensions.ProfileEntryTypes.Filesystem Filesystem { get; set; }
            /// <summary>
            /// Aws
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-capabilitydefinition.html#cfn-cloudextensions-profileentry-capabilitydefinition-aws
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Aws
            /// </summary>
            public Humidifier.CloudExtensions.ProfileEntryTypes.Aws Aws { get; set; }
        }

        public class Exec : Humidifier.Base.BaseSubResource, IHaveCommand, IHaveTimeoutInSeconds, IHaveArgs
        {
            /// <summary>
            /// Args
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-exec.html#cfn-cloudextensions-profileentry-exec-args
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Args { get; set; }
            /// <summary>
            /// TimeoutInSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-exec.html#cfn-cloudextensions-profileentry-exec-timeoutinseconds
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Double
            /// </summary>
            public dynamic TimeoutInSeconds { get; set; }
            /// <summary>
            /// Command
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-exec.html#cfn-cloudextensions-profileentry-exec-command
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Command { get; set; }
        }

        public class ExtensionKey : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// SecretKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-extensionkey.html#cfn-cloudextensions-profileentry-extensionkey-secretkey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretKey
            /// </summary>
            public Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey SecretKey { get; set; }
            /// <summary>
            /// AccessKeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-extensionkey.html#cfn-cloudextensions-profileentry-extensionkey-accesskeyid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic AccessKeyId { get; set; }
        }

        public class Filesystem : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// CreateMode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-filesystem.html#cfn-cloudextensions-profileentry-filesystem-createmode
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic CreateMode { get; set; }
            /// <summary>
            /// Paths
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-filesystem.html#cfn-cloudextensions-profileentry-filesystem-paths
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Paths { get; set; }
            /// <summary>
            /// AccessMode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-filesystem.html#cfn-cloudextensions-profileentry-filesystem-accessmode
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic AccessMode { get; set; }
            /// <summary>
            /// Directory
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-filesystem.html#cfn-cloudextensions-profileentry-filesystem-directory
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Directory { get; set; }
        }

        public class Http : Humidifier.Base.BaseSubResource, IHaveBasePath
        {
            /// <summary>
            /// Authentication
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-http.html#cfn-cloudextensions-profileentry-http-authentication
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Authentication
            /// </summary>
            public Humidifier.CloudExtensions.ProfileEntryTypes.Authentication Authentication { get; set; }
            /// <summary>
            /// BasePath
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-http.html#cfn-cloudextensions-profileentry-http-basepath
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic BasePath { get; set; }
        }

        public class Inherited : Humidifier.Base.BaseSubResource, IHaveExecutionRole
        {
            /// <summary>
            /// InterfaceDefaults
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inherited.html#cfn-cloudextensions-profileentry-inherited-interfacedefaults
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InterfaceDefaults
            /// </summary>
            public Humidifier.CloudExtensions.ProfileEntryTypes.InterfaceDefaults InterfaceDefaults { get; set; }
            /// <summary>
            /// ExecutionRole
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inherited.html#cfn-cloudextensions-profileentry-inherited-executionrole
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ExecutionRole { get; set; }
        }

        public class InheritedAuthentication : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// RuntimeCredentials
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inheritedauthentication.html#cfn-cloudextensions-profileentry-inheritedauthentication-runtimecredentials
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic RuntimeCredentials { get; set; }
            /// <summary>
            /// ExtensionKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inheritedauthentication.html#cfn-cloudextensions-profileentry-inheritedauthentication-extensionkey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InheritedExtensionKey
            /// </summary>
            public Humidifier.CloudExtensions.ProfileEntryTypes.InheritedExtensionKey ExtensionKey { get; set; }
            /// <summary>
            /// None
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inheritedauthentication.html#cfn-cloudextensions-profileentry-inheritedauthentication-none
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic None { get; set; }
        }

        public class InheritedExtensionKey : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// AccessKeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inheritedextensionkey.html#cfn-cloudextensions-profileentry-inheritedextensionkey-accesskeyid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic AccessKeyId { get; set; }
        }

        public class InheritedHttp : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Authentication
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inheritedhttp.html#cfn-cloudextensions-profileentry-inheritedhttp-authentication
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InheritedAuthentication
            /// </summary>
            public Humidifier.CloudExtensions.ProfileEntryTypes.InheritedAuthentication Authentication { get; set; }
        }

        public class Interface : Humidifier.Base.BaseSubResource, IHaveInterfaceId
        {
            /// <summary>
            /// Http
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-interface.html#cfn-cloudextensions-profileentry-interface-http
            /// Required: True
            /// UpdateType: Mutable
            /// Type: Http
            /// </summary>
            public Humidifier.CloudExtensions.ProfileEntryTypes.Http Http { get; set; }
            /// <summary>
            /// InterfaceId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-interface.html#cfn-cloudextensions-profileentry-interface-interfaceid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic InterfaceId { get; set; }
        }

        public class InterfaceDefaults : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Http
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-interfacedefaults.html#cfn-cloudextensions-profileentry-interfacedefaults-http
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InheritedHttp
            /// </summary>
            public Humidifier.CloudExtensions.ProfileEntryTypes.InheritedHttp Http { get; set; }
        }

        public class SecretKey : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Reference
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-secretkey.html#cfn-cloudextensions-profileentry-secretkey-reference
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Reference { get; set; }
            /// <summary>
            /// Literal
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-secretkey.html#cfn-cloudextensions-profileentry-secretkey-literal
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Literal { get; set; }
        }

        public class VersionPolicy : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// UpdateStrategy
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-versionpolicy.html#cfn-cloudextensions-profileentry-versionpolicy-updatestrategy
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic UpdateStrategy { get; set; }
            /// <summary>
            /// VersionSelector
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-versionpolicy.html#cfn-cloudextensions-profileentry-versionpolicy-versionselector
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic VersionSelector { get; set; }
        }
    }
}