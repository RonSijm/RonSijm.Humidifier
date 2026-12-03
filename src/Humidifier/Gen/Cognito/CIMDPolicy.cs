namespace Humidifier.Cognito
{
    using global::System.Collections.Generic;

    public class CIMDPolicy : Humidifier.Base.BaseResource, IHavePolicyName, IHaveClientId, IHaveUserPoolId
    {
        public class Attributes
        {
            public static string CIMDPolicyId =  "CIMDPolicyId" ;
        }

        public override string AWSTypeName { get => AWS.Cognito.CIMDPolicy; }

        /// <summary>
        /// UserPoolId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-cimdpolicy.html#cfn-cognito-cimdpolicy-userpoolid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic UserPoolId { get; set; }

        /// <summary>
        /// PolicyName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-cimdpolicy.html#cfn-cognito-cimdpolicy-policyname
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic PolicyName { get; set; }

        /// <summary>
        /// URLPatterns
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-cimdpolicy.html#cfn-cognito-cimdpolicy-urlpatterns
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public dynamic URLPatterns { get; set; }

        /// <summary>
        /// ClientId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-cimdpolicy.html#cfn-cognito-cimdpolicy-clientid
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic ClientId { get; set; }
        /// <summary>
        /// CacheDuration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-cimdpolicy.html#cfn-cognito-cimdpolicy-cacheduration
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public dynamic CacheDuration { get; set; }
    }
}