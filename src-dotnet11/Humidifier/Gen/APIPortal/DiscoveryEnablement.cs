namespace Humidifier.APIPortal
{
    using global::System.Collections.Generic;

    public class DiscoveryEnablement : Humidifier.Base.BaseResource, IHaveId
    {
        public override string AWSTypeName { get => AWS.APIPortal.DiscoveryEnablement; }

        /// <summary>
        /// Id
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-apiportal-discoveryenablement.html#cfn-apiportal-discoveryenablement-id
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? Id { get; set; }
    }
}