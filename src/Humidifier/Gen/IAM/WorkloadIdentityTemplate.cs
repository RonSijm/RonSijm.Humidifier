namespace Humidifier.IAM
{
    using global::System.Collections.Generic;
    using WorkloadIdentityTemplateTypes;

    public class WorkloadIdentityTemplate : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveDescription, IHaveDynamicTags
    {
        public class Attributes
        {
            public static string Arn =  "Arn" ;
        }

        public override string AWSTypeName { get => AWS.IAM.WorkloadIdentityTemplate; }
        /// <summary>
        /// PathPattern
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-pathpattern
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        public dynamic PathPattern { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-description
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        public dynamic Description { get; set; }
        /// <summary>
        /// ResourceScope
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-resourcescope
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        public dynamic ResourceScope { get; set; }
        /// <summary>
        /// AttestationPolicy
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-attestationpolicy
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Json
        /// </summary>
        public dynamic AttestationPolicy { get; set; }
        /// <summary>
        /// WorkloadIdentityProviderArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-workloadidentityproviderarn
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        public dynamic WorkloadIdentityProviderArn { get; set; }
        /// <summary>
        /// TemplateDefinition
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-templatedefinition
        /// Required: False
        /// UpdateType: Immutable
        /// Type: TemplateDefinition
        /// </summary>
        public Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition TemplateDefinition { get; set; }
        /// <summary>
        /// PathPrefix
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-pathprefix
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        public dynamic PathPrefix { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-tags
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Json
        /// </summary>
        public dynamic Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace WorkloadIdentityTemplateTypes
    {
        public class ReplacementValuesItems : Humidifier.Base.BaseSubResource, IHaveValues
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentitytemplate-replacementvaluesitems.html#cfn-iam-workloadidentitytemplate-replacementvaluesitems-values
            /// Required: True
            /// UpdateType: Immutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Values { get; set; }
        }

        public class TemplateDefinition : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// TemplateDefinitionArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentitytemplate-templatedefinition.html#cfn-iam-workloadidentitytemplate-templatedefinition-templatedefinitionarn
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TemplateDefinitionArn { get; set; }
            /// <summary>
            /// ReplacementValues
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentitytemplate-templatedefinition.html#cfn-iam-workloadidentitytemplate-templatedefinition-replacementvalues
            /// Required: False
            /// UpdateType: Immutable
            /// Type: Map
            /// ItemType: ReplacementValuesItems
            /// </summary>
            public Dictionary<string, Humidifier.IAM.WorkloadIdentityTemplateTypes.ReplacementValuesItems> ReplacementValues { get; set; }
        }
    }
}