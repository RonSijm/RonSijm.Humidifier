namespace Humidifier.RAM
{
    using global::System.Collections.Generic;
    using PermissionAssociationTypes;

    public class PermissionAssociation : Humidifier.Base.BaseResource
    {
        public class Attributes
        {
            public static string IsDefault =  "IsDefault" ;
            public static string LastUpdatedTime =  "LastUpdatedTime" ;
            public static string ResourceType =  "ResourceType" ;
            public static string FeatureSet =  "FeatureSet" ;
            public static string AssociationStatus =  "AssociationStatus" ;
            public static string PermissionVersion =  "PermissionVersion" ;
        }

        public override string AWSTypeName { get => AWS.RAM.PermissionAssociation; }
        /// <summary>
        /// Replace
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-permissionassociation.html#cfn-ram-permissionassociation-replace
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public dynamic Replace { get; set; }

        /// <summary>
        /// ResourceShareArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-permissionassociation.html#cfn-ram-permissionassociation-resourcesharearn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic ResourceShareArn { get; set; }

        /// <summary>
        /// PermissionArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-permissionassociation.html#cfn-ram-permissionassociation-permissionarn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic PermissionArn { get; set; }
        /// <summary>
        /// PermissionTemplateParameters
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-permissionassociation.html#cfn-ram-permissionassociation-permissiontemplateparameters
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: PermissionTemplateParameter
        /// </summary>
        public List<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> PermissionTemplateParameters { get; set; }
    }

    namespace PermissionAssociationTypes
    {
        public class PermissionTemplateParameter : Humidifier.Base.BaseSubResource, IHaveName, IHaveValues
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ram-permissionassociation-permissiontemplateparameter.html#cfn-ram-permissionassociation-permissiontemplateparameter-values
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Values { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ram-permissionassociation-permissiontemplateparameter.html#cfn-ram-permissionassociation-permissiontemplateparameter-name
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Name { get; set; }
        }
    }
}