namespace Humidifier.CloudExtensions
{
    using global::System.Collections.Generic;
    using ProfileEntryTypes;

    public class ProfileEntry : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveProfileId, IHaveListOfCloudExtensionsProfileEntryTypesInterfaceInterfaces, IHaveDescription, IHaveCloudExtensionsProfileEntryTypesVersionPolicyVersionPolicy, IHaveExtensionId, IHaveExecutionRole, IHaveSettings_Json, IHaveStringListOfApprove, IHaveName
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
        public Union<string, BaseFunction>? ProfileId { get; set; }
        /// <summary>
        /// Interfaces
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-interfaces
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Interface
        /// </summary>
        public Union<IReadOnlyList<Humidifier.CloudExtensions.ProfileEntryTypes.Interface>, IReadOnlyList<Union<Humidifier.CloudExtensions.ProfileEntryTypes.Interface, BaseFunction>>, BaseFunction>? Interfaces { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }
        /// <summary>
        /// VersionPolicy
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-versionpolicy
        /// Required: False
        /// UpdateType: Mutable
        /// Type: VersionPolicy
        /// </summary>
        public Union<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy, BaseFunction>? VersionPolicy { get; set; }

        /// <summary>
        /// ExtensionId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-extensionid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ExtensionId { get; set; }
        /// <summary>
        /// ExecutionRole
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-executionrole
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? ExecutionRole { get; set; }
        /// <summary>
        /// Settings
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-settings
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Json
        /// </summary>
        public Union<object, BaseFunction>? Settings { get; set; }
        /// <summary>
        /// Approve
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-approve
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Approve { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudextensions-profileentry.html#cfn-cloudextensions-profileentry-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace ProfileEntryTypes
    {
        public class Authentication : Humidifier.Base.BaseSubResource, IHaveRuntimeCredentials_Json, IHaveCloudExtensionsProfileEntryTypesExtensionKeyExtensionKey, IHaveNone_Boolean
        {
            /// <summary>
            /// RuntimeCredentials
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-authentication.html#cfn-cloudextensions-profileentry-authentication-runtimecredentials
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? RuntimeCredentials { get; set; }
            /// <summary>
            /// ExtensionKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-authentication.html#cfn-cloudextensions-profileentry-authentication-extensionkey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ExtensionKey
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey, BaseFunction>? ExtensionKey { get; set; }
            /// <summary>
            /// None
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-authentication.html#cfn-cloudextensions-profileentry-authentication-none
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? None { get; set; }
        }

        public class Aws : Humidifier.Base.BaseSubResource, IHaveServices_Json
        {
            /// <summary>
            /// Services
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-aws.html#cfn-cloudextensions-profileentry-aws-services
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? Services { get; set; }
        }

        public class CapabilityDefinition : Humidifier.Base.BaseSubResource, IHaveCloudExtensionsProfileEntryTypesExecExec, IHaveCloudExtensionsProfileEntryTypesFilesystemFilesystem, IHaveCloudExtensionsProfileEntryTypesAwsAws
        {
            /// <summary>
            /// Exec
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-capabilitydefinition.html#cfn-cloudextensions-profileentry-capabilitydefinition-exec
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Exec
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileEntryTypes.Exec, BaseFunction>? Exec { get; set; }
            /// <summary>
            /// Filesystem
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-capabilitydefinition.html#cfn-cloudextensions-profileentry-capabilitydefinition-filesystem
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Filesystem
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileEntryTypes.Filesystem, BaseFunction>? Filesystem { get; set; }
            /// <summary>
            /// Aws
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-capabilitydefinition.html#cfn-cloudextensions-profileentry-capabilitydefinition-aws
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Aws
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileEntryTypes.Aws, BaseFunction>? Aws { get; set; }
        }

        public class Exec : Humidifier.Base.BaseSubResource, IHaveStringListOfArgs, IHaveTimeoutInSeconds_Double, IHaveCommand
        {
            /// <summary>
            /// Args
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-exec.html#cfn-cloudextensions-profileentry-exec-args
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Args { get; set; }
            /// <summary>
            /// TimeoutInSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-exec.html#cfn-cloudextensions-profileentry-exec-timeoutinseconds
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Double
            /// </summary>
            public Union<double, BaseFunction>? TimeoutInSeconds { get; set; }
            /// <summary>
            /// Command
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-exec.html#cfn-cloudextensions-profileentry-exec-command
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Command { get; set; }
        }

        public class ExtensionKey : Humidifier.Base.BaseSubResource, IHaveCloudExtensionsProfileEntryTypesSecretKeySecretKey, IHaveAccessKeyId
        {
            /// <summary>
            /// SecretKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-extensionkey.html#cfn-cloudextensions-profileentry-extensionkey-secretkey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SecretKey
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey, BaseFunction>? SecretKey { get; set; }
            /// <summary>
            /// AccessKeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-extensionkey.html#cfn-cloudextensions-profileentry-extensionkey-accesskeyid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AccessKeyId { get; set; }
        }

        public class Filesystem : Humidifier.Base.BaseSubResource, IHaveCreateMode, IHaveStringListOfPaths, IHaveAccessMode, IHaveDirectory
        {
            /// <summary>
            /// CreateMode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-filesystem.html#cfn-cloudextensions-profileentry-filesystem-createmode
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CreateMode { get; set; }
            /// <summary>
            /// Paths
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-filesystem.html#cfn-cloudextensions-profileentry-filesystem-paths
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Paths { get; set; }
            /// <summary>
            /// AccessMode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-filesystem.html#cfn-cloudextensions-profileentry-filesystem-accessmode
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AccessMode { get; set; }
            /// <summary>
            /// Directory
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-filesystem.html#cfn-cloudextensions-profileentry-filesystem-directory
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Directory { get; set; }
        }

        public class Http : Humidifier.Base.BaseSubResource, IHaveCloudExtensionsProfileEntryTypesAuthenticationAuthentication, IHaveBasePath
        {
            /// <summary>
            /// Authentication
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-http.html#cfn-cloudextensions-profileentry-http-authentication
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Authentication
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication, BaseFunction>? Authentication { get; set; }
            /// <summary>
            /// BasePath
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-http.html#cfn-cloudextensions-profileentry-http-basepath
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BasePath { get; set; }
        }

        public class Inherited : Humidifier.Base.BaseSubResource, IHaveCloudExtensionsProfileEntryTypesInterfaceDefaultsInterfaceDefaults, IHaveExecutionRole
        {
            /// <summary>
            /// InterfaceDefaults
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inherited.html#cfn-cloudextensions-profileentry-inherited-interfacedefaults
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InterfaceDefaults
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileEntryTypes.InterfaceDefaults, BaseFunction>? InterfaceDefaults { get; set; }
            /// <summary>
            /// ExecutionRole
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inherited.html#cfn-cloudextensions-profileentry-inherited-executionrole
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ExecutionRole { get; set; }
        }

        public class InheritedAuthentication : Humidifier.Base.BaseSubResource, IHaveRuntimeCredentials_Json, IHaveCloudExtensionsProfileEntryTypesInheritedExtensionKeyExtensionKey, IHaveNone_Boolean
        {
            /// <summary>
            /// RuntimeCredentials
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inheritedauthentication.html#cfn-cloudextensions-profileentry-inheritedauthentication-runtimecredentials
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? RuntimeCredentials { get; set; }
            /// <summary>
            /// ExtensionKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inheritedauthentication.html#cfn-cloudextensions-profileentry-inheritedauthentication-extensionkey
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InheritedExtensionKey
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileEntryTypes.InheritedExtensionKey, BaseFunction>? ExtensionKey { get; set; }
            /// <summary>
            /// None
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inheritedauthentication.html#cfn-cloudextensions-profileentry-inheritedauthentication-none
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? None { get; set; }
        }

        public class InheritedExtensionKey : Humidifier.Base.BaseSubResource, IHaveAccessKeyId
        {
            /// <summary>
            /// AccessKeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inheritedextensionkey.html#cfn-cloudextensions-profileentry-inheritedextensionkey-accesskeyid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AccessKeyId { get; set; }
        }

        public class InheritedHttp : Humidifier.Base.BaseSubResource, IHaveCloudExtensionsProfileEntryTypesInheritedAuthenticationAuthentication
        {
            /// <summary>
            /// Authentication
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-inheritedhttp.html#cfn-cloudextensions-profileentry-inheritedhttp-authentication
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InheritedAuthentication
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileEntryTypes.InheritedAuthentication, BaseFunction>? Authentication { get; set; }
        }

        public class Interface : Humidifier.Base.BaseSubResource, IHaveCloudExtensionsProfileEntryTypesHttpHttp, IHaveInterfaceId
        {
            /// <summary>
            /// Http
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-interface.html#cfn-cloudextensions-profileentry-interface-http
            /// Required: True
            /// UpdateType: Mutable
            /// Type: Http
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileEntryTypes.Http, BaseFunction>? Http { get; set; }
            /// <summary>
            /// InterfaceId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-interface.html#cfn-cloudextensions-profileentry-interface-interfaceid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? InterfaceId { get; set; }
        }

        public class InterfaceDefaults : Humidifier.Base.BaseSubResource, IHaveCloudExtensionsProfileEntryTypesInheritedHttpHttp
        {
            /// <summary>
            /// Http
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-interfacedefaults.html#cfn-cloudextensions-profileentry-interfacedefaults-http
            /// Required: False
            /// UpdateType: Mutable
            /// Type: InheritedHttp
            /// </summary>
            public Union<Humidifier.CloudExtensions.ProfileEntryTypes.InheritedHttp, BaseFunction>? Http { get; set; }
        }

        public class SecretKey : Humidifier.Base.BaseSubResource, IHaveReference, IHaveLiteral
        {
            /// <summary>
            /// Reference
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-secretkey.html#cfn-cloudextensions-profileentry-secretkey-reference
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Reference { get; set; }
            /// <summary>
            /// Literal
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-secretkey.html#cfn-cloudextensions-profileentry-secretkey-literal
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Literal { get; set; }
        }

        public class VersionPolicy : Humidifier.Base.BaseSubResource, IHaveUpdateStrategy, IHaveVersionSelector
        {
            /// <summary>
            /// UpdateStrategy
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-versionpolicy.html#cfn-cloudextensions-profileentry-versionpolicy-updatestrategy
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? UpdateStrategy { get; set; }
            /// <summary>
            /// VersionSelector
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudextensions-profileentry-versionpolicy.html#cfn-cloudextensions-profileentry-versionpolicy-versionselector
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? VersionSelector { get; set; }
        }
    }
}