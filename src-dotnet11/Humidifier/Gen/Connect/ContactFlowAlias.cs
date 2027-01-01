namespace Humidifier.Connect
{
    using global::System.Collections.Generic;

    public class ContactFlowAlias : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveDescription, IHaveContactFlowId, IHaveContactFlowVersion_Integer, IHaveName
    {
        public class Attributes
        {
            public static string ContactFlowAliasArn =  "ContactFlowAliasArn" ;
            public static string AliasId =  "AliasId" ;
        }

        public override string AWSTypeName { get => AWS.Connect.ContactFlowAlias; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-contactflowalias.html#cfn-connect-contactflowalias-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }

        /// <summary>
        /// ContactFlowId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-contactflowalias.html#cfn-connect-contactflowalias-contactflowid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ContactFlowId { get; set; }

        /// <summary>
        /// ContactFlowVersion
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-contactflowalias.html#cfn-connect-contactflowalias-contactflowversion
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        [Required]
        public Union<int, BaseFunction>? ContactFlowVersion { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }
}