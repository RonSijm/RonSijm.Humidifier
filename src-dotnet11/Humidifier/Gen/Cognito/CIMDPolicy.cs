namespace Humidifier.Cognito
{
    using global::System.Collections.Generic;

    public class CIMDPolicy : Humidifier.Base.BaseResource, IHaveUserPoolId, IHavePolicyName, IHaveStringListOfURLPatterns, IHaveClientId, IHaveCacheDuration_Integer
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
        public Union<string, BaseFunction>? UserPoolId { get; set; }

        /// <summary>
        /// PolicyName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-cimdpolicy.html#cfn-cognito-cimdpolicy-policyname
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? PolicyName { get; set; }

        /// <summary>
        /// URLPatterns
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-cimdpolicy.html#cfn-cognito-cimdpolicy-urlpatterns
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? URLPatterns { get; set; }

        /// <summary>
        /// ClientId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-cimdpolicy.html#cfn-cognito-cimdpolicy-clientid
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ClientId { get; set; }
        /// <summary>
        /// CacheDuration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-cimdpolicy.html#cfn-cognito-cimdpolicy-cacheduration
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? CacheDuration { get; set; }
    }
}