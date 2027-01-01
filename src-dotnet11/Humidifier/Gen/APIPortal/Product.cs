namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;
    using ProductTypes;

    public class Product : Humidifier.Base.BaseResource, IHaveTags, IHaveAPIPortalProductTypesApiSelectionConfigurationApiSelectionConfiguration, IHaveDescription, IHaveDisplayName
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
        public Union<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration, BaseFunction>? ApiSelectionConfiguration { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-product.html#cfn-apiportal-product-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }

        /// <summary>
        /// DisplayName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-product.html#cfn-apiportal-product-displayname
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? DisplayName { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-product.html#cfn-apiportal-product-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace ProductTypes
    {
        public class ApiSelectionConfiguration : Humidifier.Base.BaseSubResource, IHaveApiSelectionMode, IHaveListOfAPIPortalProductTypesRuleFilterRuleFilters
        {
            /// <summary>
            /// ApiSelectionMode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-product-apiselectionconfiguration.html#cfn-apiportal-product-apiselectionconfiguration-apiselectionmode
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ApiSelectionMode { get; set; }
            /// <summary>
            /// RuleFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-product-apiselectionconfiguration.html#cfn-apiportal-product-apiselectionconfiguration-rulefilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: RuleFilter
            /// </summary>
            public Union<IReadOnlyList<Humidifier.APIPortal.ProductTypes.RuleFilter>, IReadOnlyList<Union<Humidifier.APIPortal.ProductTypes.RuleFilter, BaseFunction>>, BaseFunction>? RuleFilters { get; set; }
        }

        public class RuleFilter : Humidifier.Base.BaseSubResource, IHaveStringListOfValues, IHaveKey
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-product-rulefilter.html#cfn-apiportal-product-rulefilter-values
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Values { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-apiportal-product-rulefilter.html#cfn-apiportal-product-rulefilter-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
        }
    }
}