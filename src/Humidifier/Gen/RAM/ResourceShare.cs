namespace Humidifier.RAM
{
    using global::System.Collections.Generic;
    using ResourceShareTypes;

    public class ResourceShare : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHavePrincipals, IHaveResourceArns
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string CreationTime =  "CreationTime" ;
            public static string LastUpdatedTime =  "LastUpdatedTime" ;
            public static string OwningAccountId =  "OwningAccountId" ;
            public static string FeatureSet =  "FeatureSet" ;
            public static string Arn =  "Arn" ;
        }

        public override string AWSTypeName { get => AWS.RAM.ResourceShare; }
        /// <summary>
        /// ResourceShareConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-resourceshare.html#cfn-ram-resourceshare-resourceshareconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ResourceShareConfiguration
        /// </summary>
        public Humidifier.RAM.ResourceShareTypes.ResourceShareConfiguration ResourceShareConfiguration { get; set; }
        /// <summary>
        /// PermissionArns
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-resourceshare.html#cfn-ram-resourceshare-permissionarns
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public dynamic PermissionArns { get; set; }
        /// <summary>
        /// Principals
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-resourceshare.html#cfn-ram-resourceshare-principals
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public dynamic Principals { get; set; }
        /// <summary>
        /// PermissionTemplateParameters
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-resourceshare.html#cfn-ram-resourceshare-permissiontemplateparameters
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: PermissionArnTemplateParameters
        /// </summary>
        public List<Humidifier.RAM.ResourceShareTypes.PermissionArnTemplateParameters> PermissionTemplateParameters { get; set; }
        /// <summary>
        /// AllowExternalPrincipals
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-resourceshare.html#cfn-ram-resourceshare-allowexternalprincipals
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public dynamic AllowExternalPrincipals { get; set; }
        /// <summary>
        /// Sources
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-resourceshare.html#cfn-ram-resourceshare-sources
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public dynamic Sources { get; set; }
        /// <summary>
        /// ResourceArns
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-resourceshare.html#cfn-ram-resourceshare-resourcearns
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public dynamic ResourceArns { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-resourceshare.html#cfn-ram-resourceshare-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace ResourceShareTypes
    {
        public class PermissionArnTemplateParameters : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// PermissionArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ram-resourceshare-permissionarntemplateparameters.html#cfn-ram-resourceshare-permissionarntemplateparameters-permissionarn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic PermissionArn { get; set; }
            /// <summary>
            /// PermissionTemplateParameters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ram-resourceshare-permissionarntemplateparameters.html#cfn-ram-resourceshare-permissionarntemplateparameters-permissiontemplateparameters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: PermissionTemplateParameter
            /// </summary>
            public List<Humidifier.RAM.ResourceShareTypes.PermissionTemplateParameter> PermissionTemplateParameters { get; set; }
        }

        public class PermissionTemplateParameter : Humidifier.Base.BaseSubResource, IHaveName, IHaveValues
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ram-resourceshare-permissiontemplateparameter.html#cfn-ram-resourceshare-permissiontemplateparameter-values
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Values { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ram-resourceshare-permissiontemplateparameter.html#cfn-ram-resourceshare-permissiontemplateparameter-name
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Name { get; set; }
        }

        public class ResourceShareConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ExclusiveAccountAccess
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ram-resourceshare-resourceshareconfiguration.html#cfn-ram-resourceshare-resourceshareconfiguration-exclusiveaccountaccess
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic ExclusiveAccountAccess { get; set; }
            /// <summary>
            /// RetainSharingOnAccountLeaveOrganization
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ram-resourceshare-resourceshareconfiguration.html#cfn-ram-resourceshare-resourceshareconfiguration-retainsharingonaccountleaveorganization
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic RetainSharingOnAccountLeaveOrganization { get; set; }
        }
    }
}