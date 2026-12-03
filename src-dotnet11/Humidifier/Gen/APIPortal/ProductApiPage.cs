namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;
    using ProductApiPageTypes;

    public class ProductApiPage : Humidifier.Base.BaseResource, IHaveTags, IHaveManagedApiId, IHaveProductId, IHaveTryItState, IHaveAPIPortalProductApiPageTypesDisplayContentDisplayContent
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string ProductApiPageArn =  "ProductApiPageArn" ;
            public static string UpdatedAt =  "UpdatedAt" ;
            public static string StatusException =  "StatusException" ;
            public static string ProductApiPageId =  "ProductApiPageId" ;
            public static string ApiId =  "ApiId" ;
        }

        public override string AWSTypeName { get => AWS.APIPortal.ProductApiPage; }
        /// <summary>
        /// ManagedApiId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productapipage.html#cfn-apiportal-productapipage-managedapiid
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? ManagedApiId { get; set; }

        /// <summary>
        /// ProductId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productapipage.html#cfn-apiportal-productapipage-productid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ProductId { get; set; }
        /// <summary>
        /// TryItState
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productapipage.html#cfn-apiportal-productapipage-tryitstate
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? TryItState { get; set; }
        /// <summary>
        /// DisplayContent
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productapipage.html#cfn-apiportal-productapipage-displaycontent
        /// Required: False
        /// UpdateType: Mutable
        /// Type: DisplayContent
        /// </summary>
        public Union<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent, BaseFunction>? DisplayContent { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productapipage.html#cfn-apiportal-productapipage-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace ProductApiPageTypes
    {
        public class ApiId : Humidifier.Base.BaseSubResource, IHaveAPIPortalProductApiPageTypesIdentifierPartsIdentifierParts
        {
            /// <summary>
            /// IdentifierParts
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-apiid.html#cfn-apiportal-productapipage-apiid-identifierparts
            /// Required: True
            /// UpdateType: Mutable
            /// Type: IdentifierParts
            /// </summary>
            public Union<Humidifier.APIPortal.ProductApiPageTypes.IdentifierParts, BaseFunction>? IdentifierParts { get; set; }
        }

        public class DisplayContent : Humidifier.Base.BaseSubResource, IHaveApiUrl, IHaveOperationName, IHaveAPIPortalProductApiPageTypesDisplayContentOverridesOverrides, IHaveNone_Json, IHaveBody
        {
            /// <summary>
            /// ApiUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-displaycontent.html#cfn-apiportal-productapipage-displaycontent-apiurl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiUrl { get; set; }
            /// <summary>
            /// OperationName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-displaycontent.html#cfn-apiportal-productapipage-displaycontent-operationname
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? OperationName { get; set; }
            /// <summary>
            /// Overrides
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-displaycontent.html#cfn-apiportal-productapipage-displaycontent-overrides
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DisplayContentOverrides
            /// </summary>
            public Union<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides, BaseFunction>? Overrides { get; set; }
            /// <summary>
            /// None
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-displaycontent.html#cfn-apiportal-productapipage-displaycontent-none
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? None { get; set; }
            /// <summary>
            /// Body
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-displaycontent.html#cfn-apiportal-productapipage-displaycontent-body
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Body { get; set; }
        }

        public class DisplayContentOverrides : Humidifier.Base.BaseSubResource, IHaveApiUrl, IHaveOperationName, IHaveBody
        {
            /// <summary>
            /// ApiUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-displaycontentoverrides.html#cfn-apiportal-productapipage-displaycontentoverrides-apiurl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiUrl { get; set; }
            /// <summary>
            /// OperationName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-displaycontentoverrides.html#cfn-apiportal-productapipage-displaycontentoverrides-operationname
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? OperationName { get; set; }
            /// <summary>
            /// Body
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-displaycontentoverrides.html#cfn-apiportal-productapipage-displaycontentoverrides-body
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Body { get; set; }
        }

        public class IdentifierParts : Humidifier.Base.BaseSubResource, IHavePath, IHaveResourceArn, IHaveMethod
        {
            /// <summary>
            /// Path
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-identifierparts.html#cfn-apiportal-productapipage-identifierparts-path
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Path { get; set; }
            /// <summary>
            /// ResourceArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-identifierparts.html#cfn-apiportal-productapipage-identifierparts-resourcearn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ResourceArn { get; set; }
            /// <summary>
            /// Method
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-identifierparts.html#cfn-apiportal-productapipage-identifierparts-method
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Method { get; set; }
        }

        public class StatusException : Humidifier.Base.BaseSubResource, IHaveMessage, IHaveException
        {
            /// <summary>
            /// Message
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-statusexception.html#cfn-apiportal-productapipage-statusexception-message
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Message { get; set; }
            /// <summary>
            /// Exception
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productapipage-statusexception.html#cfn-apiportal-productapipage-statusexception-exception
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Exception { get; set; }
        }
    }
}