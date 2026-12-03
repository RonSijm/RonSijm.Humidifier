namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;
    using ProductDisplayOrderTypes;

    public class ProductDisplayOrder : Humidifier.Base.BaseResource, IHaveProductId
    {
        public override string AWSTypeName { get => AWS.APIPortal.ProductDisplayOrder; }
        /// <summary>
        /// ProductPageArns
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productdisplayorder.html#cfn-apiportal-productdisplayorder-productpagearns
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public dynamic ProductPageArns { get; set; }
        /// <summary>
        /// OverviewPageArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productdisplayorder.html#cfn-apiportal-productdisplayorder-overviewpagearn
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic OverviewPageArn { get; set; }
        /// <summary>
        /// Contents
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productdisplayorder.html#cfn-apiportal-productdisplayorder-contents
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Section
        /// </summary>
        public List<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> Contents { get; set; }

        /// <summary>
        /// ProductId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productdisplayorder.html#cfn-apiportal-productdisplayorder-productid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic ProductId { get; set; }
    }

    namespace ProductDisplayOrderTypes
    {
        public class Section : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ProductApiPageArns
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productdisplayorder-section.html#cfn-apiportal-productdisplayorder-section-productapipagearns
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic ProductApiPageArns { get; set; }
            /// <summary>
            /// SectionName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-productdisplayorder-section.html#cfn-apiportal-productdisplayorder-section-sectionname
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SectionName { get; set; }
        }
    }
}