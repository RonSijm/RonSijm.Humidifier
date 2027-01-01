namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;
    using ProductTypes;

    public class Product : Humidifier.Base.BaseResource, IHaveTags, IHaveDescription, IHaveDisplayName
    {
        public class Attributes
        {
            public static string ProductArn =  "ProductArn" ;
            public static string Status =  "Status" ;
            public static string ProductId =  "ProductId" ;
            public static string UpdatedAt =  "UpdatedAt" ;
        }

        public override string AWSTypeName { get => AWS.APIPortal.Product; }
        /// <summary>
        /// ApiSelectionConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-product.html#cfn-apiportal-product-apiselectionconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ApiSelectionConfiguration
        /// </summary>
        public Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration ApiSelectionConfiguration { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-product.html#cfn-apiportal-product-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Description { get; set; }

        /// <summary>
        /// DisplayName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-product.html#cfn-apiportal-product-displayname
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic DisplayName { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-product.html#cfn-apiportal-product-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }

    namespace ProductTypes
    {
        public class ApiSelectionConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ApiSelectionMode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-product-apiselectionconfiguration.html#cfn-apiportal-product-apiselectionconfiguration-apiselectionmode
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ApiSelectionMode { get; set; }
            /// <summary>
            /// RuleFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-product-apiselectionconfiguration.html#cfn-apiportal-product-apiselectionconfiguration-rulefilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: RuleFilter
            /// </summary>
            public List<Humidifier.APIPortal.ProductTypes.RuleFilter> RuleFilters { get; set; }
        }

        public class RuleFilter : Humidifier.Base.BaseSubResource, IHaveKey, IHaveValues
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-product-rulefilter.html#cfn-apiportal-product-rulefilter-values
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Values { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-product-rulefilter.html#cfn-apiportal-product-rulefilter-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Key { get; set; }
        }
    }
}