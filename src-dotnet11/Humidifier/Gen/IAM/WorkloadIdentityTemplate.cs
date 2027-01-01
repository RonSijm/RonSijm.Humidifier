namespace Humidifier.IAM
{
    using global::System.Collections.Generic;
    using WorkloadIdentityTemplateTypes;

    public class WorkloadIdentityTemplate : Humidifier.Base.BaseResource, IHavePathPattern_Json, IHaveDescription_Json, IHaveResourceScope_Json, IHaveAttestationPolicy_Json, IHaveWorkloadIdentityProviderArn_Json, IHaveIAMWorkloadIdentityTemplateTypesTemplateDefinitionTemplateDefinition, IHavePathPrefix_Json, IHaveTags_Json, IHaveName_Json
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
        public Union<object, BaseFunction>? PathPattern { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-description
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        public Union<object, BaseFunction>? Description { get; set; }
        /// <summary>
        /// ResourceScope
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-resourcescope
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        public Union<object, BaseFunction>? ResourceScope { get; set; }
        /// <summary>
        /// AttestationPolicy
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-attestationpolicy
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Json
        /// </summary>
        public Union<object, BaseFunction>? AttestationPolicy { get; set; }
        /// <summary>
        /// WorkloadIdentityProviderArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-workloadidentityproviderarn
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        public Union<object, BaseFunction>? WorkloadIdentityProviderArn { get; set; }
        /// <summary>
        /// TemplateDefinition
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-templatedefinition
        /// Required: False
        /// UpdateType: Immutable
        /// Type: TemplateDefinition
        /// </summary>
        public Union<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition, BaseFunction>? TemplateDefinition { get; set; }
        /// <summary>
        /// PathPrefix
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-pathprefix
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        public Union<object, BaseFunction>? PathPrefix { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-tags
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Json
        /// </summary>
        public Union<object, BaseFunction>? Tags { get; set; }
        /// <summary>
        /// Name
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentitytemplate.html#cfn-iam-workloadidentitytemplate-name
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        public Union<object, BaseFunction>? Name { get; set; }
    }

    namespace WorkloadIdentityTemplateTypes
    {
        public class ReplacementValuesItems : Humidifier.Base.BaseSubResource, IHaveStringListOfValues
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentitytemplate-replacementvaluesitems.html#cfn-iam-workloadidentitytemplate-replacementvaluesitems-values
            /// Required: True
            /// UpdateType: Immutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Values { get; set; }
        }

        public class TemplateDefinition : Humidifier.Base.BaseSubResource, IHaveTemplateDefinitionArn, IHaveMapOfIAMWorkloadIdentityTemplateTypesReplacementValuesItemsReplacementValues
        {
            /// <summary>
            /// TemplateDefinitionArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentitytemplate-templatedefinition.html#cfn-iam-workloadidentitytemplate-templatedefinition-templatedefinitionarn
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TemplateDefinitionArn { get; set; }
            /// <summary>
            /// ReplacementValues
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentitytemplate-templatedefinition.html#cfn-iam-workloadidentitytemplate-templatedefinition-replacementvalues
            /// Required: False
            /// UpdateType: Immutable
            /// Type: Map
            /// ItemType: ReplacementValuesItems
            /// </summary>
            public Union<IReadOnlyDictionary<string, Humidifier.IAM.WorkloadIdentityTemplateTypes.ReplacementValuesItems>, IReadOnlyDictionary<string, Union<Humidifier.IAM.WorkloadIdentityTemplateTypes.ReplacementValuesItems, BaseFunction>>, BaseFunction>? ReplacementValues { get; set; }
        }
    }
}