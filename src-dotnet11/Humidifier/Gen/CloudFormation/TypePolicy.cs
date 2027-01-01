namespace Humidifier.CloudFormation
{
    using global::System.Collections.Generic;

    public class TypePolicy : Humidifier.Base.BaseResource, IHavePolicyDocument_Json, IHaveTypeArn
    {
        public class Attributes
        {
            public static string OrganizationId =  "OrganizationId" ;
            public static string OwnerAccountId =  "OwnerAccountId" ;
            public static string UpdatedAt =  "UpdatedAt" ;
        }

        public override string AWSTypeName { get => AWS.CloudFormation.TypePolicy; }

        /// <summary>
        /// PolicyDocument
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudformation-typepolicy.html#cfn-cloudformation-typepolicy-policydocument
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: Json
        /// </summary>
        [Required]
        public Union<object, BaseFunction>? PolicyDocument { get; set; }

        /// <summary>
        /// TypeArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudformation-typepolicy.html#cfn-cloudformation-typepolicy-typearn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? TypeArn { get; set; }
    }
}