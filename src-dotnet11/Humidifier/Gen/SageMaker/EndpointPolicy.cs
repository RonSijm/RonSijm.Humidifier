namespace Humidifier.SageMaker
{
    using global::System.Collections.Generic;

    public class EndpointPolicy : Humidifier.Base.BaseResource, IHavePolicyDocument_Json, IHaveEndpointArn
    {
        public class Attributes
        {
            public static string EndpointName =  "EndpointName" ;
        }

        public override string AWSTypeName { get => AWS.SageMaker.EndpointPolicy; }

        /// <summary>
        /// PolicyDocument
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-sagemaker-endpointpolicy.html#cfn-sagemaker-endpointpolicy-policydocument
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: Json
        /// </summary>
        [Required]
        public Union<object, BaseFunction>? PolicyDocument { get; set; }

        /// <summary>
        /// EndpointArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-sagemaker-endpointpolicy.html#cfn-sagemaker-endpointpolicy-endpointarn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? EndpointArn { get; set; }
    }
}