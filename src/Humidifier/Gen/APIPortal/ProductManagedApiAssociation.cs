namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;

    public class ProductManagedApiAssociation : Humidifier.Base.BaseResource, IHaveProductId
    {
        public override string AWSTypeName { get => AWS.APIPortal.ProductManagedApiAssociation; }

        /// <summary>
        /// ManagedApiIds
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productmanagedapiassociation.html#cfn-apiportal-productmanagedapiassociation-managedapiids
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public dynamic ManagedApiIds { get; set; }

        /// <summary>
        /// ProductId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-productmanagedapiassociation.html#cfn-apiportal-productmanagedapiassociation-productid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic ProductId { get; set; }
    }
}