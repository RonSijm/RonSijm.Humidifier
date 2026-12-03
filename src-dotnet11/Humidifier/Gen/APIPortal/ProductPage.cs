namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;
    using ProductPageTypes;

    public class ProductPage : Humidifier.Base.BaseResource, IHaveTags, IHaveProductId, IHaveAPIPortalProductPageTypesDisplayContentDisplayContent
    {
        public class Attributes
        {
            public static string ProductPageArn =  "ProductPageArn" ;
            public static string ProductPageId =  "ProductPageId" ;
            public static string UpdatedAt =  "UpdatedAt" ;
        }

        public override string AWSTypeName { get => AWS.APIPortal.ProductPage; }

        /// <summary>
        /// ProductId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productpage.html#cfn-apiportal-productpage-productid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ProductId { get; set; }

        /// <summary>
        /// DisplayContent
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productpage.html#cfn-apiportal-productpage-displaycontent
        /// Required: True
        /// UpdateType: Mutable
        /// Type: DisplayContent
        /// </summary>
        [Required]
        public Union<Humidifier.APIPortal.ProductPageTypes.DisplayContent, BaseFunction>? DisplayContent { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productpage.html#cfn-apiportal-productpage-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace ProductPageTypes
    {
        public class DisplayContent : Humidifier.Base.BaseSubResource, IHaveTitle, IHaveBody
        {
            /// <summary>
            /// Title
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productpage-displaycontent.html#cfn-apiportal-productpage-displaycontent-title
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Title { get; set; }
            /// <summary>
            /// Body
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productpage-displaycontent.html#cfn-apiportal-productpage-displaycontent-body
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Body { get; set; }
        }
    }
}