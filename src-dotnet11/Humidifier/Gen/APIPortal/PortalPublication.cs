namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;

    public class PortalPublication : Humidifier.Base.BaseResource, IHaveDescription, IHaveChangeToken, IHavePortalArn
    {
        public override string AWSTypeName { get => AWS.APIPortal.PortalPublication; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portalpublication.html#cfn-apiportal-portalpublication-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }

        /// <summary>
        /// ChangeToken
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portalpublication.html#cfn-apiportal-portalpublication-changetoken
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ChangeToken { get; set; }

        /// <summary>
        /// PortalArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-portalpublication.html#cfn-apiportal-portalpublication-portalarn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? PortalArn { get; set; }
    }
}