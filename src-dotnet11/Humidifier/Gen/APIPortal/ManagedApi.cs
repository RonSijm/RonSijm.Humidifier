namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;
    using ManagedApiTypes;

    public class ManagedApi : Humidifier.Base.BaseResource, IHaveTags, IHaveAPIPortalManagedApiTypesApiSignatureApiSignature
    {
        public class Attributes
        {
            public static string ManagedApiArn =  "ManagedApiArn" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string ManagedApiId =  "ManagedApiId" ;
            public static string UpdatedAt =  "UpdatedAt" ;
        }

        public override string AWSTypeName { get => AWS.APIPortal.ManagedApi; }

        /// <summary>
        /// ApiSignature
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-managedapi.html#cfn-apiportal-managedapi-apisignature
        /// Required: True
        /// UpdateType: Immutable
        /// Type: ApiSignature
        /// </summary>
        [Required]
        public Union<Humidifier.APIPortal.ManagedApiTypes.ApiSignature, BaseFunction>? ApiSignature { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-managedapi.html#cfn-apiportal-managedapi-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace ManagedApiTypes
    {
        public class ApiSignature : Humidifier.Base.BaseSubResource, IHavePath, IHaveResourceArn, IHavePort_Integer, IHaveHostname, IHaveMethod
        {
            /// <summary>
            /// Path
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-managedapi-apisignature.html#cfn-apiportal-managedapi-apisignature-path
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Path { get; set; }
            /// <summary>
            /// ResourceArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-managedapi-apisignature.html#cfn-apiportal-managedapi-apisignature-resourcearn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ResourceArn { get; set; }
            /// <summary>
            /// Port
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-managedapi-apisignature.html#cfn-apiportal-managedapi-apisignature-port
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? Port { get; set; }
            /// <summary>
            /// Hostname
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-managedapi-apisignature.html#cfn-apiportal-managedapi-apisignature-hostname
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Hostname { get; set; }
            /// <summary>
            /// Method
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-managedapi-apisignature.html#cfn-apiportal-managedapi-apisignature-method
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Method { get; set; }
        }
    }
}