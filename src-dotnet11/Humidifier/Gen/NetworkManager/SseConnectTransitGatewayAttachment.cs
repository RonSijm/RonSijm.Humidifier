namespace Humidifier.NetworkManager
{
    using global::System.Collections.Generic;

    public class SseConnectTransitGatewayAttachment : Humidifier.Base.BaseResource, IHaveTags, IHaveTransitGatewayArn, IHaveSseConnectId
    {
        public class Attributes
        {
            public static string SseConnectTransitGatewayAttachmentId =  "SseConnectTransitGatewayAttachmentId" ;
            public static string State =  "State" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string OwnerAccountId =  "OwnerAccountId" ;
            public static string Arn =  "Arn" ;
            public static string UpdatedAt =  "UpdatedAt" ;
            public static string SseConnectTransitGatewayAttachmentArn =  "SseConnectTransitGatewayAttachmentArn" ;
            public static string TransitGatewayAttachmentId =  "TransitGatewayAttachmentId" ;
        }

        public override string AWSTypeName { get => AWS.NetworkManager.SseConnectTransitGatewayAttachment; }

        /// <summary>
        /// TransitGatewayArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnecttransitgatewayattachment.html#cfn-networkmanager-sseconnecttransitgatewayattachment-transitgatewayarn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? TransitGatewayArn { get; set; }

        /// <summary>
        /// SseConnectId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnecttransitgatewayattachment.html#cfn-networkmanager-sseconnecttransitgatewayattachment-sseconnectid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? SseConnectId { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-networkmanager-sseconnecttransitgatewayattachment.html#cfn-networkmanager-sseconnecttransitgatewayattachment-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }
}